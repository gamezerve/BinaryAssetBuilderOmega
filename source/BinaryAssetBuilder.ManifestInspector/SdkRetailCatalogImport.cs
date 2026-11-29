using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;

namespace BinaryAssetBuilder.ManifestInspector;

// Reborn: materialize the versioned stock inputs used by SDK builds from a user's installed game, never from redistributed game files.
internal static class SdkRetailCatalogImport
{
    private const int MiB = 1048576;
    private static readonly string[] Extensions = [".manifest", ".bin", ".relo", ".imp"];
    private static readonly string[] AuthoredMapProviders =
        ["CAMP_EP01_Y01_Facility_Rao", "CAMP_EP01_Y02_Blacksite_Davis", "CAMP_EP01_Y03_Compound_Rao"];
    private sealed record EntryReceipt(string Archive, string Entry, string Output, long Bytes, string Sha256);

    //-------------------------------------------------------------------------------------------------
    /** Reborn: stage and validate a complete private catalog generation before publishing it, refusing to replace an existing SDK catalog. */
    //-------------------------------------------------------------------------------------------------
    internal static void Run(string gameRoot, string sdkRoot, string language)
    {
        string game = SdkEnvironmentPreflight.DirectoryPath(gameRoot);
        string sdk = SdkEnvironmentPreflight.DirectoryPath(sdkRoot);
        if (string.Equals(game, sdk, StringComparison.OrdinalIgnoreCase)
            || SdkEnvironmentPreflight.Inside(game, sdk) || SdkEnvironmentPreflight.Inside(sdk, game))
            throw new InvalidDataException("Choose a separate writable SDK folder outside the Uprising installation.");
        if (language.Length is < 2 or > 32 || language.Any(c => !(c is >= 'A' and <= 'Z' or >= 'a' and <= 'z' or >= '0' and <= '9' or '-')))
            throw new InvalidDataException("Supply a Uprising archive language name such as English.");
        string installedData = SdkEnvironmentPreflight.DirectoryPath(Path.Combine(game, "Data"));
        string engine = Path.Combine(installedData, "ra3ep1_1.1.game");
        SdkEnvironmentPreflight.CheckPath(engine);
        if (!File.Exists(engine))
            throw new InvalidDataException("The selected installation does not contain the Uprising 1.1 game image.");

        string catalogs = Path.Combine(sdk, "catalogs");
        string target = Path.Combine(catalogs, "ra3ep1");
        SdkEnvironmentPreflight.CheckPath(target);
        string lockPath = Path.Combine(sdk, ".sdk.lock");
        SdkEnvironmentPreflight.CheckPath(lockPath);
        using var sdkLock = new FileStream(lockPath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
        if (Directory.Exists(target) || File.Exists(target))
            throw new InvalidDataException("SDK catalog already exists and was preserved. Choose a clean SDK folder.");
        Directory.CreateDirectory(catalogs);
        string stage = Path.Combine(catalogs, ".retail-next-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(stage);
        var receipts = new List<EntryReceipt>();
        try
        {
            // Reborn: extract only known linked streams. Stock audio CDATA, movies, game BINs and archives never go into a distributable setup.
            WithArchive("StaticStream.big", archive =>
            {
                foreach (string name in new[] { "static", "static_l", "static_m" })
                    InstallFamily(archive, "StaticStream.big", "data/" + name, "streams/static/" + name);
                Alias("streams/static/static.manifest", "static.manifest");
            });
            WithArchive("GlobalStream.big", archive =>
            {
                InstallFamily(archive, "GlobalStream.big", "data/global", "streams/global/global");
                InstallFamily(archive, "GlobalStream.big", "data/locale", "streams/locale/locale");
                Alias("streams/global/global.manifest", "global.manifest");
            });
            WithArchive(language + "Audio.big", archive =>
            {
                InstallFamily(archive, language + "Audio.big", "data/audio", "streams/audio/audio");
                Alias("streams/audio/audio.manifest", "audio.manifest");
            });
            WithArchive("WBData.big", archive =>
            {
                InstallFamily(archive, "WBData.big", "data/worldbuilder", "worldbuilder");
                InstallCustomData(archive, "WBData.big", "data/worldbuilder/cdata/", "cdata/");
            });
            WithArchive("MapsCampaign.big", archive =>
            {
                foreach (string map in AuthoredMapProviders)
                {
                    string source = "data/maps/official/" + map + "/";
                    string destination = "map-art/" + map + "/";
                    InstallFamily(archive, "MapsCampaign.big", source + "map", destination + "map");
                    InstallCustomData(archive, "MapsCampaign.big", source + "map/cdata/", destination + "cdata/");
                }
            });

            // Reborn: reuse the game's own source terrain TGAs for map atlas compilation, without touching SDK Art overrides.
            WithArchive("Terrain.big", archive =>
            {
                const string prefix = "art/terrain/";
                string[] textures = archive.Entries.Select(e => Normalize(e.Name)).Where(name =>
                    name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) && name.EndsWith(".tga", StringComparison.OrdinalIgnoreCase)).ToArray();
                if (textures.Length == 0) throw new InvalidDataException("Installed Terrain.big contains no terrain TGAs.");
                long total = 0;
                foreach (string texture in textures)
                {
                    string leaf = texture[prefix.Length..];
                    if (!System.Text.RegularExpressions.Regex.IsMatch(leaf, @"\A[A-Za-z0-9_.-]+\.tga\z", System.Text.RegularExpressions.RegexOptions.IgnoreCase)
                        || leaf.StartsWith('.') || leaf.EndsWith(' '))
                        throw new InvalidDataException("Unexpected installed terrain texture filename: " + leaf);
                    InstallEntry(archive, "Terrain.big", texture, "art/terrain/" + leaf);
                    total = checked(total + receipts[^1].Bytes);
                    if (total > 1024L * MiB) throw new InvalidDataException("Installed terrain textures exceed their aggregate size bound.");
                }
                Console.WriteLine($"Reborn: {textures.Length} local terrain TGAs verified.");
            });

            string strings = Path.Combine(installedData, language + ".big");
            SdkStringCatalog.CopyStock(strings, Path.Combine(stage, "gamestrings.csf"));
            Record(language + ".big", "data/gamestrings.csf", "gamestrings.csf");

            // Reborn: check the two previously embedded retail witnesses through the same bounded local reader the compiler will use.
            string staticManifest = Path.Combine(stage, "streams", "static", "static.manifest");
            var witnesses = new[] { "SovietAntiInfantryInfantry", "AlliedConstructionYard" }.Select(name =>
            {
                var (asset, bytes, _) = GameObjectStockReview.VerificationRecord(staticManifest, name);
                return new { asset.Name, Bytes = bytes.Length, Sha256 = Convert.ToHexString(SHA256.HashData(bytes)) };
            }).ToArray();
            File.WriteAllText(Path.Combine(stage, "retail-catalog.json"), JsonSerializer.Serialize(
                new { Format = "RebornLocalRetailCatalog1", Game = "Uprising 1.1", Language = language,
                    LocalGameCopy = true, GameFilesModified = false, Files = receipts, VerificationRecords = witnesses },
                new JsonSerializerOptions { WriteIndented = true }));
            Directory.Move(stage, target);
            Console.WriteLine($"Reborn: prepared {receipts.Count} checked local catalog files under {target}. The game installation was only read.");
        }
        finally
        {
            // Reborn: delete only an unpublished, directly owned staging generation, never the game or a prior catalog.
            if (Directory.Exists(stage) && Path.GetDirectoryName(stage) == catalogs
                && Path.GetFileName(stage).StartsWith(".retail-next-", StringComparison.Ordinal))
                DeleteOwned(stage);
        }

        // Reborn: keep each installed BIG open with FileAccess.Read for the duration of its bounded extraction.
        void WithArchive(string leaf, Action<BigArchive> work)
        {
            string path = Path.Combine(installedData, leaf);
            SdkEnvironmentPreflight.CheckPath(path);
            using var archive = BigArchive.Open(path, 100000, 16 * MiB);
            work(archive);
        }

        // Reborn: validate the manifest and the matched checksum/magic of every adjacent BIN/RELO/IMP.
        void InstallFamily(BigArchive archive, string leaf, string source, string destination)
        {
            foreach (string ext in Extensions)
                InstallEntry(archive, leaf, source + ext, destination + ext);
            var manifest = ManifestReader.Read(SdkEnvironmentPreflight.Read(Physical(destination + ".manifest"), 64 * MiB));
            TypeRegistryAudit.ValidateTarget(manifest.Header.Version, manifest.Header.AllTypesHash);
            if (!manifest.Header.IsLinked || manifest.Header.ContainerPrefixSize != 4 || manifest.Validate().Count != 0)
                throw new InvalidDataException("Invalid installed EP1 manifest: " + source);
            CheckHeader(".bin", 0xBABB0000u);
            CheckHeader(".relo", 0xBABE0000u);
            CheckHeader(".imp", 0xBAB10000u);
            Console.WriteLine("Reborn: local stream verified: " + destination);
            void CheckHeader(string extension, uint magic)
            {
                Span<byte> header = stackalloc byte[8];
                using var file = File.OpenRead(Physical(destination + extension));
                file.ReadExactly(header);
                if (BinaryPrimitives.ReadUInt32LittleEndian(header) != magic
                    || BinaryPrimitives.ReadUInt32LittleEndian(header[4..]) != manifest.Header.StreamChecksum)
                    throw new InvalidDataException("Installed EP1 sidecar checksum differs: " + source + extension);
            }
        }

        // Reborn: external WorldBuilder and map data may only use EA's fixed hexadecimal CDATA leaf names.
        void InstallCustomData(BigArchive archive, string leaf, string prefix, string destination)
        {
            foreach (var entry in archive.Entries.Where(e => Normalize(e.Name).StartsWith(prefix, StringComparison.OrdinalIgnoreCase)))
            {
                string name = Normalize(entry.Name)[prefix.Length..];
                if (!System.Text.RegularExpressions.Regex.IsMatch(name, @"\A(?:[0-9a-fA-F]{8}\.){4}cdata\z"))
                    throw new InvalidDataException("Unexpected installed CDATA entry name.");
                InstallEntry(archive, leaf, prefix + name, destination + name);
            }
        }

        // Reborn: archive names are lookup keys only; the SDK destination always comes from this explicit recipe.
        void InstallEntry(BigArchive archive, string leaf, string source, string destination)
        {
            var matches = archive.Entries.Where(e => Normalize(e.Name).Equals(source, StringComparison.OrdinalIgnoreCase)).ToArray();
            if (matches.Length != 1) throw new InvalidDataException($"{leaf} must contain one unambiguous {source} entry.");
            var entry = matches[0];
            string file = Physical(destination);
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            using (var output = new FileStream(file, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            using (var input = new BufferedStream(new EntryInput(archive, entry), 128 * 1024))
            {
                bool compressed = entry.StoredSize >= 2 && RefPack.IsCompressed(archive.ReadEntryRange(entry, 0, 2));
                long limit = destination.EndsWith(".manifest", StringComparison.Ordinal) ? 64L * MiB
                    : destination.EndsWith(".bin", StringComparison.Ordinal) ? 2L * 1024 * MiB
                    : destination.EndsWith(".tga", StringComparison.OrdinalIgnoreCase) ? 64L * MiB : 256L * MiB;
                if (compressed) Decode(input, output, limit);
                else
                {
                    if (entry.StoredSize > limit) throw new InvalidDataException("Installed catalog entry exceeds its size bound: " + source);
                    input.CopyTo(output, 128 * 1024);
                }
            }
            Record(leaf, source, destination);
        }

        // Reborn: maintain the existing SDK manifest lookup paths without re-decoding the same BIG payload.
        void Alias(string source, string destination)
        {
            File.Copy(Physical(source), Physical(destination), overwrite: false);
            var origin = receipts.Single(row => row.Output == source);
            Record(origin.Archive, origin.Entry, destination);
        }

        // Reborn: receipts describe relative files and their bytes, without serializing the user's game path.
        void Record(string archive, string entry, string relative)
        {
            using var file = File.OpenRead(Physical(relative));
            receipts.Add(new(archive, entry, relative, file.Length, Convert.ToHexString(SHA256.HashData(file))));
        }

        // Reborn: all output paths must stay inside the catalog generation.
        string Physical(string relative)
        {
            string path = SdkEnvironmentPreflight.Absolute(Path.Combine(stage, relative));
            if (!SdkEnvironmentPreflight.Inside(stage, path))
                throw new InvalidDataException("Catalog target escapes its private generation.");
            SdkEnvironmentPreflight.CheckPath(path);
            return path;
        }
    }

    //-------------------------------------------------------------------------------------------------
    /** Reborn: clean only checked descendants of the unique catalog staging directory without following links. */
    //-------------------------------------------------------------------------------------------------
    private static void DeleteOwned(string directory)
    {
        SdkEnvironmentPreflight.CheckPath(directory);
        foreach (var path in Directory.EnumerateFileSystemEntries(directory))
        {
            if (!SdkEnvironmentPreflight.Inside(directory, path))
                throw new InvalidDataException("Unsafe catalog cleanup target.");
            var flags = File.GetAttributes(path);
            if (flags.HasFlag(FileAttributes.ReparsePoint)) throw new InvalidDataException("Redirected catalog cleanup target retained.");
            if (flags.HasFlag(FileAttributes.Directory)) DeleteOwned(path);
            else File.Delete(path);
        }
        Directory.Delete(directory);
    }

    // Reborn: a stream view cannot read outside its selected BIG entry, and never owns the game archive.
    private sealed class EntryInput(BigArchive archive, BigEntry entry) : Stream
    {
        private long position;
        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => entry.StoredSize;
        public override long Position { get => position; set => throw new NotSupportedException(); }
        public override int Read(byte[] buffer, int offset, int count) => Read(buffer.AsSpan(offset, count));
        public override int Read(Span<byte> buffer)
        {
            int count = (int)Math.Min(buffer.Length, Length - position);
            if (count > 0) archive.ReadEntryRange(entry, position, buffer[..count]);
            position += count;
            return count;
        }
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void Flush() => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }

    //-------------------------------------------------------------------------------------------------
    /** Reborn: stream large RefPack records on x86 with only the 128 KiB back-reference window in memory. */
    //-------------------------------------------------------------------------------------------------
    internal static void Decode(Stream input, Stream output, long maxBytes)
    {
        int flags = ReadByte();
        if ((flags & 31) != 0x10 || ReadByte() != 0xFB) throw new InvalidDataException("Invalid installed RefPack signature.");
        int width = (flags & 0x80) != 0 ? 4 : 3;
        if ((flags & 1) != 0) ReadSize();
        long declared = ReadSize();
        if (declared < 0 || declared > maxBytes) throw new InvalidDataException("Installed RefPack stream exceeds its output limit.");
        const int Window = 0x20000;
        byte[] ring = new byte[Window];
        long produced = 0;
        int index = 0;
        while (true)
        {
            int control = ReadByte();
            if (control >= 0xFC)
            {
                Literals(control & 3);
                if (produced != declared) throw new InvalidDataException("Installed RefPack length differs from its header.");
                output.Write(ring, 0, index);
                return;
            }
            if (control >= 0xE0)
            {
                Literals(((control & 31) << 2) + 4);
                continue;
            }
            int a = ReadByte(), literals, count, back;
            if (control >= 0xC0)
            {
                int b = ReadByte(), c = ReadByte();
                literals = control & 3;
                count = ((control & 12) << 6) + c + 5;
                back = ((control & 16) << 12) + (a << 8) + b + 1;
            }
            else if (control >= 0x80)
            {
                int b = ReadByte();
                literals = a >> 6;
                count = (control & 63) + 4;
                back = ((a & 63) << 8) + b + 1;
            }
            else
            {
                literals = control & 3;
                count = ((control & 28) >> 2) + 3;
                back = ((control & 96) << 3) + a + 1;
            }
            Literals(literals);
            if (back > produced || back > Window || count > declared - produced)
                throw new InvalidDataException("Installed RefPack back-reference exceeds its window or output.");
            produced += count;
            while (count-- > 0)
            {
                ring[index] = ring[(index - back) & (Window - 1)];
                if (++index == Window) Flush();
            }
        }

        // Reborn: a truncated record must not publish even if its decoded prefix looked valid.
        int ReadByte() => input.ReadByte() is int value && value >= 0 ? value : throw new EndOfStreamException("Truncated installed RefPack stream.");
        long ReadSize()
        {
            long result = 0;
            for (int i = 0; i < width; i++) result = (result << 8) | (uint)ReadByte();
            return result;
        }
        // Reborn: retain already-flushed bytes in the ring for subsequent back-references.
        void Flush() { output.Write(ring, 0, Window); index = 0; }
        void Literals(int count)
        {
            if (count > declared - produced) throw new InvalidDataException("Installed RefPack literal exceeds its output.");
            produced += count;
            while (count > 0)
            {
                int copy = Math.Min(count, Window - index);
                input.ReadExactly(ring.AsSpan(index, copy));
                count -= copy;
                index += copy;
                if (index == Window) Flush();
            }
        }
    }

    // Reborn: BIG lookup is slash-insensitive even when source entries use Windows separators.
    private static string Normalize(string name) => name.Replace('\\', '/');
}
