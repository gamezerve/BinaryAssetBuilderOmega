using System.Text.Json;

namespace BinaryAssetBuilder.ManifestInspector;

internal static class Program
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public static int Main(string[] args)
    {
        try
        {
            // Reborn: the installer calls this bounded, read-only game importer before attempting any build.
            if (args.Length is 3 or 4 && args[0] == "sdk-prepare-retail-catalogs")
            {
                SdkRetailCatalogImport.Run(args[1], args[2], args.Length == 4 ? args[3] : "English");
                return 0;
            }
            // Reborn: audit complete original-native settings layouts independently of missing aggregate include sources.
            // Reborn: independently prove original behavior fields and metadata even if their complete owner has unrelated missing art.
            if(args.Length==4&&args[0]=="stock-behavior-native-qualification"){CompilerSmokeTest.InitializeHashProvider();return StockBehaviorQualification.Run(args[1],args[2],args[3]);}
            // Reborn: source indentation normalization retains real text and strict schema rejection.
            // Reborn: dormant original ABI writers retain separate nonzero-field/import/relocation probes.
            if(args.Length==1&&args[0]=="stock-runtime-abi-writer-self-test"){CompilerSmokeTest.InitializeHashProvider();StockRuntimeAbiContract.WriterSelfTest();return 0;}
            if(args.Length==1&&args[0]=="stock-source-formatting-self-test"){CompilerSmokeTest.InitializeHashProvider();StockRootFormatting.SelfTest();return 0;}
            if(args.Length==4&&args[0]=="stock-root-native-qualification"){CompilerSmokeTest.InitializeHashProvider();return StockAssetRootQualification.Run(args[1],args[2],args[3]);}
            // Reborn: source-only XML is tested through actual authored include consumers, separately from native asset emission.
            if(args.Length==3 && args[0]=="stock-source-plan"){SdkStockSourcePlan.Run(args[1],args[2]);return 0;}
            // Reborn: private corpus qualification executes only sequential production prepare/build requests.
            if(args.Length==2 && args[0]=="stock-source-worker"){return SdkStockCompileWorker.Run(args[1]);}
            // Reborn: warning coordinates belong to the successful compiled generation, not subsequently edited source XML.
            if(args.Length==4 && args[0]=="sdk-save-stage-diagnostics")
            {SdkBuildStageDiagnostics.Capture(args[1],args[2],args[3]);return 0;}
            // Reborn: loose stage outputs retain only validated runtime families and support independent repackaging.
            if(args.Length==4 && args[0]=="sdk-export-build-stage")
            {SdkBuildStageFiles.Export(args[1],args[2],args[3]);return 0;}
            if(args.Length==3 && args[0]=="sdk-export-global-stage")
            {SdkBuildStageFiles.ExportGlobals(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="sdk-export-aptui-stage")
            {SdkBuildStageFiles.ExportAptUI(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="sdk-verify-stage-links")
            {SdkBuildStageFiles.VerifyLinks(args[1],args[2]);return 0;}
            // Reborn: verify the shared terrain raster decoder without reading or changing authored mod content.
            if(args.Length==1&&args[0]=="terrain-raster-self-test")
            {TextureRasterSmokeTest.Run();return 0;}
            // Reborn: qualify map object/script source against its own EP1 retail stream before admitting its native layout.
            if(args.Length==6&&args[0]=="map-native-probe")
            {MapNativeCompiler.Probe(args[1],args[2],args[3],args[4],args[5]);return 0;}
            // Reborn: resource inventory is kept distinct from native graph comparisons and never pretends missing artwork compiled.
            if(args.Length==4&&args[0]=="map-resource-audit")
            {MapNativeCompiler.AuditResources(args[1],args[2],args[3]);return 0;}
            // Reborn: exit three means an optional map was skipped for warned missing terrain, not a successful partial atlas.
            if(args.Length==4&&args[0]=="map-resource-preflight")
            {return MapNativeCompiler.AuditResources(args[1],args[2],args[3],warnings:true)==0?0:3;}
            // Reborn: extract only the verified map dependency catalog from a freshly compiled static package.
            if(args.Length==3 && args[0]=="sdk-save-map-static-catalog")
            {MapPackageStage.SaveModStaticCatalog(args[1],args[2]);return 0;}
            // Reborn: map packaging requires actual linked EP1 GameMap output and preserves the map.version/_mod contract.
            if(args.Length==3&&args[0]=="sdk-stage-map-package")
            {MapPackageStage.Run(args[1],args[2]);return 0;}
            // Reborn: qualify EP1 multiplayer-rules authoring and early-global package publication in a private directory.
            if(args.Length==5&&args[0]=="mp-game-rules-self-test")
            {CompilerSmokeTest.InitializeHashProvider();MpGameRulesSmokeTest.Run(args[1],args[2],args[3],args[4]);return 0;}
            // Reborn: qualify authored credits and early-global publication using private test outputs.
            if(args.Length==5&&args[0]=="credits-self-test")
            {CompilerSmokeTest.InitializeHashProvider();CreditsSmokeTest.Run(args[1],args[2],args[3],args[4]);return 0;}
            // Reborn: qualify singleton camera authoring and early-global publication using read-only inputs and private outputs.
            // Reborn: qualify the full original map catalog before publishing authored AdditionalMaps catalogs.
            if(args.Length==3&&args[0]=="map-metadata-self-test")
            {CompilerSmokeTest.InitializeHashProvider();MapMetaDataCompiler.VerifyRetail(args[1],args[2]);return 0;}
            if(args.Length==5&&args[0]=="camera-settings-self-test")
            {CompilerSmokeTest.InitializeHashProvider();CameraSettingsSmokeTest.Run(args[1],args[2],args[3],args[4]);return 0;}
            // Reborn: compare a real custom mesh with EA's native witness without publishing a mod.
            if(args.Length==5&&args[0]=="w3d-vertex-declaration-self-test")
            {CompilerSmokeTest.InitializeHashProvider();W3DVertexDeclarationSmokeTest.Run(args[1],args[2],args[3],args[4]);return 0;}
            // Reborn: qualify real health-bar layouts and reference tables in a private stock rebuild, without a game launch.
            if (args.Length == 4 && args[0] == "healthbar-self-test")
            { CompilerSmokeTest.InitializeHashProvider(); HealthBarCompilerSmokeTest.Run(args[1], args[2], args[3]); return 0; }


            if (args.Length == 2 && args[0] == "aptui-audit-all-variants")
            {
                using var archive = BigArchive.Open(args[1]);

                var entries = archive.Entries.ToDictionary(
                    entry => entry.Name.Replace('/', '\\'),
                    entry => entry,
                    StringComparer.OrdinalIgnoreCase);

                var pages = entries.Keys
                    .Where(name => name.StartsWith(@"data\aptui\", StringComparison.OrdinalIgnoreCase)
                        && name.EndsWith(".manifest", StringComparison.OrdinalIgnoreCase))
                    .Select(name => Path.GetFileNameWithoutExtension(name))
                    .Select(name => name.EndsWith("_l", StringComparison.OrdinalIgnoreCase) ||
                                    name.EndsWith("_m", StringComparison.OrdinalIgnoreCase)
                        ? name[..^2]
                        : name)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                    .ToArray();

                int identical = 0;
                int different = 0;
                int incomplete = 0;

                foreach (string page in pages)
                {
                    bool missing = false;
                    bool mismatch = false;

                    foreach (string extension in new[] { ".manifest", ".bin", ".relo", ".imp" })
                    {
                        byte[][] data = new byte[3][];

                        string[] suffixes = { "", "_l", "_m" };

                        for (int i = 0; i < suffixes.Length; i++)
                        {
                            string name = @"data\aptui\" + page + suffixes[i] + extension;

                            if (!entries.TryGetValue(name, out var entry))
                            {
                                missing = true;
                                break;
                            }

                            data[i] = archive.ReadEntry(entry);
                        }

                        if (missing)
                            break;

                        if (!data[0].AsSpan().SequenceEqual(data[1]) ||
                            !data[0].AsSpan().SequenceEqual(data[2]))
                            mismatch = true;
                    }

                    string status = missing ? "INCOMPLETE" : mismatch ? "DIFFERENT" : "IDENTICAL";

                    if (missing)
                        incomplete++;
                    else if (mismatch)
                        different++;
                    else
                        identical++;

                    Console.WriteLine($"{status,-12} {page}");
                }

                Console.WriteLine();
                Console.WriteLine($"Total pages: {pages.Length}");
                Console.WriteLine($"Identical variants: {identical}");
                Console.WriteLine($"Different variants: {different}");
                Console.WriteLine($"Incomplete variants: {incomplete}");

                return 0;
            }


            if (args.Length == 3 && args[0] == "aptui-compare-variants")
            {
                using var archive = BigArchive.Open(args[1]);

                string page = args[2].ToLowerInvariant();

                if (page.Length == 0 || page.Any(c => !(char.IsAsciiLetterOrDigit(c) || c == '_')))
                    throw new ArgumentException("Invalid AptUI page name.");

                foreach (string extension in new[] { ".manifest", ".bin", ".relo", ".imp", ".version" })
                {
                    var variants = new List<(string Suffix, byte[] Data)>();

                    foreach (string suffix in new[] { "", "_l", "_m" })
                    {
                        string name = @"data\aptui\" + page + suffix + extension;
                        var entry = archive.Entries.SingleOrDefault(e =>
                            string.Equals(e.Name, name, StringComparison.OrdinalIgnoreCase));

                        if (entry is null)
                        {
                            Console.WriteLine($"{name}: MISSING");
                            continue;
                        }

                        byte[] data = archive.ReadEntry(entry);
                        variants.Add((suffix, data));

                        string hash = Convert.ToHexString(
                            System.Security.Cryptography.SHA256.HashData(data));

                        Console.WriteLine($"{name}: {data.Length:N0} bytes, SHA256={hash}");
                    }

                    if (variants.Count == 3)
                    {
                        bool equal = variants.All(v => v.Data.AsSpan().SequenceEqual(variants[0].Data));
                        Console.WriteLine($"{extension}: All variants identical = {equal}");
                    }

                    Console.WriteLine();
                }

                return 0;
            }


            if (args.Length == 2 && args[0] == "aptui-list-big")
            {
                using var archive = BigArchive.Open(args[1]);

                Console.WriteLine($"Archive entries: {archive.Entries.Count}");

                foreach (var entry in archive.Entries)
                    Console.WriteLine(entry.Name);

                return 0;
            }
            if (args.Length == 3 && args[0] == "aptui-inspect-big")
            {
                using var archive = BigArchive.Open(args[1]);

                string name = args[2].ToLowerInvariant();
                string aptManifestPath = "data\\aptui\\" + name + ".manifest";

                var entry = archive.Entries.Single(e => e.Name.Equals(aptManifestPath, StringComparison.OrdinalIgnoreCase));
                var manifest = ManifestReader.Read(archive.ReadEntry(entry));

                Console.WriteLine($"Manifest: {aptManifestPath}");
                Console.WriteLine($"Assets: {manifest.Assets.Count}");
                Console.WriteLine($"Types hash: 0x{manifest.Header.AllTypesHash:X8}");
                Console.WriteLine($"Linked: {manifest.Header.IsLinked}");

                foreach (var asset in manifest.Assets)
                {
                    Console.WriteLine($"{asset.Name} TypeId=0x{asset.TypeId:X8} TypeHash=0x{asset.TypeHash:X8} InstanceId=0x{asset.InstanceId:X8} InstanceHash=0x{asset.InstanceHash:X8} Bin={asset.InstanceDataSize} Relo={asset.RelocationDataSize} Imp={asset.ImportsDataSize} References={asset.AssetReferenceCount}");
                }

                foreach (string extension in new[] { ".bin", ".relo", ".imp" })
                {
                    string aptStreamEntryName = "data\\aptui\\" + name + extension;
                    var streamEntry = archive.Entries.Single(e => e.Name.Equals(aptStreamEntryName, StringComparison.OrdinalIgnoreCase));
                    byte[] data = archive.ReadEntry(streamEntry);
                    Console.WriteLine($"{extension}: Length={data.Length}, First64={Convert.ToHexString(data.AsSpan(0, Math.Min(64, data.Length)))}");
                }

                return 0;
            }
            if (args.Length == 2 && args[0] == "aptui-payload-test")
            {
                AptUIPayloadTest.Run(args[1]);
                return 0;
            }
            if (args.Length == 1 && args[0] == "aptui-types-test")
            {
                CompilerSmokeTest.InitializeHashProvider();

                var plugin = new BinaryAssetBuilder.XmlCompiler.Plugin();
                plugin.Initialize(BinaryAssetBuilder.Core.TargetPlatform.Win32);

                foreach (var name in new[]
                {
                    nameof(SageBinaryData.AptAptData),
                    nameof(SageBinaryData.AptConstData),
                    nameof(SageBinaryData.AptDatData),
                    nameof(SageBinaryData.AptGeometryData)
                })
                {
                    uint typeId = BinaryAssetBuilder.Core.Hashing.FastHash.GetHashCode(name);
                    var info = plugin.GetExtendedTypeInformation(typeId);

                    if (info == null || info.TypeName != name)
                        throw new InvalidOperationException($"AptUI type registration failed: {name}");

                    Console.WriteLine($"{name}: TypeId=0x{typeId:X8}, TypeHash=0x{info.TypeHash:X8}");
                }

                return 0;
            }

            if (args.Length == 4 && args[0] == "aptui-compile-xml-test")
            {
                CompilerSmokeTest.InitializeHashProvider();

                var streams = SdkAptUIBuild.CompileXmlAssets(args[1], args[2]);
                Directory.CreateDirectory(args[3]);

                foreach (var stream in streams)
                    File.WriteAllBytes(Path.Combine(args[3], stream.Key), stream.Value);

                var manifest = ManifestReader.Read(streams["diagnostic.manifest"]);

                if (manifest.Validate().Count != 0 || !manifest.Header.IsLinked)
                    throw new InvalidDataException("Compiled AptUI manifest validation failed.");

                Console.WriteLine($"AptUI XML compilation passed: {manifest.Assets.Count} assets.");

                return 0;
            }


            if (args.Length == 4 && args[0] == "sdk-compile-aptui")
            {
                CompilerSmokeTest.InitializeHashProvider();

                string name = Path.GetFileNameWithoutExtension(args[1]);

                if (string.IsNullOrWhiteSpace(name) ||
                    name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                    throw new InvalidDataException("Invalid AptUI page name.");

                string output = Path.Combine(args[3], name);

                if (Directory.Exists(output))
                    throw new IOException("AptUI output directory already exists: " + output);

                var streams = SdkAptUIBuild.CompileXmlAssets(args[1], args[2]);

                var manifest = ManifestReader.Read(streams["diagnostic.manifest"]);

                if (!manifest.Header.IsLinked || manifest.Validate().Count != 0 ||
                    manifest.Assets.Count == 0)
                    throw new InvalidDataException("Compiled AptUI manifest validation failed.");

                string[] extensions = { ".manifest", ".bin", ".relo", ".imp" };

                foreach (string extension in extensions)
                    if (!streams.ContainsKey("diagnostic" + extension))
                        throw new InvalidDataException("Missing AptUI stream: " + extension);

                Directory.CreateDirectory(output);

                try
                {
                    foreach (string extension in extensions)
                        File.WriteAllBytes(
                            Path.Combine(output, name + extension),
                            streams["diagnostic" + extension]);
                }
                catch
                {
                    Directory.Delete(output, true);
                    throw;
                }

                Console.WriteLine($"AptUI compiled: {name}, {manifest.Assets.Count} assets.");
                return 0;
            }


            if (args.Length == 3 && args[0] == "aptui-document-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                AptUIDocumentTest.Run(args[1], args[2]);
                return 0;
            }

            // Reborn: standalone unused-audit regressions use private synthetic metadata and the SDK's real reference schemas.
            if (args.Length==3&&args[0]=="sdk-unused-assets-self-test")
            {CompilerSmokeTest.InitializeHashProvider();SdkUnusedAssetAuditSmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: unused detection runs after all static/global streams are assembled and includes schema-typed weak references.
            if(args.Length==5&&args[0]=="sdk-unused-assets")
            {CompilerSmokeTest.InitializeHashProvider();SdkUnusedAssetAudit.Run(args[1],args[2],args[3],args[4]);return 0;}
            // Reborn: defer WorldBuilder warnings until the final package has been checked against the pending validation use sites.
            if(args.Length==4&&args[0]=="sdk-check-worldbuilder-resolution")
            {CompilerSmokeTest.InitializeHashProvider();WorldBuilderAssetResolver.CheckPending(args[1],args[2],args[3]);return 0;}
            // Reborn: resolve retail WorldBuilder references in a private package before Studio publishes it.
            if(args.Length is >=6 and <=8 && args[0]=="sdk-resolve-worldbuilder")
            {CompilerSmokeTest.InitializeHashProvider();WorldBuilderAssetResolver.Run(args[1],args[2],args[3],args[4],args[5],args.ElementAtOrDefault(6),args.ElementAtOrDefault(7));return 0;}
            // Reborn: identify completed campaign maps with missing retail collapse or debris dependencies.
            if (args.Length >= 4 && args[0] == "sdk-audit-map-spawns")
            {
                WorldBuilderSpawnAudit.Run(args[1], args[2], args.Skip(3));
                return 0;
            }
            // Reborn: exercise native extraction and package repair without rebuilding the user's mod or starting the game.
            if(args.Length==3&&args[0]=="sdk-worldbuilder-resolver-self-test")
            {CompilerSmokeTest.InitializeHashProvider();WorldBuilderAssetResolverSmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: DDS format/preservation and stock comparisons are offline, separately from game launches or package publication.
            if(args.Length==1&&args[0]=="dds-texture-self-test")
            {CompilerSmokeTest.InitializeHashProvider();Ep1DdsTextureSmokeTest.Run();return 0;}
            // Reborn: exercise authored EP1 Cloud vectors and the DDS metadata word independently of retail assets.
            if(args.Length==1&&args[0]=="weather-ondemand-self-test")
            {WeatherOnDemandSmokeTest.Run();return 0;}
            if(args.Length==3&&args[0]=="dds-texture-stock-self-test")
            {Ep1DdsTextureSmokeTest.CompareStock(args[1],args[2]);return 0;}
            // Reborn: an empty bone palette alone may use a relocation exactly at the native buffer end.
            // Reborn: animation playback proof exercises actual EP1 compression and original runtime ABI.
            // Reborn: optional shader texture omissions retain correct warning severity and resolved native imports.
            // Reborn: native audio work executes only in the disposable compiler child process.
            // Reborn: generated WAVs prove authoring, all PC codecs and exact runtime/CDATAs through the normal compiler.
            // Reborn: qualify the normal Uprising Multisound authoring and packaging route.
            if(args.Length==4&&args[0]=="multisound-authoring-self-test")
            {CompilerSmokeTest.InitializeHashProvider();Ep1MultisoundAuthoringSmokeTest.Run(args[1],args[2],args[3]);return 0;}
            // Reborn: verify every official AudioEvent submix slider through normal alpha compilation.
            if(args.Length==4&&args[0]=="audioevent-sliders-self-test")
            {CompilerSmokeTest.InitializeHashProvider();AudioEventSliderSmokeTest.Run(args[1],args[2],args[3]);return 0;}
            if(args.Length==4&&args[0]=="audio-file-authoring-self-test")
            {CompilerSmokeTest.InitializeHashProvider();Ep1AudioFileSmokeTest.Run(args[1],args[2],args[3]);return 0;}
            if(args.Length==2&&args[0]=="audio-file-encode-worker")
            {Ep1AudioFileCompiler.Worker(args[1]);return 0;}
            if(args.Length==3&&args[0]=="w3d-missing-textures-self-test")
            {CompilerSmokeTest.InitializeHashProvider();W3DMissingTextureSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==2&&args[0]=="w3d-animation-self-test")
            {CompilerSmokeTest.InitializeHashProvider();W3DAnimationSmokeTest.Run(args[1]);return 0;}
            if(args.Length==1&&args[0]=="w3d-mesh-relocation-self-test")
            {W3DMeshRelocationSmokeTest.Run();return 0;}
            // Reborn: coordinate proofs must consume both W3X uppercase axes and gameplay lowercase axes.
            if(args.Length==1&&args[0]=="w3d-coordinate-proof-self-test")
            {W3DCoordinateProofSmokeTest.Run();return 0;}
            // Reborn: compare privately compiled model streams to original EP1 without reading or dumping a whole stock BIN.
            if(args.Length==3&&args[0]=="w3d-geometry-stock-self-test")
            {W3DGeometryStockSmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: copy a validated active string table into a selected local catalog without running the game or replacing differing files.
            if(args.Length==3&&args[0]=="sdk-copy-string-catalog")
            {SdkStringCatalog.CopyStock(args[1],args[2]);return 0;}
            // Reborn: material recovery reads bounded stock field/type coordinates before authored shader support is admitted.
            if(args.Length==2&&args[0]=="shader-material-review")
            {CompilerSmokeTest.InitializeHashProvider();ShaderMaterialContract.Review(args[1]);return 0;}
            // Reborn: bounded original upgrade field evidence is separate from authored package publication.
            if(args.Length==2&&args[0]=="upgrade-template-review")
            {CompilerSmokeTest.InitializeHashProvider();UpgradeTemplateCompiler.Review(args[1]);return 0;}
            // Reborn: complete upgrade authoring checks use only fresh private sources and packages.
            if(args.Length==4&&args[0]=="upgrade-template-self-test")
            {CompilerSmokeTest.InitializeHashProvider();UpgradeTemplateSmokeTest.Run(args[1],args[2],args[3]);return 0;}
            // Reborn: variable module topology is independently qualified before changing the live alpha publication profile.
            if(args.Length is 4 or 5 && args[0]=="conscript-module-graph-self-test")
            {CompilerSmokeTest.InitializeHashProvider();ConscriptModuleGraphSmokeTest.Run(args[1],args[2],args[3],args.Length==5?args[4]:null);return 0;}
            // Reborn: source coordinate regression never edits either live mod or executes the game.
            if(args.Length==2 && args[0]=="sdk-xml-diagnostics-self-test")
            {CompilerSmokeTest.InitializeHashProvider();SdkXmlDiagnosticsSmokeTest.Run(args[1]);return 0;}
            // Reborn: verify source-only GameObject inheritance/fragments independently of complete native publication.
            if(args.Length==2 && args[0]=="gameobject-source-inheritance-self-test")
            {CompilerSmokeTest.InitializeHashProvider();SdkGameObjectInheritanceSmokeTest.Run(args[1]);return 0;}
            // Reborn: aggregate named definition/asset failures against emitted mod sources and explicit stock manifests before compilation.
            if(args.Length is >=6 and <=8 && args[0]=="sdk-missing-dependencies")
            {CompilerSmokeTest.InitializeHashProvider();return SdkMissingDependencyAudit.Run(args[1],args[2],args[3],args[4],args[5],args.ElementAtOrDefault(6),args.ElementAtOrDefault(7));}
            // Reborn: assemble already-qualified static/global families without changing the versioned SKUDef contract.
            if(args.Length==4&&args[0]=="sdk-package-global-streams")
            {SdkGlobalStreams.Package(args[1],args[2],args[3]);return 0;}

            if (args.Length == 4 && args[0] == "sdk-package-aptui")
            {
                SdkAptUIBuild.Package(args[1], args[2], args[3]);
                return 0;
            }

            // Reborn: dependency-list tests never replace the user's or developer's live mod files.
            if (args.Length==2 && args[0]=="sdk-missing-strings-self-test")
            {CompilerSmokeTest.InitializeHashProvider();SdkMissingStringAuditSmokeTest.Run(args[1]);return 0;}
            if(args.Length==2 && args[0]=="sdk-missing-dependencies-self-test")
            {CompilerSmokeTest.InitializeHashProvider();SdkMissingDependencyAuditSmokeTest.Run(args[1]);return 0;}
            // Reborn: nested damage/motion graphs and real modifier imports remain diagnostic, not GameObject publication.
            // Reborn: recover toggle layout before admitting a new native family or claiming source/compiler support.
            // Reborn: standalone AI payload/reference gates do not admit the enclosing toggle/GameObject family.
            // Reborn: direct concrete graph diagnostics keep captured-reference and dispatch/publication boundaries explicit.
            // Reborn: named source/default/reference normalization remains separate from captured native diagnostics and publication.
            // Reborn: three additional native families remain bounded diagnostics, not general GameObject publication.
            // Reborn: actual Core FX name resolution is a separate gate from captured destruction indices.
            // Reborn: selected root and module names share actual Core normalization and independent static/global target admission.
            // Reborn: opt-in EP1 ActiveBody native/token fragments do not replace legacy body dispatch or enable complete GameObjects.
            // Reborn: combined body/root/behavior projection is an explicit native/source diagnostic, not general asset publication.
            // Reborn: ArmorSet joins the selected graph without enabling complete GameObject publication.
            // Reborn: authored armor mode requires a fresh evidence child and real Core output metadata.
            // Reborn: EP1 hardpoint native/token fragments are explicit diagnostics, not legacy dispatch replacement.
            // Reborn: selected two-behavior combat graphs have explicit native allocation and never authorize a complete GameObject stream.
            // Reborn: the required SMC helper has its own stock/token gate and optional three-module integration cases.
            // Reborn: movement joins the selected graph only after independent root condition/stock/reference ownership checks.
            // Reborn: selected local ModuleData scope is separate from named asset reference closure.
            // Reborn: separate geometry ABI/default/native stock proof does not admit recursive object metadata/publication.
            // Reborn: generated standalone geometry metadata has a separate stock and corruption gate before root composition.
            // Reborn: selected geometry and genuine new-armor variants share one Core occurrence table, without enabling object publication.
            // Reborn: child-element enums and Color4 are independently verified inline EP1 root values, not pointer allocations.
            // Reborn: pointed names/flammability/camera add bounded root owners, not general localization or object publication.
            // Reborn: independently stock-matching forty-byte vision joins selected root owners without enabling complete objects.
            // Reborn: common AI/chooser native source and real inline dispatch are distinct from generated AI metadata and general object publication.
            // Reborn: generated AI fragments require complete independent stock-prefix and native/metadata corruption gates.
            // Reborn: inline AI joins the selected shared Core graph, optionally referencing a genuinely new compiled armor target.
            // Reborn: the final timeout scalar preserves stock frame-duration/default semantics rather than copying raw milliseconds.
            // Reborn: nonempty primitive Key lists require independent stock metadata and detached client-fragment controls.
            if(args.Length==2 && args[0]=="ep1-group-audio-client-token-self-test")
            {CompilerSmokeTest.InitializeHashProvider();Ep1GroupAudioClientTokenSmokeTest.Run(args[1]);return 0;}
            // Reborn: both complete Conscript tracer Draw graphs share one source/native/token/reference and fail-closed dispatch gate.
            if(args.Length==3 && args[0]=="ep1-tracer-draw-self-test")
            {CompilerSmokeTest.InitializeHashProvider();Ep1TracerDrawSmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: use both complete official scripted leaves, preserving model/animation/script contents and real typed stock references.
            if(args.Length==4 && args[0]=="ep1-scripted-draw-native-self-test")
            {CompilerSmokeTest.InitializeHashProvider();Ep1ScriptedDrawNativeSmokeTest.Run(args[1],args[2],args[3]);return 0;}
            // Reborn: recursively generated metadata must match both complete independent stock prefixes before any object publication gate.
            if(args.Length==4 && args[0]=="ep1-scripted-draw-token-self-test")
            {CompilerSmokeTest.InitializeHashProvider();Ep1ScriptedDrawNativeSmokeTest.Run(args[1],args[2],args[3],includeTokens:true);return 0;}
            // Reborn: all four complete Conscript draws share actual Core occurrences, Tracker ownership and independent stock metadata in one container gate.
            if(args.Length==4 && args[0]=="ep1-draws-composition-self-test")
            {CompilerSmokeTest.InitializeHashProvider();Ep1ScriptedDrawNativeSmokeTest.Run(args[1],args[2],args[3],includeContainer:true);return 0;}
            // Reborn: the complete selected Draws container joins root/Body/behaviors/common AI on one Core table without admitting whole GameObjects.
            // Reborn: both complete client containers join root/Draws/Body/selected behaviors/common AI on one reference table and Tracker.
            // Reborn: the full 36-leaf survey reports blocked work explicitly instead of treating CLR model presence as native support.
            // Reborn: all original 49 module graphs share one selected partial root without claiming complete root or playable publication.
            if(args.Length==4 && args[0] is "conscript-remaining-roots-survey" or "conscript-remaining-roots-self-test")
            {CompilerSmokeTest.InitializeHashProvider();ConscriptRemainingRoots.Run(args[1],args[2],args[3],requireAll:args[0].EndsWith("self-test",StringComparison.Ordinal));return 0;}

            // Reborn: six root-record metadata gates retain explicit discovery/strict separation from full root publication.
            if(args.Length==4 && args[0] is "conscript-remaining-root-tokens-survey" or "conscript-remaining-root-tokens-self-test")
            {CompilerSmokeTest.InitializeHashProvider();ConscriptRemainingRoots.Run(args[1],args[2],args[3],requireAll:true,includeTokens:true,requireTokens:args[0].EndsWith("self-test",StringComparison.Ordinal));return 0;}

            // Reborn: explicit six-owner composition retains all original module oracles without widening their default CLI route.
            // Reborn: bounded named stock discovery is not production admission or full-root publication.
            if(args.Length==2 && args[0]=="gameobject-empty-root-survey")
            {CompilerSmokeTest.InitializeHashProvider();GameObjectEmptyRootSmokeTest.Survey(args[1]);return 0;}

            // Reborn: all 126 named stock fields are checked without claiming complete original values or populated empty-profile variants.
            // Reborn: a whole native ownership union qualifies actual original root values, not merely complete field names or a published asset stream.
            // Reborn: direct default fallbacks are checked independently of schema-injected values or whole-object publication.
            if(args.Length==1 && args[0]=="gameobject-root-defaults-self-test")
            {CompilerSmokeTest.InitializeHashProvider();GameObjectRootDefaultSmokeTest.Run();return 0;}

            if(args.Length==4 && args[0]=="gameobject-original-native-self-test")
            {CompilerSmokeTest.InitializeHashProvider();Ep1ScriptedDrawNativeSmokeTest.Run(args[1],args[2],args[3],includeRoot:true,includeAllModules:true,includeOriginalRoot:true);return 0;}

            // Reborn: EA source envelopes/includes are prepared explicitly before bounded native compilation; no hidden command is generated.
            if(args.Length is >=2 and <=4 && args[0]=="conscript-source-kind")
            {Console.WriteLine(ConscriptSourceInput.Detect(args[1],args.ElementAtOrDefault(2),args.ElementAtOrDefault(3))?"conscript":"other");return 0;}
            // Reborn: isolate original/edit/default airfield processor checks from user mod publication.
            if(args.Length==3 && args[0]=="airfield-behaviors-self-test")
            {CompilerSmokeTest.InitializeHashProvider();AirfieldBehaviorSmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: qualify flexible reactor death weapons independently of editable user mod builds.
            if(args.Length==3 && args[0]=="fire-weapon-death-self-test")
            {CompilerSmokeTest.InitializeHashProvider();FireWeaponDeathSmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: test automatic money deposits against retail EP1 records without building a user mod.
            if(args.Length==3 && args[0]=="auto-deposit-self-test")
            {CompilerSmokeTest.InitializeHashProvider();AutoDepositSmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: qualify slaughter containers privately against real Uprising native records and full GameObject composition.
            if(args.Length==3 && args[0]=="slaughter-contain-self-test")
            {CompilerSmokeTest.InitializeHashProvider();SlaughterContainSmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: qualify production-info markers privately before authoring them through Studio.
            if(args.Length==3 && args[0]=="production-update-info-self-test")
            {CompilerSmokeTest.InitializeHashProvider();ProductionUpdateInfoSmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: exercise authored command-set swaps and complete inherited upgrade payloads.
            // Reborn: independently verify the original, default and edited dying-aircraft movement/death graphs.
            // Reborn: absent ART all-includes are warning-only across routing, preprocessing and dependency audit.
            if(args.Length==2 && args[0]=="missing-art-include-self-test")
            {CompilerSmokeTest.InitializeHashProvider();MissingArtIncludeSmokeTest.Run(args[1]);return 0;}
            if(args.Length==3 && args[0]=="dying-projectile-self-test")
            {CompilerSmokeTest.InitializeHashProvider();DyingProjectileSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="command-set-upgrade-self-test")
            {CompilerSmokeTest.InitializeHashProvider();CommandSetUpgradeSmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: exercise full tech-transmitter inheritance, defaults, optional radius and filters.
            if(args.Length==3 && args[0]=="tech-upgrade-self-test")
            {CompilerSmokeTest.InitializeHashProvider();TechUpgradeSmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: exercise lift defaults, edits, nested state filters and complete object composition.
            if(args.Length==3 && args[0]=="lift-object-self-test")
            {CompilerSmokeTest.InitializeHashProvider();LiftObjectSmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: qualify both Allied receiver levels, authored filters/radii/radar values and inherited upgrade controls offline.
            if(args.Length==3 && args[0]=="tech-upgrade-receiver-self-test")
            {CompilerSmokeTest.InitializeHashProvider();TechUpgradeReceiverSmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: qualify MiG return and Kirov switch updates through whole-object offline regressions.
            if(args.Length==3 && args[0]=="aircraft-update-self-test")
            {CompilerSmokeTest.InitializeHashProvider();AircraftUpdateSmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: qualify Stingray circular damage and Dreadnought health drain in private whole-object regressions.
            if(args.Length==3 && args[0]=="naval-update-self-test")
            {CompilerSmokeTest.InitializeHashProvider();NavalUpdateSmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: qualify the five-vehicle batch ability and TankDraw extensions offline.
            if(args.Length==3 && args[0]=="vehicle-batch-ability-self-test")
            {CompilerSmokeTest.InitializeHashProvider();VehicleBatchAbilitySmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: qualify all Hammer leech/upgrade module families through original and authored whole-object graphs.
            if(args.Length==3 && args[0]=="hammer-behavior-self-test")
            {CompilerSmokeTest.InitializeHashProvider();HammerBehaviorSmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: exercise complete Reaper projectile transformation and reference/default edits offline.
            if(args.Length==3 && args[0]=="projectile-replace-self-self-test")
            {CompilerSmokeTest.InitializeHashProvider();ProjectileReplaceSelfSmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: qualify self-replacement privately with original retail payloads and complete-object composition.
            if(args.Length==3 && args[0]=="replace-self-special-ability-self-test")
            {CompilerSmokeTest.InitializeHashProvider();ReplaceSelfSmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: qualify the new wall-builder processor without changing either live mod or launching the game.
            // Reborn: exercise timer-monitor native references, metadata and complete-object composition offline.
            // Reborn: independently exercise radar source, stock metadata and full object composition.
            // Reborn: verify the complete power-manager EP1 native, imports and composition.
            // Reborn: cover all production-bonus source percentages and inherited power metadata.
            // Reborn: verify object-storage fields, imports, marker IDs and full GameObject composition.
            // Reborn: verify teleport storage flags, linking and OCL imports against original EP1 records.
            // Reborn: verify complete teleport-update timing, enums, filters and optional shader data.
            // Reborn: verify the complete EP1 OCL power layout, enum values and source-driven child lists.
            // Reborn: verify player-upgrade SpecialPower inheritance and source-owned strong upgrade lists.
            // Reborn: verify template-ID store source identity, retail metadata and complete-object composition.
            // Reborn: qualify complete EP1 weapon-fire ability attributes and their inherited graph.
            if(args.Length==3 && args[0]=="weapon-fire-ability-self-test")
            {CompilerSmokeTest.InitializeHashProvider();WeaponFireAbilitySmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: prove PropBody allocation and direct root metadata alongside ordinary GameObject graphs.
            // Reborn: cover complete readiness announcements, strong EVA imports and mixed client-update lists.
            // Reborn: verify optional vision across source admission, receipts, complete native output and null metadata.
            if(args.Length==3 && args[0]=="optional-vision-info-self-test")
            {CompilerSmokeTest.InitializeHashProvider();OptionalVisionInfoSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="eva-ready-client-self-test")
            {CompilerSmokeTest.InitializeHashProvider();EvaReadyClientSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="prop-body-self-test")
            {CompilerSmokeTest.InitializeHashProvider();PropBodySmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="store-template-id-self-test")
            {CompilerSmokeTest.InitializeHashProvider();StoreTemplateIDSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="player-upgrade-power-self-test")
            {CompilerSmokeTest.InitializeHashProvider();PlayerUpgradePowerSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="ocl-special-power-self-test")
            {CompilerSmokeTest.InitializeHashProvider();OclSpecialPowerSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="teleport-stored-update-self-test")
            {CompilerSmokeTest.InitializeHashProvider();TeleportStoredUpdateSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="teleport-stored-objects-self-test")
            {CompilerSmokeTest.InitializeHashProvider();TeleportStoredObjectsSmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: expose the base-power source/native/metadata regression without touching user mods.
            // Reborn: validate campaign OCL power imports and local power linkage using private evidence output.
            // Reborn: qualify complete Uprising command AI records and private package output.
            if(args.Length==4 && args[0]=="ai-special-power-info-self-test")
            {CompilerSmokeTest.InitializeHashProvider();AiSpecialPowerInfoSmokeTest.Run(args[1],args[2],args[3]);return 0;}
            if(args.Length==4 && args[0]=="ocl-fire-special-power-self-test")
            {CompilerSmokeTest.InitializeHashProvider();OclFireSpecialPowerSmokeTest.Run(args[1],args[2],args[3]);return 0;}
            if(args.Length==3 && args[0]=="special-power-self-test")
            {CompilerSmokeTest.InitializeHashProvider();SpecialPowerSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="store-objects-self-test")
            {CompilerSmokeTest.InitializeHashProvider();StoreObjectsSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="production-bonus-self-test")
            {CompilerSmokeTest.InitializeHashProvider();ProductionBonusSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="player-power-manager-self-test")
            {CompilerSmokeTest.InitializeHashProvider();PlayerPowerManagerSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="radar-behavior-self-test")
            {CompilerSmokeTest.InitializeHashProvider();RadarBehaviorSmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: exercise complete attack notification source/native/metadata graphs offline.
            // Reborn: cover complete EP1 subobject upgrade graphs through real native/metadata dispatch.
            // Reborn: exercise EP1 transport passengers, inherited filters, defaults and extended upgrade lists offline.
            // Reborn: exercise modifier references and complete inherited upgrade graphs offline.
            // Reborn: cover complete passenger-ejection native/metadata graphs through the real EP1 dispatcher.
            // Reborn: exercise concrete EP1 jet AI storage, imports and inline full-object metadata offline.
            // Reborn: verify source-driven waypoint names and complete EP1 run-off-map flag graphs offline.
            // Reborn: exercise full EP1 attack-assistance masks/slots and notification-pair composition offline.
            // Reborn: verify populated extra-crush lists, nested filters/conditions and original-file native diagnostics offline.
            // Reborn: verify raw EVA-create logic-frame words, retail uint metadata and strong announcement references offline.
            // Reborn: test complete garrison and inherited passenger graphs through actual native and metadata dispatch offline.
            // Reborn: verify strong invisibility-template imports, retargets, garrison composition and missing-reference diagnostics offline.
            // Reborn: verify full aura source/native graphs without user output or a game launch.
            // Reborn: test full detector native/metadata graphs and authored GameObject composition offline.
            // Reborn: test full death phase/native graphs and multiple authored death modules offline.
            // Reborn: test populated selector sound arrays and complete object metadata offline.
            // Reborn: test original and authored aiming values through real behavior dispatch and object composition.
            // Reborn: expose complete EP1 collision regression without user mod or installation writes.
            // Reborn: verify complete source-driven toggle modules through the GameObject production route.
            // Reborn: exercise the full Engineer assembly ability through its production GameObject route.
            // Reborn: cover original and authored EP1 emotion trackers through full GameObject composition.
            // Reborn: exercise shared-include capture abilities and authored inherited fields through full GameObject composition.
            // Reborn: exercise full EP1 passive healing and modifier graphs through the production GameObject path.
            // Reborn: validate EP1 repeated weapon firing through full source/native/metadata object composition.
            // Reborn: object-specific root voices have an isolated full-object regression entry point.
            if(args.Length==3 && args[0]=="object-specific-voice-self-test")
            {CompilerSmokeTest.InitializeHashProvider();ObjectSpecificVoiceSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="fire-weapon-update-self-test")
            {CompilerSmokeTest.InitializeHashProvider();FireWeaponUpdateSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="passive-area-effect-self-test")
            {CompilerSmokeTest.InitializeHashProvider();PassiveAreaEffectSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="capture-ability-self-test")
            {CompilerSmokeTest.InitializeHashProvider();CaptureAbilitySmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="emotion-tracker-self-test")
            {CompilerSmokeTest.InitializeHashProvider();EmotionTrackerSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="assemble-structure-self-test")
            {CompilerSmokeTest.InitializeHashProvider();AssembleStructureSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="toggle-status-composition-self-test")
            {CompilerSmokeTest.InitializeHashProvider();ToggleStatusCompositionSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="fire-weapon-collide-self-test")
            {CompilerSmokeTest.InitializeHashProvider();FireWeaponCollideSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="aim-weapon-self-test")
            {CompilerSmokeTest.InitializeHashProvider();AimWeaponSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="client-sound-array-self-test")
            {CompilerSmokeTest.InitializeHashProvider();ClientSoundArraySmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="slow-death-self-test")
            {CompilerSmokeTest.InitializeHashProvider();SlowDeathSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="stealth-detector-self-test")
            {CompilerSmokeTest.InitializeHashProvider();StealthDetectorSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="attribute-modifier-aura-self-test")
            {CompilerSmokeTest.InitializeHashProvider();AttributeModifierAuraSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="invisibility-behavior-self-test")
            {CompilerSmokeTest.InitializeHashProvider();InvisibilityBehaviorSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="garrison-contain-self-test")
            {CompilerSmokeTest.InitializeHashProvider();GarrisonContainSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="eva-create-client-self-test")
            {CompilerSmokeTest.InitializeHashProvider();EvaCreateClientSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="weapon-template-self-test")
            {CompilerSmokeTest.InitializeHashProvider();WeaponTemplateSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="crusher-children-self-test")
            {CompilerSmokeTest.InitializeHashProvider();CrusherChildrenSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="attack-assist-response-self-test")
            {CompilerSmokeTest.InitializeHashProvider();AttackAssistResponseSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="run-off-map-self-test")
            {CompilerSmokeTest.InitializeHashProvider();RunOffMapSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="ai-vision-self-test")
            {CompilerSmokeTest.InitializeHashProvider();AIVisionSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="jet-ai-self-test")
            {CompilerSmokeTest.InitializeHashProvider();JetAIUpdateSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="eject-passengers-self-test")
            {CompilerSmokeTest.InitializeHashProvider();EjectPassengersSmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: check schema-backed Unpause fields and complete GameObject composition without editing user mods.
            if(args.Length==3 && args[0]=="unpause-special-power-upgrade-self-test")
            {CompilerSmokeTest.InitializeHashProvider();UnpauseSpecialPowerUpgradeSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="attribute-modifier-upgrade-self-test")
            {CompilerSmokeTest.InitializeHashProvider();AttributeModifierUpgradeSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="transport-contain-self-test")
            {CompilerSmokeTest.InitializeHashProvider();TransportContainSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="subobjects-upgrade-self-test")
            {CompilerSmokeTest.InitializeHashProvider();SubObjectsUpgradeSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="notify-when-attacking-self-test")
            {CompilerSmokeTest.InitializeHashProvider();NotifyWhenAttackingSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="monitor-special-power-timer-self-test")
            {CompilerSmokeTest.InitializeHashProvider();MonitorSpecialPowerTimerSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="wall-builder-self-test")
            {CompilerSmokeTest.InitializeHashProvider();WallBuilderSmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: general FX assets have a private native/stream regression independent of live mod builds.
            if(args.Length==4 && args[0]=="fxlist-general-self-test")
            {CompilerSmokeTest.InitializeHashProvider();FXListCompilerSmokeTest.Run(args[1],args[2],args[3]);return 0;}
            // Reborn: particle templates have a private native and linked-stream regression.
            // Reborn: privately qualify source-sized turret weapon lists and complete GameObject composition.
            // Reborn: tracer optional-status shapes use a private complete-object regression.
            // Reborn: scripted model-state turrets have a private native/metadata composition regression.
            // Reborn: source-only XInclude expressions retain defining context and original fragment coordinates.
            // Reborn: experience assets have a private original-native and authored-stream regression.
            // Reborn: special powers have a private EP1 native and authored-command/stream regression.
            // Reborn: power-button variants are verified offline through the ordinary source and package path.
            // Reborn: validate every joypad button alternative through the normal source/compiler/package path.
            // Reborn: verify standalone state text/image data, consumer imports and localization warnings privately.
            // Reborn: prove same-ID imported inheritance through actual source/native/package paths.
            if(args.Length==4 && args[0]=="same-id-instance-self-test")
            {CompilerSmokeTest.InitializeHashProvider();SdkSameIdInstanceSmokeTest.Run(args[1],args[2],args[3]);return 0;}
            // Reborn: exercise native technology defaults/dependencies and local power consumers in private streams.
            // Reborn: exercise all unit-button native alternatives and local consumers in a private package.
            // Reborn: purchase-button imports are verified against original data and a private local tech/state chain.
            if(args.Length==4 && args[0]=="purchase-tech-button-self-test")
            {CompilerSmokeTest.InitializeHashProvider();PurchaseTechButtonCompilerSmokeTest.Run(args[1],args[2],args[3]);return 0;}
            if(args.Length==4 && args[0]=="unit-ability-button-self-test")
            {CompilerSmokeTest.InitializeHashProvider();UnitAbilityButtonCompilerSmokeTest.Run(args[1],args[2],args[3]);return 0;}
            // Reborn: qualify retail protocol-to-upgrade bindings and exercise shared threshold grants privately.
            if(args.Length==4 && args[0]=="player-tech-binding-self-test")
            {CompilerSmokeTest.InitializeHashProvider();PlayerTechUpgradeBindingCompilerSmokeTest.Run(args[1],args[2],args[3]);return 0;}
            if(args.Length==4 && args[0]=="player-tech-self-test")
            {CompilerSmokeTest.InitializeHashProvider();PlayerTechCompilerSmokeTest.Run(args[1],args[2],args[3]);return 0;}
            if(args.Length==4 && args[0]=="button-state-self-test")
            {CompilerSmokeTest.InitializeHashProvider();ButtonStateCompilerSmokeTest.Run(args[1],args[2],args[3]);return 0;}
            if(args.Length==4 && args[0]=="joypad-button-self-test")
            {CompilerSmokeTest.InitializeHashProvider();JoypadButtonCompilerSmokeTest.Run(args[1],args[2],args[3]);return 0;}
            if(args.Length==4 && args[0]=="player-power-button-self-test")
            {CompilerSmokeTest.InitializeHashProvider();PlayerPowerButtonCompilerSmokeTest.Run(args[1],args[2],args[3]);return 0;}
            if(args.Length==4 && args[0]=="special-power-template-self-test")
            {CompilerSmokeTest.InitializeHashProvider();SpecialPowerTemplateCompilerSmokeTest.Run(args[1],args[2],args[3]);return 0;}
            // Reborn: test normal modifier authoring and linked streams without publishing user mods.
            // Reborn: test optional weapon sound/FX slots through normal source and package output offline.
            if(args.Length==4 && args[0]=="weapon-optional-references-self-test")
            {CompilerSmokeTest.InitializeHashProvider();WeaponOptionalReferencesSmokeTest.Run(args[1],args[2],args[3]);return 0;}
            if(args.Length==4 && args[0]=="attribute-modifier-compiler-self-test")
            {CompilerSmokeTest.InitializeHashProvider();AttributeModifierCompilerSmokeTest.Run(args[1],args[2],args[3]);return 0;}
            // Reborn: icons use ordinary source inheritance, image references and final stream/package output.
            if(args.Length==4 && args[0]=="unit-type-icon-self-test")
            {CompilerSmokeTest.InitializeHashProvider();UnitTypeIconCompilerSmokeTest.Run(args[1],args[2],args[3]);return 0;}
            if(args.Length==4 && args[0]=="experience-level-self-test")
            {CompilerSmokeTest.InitializeHashProvider();ExperienceLevelCompilerSmokeTest.Run(args[1],args[2],args[3]);return 0;}
            if(args.Length==2 && args[0]=="fragment-definitions-self-test")
            {CompilerSmokeTest.InitializeHashProvider();FragmentDefinitionSmokeTest.Run(args[1]);return 0;}
            if(args.Length==3 && args[0]=="scripted-turret-self-test")
            {CompilerSmokeTest.InitializeHashProvider();ScriptedTurretSmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: stream draws are tested on original and authored complete GameObject graphs.
            // Reborn: stream-state IDs have original native/metadata and complete object regression coverage.
            // Reborn: OCL monitors have an original Natasha witness plus edited/default/composition coverage.
            // Reborn: locomotors use original native witnesses plus inherited/edited/default proofs.
            if(args.Length==3 && args[0]=="locomotor-self-test")
            {CompilerSmokeTest.InitializeHashProvider();LocomotorTemplateSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="ocl-monitor-self-test")
            {CompilerSmokeTest.InitializeHashProvider();OCLMonitorSmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: laser draws and laser states share original Natasha/Mirage/Future Tank witnesses plus edited/default graphs.
            if(args.Length==3 && args[0]=="laser-self-test")
            {CompilerSmokeTest.InitializeHashProvider();LaserSmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: assisted-placement info has one original witness plus edited/default/composition coverage.
            if(args.Length==3 && args[0]=="assisted-placement-info-self-test")
            {CompilerSmokeTest.InitializeHashProvider();AssistedPlacementInfoSmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: ore nodes have one original witness plus edited/default/composition coverage.
            if(args.Length==3 && args[0]=="ore-node-self-test")
            {CompilerSmokeTest.InitializeHashProvider();OreNodeSmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: producer-death watchers have one original witness plus edited/default/composition coverage.
            if(args.Length==3 && args[0]=="die-on-producer-death-self-test")
            {CompilerSmokeTest.InitializeHashProvider();DieOnProducerDeathSmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: slave watchers have four original witnesses plus edited/default/composition coverage.
            if(args.Length==3 && args[0]=="slave-watcher-self-test")
            {CompilerSmokeTest.InitializeHashProvider();SlaveWatcherSmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: dynamics updates cover original records and source-driven optional physics volumes.
            // Reborn: ore delivery and both Miner armor-mode trackers have combined native/metadata regression coverage.
            // Reborn: all three Terror Drone behavior contracts are covered together before the full source snapshot build.
            if(args.Length==3 && args[0]=="scout-behavior-self-test")
            {CompilerSmokeTest.InitializeHashProvider();ScoutVehicleBehaviorSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="miner-behavior-self-test")
            {CompilerSmokeTest.InitializeHashProvider();MinerBehaviorSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="dynamics-update-self-test")
            {CompilerSmokeTest.InitializeHashProvider();DynamicsUpdateSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="stream-state-self-test")
            {CompilerSmokeTest.InitializeHashProvider();StreamStateSmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: EP1 truck draws have original native/metadata and edited complete-object coverage.
            if(args.Length==3 && args[0]=="truck-draw-self-test")
            {CompilerSmokeTest.InitializeHashProvider();TruckDrawSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="stream-draw-self-test")
            {CompilerSmokeTest.InitializeHashProvider();StreamDrawSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="tracer-source-self-test")
            {CompilerSmokeTest.InitializeHashProvider();TracerSourceSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="weapon-turret-self-test")
            {CompilerSmokeTest.InitializeHashProvider();WeaponTurretSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==4 && args[0]=="particle-template-self-test")
            {CompilerSmokeTest.InitializeHashProvider();FXParticleSystemCompilerSmokeTest.Run(args[1],args[2],args[3]);return 0;}
            // Reborn: verify complete Japan module and hierarchical turret source/native graphs without user-source writes.
            if(args.Length==3 && args[0]=="japan-modules-self-test")
            {CompilerSmokeTest.InitializeHashProvider();JapanModuleSmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: collect all prepared-object native failures in one isolated diagnostic pass, without stream publication.
            if(args.Length==5 && args[0]=="conscript-batch-native-review")
            {CompilerSmokeTest.InitializeHashProvider();ConscriptMultiAssetBuild.TryRun(args[1],args[2],args[3],args[4],nativeReview:true);return 0;}
            // Reborn: verify the Allied unit native batch and numeric source expressions without launching a game.
            if(args.Length==3 && args[0]=="allied-unit-modules-self-test")
            {CompilerSmokeTest.InitializeHashProvider();AlliedUnitModuleSmokeTest.Run(args[1],args[2]);return 0;}
            // Reborn: inspect every expanded object in a developer batch without publishing or launching a mod.
            if(args.Length==4 && args[0]=="allied-unit-source-review")
            {CompilerSmokeTest.InitializeHashProvider();return AlliedUnitSourceReview.Run(args[1],args[2],args[3]);}
            // Reborn: empty corpus declarations receive source-only evidence, never native compilation claims.
            if(args.Length is 4 or 5 && args[0]=="stock-source-empty-validate")
            {CompilerSmokeTest.InitializeHashProvider();StockEmptySourceQualification.Run(args[1],args[2],args[3],args.ElementAtOrDefault(4));return 0;}
            if(args.Length is >=3 and <=5 && args[0]=="conscript-source-prepare")
            {CompilerSmokeTest.InitializeHashProvider();ConscriptSourceInput.Prepare(args[1],args[2],args.ElementAtOrDefault(3),args.ElementAtOrDefault(4));return 0;}
            // Reborn: group frontend structure/default/no-hidden-command checks independently of full GameObject compilation.
            if(args.Length==3 && args[0]=="sdk-source-search-self-test")
            {CompilerSmokeTest.InitializeHashProvider();SdkSourceSearchSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="conscript-source-self-test")
            {CompilerSmokeTest.InitializeHashProvider();ConscriptSourceInput.SelfTest(args[1],args[2]);return 0;}
            // Reborn: qualify EP1 production commands independently before exposing the bounded new-identity recruitment trial.
            if(args.Length==2 && args[0]=="conscript-recruitment-command-self-test")
            {CompilerSmokeTest.InitializeHashProvider();ConscriptRecruitmentSmokeTest.Run(args[1]);return 0;}
            // Reborn: regenerate the reviewed grammar resource from original retail metadata in developer tooling.
            if(args.Length==5&&args[0]=="metadata-rules-capture")
            {
                CompilerSmokeTest.InitializeHashProvider();
                MetadataRules.Capture(args[1],args[2],args[3],args[4]);
                return 0;
            }
            // Reborn: expose complete Conscript scalar/source builds, retaining native/metadata/reference qualification before publication.
            // Reborn: map mode supplies the same-build mod static BIG as a reference-only dependency.
            if(args.Length is >=6 and <=9 && args[0]=="conscript-alpha-build" &&
                (args.Length<8 || args.Length==8 && args[7]=="global" || args.Length==9 && args[7]=="map"))
            {
                CompilerSmokeTest.InitializeHashProvider();
                CompileConscript(args[1], args[2], args[3], args[4], args[5], args.ElementAtOrDefault(6), args.Length == 8, args.ElementAtOrDefault(8));
                return 0;
            }

            // Reborn: keep authored XML locked across source preparation and native compilation in one process.
            if (args.FirstOrDefault() == "sdk-compile-xml-stream" &&
                (args.Length is 9 or 10 || args.Length == 11 && args[10] == "global" || args.Length == 12 && args[10] == "map"))
                return CompileXmlStream(args);

            if(args.Length==4 && args[0]=="gameobject-root-fields-self-test")
            {CompilerSmokeTest.InitializeHashProvider();Ep1ScriptedDrawNativeSmokeTest.Run(args[1],args[2],args[3],includeRoot:true,includeAllModules:true,includeRootOwners:true,includeEmptyRoots:true);return 0;}

            if(args.Length==4 && args[0]=="gameobject-root-owners-self-test")
            {CompilerSmokeTest.InitializeHashProvider();Ep1ScriptedDrawNativeSmokeTest.Run(args[1],args[2],args[3],includeRoot:true,includeAllModules:true,includeRootOwners:true);return 0;}

            if(args.Length==4 && args[0]=="gameobject-all-modules-self-test")
            {CompilerSmokeTest.InitializeHashProvider();Ep1ScriptedDrawNativeSmokeTest.Run(args[1],args[2],args[3],includeRoot:true,includeAllModules:true);return 0;}

            if(args.Length==4 && args[0]=="conscript-behavior-survey")
            {CompilerSmokeTest.InitializeHashProvider();ConscriptBehaviorSurvey.Run(args[1],args[2],args[3]);return 0;}
            // Reborn: generated behavior metadata discovery reports blocked rows without claiming successful admission of all families.
            if(args.Length==4 && args[0]=="conscript-behavior-token-survey")
            {CompilerSmokeTest.InitializeHashProvider();ConscriptBehaviorSurvey.Run(args[1],args[2],args[3],requireAll:true,includeTokens:true);return 0;}

            // Reborn: publication-independent metadata regression requires all original leaves, never a successful discovery survey with blocked token rows.
            if(args.Length==4 && args[0]=="conscript-behavior-token-self-test")
            {CompilerSmokeTest.InitializeHashProvider();ConscriptBehaviorSurvey.Run(args[1],args[2],args[3],requireAll:true,includeTokens:true,requireTokens:true);return 0;}

            // Reborn: complete shared behavior metadata retains every original source leaf and one common Core occurrence table.
            if(args.Length==4 && args[0]=="conscript-behavior-composition-self-test")
            {CompilerSmokeTest.InitializeHashProvider();ConscriptBehaviorSurvey.Run(args[1],args[2],args[3],requireAll:true,includeTokens:true,requireTokens:true,compose:true);return 0;}
            // Reborn: a green full native behavior gate requires all 36 rows to pass; a survey with blocked rows never satisfies this command.
            if(args.Length==4 && args[0]=="conscript-behavior-native-self-test")
            {CompilerSmokeTest.InitializeHashProvider();ConscriptBehaviorSurvey.Run(args[1],args[2],args[3],requireAll:true);return 0;}
            if(args.Length==4 && args[0]=="gameobject-clients-composition-self-test")
            {CompilerSmokeTest.InitializeHashProvider();Ep1ScriptedDrawNativeSmokeTest.Run(args[1],args[2],args[3],includeRoot:true,includeClients:true);return 0;}
            if(args.Length==4 && args[0]=="gameobject-draws-composition-self-test")
            {CompilerSmokeTest.InitializeHashProvider();Ep1ScriptedDrawNativeSmokeTest.Run(args[1],args[2],args[3],includeRoot:true);return 0;}
            // Reborn: all six original client behavior leaves share actual Core audio names and independent complete native stock comparison.
            // Reborn: generated client tables have a separate offline gate from the independently preserved native-only proof.
            if(args.Length==4 && args[0]=="ep1-client-behaviors-token-self-test")
            {CompilerSmokeTest.InitializeHashProvider();Ep1ClientBehaviorsNativeSmokeTest.Run(args[1],args[2],args[3],includeTokens:true);return 0;}
            if(args.Length==4 && args[0]=="ep1-client-behaviors-native-self-test")
            {CompilerSmokeTest.InitializeHashProvider();Ep1ClientBehaviorsNativeSmokeTest.Run(args[1],args[2],args[3]);return 0;}
            if(args.Length==3 && args[0]=="gameobject-duration-self-test")
            {CompilerSmokeTest.InitializeHashProvider();GameObjectDurationSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="gameobject-ai-composition-self-test")
            {CompilerSmokeTest.InitializeHashProvider();GameObjectAiCompositionSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==4 && args[0]=="gameobject-authored-ai-composition-self-test")
            {CompilerSmokeTest.InitializeHashProvider();GameObjectAiCompositionSmokeTest.Run(args[2],args[3],args[1]);return 0;}
            if(args.Length==3 && args[0]=="ep1-ai-update-token-self-test")
            {CompilerSmokeTest.InitializeHashProvider();Ep1AIUpdateSmokeTest.Run(args[1],args[2],includeTokens:true);return 0;}
            if(args.Length==3 && args[0]=="ep1-ai-update-self-test")
            {CompilerSmokeTest.InitializeHashProvider();Ep1AIUpdateSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="ep1-vision-info-self-test")
            {CompilerSmokeTest.InitializeHashProvider();Ep1VisionInfoSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="gameobject-pointer-root-self-test")
            {CompilerSmokeTest.InitializeHashProvider();GameObjectPointerRootSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==4 && args[0]=="gameobject-authored-pointer-root-self-test")
            {CompilerSmokeTest.InitializeHashProvider();GameObjectPointerRootSmokeTest.Run(args[2],args[3],args[1]);return 0;}
            if(args.Length==2 && args[0]=="gameobject-inline-child-self-test")
            {CompilerSmokeTest.InitializeHashProvider();GameObjectInlineChildSmokeTest.Run(args[1]);return 0;}
            if(args.Length==3 && args[0]=="gameobject-geometry-composition-self-test")
            {CompilerSmokeTest.InitializeHashProvider();GameObjectGeometryCompositionSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==4 && args[0]=="gameobject-authored-geometry-composition-self-test")
            {CompilerSmokeTest.InitializeHashProvider();GameObjectGeometryCompositionSmokeTest.Run(args[2],args[3],args[1]);return 0;}
            if(args.Length==2 && args[0]=="ep1-geometry-token-self-test")
            {CompilerSmokeTest.InitializeHashProvider();Ep1GeometryNativeSmokeTest.Run(args[1],includeTokens:true);return 0;}
            if(args.Length==2 && args[0]=="ep1-geometry-native-self-test")
            {CompilerSmokeTest.InitializeHashProvider();Ep1GeometryNativeSmokeTest.Run(args[1]);return 0;}
            if(args.Length==1 && args[0]=="selected-module-identity-self-test")
            {CompilerSmokeTest.InitializeHashProvider();SelectedModuleIdentitySmokeTest.Run();return 0;}
            if(args.Length==3 && args[0]=="gameobject-movement-composition-self-test")
            {CompilerSmokeTest.InitializeHashProvider();GameObjectMovementCompositionSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==2 && args[0]=="ep1-smc-helper-token-self-test")
            {CompilerSmokeTest.InitializeHashProvider();Ep1SmcHelperTokenSmokeTest.Run(args[1]);return 0;}
            if(args.Length==3 && args[0]=="gameobject-smc-combat-self-test")
            {CompilerSmokeTest.InitializeHashProvider();GameObjectCombatCompositionSmokeTest.Run(args[1],args[2],includeSmc:true);return 0;}
            if(args.Length==4 && args[0]=="gameobject-authored-smc-combat-self-test")
            {CompilerSmokeTest.InitializeHashProvider();GameObjectCombatCompositionSmokeTest.Run(args[2],args[3],args[1],includeSmc:true);return 0;}
            if(args.Length==3 && args[0]=="gameobject-combat-composition-self-test")
            {CompilerSmokeTest.InitializeHashProvider();GameObjectCombatCompositionSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==4 && args[0]=="gameobject-authored-combat-composition-self-test")
            {CompilerSmokeTest.InitializeHashProvider();GameObjectCombatCompositionSmokeTest.Run(args[2],args[3],args[1]);return 0;}
            if(args.Length==3 && args[0]=="ep1-weapon-set-self-test")
            {CompilerSmokeTest.InitializeHashProvider();Ep1WeaponSetSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==4 && args[0]=="gameobject-authored-armor-composition-self-test")
            {CompilerSmokeTest.InitializeHashProvider();GameObjectArmorCompositionSmokeTest.Run(args[2],args[3],args[1]);return 0;}
            if(args.Length==3 && args[0]=="gameobject-armor-composition-self-test")
            {CompilerSmokeTest.InitializeHashProvider();GameObjectArmorCompositionSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==3 && args[0]=="gameobject-body-projection-self-test")
            {CompilerSmokeTest.InitializeHashProvider();GameObjectBodyProjectionSmokeTest.Run(args[1],args[2]);return 0;}
            if(args.Length==2 && args[0]=="ep1-active-body-self-test")
            {CompilerSmokeTest.InitializeHashProvider();Ep1ActiveBodySmokeTest.Run(args[1]);return 0;}
            if (args.Length == 3 && args[0] == "gameobject-root-strong-source-self-test")
            { CompilerSmokeTest.InitializeHashProvider(); GameObjectRootStrongSourceSmokeTest.Run(args[1],args[2]); return 0; }
            if (args.Length == 2 && args[0] == "ep1-destruction-source-self-test")
            { CompilerSmokeTest.InitializeHashProvider(); Ep1DestructionSourceSmokeTest.Run(args[1]); return 0; }
            if (args.Length == 2 && args[0] == "ep1-allied-modules-self-test")
            { CompilerSmokeTest.InitializeHashProvider(); Ep1AlliedModuleSmokeTest.Run(args[1]); return 0; }
            if (args.Length == 3 && args[0] == "ep1-toggle-source-self-test")
            { CompilerSmokeTest.InitializeHashProvider(); Ep1ToggleSourceSmokeTest.Run(args[1], args[2]); return 0; }
            if (args.Length == 2 && args[0] == "ep1-toggle-module-self-test")
            { CompilerSmokeTest.InitializeHashProvider(); Ep1ToggleModuleSmokeTest.Run(args[1]); return 0; }
            if (args.Length == 2 && args[0] == "ep1-toggle-ai-self-test")
            { CompilerSmokeTest.InitializeHashProvider(); Ep1ToggleAiSmokeTest.Run(args[1]); return 0; }
            if ((args.Length == 2 || args.Length == 3) && args[0] == "toggle-status-layout-review")
            { CompilerSmokeTest.InitializeHashProvider(); Console.WriteLine(JsonSerializer.Serialize(ToggleStatusLayoutReview.Inspect(args[1], args.Length == 3 ? args[2] : "GameObject:SovietAntiInfantryInfantry"), JsonOptions)); return 0; }
            // Reborn: reject detached stock-field/list corruptions without editing stock or launching the game.
            if (args.Length == 2 && args[0] == "toggle-status-layout-self-test")
            { CompilerSmokeTest.InitializeHashProvider(); ToggleStatusLayoutReview.SelfTest(args[1]); return 0; }
            if (args.Length == 2 && args[0] == "ep1-damage-motion-self-test")
            { CompilerSmokeTest.InitializeHashProvider(); Ep1DamageMotionSmokeTest.Run(args[1]); return 0; }
            // Reborn: selected new module payload/dispatch tests remain distinct from general GameObject publication.
            if (args.Length == 2 && args[0] == "ep1-basic-module-self-test")
            { CompilerSmokeTest.InitializeHashProvider(); Ep1BasicModuleSmokeTest.Run(args[1]); return 0; }
            // Reborn: selected stock module topology and AI marshaler controls remain separate from general source/publication.
            if (args.Length is 3 or 4 && args[0] == "gameobject-module-review" && (args.Length==3 || args[3]=="allow-null-armor"))
            { CompilerSmokeTest.InitializeHashProvider(); Console.WriteLine(JsonSerializer.Serialize(GameObjectModuleReview.Inspect(args[1], args[2],allowNullArmorReferences:args.Length==4), JsonOptions)); return 0; }
            if (args.Length == 2 && args[0] == "gameobject-module-self-test")
            { CompilerSmokeTest.InitializeHashProvider(); GameObjectModuleReview.SelfTest(args[1]); return 0; }
            // Reborn: full root-name/offset inventory still does not grant indirect module/compiler authority.
            if (args.Length == 3 && args[0] == "gameobject-root-layout-review")
            { CompilerSmokeTest.InitializeHashProvider(); Console.WriteLine(JsonSerializer.Serialize(GameObjectRootLayoutReview.Inspect(args[1], args[2]), JsonOptions)); return 0; }
            // Reborn: stock root drift controls stay offline and read-only.
            if (args.Length == 2 && args[0] == "gameobject-root-layout-self-test")
            { CompilerSmokeTest.InitializeHashProvider(); GameObjectRootLayoutReview.SelfTest(args[1]); return 0; }
            // Reborn: named consumer preparation stays separate from GameObject stream/alpha publication.
            if (args.Length is 3 or 4 && args[0] == "gameobject-armor-source-probe")
            { CompilerSmokeTest.InitializeHashProvider(); Console.WriteLine(JsonSerializer.Serialize(GameObjectArmorSourceProbe.Inspect(args[1], args.Skip(2).ToArray()), JsonOptions)); return 0; }
            // Reborn: exercise real authored armor targets and source/native refusal controls without a GameObject package.
            if (args.Length == 3 && args[0] == "gameobject-armor-source-self-test")
            { CompilerSmokeTest.InitializeHashProvider(); GameObjectArmorSourceProbe.SelfTest(args[1], args[2]); return 0; }
            // Reborn: bounded stock GameObject review does not authorize general source or package publication.
            if (args.Length == 3 && args[0] == "gameobject-stock-review")
            { CompilerSmokeTest.InitializeHashProvider(); Console.WriteLine(JsonSerializer.Serialize(GameObjectStockReview.Inspect(args[1], args[2]), JsonOptions)); return 0; }
            // Reborn: corruption tests and optional stock comparisons remain read-only, separate from the alpha build surface.
            if (args.Length is 1 or 2 && args[0] == "gameobject-stock-self-test")
            { CompilerSmokeTest.InitializeHashProvider(); GameObjectStockReview.SelfTest(args.Length == 2 ? args[1] : null); return 0; }
            // Reborn: source preflight prepares the complete armor graph without creating or compiling a native package.
            if (args.Length is >=4 and <=6 && args[0] == "armor-source-preflight")
            { CompilerSmokeTest.InitializeHashProvider(); GeneralArmorSourceBuild.Run(args[1], args[2], args[3], true,args.ElementAtOrDefault(4),args.ElementAtOrDefault(5)); return 0; }
            // Reborn: captured armor source semantics bridge into scoped set output through a separate explicit command.
            if (args.Length is >=4 and <=6 && args[0] == "armor-source-build")
            { CompilerSmokeTest.InitializeHashProvider(); GeneralArmorSourceBuild.Run(args[1], args[2], args[3], false,args.ElementAtOrDefault(4),args.ElementAtOrDefault(5)); return 0; }
            // Reborn: test source-to-native behavior jointly rather than counting diagnostic preprocessing alone as publication support.
            if (args.Length == 2 && args[0] == "armor-source-self-test")
            { CompilerSmokeTest.InitializeHashProvider(); GeneralArmorSourceBuild.SelfTest(args[1]); return 0; }
            // Reborn: general sets use separately bounded multi-member output, never the fixed-yard alpha adapter.
            if (args.Length == 3 && args[0] == "armor-general-set-build")
            { CompilerSmokeTest.InitializeHashProvider(); GeneralArmorAuthoredBuild.Run(args[1], args[2], true); return 0; }
            // Reborn: batch variable shapes, maximum size, identity collisions and scoped publication controls.
            if (args.Length == 2 && args[0] == "armor-general-set-self-test")
            { CompilerSmokeTest.InitializeHashProvider(); GeneralArmorAuthoredBuild.SetSelfTest(args[1]); return 0; }
            // Reborn: general single-armor candidates are separate from the fixed-yard alpha authoring gate.
            if (args.Length == 3 && args[0] == "armor-general-authored-build")
            { CompilerSmokeTest.InitializeHashProvider(); GeneralArmorAuthoredBuild.Run(args[1], args[2]); return 0; }
            // Reborn: validate broader armor identity/list/literal support as one owned regression batch.
            if (args.Length == 2 && args[0] == "armor-general-authored-self-test")
            { CompilerSmokeTest.InitializeHashProvider(); GeneralArmorAuthoredBuild.SelfTest(args[1]); return 0; }
            // Reborn: selected weapon regression uses owned fixtures and never installs or launches packages.
            if (args.Length == 4 && args[0] == "weapon-authored-build-self-test")
            { CompilerSmokeTest.InitializeHashProvider(); WeaponAuthoredBuild.SelfTest(args[1], args[2], args[3]); return 0; }
            // Reborn: selected weapon authoring uses scoped real Core output; no automatic alpha export/install/launch.
            if (args.Length == 5 && args[0] == "weapon-authored-build")
            { CompilerSmokeTest.InitializeHashProvider(); WeaponAuthoredBuild.Run(args[1], args[2], args[3], args[4]); return 0; }
            // Reborn: editable weapon admission does not yet grant alpha build, package or runtime authority.
            if (args.Length == 1 && args[0] == "weapon-authoring-input-self-test")
            { WeaponAuthoringAdmission.SelfTest(); return 0; }
            // Reborn: freeze only fully admitted selected XML without substituting the fixed Damage=50 diagnostic.
            if (args.Length == 3 && args[0] == "weapon-authoring-preflight")
            { WeaponAuthoringAdmission.Stage(args[1], args[2]); return 0; }
            // Reborn: offline fixed-weapon package candidates do not authorize alpha publication, installation or a game launch.
            if (args.Length == 5 && args[0] == "weapon-package-probe")
            { CompilerSmokeTest.InitializeHashProvider(); WeaponDocumentProbe.Run(args[1], args[2], args[3], args[4], true, true); return 0; }
            // Reborn: separate scoped stream opt-in does not permit BIG packaging, alpha publication or game launch.
            if (args.Length == 5 && args[0] == "weapon-stream-probe")
            { CompilerSmokeTest.InitializeHashProvider(); WeaponDocumentProbe.Run(args[1], args[2], args[3], args[4], true); return 0; }
            // Reborn: actual document/plugin weapon proof has no production stream or game authority.
            if (args.Length == 5 && args[0] == "weapon-document-probe")
            { CompilerSmokeTest.InitializeHashProvider(); WeaponDocumentProbe.Run(args[1], args[2], args[3], args[4]); return 0; }
            // Reborn: native weapon comparison does not enable authored/tokenized weapon output.
            if (args.Length is 3 or 4 && args[0] == "weapon-native-probe")
            { CompilerSmokeTest.InitializeHashProvider(); Console.WriteLine(JsonSerializer.Serialize(WeaponNativeProbe.Inspect(args[1], args[2], args.Length == 4 ? args[3] : null), JsonOptions)); return 0; }
            // Reborn: weapon stock review is read-only and never enables the alpha build gate.
            if (args.Length is 2 or 3 && args[0] == "weapon-stock-review")
            { CompilerSmokeTest.InitializeHashProvider(); Console.WriteLine(JsonSerializer.Serialize(WeaponStockReview.Inspect(args[1], args.Length == 3 ? args[2] : null), JsonOptions)); return 0; }
            // Reborn: detached weapon token controls never modify reference streams or enable builds.
            if (args.Length == 1 && args[0] == "weapon-stock-self-test")
            { CompilerSmokeTest.InitializeHashProvider(); WeaponStockReview.SelfTest(); return 0; }
            // Reborn: authored publication is explicit and limited to one admitted armor with a required stock baseline.
            if (args.Length == 4 && args[0] == "armor-authored-build")
            { CompilerSmokeTest.InitializeHashProvider(); ArmorAuthoredBuild.Run(args[1], args[2], args[3]); return 0; }
            // Reborn: offline authored regression never grants engine launch or general type publication.
            if (args.Length == 3 && args[0] == "armor-authored-build-self-test")
            { CompilerSmokeTest.InitializeHashProvider(); ArmorAuthoredBuild.SelfTest(args[1], args[2]); return 0; }
            // Reborn: editable input admission is explicitly separate from production build or runtime loading.
            if (args.Length == 1 && args[0] == "armor-authoring-input-self-test")
            { ArmorAuthoringAdmission.SelfTest(); return 0; }
            if (args.Length == 3 && args[0] == "armor-authoring-preflight")
            { ArmorAuthoringAdmission.Stage(args[1], args[2]); return 0; }
            // Reborn: candidate config/package preparation and detached controls never launch the engine or replace stock files.
            if (args.Length == 3 && args[0] is "armor-trial-prepare" or "armor-trial-controls" or "armor-default-trial-prepare" or "armor-default-trial-controls")
            {
                CompilerSmokeTest.InitializeHashProvider();
                bool defaultRoute = args[0].StartsWith("armor-default-", StringComparison.Ordinal);
                if (args[0].EndsWith("-prepare", StringComparison.Ordinal)) ArmorTrialPreparation.Prepare(args[1], args[2], defaultRoute);
                else ArmorTrialPreparation.Controls(args[1], args[2], defaultRoute);
                return 0;
            }
            // Reborn: inspect a caller-selected version-marker stream family without codecs, compiler initialization or game execution.
            if (args.FirstOrDefault() == "stream-variant-audit" && args.Length == 3) { StreamVariantAudit.Run(args[1], args[2]); return 0; }
            if (args.FirstOrDefault() == "stream-variant-self-test" && args.Length == 1) { StreamVariantAudit.SelfTest(); return 0; }
            // Reborn: worker transport is handled before compiler initialization; synthetic worker failure tests never load native codecs.
            if (args.FirstOrDefault() == "audio-encoder-worker" && args.Length == 3) { AudioEncoderSupervisor.Worker(args[1],args[2]); return 0; }
            // Reborn: the supervising parent validates results independently and never loads the native audio DLL itself.
            if (args.FirstOrDefault() == "supervised-core-audio-poc" && args.Length == 2) { CompilerSmokeTest.InitializeHashProvider(); AudioEncoderSupervisor.Run(args[1]); return 0; }
            // Reborn: copy and validate the narrow caller-source pair before launching native work; originals are read-only.
            if (args.FirstOrDefault() == "supervised-authored-audio-poc" && args.Length == 3) { CompilerSmokeTest.InitializeHashProvider(); AudioEncoderSupervisor.Run(args[1],"encode-authored",authored:AuthoredAudioSnapshot.Read(args[2])); return 0; }
            // Reborn: caller event admission explicitly freezes four files, retaining the legacy three-file command unchanged.
            if (args.FirstOrDefault() == "supervised-authored-audio-event-poc" && args.Length == 3) { CompilerSmokeTest.InitializeHashProvider(); AudioEncoderSupervisor.Run(args[1],"encode-authored-event",authored:AuthoredAudioSnapshot.Read(args[2],true)); return 0; }
            if (args.FirstOrDefault() == "authored-audio-snapshot-self-test") { CompilerSmokeTest.InitializeHashProvider(); AuthoredAudioSnapshotSmokeTest.Run(); return 0; }
            // Reborn: separate opt-in pool worker modes retain the fixed encoder path and do not emit package/event graphs.
            if (args.FirstOrDefault() == "supervised-audio-pool-preflight" && args.Length == 2) { CompilerSmokeTest.InitializeHashProvider(); AudioEncoderSupervisor.Run(Path.Combine(Path.GetTempPath(),"unused-native-library.dll"),"preflight-pool",pool:AuthoredAudioPool.Read(args[1])); return 0; }
            if (args.FirstOrDefault() == "supervised-audio-pool-encode" && args.Length == 3) { CompilerSmokeTest.InitializeHashProvider(); AudioEncoderSupervisor.Run(args[1],"encode-pool",pool:AuthoredAudioPool.Read(args[2])); return 0; }
            // Reborn: variable package publication is explicit and leaf-only, never an implicit extension of raw/event commands.
            if (args.FirstOrDefault() == "supervised-audio-pool-package" && args.Length == 3) { CompilerSmokeTest.InitializeHashProvider(); AudioEncoderSupervisor.Run(args[1],"encode-pool-package",pool:AuthoredAudioPool.Read(args[2])); return 0; }
            // Reborn: mixed publication requires an explicitly frozen event.xml and never widens leaf-only worker modes.
            if (args.FirstOrDefault() == "supervised-audio-pool-event" && args.Length == 3) { CompilerSmokeTest.InitializeHashProvider(); AudioEncoderSupervisor.Run(args[1],"encode-pool-event",pool:AuthoredAudioPool.Read(args[2],true)); return 0; }
            // Reborn: version-2 duration commands are explicit and leaf-only; canonical/mixed commands retain their old bounds.
            if (args.FirstOrDefault() == "supervised-audio-duration-preflight" && args.Length == 2) { CompilerSmokeTest.InitializeHashProvider(); AudioEncoderSupervisor.Run(Path.Combine(Path.GetTempPath(),"unused-native-library.dll"),"preflight-pool-duration",pool:AuthoredAudioPool.Read(args[1],durationCandidate:true)); return 0; }
            if (args.FirstOrDefault() == "supervised-audio-duration-encode" && args.Length == 3) { CompilerSmokeTest.InitializeHashProvider(); AudioEncoderSupervisor.Run(args[1],"encode-pool-duration",pool:AuthoredAudioPool.Read(args[2],durationCandidate:true)); return 0; }
            if (args.FirstOrDefault() == "supervised-audio-duration-package" && args.Length == 3) { CompilerSmokeTest.InitializeHashProvider(); AudioEncoderSupervisor.Run(args[1],"encode-pool-duration-package",pool:AuthoredAudioPool.Read(args[2],durationCandidate:true)); return 0; }
            if (args.FirstOrDefault() == "audio-duration-pool-self-test") { CompilerSmokeTest.InitializeHashProvider(); AudioDurationPoolSmokeTest.Run(); return 0; }
            if (args.FirstOrDefault() == "audio-duration-native-proof" && args.Length == 2) { CompilerSmokeTest.InitializeHashProvider(); AudioDurationPoolSmokeTest.NativeProof(args[1]); return 0; }
            // Reborn: duration mixed publication requires version-2 PCM admission plus explicitly frozen event.xml.
            if (args.FirstOrDefault() == "supervised-audio-duration-event" && args.Length == 3) { CompilerSmokeTest.InitializeHashProvider(); AudioEncoderSupervisor.Run(args[1],"encode-pool-duration-event",pool:AuthoredAudioPool.Read(args[2],true,true)); return 0; }
            if (args.FirstOrDefault() == "audio-duration-event-native-proof" && args.Length == 2) { CompilerSmokeTest.InitializeHashProvider(); AudioDurationEventSmokeTest.Run(args[1]); return 0; }
            if (args.FirstOrDefault() == "audio-pool-mixed-self-test") { CompilerSmokeTest.InitializeHashProvider(); AudioPoolEventSmokeTest.MixedRun(); return 0; }
            // Reborn: vector regression and native integration are explicit and preserve all fixed-pair command defaults.
            if (args.FirstOrDefault() == "audio-event-vector-self-test") { CompilerSmokeTest.InitializeHashProvider(); AudioEventVectorSmokeTest.Run(); return 0; }
            if (args.FirstOrDefault() == "audio-event-vector-native-proof" && args.Length == 2) { CompilerSmokeTest.InitializeHashProvider(); AudioEventVectorSmokeTest.NativeProof(args[1]); return 0; }
            if (args.FirstOrDefault() == "audio-pool-mixed-native-proof" && args.Length == 2) { CompilerSmokeTest.InitializeHashProvider(); AudioPoolEventSmokeTest.MixedNativeProof(args[1]); return 0; }
            if (args.FirstOrDefault() == "audio-pool-package-native-proof" && args.Length == 2) { CompilerSmokeTest.InitializeHashProvider(); AudioPoolWorkerSmokeTest.NativeProof(args[1],true); return 0; }
            if (args.FirstOrDefault() == "audio-pool-package-self-test") { CompilerSmokeTest.InitializeHashProvider(); AudioPoolPackageSmokeTest.Run(); return 0; }
            // Reborn: variable event closure is explicit, independently verifies a leaf package and never emits a mixed manifest.
            if (args.FirstOrDefault() == "audio-pool-event-preflight" && args.Length == 3) { CompilerSmokeTest.InitializeHashProvider(); AudioPoolEventPreflight.Run(args[1],args[2]); return 0; }
            if (args.FirstOrDefault() == "audio-pool-event-self-test") { CompilerSmokeTest.InitializeHashProvider(); AudioPoolEventSmokeTest.Run(); return 0; }
            if (args.FirstOrDefault() == "audio-pool-event-native-proof" && args.Length == 2) { CompilerSmokeTest.InitializeHashProvider(); AudioPoolEventSmokeTest.NativeProof(args[1]); return 0; }
            // Reborn: pool worker/native regression entry points are explicit and mutate only freshly owned fixtures.
            if (args.FirstOrDefault() == "audio-pool-worker-self-test") { CompilerSmokeTest.InitializeHashProvider(); AudioPoolWorkerSmokeTest.Run(); return 0; }
            if (args.FirstOrDefault() == "audio-pool-native-proof" && args.Length == 2) { CompilerSmokeTest.InitializeHashProvider(); AudioPoolWorkerSmokeTest.NativeProof(args[1]); return 0; }
            // Reborn: the original unsupervised preflight remains metadata-only and never launches a codec.
            if (args.FirstOrDefault() == "authored-audio-pool-preflight" && args.Length == 2)
            {
                CompilerSmokeTest.InitializeHashProvider(); var result = AuthoredAudioPool.Read(args[1]).Preflight();
                Console.WriteLine("Owned pool preflight copies: "+result.Directory);
                foreach (var row in result.Rows) Console.WriteLine($"{row.Source}: AudioFile:{row.Name}, id={row.Id:X8}, core={row.CoreHash:X8}, streamed={row.Streamed}");
                Console.WriteLine("Audio pool preflight: OK (frozen source/current core metadata only; no native/event/stream/production admission)."); return 0;
            }
            // Reborn: the standalone pool regression command performs only owned managed fixture work.
            if (args.FirstOrDefault() == "authored-audio-pool-self-test") { CompilerSmokeTest.InitializeHashProvider(); AuthoredAudioPoolSmokeTest.Run(); return 0; }
            // Reborn: caller PCM/subtitle and stale-original integration proof uses only owned sources and opt-in supervised native children.
            if (args.FirstOrDefault() == "authored-audio-native-proof" && args.Length == 2) { CompilerSmokeTest.InitializeHashProvider(); AuthoredAudioNativeProbe.Run(args[1]); return 0; }
            // Reborn: opt-in native evidence exercises event provenance/staleness separately from the three-file baseline.
            if (args.FirstOrDefault() == "authored-audio-event-native-proof" && args.Length == 2) { CompilerSmokeTest.InitializeHashProvider(); AuthoredAudioNativeProbe.Run(args[1],true); return 0; }
            // Reborn: opt-in singleton/reversed list evidence remains isolated from all default managed tests.
            if (args.FirstOrDefault() == "authored-audio-list-native-proof" && args.Length == 2)
            { CompilerSmokeTest.InitializeHashProvider(); foreach (string selection in new[] { "ram","streamed","reversed" }) AuthoredAudioNativeProbe.Run(args[1],true,selection); return 0; }
            // Reborn: opt-in control evidence covers zero/single/combined bits across singleton and reversed list shapes.
            if (args.FirstOrDefault() == "authored-audio-control-native-proof" && args.Length == 2)
            {
                CompilerSmokeTest.InitializeHashProvider(); AuthoredAudioNativeProbe.Run(args[1],true,"streamed","",0);
                AuthoredAudioNativeProbe.Run(args[1],true,"ram","LOOP",1);
                AuthoredAudioNativeProbe.Run(args[1],true,"reversed","LOOP INTERRUPT FADE_ON_KILL IMMEDIATE_DECAY_ON_KILL",0x129); return 0;
            }
            // Reborn: real encoded-result tamper tests execute native work only in supervised opt-in children.
            if (args.FirstOrDefault() == "supervised-audio-tamper-test" && args.Length == 2) { CompilerSmokeTest.InitializeHashProvider(); AudioEncoderSupervisor.NativeTamperTests(args[1]); return 0; }
            if (args.FirstOrDefault() == "audio-supervisor-self-test") { AudioEncoderSupervisorSmokeTest.Run(); return 0; }
            // Reborn: pin reference identity evidence and exercise managed hash boundaries without loading old compilers or codecs.
            if (args.FirstOrDefault() == "hashing-writer-boundary-self-test") { HashingWriterBoundarySmokeTest.Run(); return 0; }
            // Reborn: exercise real AudioFile file-reference identity with owned WAV fixtures and no native codec/output.
            if (args.FirstOrDefault() == "audiofile-identity-self-test") { CompilerSmokeTest.InitializeHashProvider(); AudioFileIdentitySmokeTest.Run(); return 0; }
            // Reborn: verify disk/core preparation invalidation without admitting native audio or production streams.
            if (args.FirstOrDefault() == "core-audiofile-preparation-self-test") { CompilerSmokeTest.InitializeHashProvider(); AudioFileCorePreparationSmokeTest.Run(); return 0; }
            // Reborn: current-source package publication regression never executes the optional native encoder.
            if (args.FirstOrDefault() == "core-audio-package-gate-self-test") { CompilerSmokeTest.InitializeHashProvider(); CoreAudioPackageGateSmokeTest.Run(); return 0; }
            // Reborn: managed callbacks test the real cleanup control flow without native DLL execution.
            if (args.FirstOrDefault() == "audio-encoder-cleanup-self-test") { AudioEncoderCleanupSmokeTest.Run(); return 0; }
            // Reborn: local event/audio packaging proof uses synthetic framing unless the native encoder command is explicitly invoked.
            if (args.FirstOrDefault() == "local-audio-package-self-test") { CompilerSmokeTest.InitializeHashProvider(); AudioFileLocalEventSmokeTest.Run(); return 0; }
            // Reborn: managed fixed-package fixtures never execute native codecs or activate production AudioFile compilation.
            if (args.FirstOrDefault() == "audiofile-package-self-test") { CompilerSmokeTest.InitializeHashProvider(); AudioFilePackageSmokeTest.Run(); return 0; }
            // Reborn: authored input preparation is managed-only and remains separate from codec/plugin/stream admission.
            if (args.FirstOrDefault() == "ep1-audiofile-input-self-test") { CompilerSmokeTest.InitializeHashProvider(); Ep1AudioFileInputSmokeTest.Run(); return 0; }
            // Reborn: native AudioFile serialization proof optionally compares actual selected stock slices without registering an audio processor.
            if (args.FirstOrDefault() == "audiofile-serializer-self-test") { AudioFileSerializationSmokeTest.Run(args.Skip(1).ToArray()); return 0; }
            // Reborn: inspect audio library API evidence without invoking DLL entry points or codecs.
            if (args.FirstOrDefault() == "native-audio-api-audit" && args.Length == 2) { NativeAudioApiProbe.Run(args[1]); return 0; }
            // Reborn: default-compatible audio regressions inspect PE data and managed WAV bytes but never initialize native codecs.
            if (args.FirstOrDefault() == "native-audio-api-self-test") { NativeAudioApiProbe.SelfTest(); return 0; }
            if (args.FirstOrDefault() == "audio-encoder-wav-self-test") { AudioEncoderPoc.SelfTest(); return 0; }
            // Reborn: native encoding is opt-in and runs only in this standalone inspector process, never in default compiler tests.
            if (args.FirstOrDefault() == "audio-encoder-poc" && args.Length == 2) { CompilerSmokeTest.InitializeHashProvider(); AudioEncoderPoc.Run(args[1]); return 0; }
            // Reborn: opt-in native encoding now accepts actual core preparation and rechecks current sources before diagnostic publication.
            if (args.FirstOrDefault() == "core-audio-encoder-poc" && args.Length == 2) { CompilerSmokeTest.InitializeHashProvider(); AudioEncoderPoc.Run(args[1],true); return 0; }
            // Reborn: native fault scenarios are opt-in standalone workers, never part of default compiler tests.
            if (args.FirstOrDefault() == "core-audio-encoder-fault" && args.Length == 3) { CompilerSmokeTest.InitializeHashProvider(); AudioEncoderFaultAudit.Run(args[1],args[2]); return 0; }
            // Reborn: expose read-only native audio envelope evidence separately from compilation and codec activation.
            // Reborn: compare the four rejected records directly with bounded original BIG entries, without extraction.
            if (args.FirstOrDefault() == "audio-archive-self-test") { AudioArchiveComparisonProbe.SelfTest(); return 0; }
            if (args.FirstOrDefault() == "audio-archive-compare" && args.Length == 3) { AudioArchiveComparisonProbe.Run(args[1],args[2]); return 0; }
            // Reborn: opt into a verified four-record in-memory overlay; strict local-only custom audits are unchanged.
            if (args.FirstOrDefault() == "audio-custom-reconciled-audit" && args.Length == 3)
            { var corrections = AudioArchiveComparisonProbe.ReadCorrections(args[1],args[2]); AudioFileRuntimeProbe.Run(args[1],true,corrections); return 0; }
            if (args.FirstOrDefault() == "audiofile-runtime-self-test") { AudioFileRuntimeProbe.SelfTest(); return 0; }
            // Reborn: validate mapped custom block envelopes without enabling codecs or copying custom payloads.
            if (args.FirstOrDefault() == "audio-custom-self-test") { AudioCustomDataProbe.SelfTest(); return 0; }
            if (args.FirstOrDefault() == "audio-custom-audit" && args.Length == 2) { AudioFileRuntimeProbe.Run(args[1],true); return 0; }
            if (args.FirstOrDefault() == "audiofile-runtime-audit" && args.Length == 2) { AudioFileRuntimeProbe.Run(args[1]); return 0; }
            // Reborn: general checked AudioEvent admission optionally exercises actual external AudioFile metadata.
            if (args.FirstOrDefault() == "diagnostic-audioevent-build-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider(); DiagnosticAudioEventBuildSmokeTest.Run(args.Skip(1).ToArray()); return 0;
            }
            // Reborn: fixed local event/sound/FX proof optionally resolves real AudioFile metadata without public root admission.
            if (args.FirstOrDefault() == "audioevent-fx-stream-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider(); AudioEventFXStreamSmokeTest.Run(args.Skip(1).ToArray()); return 0;
            }
            // Reborn: checked isolated AudioEvent entries optionally resolve real AudioFile metadata and compare stock slices.
            if (args.FirstOrDefault() == "ep1-audioevent-profile-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider(); Ep1AudioEventProfileSmokeTest.Run(args.Skip(1).ToArray()); return 0;
            }
            // Reborn: isolated native AudioEvent evidence optionally compares bounded stock slices.
            if (args.FirstOrDefault() == "audioevent-native-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider(); AudioEventNativeSmokeTest.Run(args.Skip(1).ToArray()); return 0;
            }
            // Reborn: exercise public sound admission with optional real stock mappings.
            if (args.FirstOrDefault() == "diagnostic-multisound-build-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider(); DiagnosticMultisoundBuildSmokeTest.Run(args.Skip(1).ToArray()); return 0;
            }
            // Reborn: fixed local sound chain proof stays separate from public command admission and game packaging.
            if (args.FirstOrDefault() == "multisound-fx-stream-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                MultisoundFXStreamSmokeTest.Run(args.Skip(1).ToArray());
                return 0;
            }
            // Reborn: exercise checked sound profile entries without admitting production audio output.
            if (args.FirstOrDefault() == "ep1-multisound-profile-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                Ep1MultisoundProfileSmokeTest.Run(args.Skip(1).ToArray());
                return 0;
            }
            // Reborn: isolated EP1 native sound evidence never enables audio production or diagnostic root admission.
            if (args.FirstOrDefault() == "multisound-native-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                MultisoundNativeSmokeTest.Run(args.Skip(1).ToArray());
                return 0;
            }
            // Reborn: exercise narrow FX command admission and optional real-stock comparisons without production output.
            if (args.FirstOrDefault() == "diagnostic-fx-build-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                DiagnosticFXBuildSmokeTest.Run(args.Skip(1).ToArray());
                return 0;
            }
            // Reborn: fixed owned modifier/FX proof remains separate from general command admission tests.
            if (args.Length == 1 && args[0] == "modifier-fx-stream-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                ModifierFXStreamSmokeTest.Run();
                return 0;
            }
            // Reborn: exercise the isolated FX compiler without production stream publication.
            if (args.FirstOrDefault() == "ep1-fx-profile-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                Ep1FXListProfileSmokeTest.Run(args.Skip(1).ToArray());
                return 0;
            }
            // Reborn: concrete external audio proof never enables FX/audio processors or production output.
            if (args.FirstOrDefault() == "fx-audio-resolution-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                FXAudioResolutionSmokeTest.Run(args.Skip(1).ToArray());
                return 0;
            }
            // Reborn: native FX proof reads selected stock slices and never enables production processors.
            if (args.FirstOrDefault() == "fx-native-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                FXListNativeSmokeTest.Run(args.Skip(1).ToArray());
                return 0;
            }
            // Reborn: exercise bounded input/publication and Include guards without accepting production SDK builds.
            if (args.Length == 1 && args[0] == "diagnostic-build-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                BoundedDiagnosticBuildSmokeTest.Run();
                DiagnosticIncludeBuildSmokeTest.Run();
                DiagnosticFilterBuildSmokeTest.Run();
                DiagnosticFXBuildSmokeTest.Run();
                // Reborn: aggregate command proof now includes narrow authored/local Multisound admission.
                DiagnosticMultisoundBuildSmokeTest.Run();
                // Reborn: all generic command families must include checked AudioEvent snapshot/publication tests.
                DiagnosticAudioEventBuildSmokeTest.Run();
                return 0;
            }
            // Reborn: bounded diagnostic Include build publishes only a new verified directory and never enables production/cache policies.
            // Reborn: expose staged file-field declaration evidence separately from source-path completeness.
            // Reborn: strict effective schema evidence stays separate from production compilation and source readiness.
            if (args.FirstOrDefault() is "sdk-effective-schema" or "sdk-shield-schema-candidate" or "sdk-reviewed-schema-candidate")
            {
                if (args.Length is < 1 or > 2) throw new ArgumentException("sdk-effective-schema / sdk-shield-schema-candidate / sdk-reviewed-schema-candidate [absolute-source.xml]");
                // Reborn: normalization is opt-in through a separate named diagnostic command, never a silent resolver fallback.
                var effective = SdkEffectiveSchema.Inspect(args.Length == 2 ? args[1] : null,args[0] != "sdk-effective-schema",args[0] == "sdk-reviewed-schema-candidate"); Console.WriteLine(JsonSerializer.Serialize(effective,JsonOptions)); return effective.SchemaAdmitted && effective.SourceBinding?.XmlValidated != false ? 0 : 2;
            }
            // Reborn: keep effective-schema positive fixtures and real duplicate rejection available without source compilation.
            if (args.FirstOrDefault() == "sdk-effective-schema-self-test") { SdkEffectiveSchemaSmokeTest.Run(); return 0; }
            // Reborn: prove pinned normalization independently of default strict schema compilation.
            if (args.FirstOrDefault() == "sdk-shield-schema-candidate-self-test") { SdkShieldSchemaCandidateSmokeTest.Run(); return 0; }
            // Reborn: test exact warning admission with actual compiled candidate source probes, never codecs/processors.
            if (args.FirstOrDefault() == "sdk-reviewed-schema-candidate-self-test") { SdkSchemaHookReviewSmokeTest.Run(); return 0; }
            if (args.FirstOrDefault() is "sdk-file-reference-catalog" or "sdk-file-reference-catalog-self-test")
            {
                if (args.Length != 1) throw new ArgumentException("File-reference catalog commands take no arguments; the staged schema root is explicit in the report.");
                if (args[0] == "sdk-file-reference-catalog-self-test") SdkFileReferenceCatalogSmokeTest.Run();
                else Console.WriteLine(JsonSerializer.Serialize(SdkFileReferenceCatalog.Inspect(),JsonOptions));
                return 0;
            }
            // Reborn: add explicit bounded source-path planning without changing the original environment-only command.
            // Reborn: expose successful sound expression preparation separately from repeated-singleton owner admission.
            if (args.FirstOrDefault() == "sdk-sound-expression-review")
            {
                if (args.Length != 6 || args[1] != "ra3ep1") throw new ArgumentException("sdk-sound-expression-review ra3ep1 <schema-root> <source-root> <source-entry.xml> <new-output-directory>");
                var environment = SdkEnvironmentPreflight.Inspect(args[1],args[2],args[3],args[4],args[5],Array.Empty<string>());
                var paths = SdkSourcePathAudit.Inspect(environment);
                System.Xml.Schema.XmlSchemaSet? schemas = null;
                var schema = SdkEffectiveSchema.Inspect(shieldCandidate:true,reviewHooks:true,onAdmitted:set => schemas = set);
                if (!schema.SchemaAdmitted || schemas == null) throw new InvalidDataException("Reviewed diagnostic schema required.");
                Console.WriteLine(JsonSerializer.Serialize(SdkSoundExpressionReview.Inspect(paths,schemas,environment.SourceEntry),JsonOptions));
                return 2;
            }
            // Reborn: summarize remaining failures after the admitted XML profile without changing roots or Include resolution.
            if (args.FirstOrDefault() == "sdk-dependency-review")
            {
                if (args.Length != 6 || args[1] != "ra3ep1") throw new ArgumentException("sdk-dependency-review ra3ep1 <schema-root> <source-root> <source-entry.xml> <new-output-directory>");
                var environment = SdkEnvironmentPreflight.Inspect(args[1],args[2],args[3],args[4],args[5],Array.Empty<string>());
                var paths = SdkSourcePathAudit.Inspect(environment);
                var typed = SdkTypedSourceGraph.Inspect(paths,instanceSoundSingletons:true);
                var review = SdkDependencyReview.Inspect(paths,typed.Graph,observeAliases:true);
                foreach (var source in paths.Sources)
                    if (Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(SdkEnvironmentPreflight.Read(source.PhysicalPath,4*1048576))) != source.Sha256) throw new InvalidDataException("Source changed during dependency review.");
                Console.WriteLine(JsonSerializer.Serialize(review,JsonOptions)); return 2;
            }
            // Reborn: classifier fixtures require no external sources or native path/codec execution.
            if (args.FirstOrDefault() == "sdk-dependency-review-self-test") { SdkDependencyReviewSmokeTest.Run(); return 0; }
            // Reborn: observe exact stock event identities/words without replacing missing authored headers or registering a processor.
            if (args.FirstOrDefault() == "pathmusic-stock-review")
            {
                if (args.Length != 3) throw new ArgumentException("pathmusic-stock-review <PathMusicEvents.xml> <global.manifest>");
                CompilerSmokeTest.InitializeHashProvider(); Console.WriteLine(JsonSerializer.Serialize(PathMusicStockReview.Inspect(args[1],args[2]),JsonOptions)); return 0;
            }
            // Reborn: synthetic music evidence tests require neither external streams nor codecs.
            if (args.FirstOrDefault() == "pathmusic-stock-review-self-test") { CompilerSmokeTest.InitializeHashProvider(); PathMusicStockReviewSmokeTest.Run(); return 0; }
            // Reborn: pin static reference IL metadata without executing the mixed-mode audio compiler.
            if (args.FirstOrDefault() == "pathmusic-reference-review")
            {
                if (args.Length != 2) throw new ArgumentException("pathmusic-reference-review <reference-audio.dll>");
                Console.WriteLine(JsonSerializer.Serialize(PathMusicHeaderSemantics.InspectReference(args[1]),JsonOptions)); return 0;
            }
            // Reborn: caller-supplied headers are diagnostic snapshots only; first-match/zero/unsupported distinctions never enable production music.
            if (args.FirstOrDefault() == "pathmusic-header-review")
            {
                if (args.Length != 4) throw new ArgumentException("pathmusic-header-review <reference-audio.dll> <header.h> <event-id>");
                Console.WriteLine(JsonSerializer.Serialize(PathMusicHeaderSemantics.InspectHeader(args[1],args[2],args[3]),JsonOptions)); return 0;
            }
            // Reborn: header semantics fixtures remain entirely managed and independent of authentic headers/native code.
            if (args.FirstOrDefault() == "pathmusic-header-semantics-self-test") { PathMusicHeaderSemanticsSmokeTest.Run(); return 0; }
            // Reborn: isolated music layout proof replays stock words, not recovered header inputs or production processor output.
            if (args.FirstOrDefault() == "pathmusic-runtime-layout-proof")
            {
                if (args.Length != 3) throw new ArgumentException("pathmusic-runtime-layout-proof <PathMusicEvents.xml> <global.manifest>");
                CompilerSmokeTest.InitializeHashProvider(); Console.WriteLine(JsonSerializer.Serialize(PathMusicRuntimeProbe.CompareStock(args[1],args[2]),JsonOptions)); return 0;
            }
            // Reborn: native ABI fixture checks use the existing tracker only, without reference compiler/codec execution.
            if (args.FirstOrDefault() == "pathmusic-runtime-self-test") { CompilerSmokeTest.InitializeHashProvider(); PathMusicRuntimeProbeSmokeTest.Run(); return 0; }
            // Reborn: local authored music snapshots never resolve official AUDIO dependencies or emit a production package.
            if (args.FirstOrDefault() == "pathmusic-authored-preflight")
            {
                if (args.Length != 2) throw new ArgumentException("pathmusic-authored-preflight <events.xml/events.h-directory>");
                CompilerSmokeTest.InitializeHashProvider(); var snapshot = PathMusicAuthoredSnapshot.Read(args[1]); snapshot.VerifyCurrent();
                Console.WriteLine(JsonSerializer.Serialize(snapshot.Preflight(),JsonOptions)); return 0;
            }
            // Reborn: authored music fixtures own only temporary source/header files and detached native chunks.
            if (args.FirstOrDefault() == "pathmusic-authored-self-test") { CompilerSmokeTest.InitializeHashProvider(); PathMusicAuthoredSnapshotSmokeTest.Run(); return 0; }
            // Reborn: explicit diagnostic music publication cannot be mistaken for the production SDK build command.
            if (args.FirstOrDefault() is "pathmusic-diagnostic-package" or "pathmusic-diagnostic-verify")
            {
                if (args.Length != 3) throw new ArgumentException("pathmusic-diagnostic-package/verify <events.xml/events.h-directory> <package-directory>");
                CompilerSmokeTest.InitializeHashProvider(); var snapshot = PathMusicAuthoredSnapshot.Read(args[1]);
                if (args[0] == "pathmusic-diagnostic-package") PathMusicPackageProbe.Publish(args[2],snapshot);
                PathMusicPackageProbe.Verify(args[2],snapshot);
                Console.WriteLine("Local music diagnostic package verified; TypeHash/AllTypesHash=0; production/game readiness=false."); return 0;
            }
            // Reborn: synthetic package tests never need official AUDIO inputs or native codecs.
            if (args.FirstOrDefault() == "pathmusic-package-self-test") { CompilerSmokeTest.InitializeHashProvider(); PathMusicPackageSmokeTest.Run(); return 0; }
            // Reborn: expose actual Core identity evidence only under the explicit synthetic processing domain, never as a package-build switch.
            if (args.FirstOrDefault() == "pathmusic-core-identity")
            {
                if (args.Length != 2) throw new ArgumentException("pathmusic-core-identity <events.xml/events.h-directory>");
                CompilerSmokeTest.InitializeHashProvider(); Console.WriteLine(JsonSerializer.Serialize(PathMusicCoreIdentity.Inspect(args[1]),JsonOptions)); return 0;
            }
            // Reborn: Core identity regressions use owned temporary music fixtures and metadata-only registration.
            if (args.FirstOrDefault() == "pathmusic-core-identity-self-test") { CompilerSmokeTest.InitializeHashProvider(); PathMusicCoreIdentitySmokeTest.Run(); return 0; }
            // Reborn: pinned RA3 processing metadata is evidence only; it cannot authorize EP1 package identities.
            if (args.FirstOrDefault() == "pathmusic-reference-identity")
            {
                if (args.Length != 2) throw new ArgumentException("pathmusic-reference-identity <reference-audio-compiler.dll>");
                Console.WriteLine(JsonSerializer.Serialize(PathMusicReferenceIdentity.Inspect(args[1]),JsonOptions)); return 0;
            }
            // Reborn: review static reference bytes only, never execute the mixed-mode compiler.
            if (args.FirstOrDefault() == "pathmusic-reference-identity-self-test") { PathMusicReferenceIdentitySmokeTest.Run(); return 0; }
            // Reborn: Core-bound local music preflight proves fresh identity/native pairing, never production/package authorization.
            if (args.FirstOrDefault() == "pathmusic-core-preflight")
            {
                if (args.Length != 2) throw new ArgumentException("pathmusic-core-preflight <events.xml/events.h-directory>");
                CompilerSmokeTest.InitializeHashProvider(); var prepared = PathMusicCorePreparation.Read(args[1]); prepared.Compile();
                Console.WriteLine(JsonSerializer.Serialize(prepared.Preflight(),JsonOptions)); return 0;
            }
            // Reborn: Core-bound music fixtures own temporary source/header files only.
            if (args.FirstOrDefault() == "pathmusic-core-preparation-self-test") { CompilerSmokeTest.InitializeHashProvider(); PathMusicCorePreparationSmokeTest.Run(); return 0; }
            // Reborn: distinct Core-gated package commands retain diagnostic SHA identities and zero type/catalog hashes.
            if (args.FirstOrDefault() is "pathmusic-core-diagnostic-package" or "pathmusic-core-diagnostic-verify")
            {
                if (args.Length != 3) throw new ArgumentException("pathmusic-core-diagnostic-package/verify <events.xml/events.h-directory> <package-directory>");
                CompilerSmokeTest.InitializeHashProvider(); var prepared = PathMusicCorePreparation.Read(args[1]);
                if (args[0] == "pathmusic-core-diagnostic-package") prepared.PublishDiagnosticPackage(args[2]);
                prepared.VerifyDiagnosticPackage(args[2]);
                Console.WriteLine("Core-bound music diagnostic package verified; manifest hash policy unchanged; production/game readiness=false."); return 0;
            }
            // Reborn: Core-gated package fixtures use owned temporary files and do not execute codecs.
            if (args.FirstOrDefault() == "pathmusic-core-package-self-test") { CompilerSmokeTest.InitializeHashProvider(); PathMusicCorePackageSmokeTest.Run(); return 0; }
            // Reborn: checksum audit reports current synthetic Core identities only and never publishes or relabels a package.
            if (args.FirstOrDefault() == "pathmusic-core-checksum")
            {
                if (args.Length != 2) throw new ArgumentException("pathmusic-core-checksum <events.xml/events.h-directory>");
                CompilerSmokeTest.InitializeHashProvider();
                Console.WriteLine(JsonSerializer.Serialize(PathMusicCoreChecksum.Inspect(PathMusicCorePreparation.Read(args[1])),JsonOptions)); return 0;
            }
            // Reborn: managed checksum fixtures do not run codecs or mutate reference sources.
            if (args.FirstOrDefault() == "pathmusic-core-checksum-self-test") { CompilerSmokeTest.InitializeHashProvider(); PathMusicCoreChecksumSmokeTest.Run(); return 0; }
            // Reborn: explicit versioned experimental publication never relabels old diagnostic or production commands.
            if (args.FirstOrDefault() is "pathmusic-experimental-core-v1-package" or "pathmusic-experimental-core-v1-verify")
            {
                if (args.Length != 3) throw new ArgumentException("pathmusic-experimental-core-v1-package/verify <events.xml/events.h-directory> <package-directory>");
                CompilerSmokeTest.InitializeHashProvider(); var prepared = PathMusicCorePreparation.Read(args[1]);
                if (args[0] == "pathmusic-experimental-core-v1-package") prepared.PublishExperimentalPackage(args[2]);
                prepared.VerifyExperimentalPackage(args[2]);
                Console.WriteLine("Experimental Core music profile v1 verified; synthetic processing domain, zero type/catalog hashes, production/game readiness=false."); return 0;
            }
            // Reborn: experimental profile regressions use only owned temporary files and managed Core identities.
            if (args.FirstOrDefault() == "pathmusic-experimental-core-v1-self-test") { CompilerSmokeTest.InitializeHashProvider(); PathMusicExperimentalCoreSmokeTest.Run(); return 0; }
            // Reborn: controlled registered music dispatch is memory-only, never production output or implicit package admission.
            if (args.FirstOrDefault() == "pathmusic-controlled-compile")
            {
                if (args.Length != 2) throw new ArgumentException("pathmusic-controlled-compile <events.xml/events.h-directory>");
                CompilerSmokeTest.InitializeHashProvider(); Console.WriteLine(JsonSerializer.Serialize(PathMusicControlledCompiler.Compile(args[1]),JsonOptions)); return 0;
            }
            // Reborn: managed owned-input fixtures prove containment without native codec execution.
            if (args.FirstOrDefault() == "pathmusic-controlled-compiler-self-test") { CompilerSmokeTest.InitializeHashProvider(); PathMusicControlledCompilerSmokeTest.Run(); return 0; }
            // Reborn: local v2 type metadata is an explicit synthetic domain, not recovered stock EP1 processing or production output admission.
            if (args.FirstOrDefault() == "pathmusic-selected-compile-v2")
            {
                if (args.Length != 2) throw new ArgumentException("pathmusic-selected-compile-v2 <events.xml/events.h-directory>");
                CompilerSmokeTest.InitializeHashProvider(); Console.WriteLine(JsonSerializer.Serialize(PathMusicControlledCompiler.CompileSelected(args[1]),JsonOptions)); return 0;
            }
            // Reborn: test original nonzero local metadata and unchanged Core selection with owned temporary fixtures only.
            if (args.FirstOrDefault() == "pathmusic-selected-compiler-v2-self-test") { CompilerSmokeTest.InitializeHashProvider(); PathMusicSelectedCompilerSmokeTest.Run(); return 0; }
            // Reborn: selected-owner package v2 is an explicit local experimental profile, never an implicit upgrade of older diagnostic formats.
            if (args.FirstOrDefault() is "pathmusic-experimental-core-v2-package" or "pathmusic-experimental-core-v2-verify")
            {
                if (args.Length != 3) throw new ArgumentException("pathmusic-experimental-core-v2-package/verify <events.xml/events.h-directory> <package-directory>");
                CompilerSmokeTest.InitializeHashProvider(); var prepared = PathMusicCorePreparation.Read(args[1]);
                if (args[0] == "pathmusic-experimental-core-v2-package") prepared.PublishSelectedPackage(args[2]);
                prepared.VerifySelectedPackage(args[2]);
                Console.WriteLine("Selected Core music package v2 verified; local type/synthetic processing domain, actual selected plugin payloads, zero catalog hash, production/game readiness=false."); return 0;
            }
            // Reborn: owned temporary package fixtures never run codecs or publish production SDK output.
            if (args.FirstOrDefault() == "pathmusic-selected-package-v2-self-test") { CompilerSmokeTest.InitializeHashProvider(); PathMusicSelectedPackageSmokeTest.Run(); return 0; }
            // Reborn: exact alias fixtures are independent of general source-path and dependency classification tests.
            if (args.FirstOrDefault() == "sdk-known-map-aliases-self-test") { SdkKnownMapAliasesSmokeTest.Run(); return 0; }
            if (args.FirstOrDefault() is "sdk-source-preflight" or "sdk-typed-source-graph")
            {
                if (args.Length < 6) throw new ArgumentException("sdk-source-preflight ra3ep1 <schema-root> <source-root> <source-entry.xml> <new-output-directory> [--art-root absolute-directory] [--audio-root absolute-directory] [absolute.manifest=runtime.manifest ...]");
                string? art = null,audio = null; List<string> mappings = new();
                // Reborn: two known map aliases require an independent path option and the fully proved XML preparation profile.
                bool knownMapAliases = false;
                // Reborn: diagnostic local literal expressions are never implicitly enabled for the path-only/default graph commands.
                // Reborn: complex leaf copying is a separate diagnostic profile, not an implicit widening of older flags.
                // Reborn: matching empty children remains a distinct opt-in, separate from tree copying and imported base visibility.
                // Reborn: recursive preparation remains separately explicit from direct-only visibility and local child matching.
                bool localDefines = false,includeDefines = false,definitionExpressions = false,selfAttributeInheritance = false,selfChildCopy = false,selfComplexChildCopy = false,selfTreeCopy = false,instanceInheritance = false,instanceRootFiles = false,selfChildMerge = false,instanceChains = false,instanceRemovals = false,instanceChoices = false,instanceMarkers = false,instanceBitflags = false,instanceFilters = false,instanceUpgrades = false,instanceMetadata = false,instanceExpressions = false,instanceIdenticalStates = false,instanceStateReadds = false,instanceCrossStateRemovals = false,instanceMusicOffsets = false,instanceAudioTrees = false,instanceSoundOffsets = false,instanceSoundSingletons = false;
                for (int index = 6; index < args.Length; index++)
                {
                    string option = args[index];
                    if (option is "--local-defines" or "--include-defines" or "--definition-expressions" or "--self-attribute-inheritance" or "--self-child-copy" or "--self-complex-child-copy" or "--self-tree-copy" or "--instance-inheritance" or "--instance-root-files" or "--self-child-merge" or "--instance-chains" or "--instance-removals" or "--instance-choices" or "--instance-markers" or "--instance-bitflags" or "--instance-filters" or "--instance-upgrades" or "--instance-metadata" or "--instance-expressions" or "--instance-identical-states" or "--instance-state-readds" or "--instance-cross-state-removals" or "--instance-music-offsets" or "--instance-audio-trees" or "--instance-sound-offsets" or "--instance-sound-singletons")
                    {
                        if (args[0] != "sdk-typed-source-graph" || localDefines || includeDefines || definitionExpressions || selfAttributeInheritance || selfChildCopy || selfComplexChildCopy || selfTreeCopy || instanceInheritance || instanceRootFiles || selfChildMerge || instanceChains || instanceRemovals || instanceChoices || instanceMarkers || instanceBitflags || instanceFilters || instanceUpgrades || instanceMetadata || instanceExpressions || instanceIdenticalStates || instanceStateReadds || instanceCrossStateRemovals || instanceMusicOffsets || instanceAudioTrees || instanceSoundOffsets || instanceSoundSingletons) throw new ArgumentException("Choose one preprocessing profile on the typed graph command only.");
                        localDefines = option == "--local-defines"; includeDefines = option == "--include-defines";
                        // Reborn: the three-form definition subset must be requested separately from either literal profile.
                        definitionExpressions = option == "--definition-expressions";
                        // Reborn: local leaf overlays are separately explicit and preserve the subset on non-inherited documents only.
                        selfAttributeInheritance = option == "--self-attribute-inheritance";
                        // Reborn: flat one-sided child copying is a distinct admission rule, never enabled by the original leaf flag.
                        selfChildCopy = option == "--self-child-copy";
                        // Reborn: select complex leaf copying only from its own explicit command-line option.
                        selfComplexChildCopy = option == "--self-complex-child-copy";
                        // Reborn: recursive sequence-tree copying is selected only by its distinct opt-in flag.
                        selfTreeCopy = option == "--self-tree-copy";
                        // Reborn: source-backed direct-instance visibility is independently explicit and remains copy-only.
                        instanceInheritance = option == "--instance-inheritance";
                        // Reborn: admit inherited alias-root file fields only with their own explicit profile.
                        instanceRootFiles = option == "--instance-root-files";
                        // Reborn: match only schema-empty complex children under the new independent local profile.
                        selfChildMerge = option == "--self-child-merge";
                        // Reborn: recursively prepare child documents without exporting transitive handles as direct bases.
                        instanceChains = option == "--instance-chains";
                        // Reborn: admit keyed empty-child Remove commands only under their independent profile.
                        instanceRemovals = option == "--instance-removals";
                        // Reborn: enable repeated-choice copying only through its independently requested profile.
                        instanceChoices = option == "--instance-choices";
                        // Reborn: consume pipeline inheritance markers only under the independently requested diagnostic profile.
                        instanceMarkers = option == "--instance-markers";
                        // Reborn: enable whole-token-proven enum-list modifications only through their independent profile.
                        instanceBitflags = option == "--instance-bitflags";
                        // Reborn: explicitly select one-sided matched ObjectFilter payload copying, never general branch merging.
                        instanceFilters = option == "--instance-filters";
                        // Reborn: select separately proved complementary UpgradeTemplate singleton normalization.
                        instanceUpgrades = option == "--instance-upgrades";
                        // Reborn: enable only separately proved definition-only leaf all Includes, without expression-before-inheritance admission.
                        instanceMetadata = option == "--instance-metadata";
                        // Reborn: explicitly select expression substitution before guarded owner inheritance.
                        instanceExpressions = option == "--instance-expressions";
                        // Reborn: identical-state folding is separately requested and cannot silently widen expression-only preparation.
                        instanceIdenticalStates = option == "--instance-identical-states";
                        // Reborn: explicitly select ordered literal state Remove/re-add rather than changing duplicate coalescing.
                        instanceStateReadds = option == "--instance-state-readds";
                        // Reborn: explicitly select removal-only cross-QName state commands, never generic replacement.
                        instanceCrossStateRemovals = option == "--instance-cross-state-removals";
                        // Reborn: request direct MusicTrack.Volume integer offsets without opening other audio arithmetic.
                        instanceMusicOffsets = option == "--instance-music-offsets";
                        // Reborn: admit only separately proved shallow broad-audio budgets, retaining old tree limits elsewhere.
                        instanceAudioTrees = option == "--instance-audio-trees";
                        // Reborn: select schema-typed sound integer offsets, never a generic evaluator.
                        instanceSoundOffsets = option == "--instance-sound-offsets";
                        // Reborn: choose only the known full-owner-proved sound singleton scope.
                        instanceSoundSingletons = option == "--instance-sound-singletons";
                    }
                    else if (option == "--known-map-aliases")
                    {
                        if (args[0] != "sdk-typed-source-graph" || knownMapAliases) throw new ArgumentException("Known map aliases require typed graph command and one explicit option.");
                        knownMapAliases = true;
                    }
                    else if (option is "--art-root" or "--audio-root")
                    {
                        if (++index >= args.Length || args[index].StartsWith("--",StringComparison.Ordinal)) throw new ArgumentException("Explicit root option requires a value.");
                        if (option == "--art-root") { if (art != null) throw new ArgumentException("Duplicate ART root."); art = args[index]; }
                        else { if (audio != null) throw new ArgumentException("Duplicate AUDIO root."); audio = args[index]; }
                    }
                    else if (option.StartsWith("--",StringComparison.Ordinal)) throw new ArgumentException("Unknown source preflight option.");
                    else mappings.Add(option);
                }
                var environment = SdkEnvironmentPreflight.Inspect(args[1],args[2],args[3],args[4],args[5],mappings.ToArray());
                // Reborn: earlier preparation profiles cannot gain map alias authority through this new option.
                if (knownMapAliases && !instanceSoundSingletons) throw new ArgumentException("Known map aliases require --instance-sound-singletons.");
                var paths = SdkSourcePathAudit.Inspect(environment,art,audio,knownMapAliases);
                // Reborn: typed graph admission is explicit and preserves the original path-only command/report contract.
                if (args[0] == "sdk-typed-source-graph")
                {
                    var typed = SdkTypedSourceGraph.Inspect(paths,localDefines,includeDefines,definitionExpressions,selfAttributeInheritance,selfChildCopy,selfComplexChildCopy,selfTreeCopy,instanceInheritance,instanceRootFiles,selfChildMerge,instanceChains,instanceRemovals,instanceChoices,instanceMarkers,instanceBitflags,instanceFilters,instanceUpgrades,instanceMetadata,instanceExpressions,instanceIdenticalStates,instanceStateReadds,instanceCrossStateRemovals,instanceMusicOffsets,instanceAudioTrees,instanceSoundOffsets,instanceSoundSingletons);
                    Console.WriteLine(JsonSerializer.Serialize(new { environment.Target,ReadOnly = true,SnapshotOnly = true,ProductionBuildReady = false,Environment = environment,SourcePaths = paths,TypedSources = typed },JsonOptions));
                    return typed.Graph.ScopedGraphComplete ? 0 : 2;
                }
                Console.WriteLine(JsonSerializer.Serialize(new { environment.Target,ReadOnly = true,SnapshotOnly = true,ProductionBuildReady = false,Environment = environment,SourcePaths = paths },JsonOptions));
                return paths.ScopedPathAuditComplete ? 0 : 2;
            }
            // Reborn: run path-only fixtures without invoking codecs, builders or registry discovery.
            if (args.FirstOrDefault() == "sdk-source-preflight-self-test") { SdkSourcePathAuditSmokeTest.Run(); return 0; }
            // Reborn: expose managed graph snapshot/type/resource regressions separately from production SDK builds.
            if (args.FirstOrDefault() == "sdk-typed-source-graph-self-test") { SdkTypedSourceGraphSmokeTest.Run(); return 0; }
            // Reborn: independently exercise bounded literal expression diagnostics without native asset compilation.
            if (args.FirstOrDefault() == "sdk-local-defines-self-test") { SdkLocalDefineProfileSmokeTest.Run(); return 0; }
            // Reborn: test imported literal origin/snapshot rules separately from EA expression evaluation and production builds.
            if (args.FirstOrDefault() == "sdk-include-defines-self-test") { SdkIncludeDefineProfileSmokeTest.Run(); return 0; }
            // Reborn: independently test bounded definition syntax without loading/executing the reference evaluator DLL.
            if (args.FirstOrDefault() == "sdk-definition-subset-self-test") { SdkDefinitionSubsetSmokeTest.Run(); return 0; }
            // Reborn: test local leaf overlays through the existing core joiner without admitting imported or complex inheritance.
            if (args.FirstOrDefault() == "sdk-self-attribute-inheritance-self-test") { SdkSelfAttributeInheritanceSmokeTest.Run(); return 0; }
            // Reborn: exercise flat child copying independently of complex merge/instance-source semantics.
            if (args.FirstOrDefault() == "sdk-self-child-copy-self-test") { SdkSelfChildCopySmokeTest.Run(); return 0; }
            // Reborn: expose complex leaf fixtures independently from the default compiler suite.
            if (args.FirstOrDefault() == "sdk-self-complex-child-copy-self-test") { SdkSelfComplexChildCopySmokeTest.Run(); return 0; }
            // Reborn: expose recursive sequence-tree copying fixtures separately from the default compiler suite.
            if (args.FirstOrDefault() == "sdk-self-tree-copy-self-test") { SdkSelfTreeCopySmokeTest.Run(); return 0; }
            // Reborn: independently exercise two-sided empty-child matching without admitting text/branch/imported merging.
            if (args.FirstOrDefault() == "sdk-self-child-merge-self-test") { SdkSelfChildMergeSmokeTest.Run(); return 0; }
            // Reborn: expose direct-instance eligibility/source/provenance regression fixtures independently.
            if (args.FirstOrDefault() == "sdk-instance-inheritance-self-test") { SdkInstanceInheritanceSmokeTest.Run(); return 0; }
            // Reborn: expose alias-root versus consumer-relative field handling tests independently.
            if (args.FirstOrDefault() == "sdk-instance-root-files-self-test") { SdkInstanceRootFilesSmokeTest.Run(); return 0; }
            // Reborn: test recursive preparation, closure identity and direct-definition eligibility independently.
            if (args.FirstOrDefault() == "sdk-instance-chains-self-test") { SdkInstanceChainsSmokeTest.Run(); return 0; }
            // Reborn: expose managed removal identity/cardinality/source-closure tests independently.
            if (args.FirstOrDefault() == "sdk-instance-removals-self-test") { SdkInstanceRemovalsSmokeTest.Run(); return 0; }
            // Reborn: run bounded repeated-choice admission fixtures without production compiler or output activation.
            if (args.FirstOrDefault() == "sdk-instance-choices-self-test") { SdkInstanceChoicesSmokeTest.Run(); return 0; }
            // Reborn: test declaration-time marker consumption without widening production compiler admission.
            if (args.FirstOrDefault() == "sdk-instance-markers-self-test") { SdkInstanceMarkersSmokeTest.Run(); return 0; }
            // Reborn: independently prove bounded KindOf modifiers without invoking production compilation.
            if (args.FirstOrDefault() == "sdk-instance-bitflags-self-test") { SdkInstanceBitflagsSmokeTest.Run(); return 0; }
            // Reborn: expose the independently scoped matched ObjectFilter regression without running native compilers.
            if (args.FirstOrDefault() == "sdk-instance-filters-self-test") { SdkInstanceFiltersSmokeTest.Run(); return 0; }
            // Reborn: characterize duplicate upgrade singleton semantics without admitting production normalization.
            if (args.FirstOrDefault() == "sdk-upgrade-semantics-self-test") { SdkUpgradeSemanticsSmokeTest.Run(); return 0; }
            // Reborn: independently test complementary upgrade singleton admission without native compilers.
            if (args.FirstOrDefault() == "sdk-instance-upgrades-self-test") { SdkInstanceUpgradesSmokeTest.Run(); return 0; }
            // Reborn: independently test definition-only leaf Include authority without evaluating inherited expressions.
            if (args.FirstOrDefault() == "sdk-instance-metadata-self-test") { SdkInstanceMetadataSmokeTest.Run(); return 0; }
            // Reborn: test separately admitted expression-before-overlay ordering without native compiler execution.
            if (args.FirstOrDefault() == "sdk-instance-expressions-self-test") { SdkInstanceExpressionsSmokeTest.Run(); return 0; }
            // Reborn: expose owned sibling-key characterization without admitting new source normalization.
            if (args.FirstOrDefault() == "sdk-sibling-identity-semantics-self-test") { SdkSiblingIdentitySemanticsSmokeTest.Run(); return 0; }
            // Reborn: test narrow identical-state admission independently of sibling operation characterization.
            if (args.FirstOrDefault() == "sdk-instance-identical-states-self-test") { SdkInstanceIdenticalStatesSmokeTest.Run(); return 0; }
            // Reborn: independently test original ordered state commands without native compiler execution.
            if (args.FirstOrDefault() == "sdk-instance-state-readds-self-test") { SdkInstanceStateReaddsSmokeTest.Run(); return 0; }
            // Reborn: expose read-only pinned CC32 source/core/native-metadata review without changing graph admission.
            if (args.FirstOrDefault() == "sdk-cc32-review")
            {
                if (args.Length != 3) throw new ArgumentException("sdk-cc32-review <absolute-Uprising-source-root> <absolute-EP1-global.manifest>");
                Console.WriteLine(JsonSerializer.Serialize(SdkCc32Review.Review(args[1],args[2]),JsonOptions)); return 0;
            }
            // Reborn: independently test metadata identity boundaries without external native payloads.
            if (args.FirstOrDefault() == "sdk-cc32-review-self-test") { SdkCc32ReviewSmokeTest.Run(); return 0; }
            // Reborn: test independent removal-only cross-QName admission without native emission.
            // Reborn: exercise bounded music arithmetic, definition closure and earlier-profile isolation without native codecs.
            // Reborn: test independent audio breadth/work guards without native codecs or game output.
            // Reborn: test typed sound arithmetic and actual Core field retention independently of earlier scopes.
            if (args.FirstOrDefault() == "sdk-instance-sound-offsets-self-test") { SdkInstanceSoundOffsetsSmokeTest.Run(); return 0; }
            // Reborn: run independently scoped known sound singleton admission fixtures without native codecs.
            if (args.FirstOrDefault() == "sdk-instance-sound-singletons-self-test") { SdkInstanceSoundSingletonsSmokeTest.Run(); return 0; }
            // Reborn: characterize reviewed-schema sound singleton conflicts without native execution or graph admission.
            if (args.FirstOrDefault() == "sdk-sound-singleton-semantics-self-test") { SdkSoundSingletonSemanticsSmokeTest.Run(); return 0; }
            // Reborn: review complete pinned isolated sound owners without admitting the whole source or writing outputs.
            if (args.FirstOrDefault() == "sdk-sound-owner-review")
            {
                if (args.Length != 2) throw new ArgumentException("sdk-sound-owner-review <absolute-Uprising-source-root>");
                Console.WriteLine(JsonSerializer.Serialize(SdkSoundOwnerReview.Review(args[1]),JsonOptions)); return 2;
            }
            // Reborn: run owned projection/tamper fixtures without external source/game dependencies.
            if (args.FirstOrDefault() == "sdk-sound-owner-review-self-test") { SdkSoundOwnerReviewSmokeTest.Run(); return 0; }
            if (args.FirstOrDefault() == "sdk-instance-audio-trees-self-test") { SdkInstanceAudioTreesSmokeTest.Run(); return 0; }
            if (args.FirstOrDefault() == "sdk-instance-music-offsets-self-test") { SdkInstanceMusicOffsetsSmokeTest.Run(); return 0; }
            if (args.FirstOrDefault() == "sdk-instance-cross-state-removals-self-test") { SdkInstanceCrossStateRemovalsSmokeTest.Run(); return 0; }
            // Reborn: review explicit source bytes only for the two known upgrade owners, without graph admission or emitted output.
            if (args.FirstOrDefault() == "sdk-upgrade-semantics-review")
            {
                if (args.Length != 2) throw new ArgumentException("sdk-upgrade-semantics-review <absolute-upgrade.xml>");
                Console.WriteLine(JsonSerializer.Serialize(SdkUpgradeSemanticsSmokeTest.Review(args[1]),JsonOptions)); return 0;
            }
            if (args.FirstOrDefault() == "sdk-preflight")
            {
                // Reborn: inspect explicit roots and target metadata only; never execute the reference SDK batch files or production compiler.
                if (args.Length < 6) throw new ArgumentException("sdk-preflight ra3ep1 <schema-root> <source-root> <source-entry.xml> <new-output-directory> [absolute.manifest=runtime.manifest ...]");
                Console.WriteLine(JsonSerializer.Serialize(SdkEnvironmentPreflight.Inspect(args[1],args[2],args[3],args[4],args[5],args.Skip(6).ToArray()),JsonOptions)); return 0;
            }
            // Reborn: standalone environment tests use owned fixtures and never launch native codecs or the legacy SDK.
            if (args.FirstOrDefault() == "sdk-preflight-self-test") { CompilerSmokeTest.InitializeHashProvider(); SdkEnvironmentPreflightSmokeTest.Run(); return 0; }
            if (args.FirstOrDefault() == "diagnostic-build")
            {
                if (args.Length < 3) throw new ArgumentException("diagnostic-build <source.xml> <new-output-directory> [physical.manifest=runtime.manifest ...]");
                CompilerSmokeTest.InitializeHashProvider();
                Console.WriteLine("Diagnostic build verified (NOT a playable mod): " + BoundedDiagnosticBuild.Build(args[1], args[2], args.Skip(3).ToArray()));
                return 0;
            }
            // Reborn: fixed diagnostic stream proof writes only its own temporary fixtures, never production SDK output.
            if (args.Length == 1 && args[0] == "modifier-shader-stream-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                ModifierShaderStreamSmokeTest.Run();
                return 0;
            }
            // Reborn: run actual include integration with mixed local/external dependency identities.
            if (args.Length == 1 && args[0] == "included-modifier-shader-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                IncludedModifierShaderSmokeTest.Run();
                return 0;
            }
            // Reborn: expose real modifier/shader graph proof without a production output manager.
            if (args.Length == 1 && args[0] == "modifier-shader-graph-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                ModifierShaderGraphSmokeTest.Run();
                return 0;
            }
            // Reborn: validate isolated shader compiler eligibility without activating production output.
            if (args.Length == 1 && args[0] == "ep1-shader-profile-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                Ep1ShaderOverrideProfileSmokeTest.Run();
                return 0;
            }
            // Reborn: expose recovered shader native/document proof and optional bounded stock comparisons.
            if (args.FirstOrDefault() == "shader-override-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                ShaderOverrideNativeSmokeTest.Run(args.Skip(1).ToArray());
                return 0;
            }
            // Reborn: exercise only the isolated filter compiler/document profile, never production output.
            if (args.Length == 1 && args[0] == "ep1-object-filter-profile-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                Ep1ObjectFilterProfileSmokeTest.Run();
                return 0;
            }
            // Reborn: prove native ObjectFilter root output and optional stock slices without enabling production processors.
            if (args.FirstOrDefault() == "object-filter-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                ObjectFilterNativeSmokeTest.Run(args.Skip(1).ToArray());
                return 0;
            }
            // Reborn: run actual dependency preparation retry/mapping checks without authorizing output emission.
            if (args.Length == 1 && args[0] == "dependency-resolution-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                DependencyResolutionSmokeTest.Run();
                return 0;
            }
            // Reborn: verify normalized modifier references against one-biased native imports and optional real EP1 goldens.
            if (args.FirstOrDefault() == "modifier-import-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                AttributeModifierImportSmokeTest.Run(args.Skip(1).ToArray());
                return 0;
            }
            // Reborn: route native EP1 modifiers through the isolated descriptor/registry/document profile.
            if (args.Length == 1 && args[0] == "ep1-modifier-profile-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                Ep1AttributeModifierProfileSmokeTest.Run();
                return 0;
            }
            // Reborn: validate official EP1 modifier ABI and optionally compare named bounded real-game slices.
            if (args.FirstOrDefault() == "attribute-modifier-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                AttributeModifierNativeSmokeTest.Run(args.Skip(1).ToArray());
                return 0;
            }
            // Reborn: test real retained and serialized document reuse without authorizing diagnostic compiler output.
            if (args.Length == 1 && args[0] == "document-reuse-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                DocumentReuseSmokeTest.Run();
                return 0;
            }
            // Reborn: exercise the atomic monitor/cache handoff used by the builder, including initialization failure recovery.
            if (args.Length == 1 && args[0] == "monitor-batch-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                MonitorBatchSmokeTest.Run();
                return 0;
            }
            // Reborn: verify watcher-driven hash invalidation and resident stream hints without native compiler output.
            if (args.Length == 1 && args[0] == "watcher-cache-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                WatcherCacheSmokeTest.Run();
                return 0;
            }
            // Reborn: validate file-signature invalidation and document dependency hashes without production output.
            if (args.Length == 1 && args[0] == "dependency-hash-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                DependencyHashSmokeTest.Run();
                return 0;
            }
            // Reborn: exercise failed-copy preservation and asset/custom-data rollback in isolated synthetic directories.
            if (args.Length == 1 && args[0] == "copy-recovery-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                CopyRecoverySmokeTest.Run();
                return 0;
            }
            // Reborn: audit identity checksum candidates using only valid EP1 manifest metadata.
            if (args.Length >= 2 && args[0] == "checksum-audit")
            {
                ChecksumAudit.Print(args.Skip(1).ToArray());
                return 0;
            }
            // Reborn: lock official checksum padding and patch equivalence without changing compatibility behavior.
            if (args.Length == 1 && args[0] == "checksum-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                ChecksumAudit.Run();
                return 0;
            }
            // Reborn: validate real intermediate commits and coordinated linking with tiny synthetic diagnostic assets.
            if (args.Length == 2 && args[0] == "linked-stream-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                LinkedStreamSmokeTest.Run(args[1]);
                return 0;
            }
            // Reborn: exercise focused full-document stages and experimental cache guards without production output.
            if (args.Length == 4 && args[0] == "armor-pair-authored-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                ArmorPairAuthoredBuild.SelfTest(args[1], args[2], args[3]);
                return 0;
            }
            if (args.Length == 4 && args[0] == "armor-pair-authored-build")
            {
                CompilerSmokeTest.InitializeHashProvider();
                ArmorPairAuthoredBuild.Run(args[1], args[2], args[3]);
                return 0;
            }
            // Reborn: pair preflight creates only a frozen admitted snapshot and two-identity value receipt.
            if (args.Length == 3 && args[0] == "armor-pair-authoring-preflight")
            {
                CompilerSmokeTest.InitializeHashProvider();
                ArmorPairAuthoredBuild.Stage(args[1], args[2]);
                return 0;
            }
            if (args.Length == 3 && args[0] == "armor-pair-document-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                ArmorPairDocumentSmokeTest.Run(args[1], args[2]);
                return 0;
            }
            // Reborn: retain the historical single-document proof separately from pair admission.
            if (args.Length is 2 or 3 && args[0] == "ep1-armor-document-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                Ep1ArmorDocumentSmokeTest.Run(args[1], args.Length == 3 ? args[2] : null);
                return 0;
            }
            // Reborn: exercise the opt-in EP1 profile through the actual descriptor and compiler entry point.
            if (args.Length == 1 && args[0] == "ep1-armor-profile-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                Ep1ArmorProfileSmokeTest.Run();
                return 0;
            }
            // Reborn: isolate experimental armor token/writer validation from production registry activation.
            if (args.FirstOrDefault() == "armor-token-self-test" && args.Length is 2 or 3)
            {
                ArmorTokenSmokeTest.Run(args[1], args.Length == 3 ? args[2] : null);
                return 0;
            }
            // Reborn: handle the metadata-only type audit independently of the older command whitelist.
            if (args.FirstOrDefault() == "type-audit" && args.Length >= 2)
            {
                TypeRegistryAudit.Print(args.Skip(1).Where(value => value != "--json").ToArray(), args.Contains("--json"));
                return 0;
            }
            // Reborn: expose focused schema-to-import validation with optional real EP1 manifests.
            if ((args.Length < 2 && args.FirstOrDefault() is not ("layout-self-test" or "compiler-self-test")) || args.FirstOrDefault() is not ("inspect" or "verify" or "compare" or "schema-diff" or "writer-self-test" or "utility-verify" or "assembly-fields" or "assembly-methods" or "assembly-il" or "assembly-size-diff" or "current-layout" or "current-layout-index" or "layout-self-test" or "compiler-self-test" or "reference-self-test" or "external-link-self-test" or "asset-bytes" or "hash" or "find-assets"))
            {
                PrintUsage();
                return 2;
            }

            var command = args[0];
            // Reborn: generate small link metadata fixtures and optionally validate the actual external EP1 lookup.
            if (command == "external-link-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                ExternalLinkSmokeTest.Run(args[1], args.Skip(2).ToArray());
                return 0;
            }
            // Reborn: reuse the production schema reference stage and optionally check its targets in game manifests.
            if (command == "reference-self-test")
            {
                CompilerSmokeTest.InitializeHashProvider();
                ReferencePipelineSmokeTest.Run(args[1], args.Skip(2).ToArray());
                return 0;
            }
            if (command == "hash")
            {
                foreach (string value in args.Skip(1))
                {
                    Console.WriteLine($"0x{BinaryAssetBuilder.Core.Hashing.FastHash.GetHashCode(value):X8} {value}");
                }
                return 0;
            }
            if (command == "compiler-self-test")
            {
                CompilerSmokeTest.Run();
                return 0;
            }

            if (command == "asset-bytes")
            {
                if (args.Length < 4)
                {
                    PrintUsage();
                    return 2;
                }
                AssetStreamProbe.Print(
                    args[1], args[2], args[3], GetOption(args, "--entry"),
                    GetOption(args, "--bin-entry"), GetOption(args, "--asset"),
                    ParseUInt32Option(args, "--find-u32"),
                    ParseInt32Option(args, "--offset"), ParseInt32Option(args, "--count"),
                    GetOption(args, "--relo"), GetOption(args, "--relo-entry"),
                    GetOption(args, "--imp"), GetOption(args, "--imp-entry"));
                return 0;
            }

            if (command == "layout-self-test")
            {
                UprisingLayoutSmokeTest.Run();
                return 0;
            }

            if (command == "assembly-il")
            {
                if (args.Length < 3)
                {
                    PrintUsage();
                    return 2;
                }
                IlDisassembler.Print(args[1], args[2]);
                return 0;
            }

            // Reborn: expose an x86 compiler-measured index for external layout consumers.
            if (command == "current-layout-index")
            {
                Console.WriteLine(CurrentLayoutProbe.Index(args.Skip(1)));
                return 0;
            }

            if (command == "current-layout")
            {
                CurrentLayoutProbe.Print(args[1]);
                return 0;
            }

            // Reborn: expose official-to-current ABI drift as a repeatable migration audit.
            if (command == "assembly-size-diff")
            {
                AssemblySizeDiffProbe.Print(args[1], GetOption(args, "--top"));
                return 0;
            }

            if (command == "assembly-fields")
            {
                if (args.Length < 3)
                {
                    PrintUsage();
                    return 2;
                }
                AssemblyFieldProbe.Print(args[1], args[2]);
                return 0;
            }

            if (command == "assembly-methods")
            {
                if (args.Length < 3)
                {
                    PrintUsage();
                    return 2;
                }
                AssemblyFieldProbe.PrintMethods(args[1], args[2], args.Length > 3 ? args[3] : null);
                return 0;
            }

            if (command == "writer-self-test")
            {
                WriterSmokeTest.Run(args[1]);
                return 0;
            }

            if (command == "utility-verify")
            {
                UtilityManifestVerifier.Verify(args[1], GetOption(args, "--entry"));
                return 0;
            }

            if (command == "find-assets")
            {
                string search = args[2];

                foreach (var asset in ManifestReader.Read(File.ReadAllBytes(args[1])).Assets)
                {
                    if (!asset.Name.Contains(search, StringComparison.OrdinalIgnoreCase) &&
    !asset.InstanceId.ToString("X8").Equals(search, StringComparison.OrdinalIgnoreCase))
                        continue;

                    Console.WriteLine($"{asset.TypeName}:{asset.Name}");
                    Console.WriteLine($"TypeId: {asset.TypeId:X8}");
                    Console.WriteLine($"InstanceId: {asset.InstanceId:X8}");
                    Console.WriteLine($"TypeHash: {asset.TypeHash:X8}");
                    Console.WriteLine($"InstanceHash: {asset.InstanceHash:X8}");
                    Console.WriteLine($"References: {JsonSerializer.Serialize(asset.References)}");
                    Console.WriteLine();
                }

                return 0;
            }

            if (command == "schema-diff")
            {
                return CompareSchemas(args);
            }

            if (command == "compare")
            {
                return Compare(args);
            }

            var path = Path.GetFullPath(args[1]);
            var entryName = GetOption(args, "--entry");
            var json = args.Contains("--json", StringComparer.OrdinalIgnoreCase);
            var documents = LoadDocuments(path, entryName);

            if (json)
            {
                Console.WriteLine(JsonSerializer.Serialize(documents.Select(ToReport), JsonOptions));
            }
            else
            {
                foreach (var (source, document) in documents)
                {
                    PrintDocument(source, document);
                }
            }

            if (command == "verify")
            {
                var errors = documents
                    .SelectMany(item => item.Document.Validate().Select(error => $"{item.Source}: {error}"))
                    .ToArray();
                foreach (var error in errors)
                {
                    Console.Error.WriteLine($"ERROR: {error}");
                }

                return errors.Length == 0 ? 0 : 1;
            }

            return 0;
        }
        catch (Exception exception)
        {
            // Reborn: Studio receives a concise located diagnostic; the original exception/stack remains in the raw detail stream.
            string? located=SdkXmlDiagnostics.Format(exception,args);
            if(located!=null){Console.Error.WriteLine("ERROR: "+located);Console.Error.WriteLine(exception);}else Console.Error.WriteLine($"ERROR: {exception}");
            return 1;
        }
    }

    //-------------------------------------------------------------------------------------------------
    /** Reborn: qualify a source stream and replay XML alias selection before releasing its inputs. */
    //-------------------------------------------------------------------------------------------------
    private static int CompileXmlStream(string[] args)
    {
        CompilerSmokeTest.InitializeHashProvider();
        using var inputs = new SdkXmlInputScope();
        string prepared = args[2];
        inputs.Prepare(args[1], prepared, args[3], args[4]);

        using var receipt = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(prepared, "source-input.json")));
        var source = receipt.RootElement;
        int assetCount = source.GetProperty("AssetCount").GetInt32();
        // Reborn: only report issues found in the submitted assets; coverage is not a warning on admission.
        Console.WriteLine($"Validation completed: {source.GetProperty("Sources").GetArrayLength()} source file(s), {assetCount} asset(s) admitted.");
        Console.WriteLine($"Compilation started: {assetCount} asset(s).");
        CompileConscript(args[5], args[6], args[7], source.GetProperty("GamePath").GetString()!, args[8],
            args.ElementAtOrDefault(9), args.Length == 11, args.ElementAtOrDefault(11));
        // Reborn: XML is already protected by the stream handles; keep the original change check for other inputs such as W3X and headers.
        foreach (var input in source.GetProperty("Sources").Deserialize<ConscriptSourceInput.SourceFile[]>()!)
        {
            if (Path.GetExtension(input.Path).Equals(".xml", StringComparison.OrdinalIgnoreCase) || SdkXmlInputScope.IsMutableMedia(input.Path))
                continue;
            using var stream = File.Open(input.Path, FileMode.Open, FileAccess.Read, FileShare.Read);
            if (Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(stream)) != input.Sha256)
                throw new InvalidDataException("Authored source changed during compilation: " + input.Path);
        }
        var searches = source.GetProperty("Searches").Deserialize<SdkSourceSearch.Selection[]>()!;
        SdkSourceSearch.Verify(searches.Where(s => !SdkXmlInputScope.IsMutableMedia(s.PhysicalPath)));
        return 0;
    }

    //-------------------------------------------------------------------------------------------------
    /** Reborn: share the native compiler routes between standalone diagnostics and the stream build. */
    //-------------------------------------------------------------------------------------------------
    private static void CompileConscript(string uprising, string staticManifest, string globalManifest, string prepared,
        string output, string? context, bool earlyGlobal, string? mapStaticPackage)
    {
        if (ConscriptMultiAssetBuild.TryRun(prepared, staticManifest, globalManifest, output, context, earlyGlobal,
            mapStaticPackage: mapStaticPackage))
            return;

        var single = ConscriptCompileLog.ForPrepared(prepared);
        var root = new System.Xml.XmlDocument { XmlResolver = null };
        root.Load(prepared);
        var progress = single.Begin(root.DocumentElement!.LocalName, root.DocumentElement.GetAttribute("id"));
        if (!ConscriptVariableBehaviorBuild.TryRun(prepared, staticManifest, globalManifest, output))
            Ep1ScriptedDrawNativeSmokeTest.Run(uprising, staticManifest, globalManifest, includeRoot: true,
                includeAllModules: true, includeOriginalRoot: true, alphaSource: prepared, alphaOutput: output);
        single.End(progress);
        single.Statistics();
    }

    private static int CompareSchemas(string[] args)
    {
        if (args.Length < 3)
        {
            PrintUsage();
            return 2;
        }

        var differences = SchemaComparer.Compare(args[1], args[2]);
        if (args.Contains("--json", StringComparer.OrdinalIgnoreCase))
        {
            Console.WriteLine(JsonSerializer.Serialize(differences, JsonOptions));
        }
        else
        {
            foreach (var difference in differences)
            {
                Console.WriteLine($"{difference.Status,-7} {difference.Path}");
            }

            Console.WriteLine(
                $"Summary: Added={differences.Count(item => item.Status == "Added")}, " +
                $"Removed={differences.Count(item => item.Status == "Removed")}, " +
                $"Changed={differences.Count(item => item.Status == "Changed")}");
        }

        return 0;
    }

    private static int Compare(string[] args)
    {
        if (args.Length < 3)
        {
            PrintUsage();
            return 2;
        }

        var left = LoadDocuments(Path.GetFullPath(args[1]), GetOption(args, "--left-entry"));
        var right = LoadDocuments(Path.GetFullPath(args[2]), GetOption(args, "--right-entry"));
        if (left.Count != 1 || right.Count != 1)
        {
            throw new ArgumentException("Compare requires exactly one manifest on each side; select BIG entries explicitly.");
        }

        var leftTypes = BuildTypeMap(left[0].Document);
        var rightTypes = BuildTypeMap(right[0].Document);
        var names = leftTypes.Keys.Union(rightTypes.Keys).OrderBy(name => name).ToArray();
        var rows = names.Select(name => new
        {
            TypeName = name,
            Left = leftTypes.GetValueOrDefault(name),
            Right = rightTypes.GetValueOrDefault(name),
            Status = !leftTypes.ContainsKey(name) ? "Added" :
                !rightTypes.ContainsKey(name) ? "Removed" :
                leftTypes[name] != rightTypes[name] ? "Changed" : "Same"
        }).ToArray();

        if (args.Contains("--json", StringComparer.OrdinalIgnoreCase))
        {
            Console.WriteLine(JsonSerializer.Serialize(rows, JsonOptions));
        }
        else
        {
            Console.WriteLine($"LEFT  {left[0].Source}");
            Console.WriteLine($"RIGHT {right[0].Source}");
            foreach (var row in rows.Where(row => row.Status != "Same"))
            {
                Console.WriteLine(
                    $"{row.Status,-7} {row.TypeName,-36} " +
                    $"{FormatFingerprint(row.Left),24} -> {FormatFingerprint(row.Right),24}");
            }

            Console.WriteLine(
                $"Summary: Added={rows.Count(row => row.Status == "Added")}, " +
                $"Removed={rows.Count(row => row.Status == "Removed")}, " +
                $"Changed={rows.Count(row => row.Status == "Changed")}, " +
                $"Same={rows.Count(row => row.Status == "Same")}");
        }

        return 0;
    }

    private static Dictionary<string, TypeFingerprint> BuildTypeMap(ManifestDocument document) =>
        document.Assets
            .GroupBy(asset => asset.TypeName)
            .ToDictionary(
                group => group.Key,
                group =>
                {
                    var sample = group.First();
                    return new TypeFingerprint(sample.TypeId, sample.TypeHash, sample.Tokenized);
                });

    private static string FormatFingerprint(TypeFingerprint? value) => value is null
        ? "-"
        : $"0x{value.TypeId:X8}/0x{value.TypeHash:X8}/T{value.Tokenized?.ToString() ?? "-"}";

    private static IReadOnlyList<(string Source, ManifestDocument Document)> LoadDocuments(
        string path,
        string? entryName)
    {
        if (!path.EndsWith(".big", StringComparison.OrdinalIgnoreCase))
        {
            return [(path, ManifestReader.Read(File.ReadAllBytes(path)))];
        }

        using var archive = BigArchive.Open(path);
        var entries = archive.Entries.Where(entry =>
            entry.Name.EndsWith(".manifest", StringComparison.OrdinalIgnoreCase) &&
            (entryName is null || entry.Name.Equals(entryName, StringComparison.OrdinalIgnoreCase)))
            .ToArray();
        if (entries.Length == 0)
        {
            throw new InvalidDataException(
                entryName is null
                    ? "BIG archive contains no .manifest entries."
                    : $"BIG archive does not contain manifest entry '{entryName}'.");
        }

        return entries
            .Select(entry => ($"{path}::{entry.Name}", ManifestReader.Read(archive.ReadEntry(entry))))
            .ToArray();
    }

    private static string? GetOption(IReadOnlyList<string> args, string name)
    {
        for (var index = 0; index < args.Count; index++)
        {
            if (args[index].Equals(name, StringComparison.OrdinalIgnoreCase))
            {
                if (index + 1 >= args.Count)
                {
                    throw new ArgumentException($"Missing value for {name}.");
                }

                return args[index + 1];
            }
        }

        return null;
    }

    private static uint? ParseUInt32Option(IReadOnlyList<string> args, string name)
    {
        string? value = GetOption(args, name);
        if (value is null)
        {
            return null;
        }

        string digits = value.StartsWith("0x", StringComparison.OrdinalIgnoreCase) ? value[2..] : value;
        if (!uint.TryParse(digits, System.Globalization.NumberStyles.HexNumber,
                System.Globalization.CultureInfo.InvariantCulture, out uint result))
        {
            throw new ArgumentException($"Invalid hexadecimal 32-bit value '{value}' for {name}.");
        }

        return result;
    }

    private static int? ParseInt32Option(IReadOnlyList<string> args, string name)
    {
        string? value = GetOption(args, name);
        if (value is null)
        {
            return null;
        }

        bool hexadecimal = value.StartsWith("0x", StringComparison.OrdinalIgnoreCase);
        string digits = hexadecimal ? value[2..] : value;
        System.Globalization.NumberStyles style = hexadecimal
            ? System.Globalization.NumberStyles.HexNumber
            : System.Globalization.NumberStyles.Integer;
        if (!int.TryParse(digits, style, System.Globalization.CultureInfo.InvariantCulture, out int result))
        {
            throw new ArgumentException($"Invalid non-negative 32-bit value '{value}' for {name}.");
        }

        return result;
    }

    private static void PrintDocument(string source, ManifestDocument document)
    {
        var header = document.Header;
        Console.WriteLine(source);
        Console.WriteLine(
            $"  Version={header.Version} Linked={header.IsLinked} Checksum=0x{header.StreamChecksum:X8} " +
            $"AllTypesHash=0x{header.AllTypesHash:X8}");
        Console.WriteLine(
            $"  Profile={document.Profile?.Name ?? "Unknown"} Assets={header.AssetCount:N0} " +
            $"InstanceBytes={header.TotalInstanceDataSize:N0} RefPack={document.WasRefPackCompressed}");
        Console.WriteLine(
            $"  References={string.Join(", ", document.ReferencedManifests.Select(reference =>
                reference.IsPatch ? $"{reference.Path} (patch)" : reference.Path).DefaultIfEmpty("(none)"))}");
        foreach (var group in document.Assets
                     .GroupBy(asset => asset.TypeName)
                     .OrderByDescending(group => group.Count())
                     .ThenBy(group => group.Key)
                     .Take(20))
        {
            var sample = group.First();
            Console.WriteLine(
                $"  {group.Count(),6:N0} {group.Key,-32} TypeId=0x{sample.TypeId:X8} TypeHash=0x{sample.TypeHash:X8}");
        }

        var errors = document.Validate();
        Console.WriteLine(errors.Count == 0 ? "  Validation=OK" : $"  Validation={errors.Count} error(s)");
    }

    private static object ToReport((string Source, ManifestDocument Document) item) => new
    {
        item.Source,
        item.Document.Profile?.Name,
        item.Document.Header,
        item.Document.ReferencedManifests,
        item.Document.WasRefPackCompressed,
        ValidationErrors = item.Document.Validate(),
        Types = item.Document.Assets
            .GroupBy(asset => new { asset.TypeName, asset.TypeId, asset.TypeHash, asset.Tokenized })
            .Select(group => new
            {
                group.Key.TypeName,
                TypeId = $"0x{group.Key.TypeId:X8}",
                TypeHash = $"0x{group.Key.TypeHash:X8}",
                group.Key.Tokenized,
                Count = group.Count()
            })
            .OrderByDescending(group => group.Count)
            .ThenBy(group => group.TypeName)
    };

    private static void PrintUsage()
    {
        // Reborn: bounded module graph/native/reference checks do not create a playable object.
        // Reborn: toggle layout diagnostics do not enable source compilation or GameObject publication.
        // Reborn: verify selected AI native graphs separately from GameObject dispatch/publication.
        // Reborn: selected direct module graph checks do not admit general source/Core/GameObject publication.
        // Reborn: the source gate requires explicit independently validated static/global lookup catalogs.
        // Reborn: compare the Allied family batch without invoking the game or opening general asset publication.
        // Reborn: named root/module resolution is an explicit diagnostic gate, not an alpha build command.
        Console.WriteLine("  gameobject-root-strong-source-self-test <static.manifest> <global.manifest>");
        // Reborn: body native/fragment admission is a separate diagnostic command.
        Console.WriteLine("  ep1-active-body-self-test <static.manifest>");
        // Reborn: root/body composition still requires independent stock lookup inputs and explicit EP1 allocation.
        Console.WriteLine("  gameobject-body-projection-self-test <static.manifest> <global.manifest>");
        // Reborn: ordered armor metadata/import ownership is verified independently from body-only composition.
        Console.WriteLine("  gameobject-armor-composition-self-test <static.manifest> <global.manifest>");
        // Reborn: custom armor target proof publishes the armor only, not a complete consuming GameObject asset.
        Console.WriteLine("  gameobject-authored-armor-composition-self-test <fresh-output> <static.manifest> <global.manifest>");
        // Reborn: this bounded weapon-set profile does not admit turret/contained slots or complete GameObject publication.
        Console.WriteLine("  ep1-weapon-set-self-test <static.manifest> <global.manifest>");
        // Reborn: combat composition is a bounded source/native diagnostic, not a game launch or full asset build.
        Console.WriteLine("  gameobject-combat-composition-self-test <static.manifest> <global.manifest>");
        Console.WriteLine("  gameobject-authored-combat-composition-self-test <fresh-output> <static.manifest> <global.manifest>");
        // Reborn: SMC selection extends the diagnostic module list, not the public SDK asset registry.
        Console.WriteLine("  ep1-smc-helper-token-self-test <static.manifest>");
        Console.WriteLine("  gameobject-smc-combat-self-test <static.manifest> <global.manifest>");
        // Reborn: movement remains a bounded offline diagnostic, not a generic object publication command.
        Console.WriteLine("  gameobject-movement-composition-self-test <static.manifest> <global.manifest>");
        // Reborn: check selected source/native local module identities without launching a game.
        Console.WriteLine("  selected-module-identity-self-test");
        // Reborn: stock/authoring geometry remains an offline native gate.
        Console.WriteLine("  ep1-geometry-native-self-test <static.manifest>");
        // Reborn: generated standalone geometry metadata is not a complete GameObject stream.
        Console.WriteLine("  ep1-geometry-token-self-test <static.manifest>");
        // Reborn: geometry/armor/body/combat composition remains a bounded offline graph diagnostic.
        Console.WriteLine("  gameobject-geometry-composition-self-test <static.manifest> <global.manifest>");
        Console.WriteLine("  gameobject-authored-geometry-composition-self-test <fresh-output> <static.manifest> <global.manifest>");
        // Reborn: inline root child proof remains an offline source/native/token diagnostic.
        Console.WriteLine("  gameobject-inline-child-self-test <static.manifest>");
        // Reborn: optional pointed root children remain selected offline source/native/token diagnostics.
        Console.WriteLine("  gameobject-pointer-root-self-test <static.manifest> <global.manifest>");
        Console.WriteLine("  gameobject-authored-pointer-root-self-test <absolute-fresh-output> <static.manifest> <global.manifest>");
        Console.WriteLine("  gameobject-authored-smc-combat-self-test <fresh-output> <static.manifest> <global.manifest>");
        // Reborn: private developer batch commands never replace the Studio authoring workflow.
        Console.WriteLine("  allied-unit-source-review <entry.xml> <sdk> <fresh-output>");
        // Reborn: Japan behavior and hierarchy regression controls.
        Console.WriteLine("  japan-modules-self-test <static.manifest> <global.manifest>");
        Console.WriteLine("  allied-unit-modules-self-test <static.manifest> <global.manifest>");
        Console.WriteLine("  conscript-batch-native-review <prepared-game.xml> <static.manifest> <global.manifest> <fresh-output>");
        Console.WriteLine("  ep1-allied-modules-self-test <static.manifest>");
        // Reborn: explicit source normalization does not open general GameObject publication.
        Console.WriteLine("  ep1-destruction-source-self-test <static.manifest>");
        Console.WriteLine("  ep1-toggle-source-self-test <static.manifest> <global.manifest>");
        Console.WriteLine("  ep1-toggle-module-self-test <static.manifest>");
        Console.WriteLine("  ep1-toggle-ai-self-test <static.manifest>");
        Console.WriteLine("  toggle-status-layout-review <static.manifest> [GameObject:Name]");
        Console.WriteLine("  toggle-status-layout-self-test <static.manifest>");
        Console.WriteLine("  ep1-damage-motion-self-test <static.manifest>");
        // Reborn: this command tests bounded module families without building a GameObject package.
        Console.WriteLine("  ep1-basic-module-self-test <static.manifest>");
        // Reborn: module review does not enable GameObject package publication.
        Console.WriteLine("  gameobject-module-review <static.manifest> <GameObject:Name>");
        Console.WriteLine("  gameobject-module-self-test <static.manifest>");
        // Reborn: root coverage commands report incomplete indirect graphs explicitly.
        Console.WriteLine("  gameobject-root-layout-review <static.manifest> <GameObject:Name>");
        // Reborn: vision source/native/token diagnostics remain separate from alpha or GameObject publication.
        Console.WriteLine("  ep1-vision-info-self-test <static.manifest> <global.manifest>");
        // Reborn: this AI native gate admits zero or one ObjectVisionRange item and does not publish a GameObject.
        Console.WriteLine("  ep1-ai-update-self-test <static.manifest> <global.manifest>");
        // Reborn: nonempty contact lists, multi-item vision lists and shared object publication are separate unfinished gates.
        Console.WriteLine("  ep1-ai-update-token-self-test <static.manifest> <global.manifest>");
        // Reborn: one-item AIUpdate ObjectVisionRange through the production object compile and stock-learned grammar.
        Console.WriteLine("  ai-vision-self-test <static.manifest> <global.manifest>");
        // Reborn: selected combined AI graphs do not authorize general GameObject stream publication.
        Console.WriteLine("  gameobject-ai-composition-self-test <static.manifest> <global.manifest>");
        Console.WriteLine("  gameobject-authored-ai-composition-self-test <fresh-output> <static.manifest> <global.manifest>");
        // Reborn: duration default/rounding and shared graph diagnostics do not publish a GameObject.
        Console.WriteLine("  gameobject-duration-self-test <static.manifest> <global.manifest>");
        // Reborn: this client metadata diagnostic does not compile sound assets or publish a whole GameObject.
        Console.WriteLine("  ep1-group-audio-client-token-self-test <static.manifest>");
        // Reborn: this Draw diagnostic retains both official tracers but does not publish the complete Conscript.
        Console.WriteLine("  ep1-tracer-draw-self-test <static.manifest> <global.manifest>");
        // Reborn: the external official source root is explicit; this diagnostic never copies stock XML into a published mod.
        Console.WriteLine("  ep1-scripted-draw-native-self-test <official-xml-root> <static.manifest> <global.manifest>");
        // Reborn: explicit token diagnostic preserves the original native-only command.
        Console.WriteLine("  ep1-scripted-draw-token-self-test <official-xml-root> <static.manifest> <global.manifest>");
        // Reborn: container composition is explicitly separate from standalone component and complete GameObject admission.
        Console.WriteLine("  ep1-draws-composition-self-test <official-xml-root> <static.manifest> <global.manifest>");
        // Reborn: selected root integration is a separate diagnostic from complete GameObject publication.
        Console.WriteLine("  gameobject-draws-composition-self-test <official-xml-root> <static.manifest> <global.manifest>");
        Console.WriteLine("  gameobject-clients-composition-self-test <official-xml-root> <static.manifest> <global.manifest>");
        Console.WriteLine("  conscript-behavior-survey <official-xml-root> <static.manifest> <global.manifest>");
        Console.WriteLine("  conscript-behavior-native-self-test <official-xml-root> <static.manifest> <global.manifest>");
        // Reborn: keep discovery and strict all-leaf metadata qualification visibly distinct.
        Console.WriteLine("  conscript-behavior-token-survey <official-xml-root> <static.manifest> <global.manifest>");
        Console.WriteLine("  conscript-behavior-token-self-test <official-xml-root> <static.manifest> <global.manifest>");
        // Reborn: composed metadata is a separate gate from individually correct fragments.
        Console.WriteLine("  conscript-behavior-composition-self-test <official-xml-root> <static.manifest> <global.manifest>");
        // Reborn: explicit whole-module integration remains separate from general full-object support.
        Console.WriteLine("  gameobject-all-modules-self-test <official-xml-root> <static.manifest> <global.manifest>");
        // Reborn: original populated owners are a further opt-in, not a full original root or playable package.
        Console.WriteLine("  gameobject-root-owners-self-test <official-xml-root> <static.manifest> <global.manifest>");
        // Reborn: explicit complete-name profile still requires independent original-value qualification before publication.
        Console.WriteLine("  gameobject-root-fields-self-test <official-xml-root> <static.manifest> <global.manifest>");
        // Reborn: original-value/native closure is separate from complete metadata and asset publication.
        Console.WriteLine("  gameobject-original-native-self-test <official-xml-root> <static.manifest> <global.manifest>");
        // Reborn: direct default vectors require no external game source assets.
        Console.WriteLine("  gameobject-root-defaults-self-test");
        // Reborn: root-owner native and metadata qualification do not imply complete object publication.
        Console.WriteLine("  conscript-remaining-roots-self-test <official-xml-root> <static.manifest> <global.manifest>");
        Console.WriteLine("  conscript-remaining-root-tokens-self-test <official-xml-root> <static.manifest> <global.manifest>");
        // Reborn: native client proof is separate from generated metadata, inheritance execution and playback/publication.
        Console.WriteLine("  ep1-client-behaviors-native-self-test <official-xml-root> <static.manifest> <global.manifest>");
        Console.WriteLine("  ep1-client-behaviors-token-self-test <official-xml-root> <static.manifest> <global.manifest>");
        Console.WriteLine("  gameobject-root-layout-self-test <static.manifest>");
        // Reborn: advertise named-reference diagnostic commands without implying a general GameObject compiler.
        Console.WriteLine("  gameobject-armor-source-probe <GameObject.xml> <static.manifest> [authored-armor.manifest]");
        Console.WriteLine("  gameobject-armor-source-self-test <new-output-directory> <static.manifest>");
        // Reborn: advertise read-only armor-consumer recovery separately from source/compiler commands.
        Console.WriteLine("  gameobject-stock-review <ep1-static-manifest> <GameObject:Name>");
        Console.WriteLine("  gameobject-stock-self-test [ep1-static-manifest]");
        // Reborn: document the bounded stock weapon proof separately from build commands.
        Console.WriteLine("  weapon-stock-review <ep1-static-manifest> [ep1-global-manifest]");
        Console.WriteLine("  weapon-stock-self-test");
        Console.WriteLine("  weapon-authoring-input-self-test");
        Console.WriteLine("  weapon-authored-build-self-test <new-output-directory> <static-manifest> <global-manifest>");
        Console.WriteLine("  weapon-authored-build <selected-AK47.xml> <new-output-directory> <static-manifest> <global-manifest>");
        Console.WriteLine("  weapon-authoring-preflight <selected-AK47.xml> <new-output-directory>");
        Console.WriteLine("  weapon-native-probe <reference-Weapon.xml> <ep1-static-manifest> [ep1-global-manifest]");
        Console.WriteLine("  weapon-document-probe <reference-Weapon.xml> <ep1-static-manifest> <ep1-global-manifest> <new-output-directory>");
        Console.WriteLine("  weapon-stream-probe <reference-Weapon.xml> <ep1-static-manifest> <ep1-global-manifest> <new-output-directory>");
        Console.WriteLine("  weapon-package-probe <reference-Weapon.xml> <ep1-static-manifest> <ep1-global-manifest> <new-output-directory>");
        Console.WriteLine("BinaryAssetBuilder.ManifestInspector");
        // Reborn: marker candidates are package metadata checks, not native suffix selection or playable-mod certification.
        Console.WriteLine("  stream-variant-audit <BIG> <relative-stream-stem-without-extension>");
        Console.WriteLine("  stream-variant-self-test");
        // Reborn: expose the clean-SDK retail import command before other inspection options.
        Console.WriteLine("  sdk-prepare-retail-catalogs <installed-uprising-root> <clean-sdk-root> [archive-language]");
        Console.WriteLine("  inspect <manifest-or-big> [--entry <BIG entry>] [--json]");
        Console.WriteLine("  verify  <manifest-or-big> [--entry <BIG entry>] [--json]");
        Console.WriteLine("  compare <left> <right> [--left-entry <entry>] [--right-entry <entry>] [--json]");
        Console.WriteLine("  schema-diff <left-xsd-directory> <right-xsd-directory> [--json]");
        Console.WriteLine("  writer-self-test <output-manifest>");
        // Reborn: this command writes only isolated synthetic asset/link regression fixtures.
        Console.WriteLine("  linked-stream-self-test <output-directory>");
        // Reborn: checksum auditing reads manifest metadata only and does not certify payload integrity.
        Console.WriteLine("  checksum-audit <ep1-manifest ...>");
        Console.WriteLine("  checksum-self-test");
        // Reborn: file-lock and rollback fixtures never operate on real build caches or game files.
        Console.WriteLine("  copy-recovery-self-test");
        // Reborn: dependency fixtures compare source identities, not approved native compiler output.
        Console.WriteLine("  dependency-hash-self-test");
        // Reborn: this checks strict output dependency metadata, not production compiler readiness.
        Console.WriteLine("  dependency-resolution-self-test");
        // Reborn: optional real manifests require all eleven source-derived filter goldens.
        Console.WriteLine("  object-filter-self-test [ep1-static-manifest ...]");
        // Reborn: this profile command keeps production/cache and unproven filter combinations disabled.
        Console.WriteLine("  ep1-object-filter-profile-self-test");
        // Reborn: shader proof requires selected stock roots, never full BIN dumps or production activation.
        Console.WriteLine("  shader-override-self-test [ep1-static-manifest ...]");
        // Reborn: shader profile proof retains all output/cache restrictions.
        Console.WriteLine("  ep1-shader-profile-self-test");
        // Reborn: graph proof keeps dependency and native compilation stages separate from production/linker output.
        Console.WriteLine("  modifier-shader-graph-self-test");
        // Reborn: include proof does not activate the production linker or external FX processors.
        Console.WriteLine("  included-modifier-shader-self-test");
        // Reborn: the multi-family serializer command is fixture-only and retains production restrictions.
        Console.WriteLine("  modifier-shader-stream-self-test");
        // Reborn: admitted Include graphs and explicit runtime mappings are bounded diagnostic inputs, not a full SDK build.
        Console.WriteLine("  diagnostic-build <source.xml> <new-output-directory> [physical.manifest=runtime.manifest ...]");
        // Reborn: SDK planning is explicitly target-aware/read-only and separate from diagnostic or production compilation.
        Console.WriteLine("  sdk-preflight ra3ep1 <schema-root> <source-root> <source-entry.xml> <new-output-directory> [absolute.manifest=runtime.manifest ...]");
        Console.WriteLine("  conscript-module-graph-self-test <static.manifest> <global.manifest> <fresh-output-directory> [case-name]");
        // Reborn: native upgrade qualification and complete authoring regression do not publish into live mod output.
        Console.WriteLine("  upgrade-template-review <global.manifest>");
        Console.WriteLine("  upgrade-template-self-test <static.manifest> <global.manifest> <fresh-output-directory>");
        Console.WriteLine("  sdk-xml-diagnostics-self-test <fresh-output-directory>");
        // Reborn: localization parser/source regression is independent of game launches and editable mod workspaces.
        Console.WriteLine("  sdk-missing-strings-self-test <fresh-output-directory>");
        Console.WriteLine("  sdk-preflight-self-test");
        // Reborn: expose optional explicit ART/AUDIO roots and incomplete graph exit status separately from environment readiness.
        Console.WriteLine("  sdk-source-preflight ra3ep1 <schema-root> <source-root> <source-entry.xml> <new-output-directory> [--art-root absolute-directory] [--audio-root absolute-directory] [absolute.manifest=runtime.manifest ...]");
        Console.WriteLine("  sdk-source-preflight-self-test");
        // Reborn: report declaration inventory without promising source binding or payload availability.
        Console.WriteLine("  sdk-file-reference-catalog");
        Console.WriteLine("  sdk-file-reference-catalog-self-test");
        // Reborn: report strict compiled XSD evidence without opening source compilation.
        Console.WriteLine("  sdk-effective-schema [absolute-source.xml]");
        Console.WriteLine("  sdk-effective-schema-self-test");
        // Reborn: fingerprint-pinned in-memory candidate keeps the default strict schema gate intact.
        Console.WriteLine("  sdk-shield-schema-candidate [absolute-source.xml]");
        Console.WriteLine("  sdk-shield-schema-candidate-self-test");
        // Reborn: reviewed warning admission remains explicit, diagnostic and separate from clean/default schema status.
        Console.WriteLine("  sdk-reviewed-schema-candidate [absolute-source.xml]");
        Console.WriteLine("  sdk-reviewed-schema-candidate-self-test");
        // Reborn: combine existing explicit path/root planning with rechecked reviewed-schema source bindings.
        Console.WriteLine("  sdk-typed-source-graph ra3ep1 <schema-root> <source-root> <source-entry.xml> <new-output-directory> [--local-defines | --include-defines | --definition-expressions | --self-attribute-inheritance | --self-child-copy | --self-complex-child-copy | --self-tree-copy | --instance-inheritance | --instance-root-files | --self-child-merge | --instance-chains | --instance-removals | --instance-choices | --instance-markers | --instance-bitflags | --instance-filters | --instance-upgrades | --instance-metadata | --instance-expressions | --instance-identical-states | --instance-state-readds | --instance-cross-state-removals | --instance-music-offsets | --instance-audio-trees | --instance-sound-offsets | --instance-sound-singletons] [--art-root absolute-directory] [--audio-root absolute-directory] [absolute.manifest=runtime.manifest ...]");
        Console.WriteLine("  sdk-typed-source-graph-self-test");
        Console.WriteLine("  sdk-local-defines-self-test");
        Console.WriteLine("  sdk-include-defines-self-test");
        Console.WriteLine("  sdk-definition-subset-self-test");
        Console.WriteLine("  sdk-self-attribute-inheritance-self-test");
        Console.WriteLine("  sdk-self-child-copy-self-test");
        // Reborn: advertise the separately scoped complex leaf admission test.
        Console.WriteLine("  sdk-self-complex-child-copy-self-test");
        // Reborn: advertise the bounded recursive sequence-tree admission test.
        Console.WriteLine("  sdk-self-tree-copy-self-test");
        // Reborn: expose the separately named empty-child merge fixture runner.
        Console.WriteLine("  sdk-self-child-merge-self-test");
        // Reborn: advertise imported-base eligibility and source-identity tests.
        Console.WriteLine("  sdk-instance-inheritance-self-test");
        // Reborn: advertise inherited alias-root field regression checks.
        Console.WriteLine("  sdk-instance-root-files-self-test");
        // Reborn: list the independently bounded recursive instance preparation runner.
        Console.WriteLine("  sdk-instance-chains-self-test");
        // Reborn: list the independent bounded removal fixture runner.
        Console.WriteLine("  sdk-instance-removals-self-test");
        // Reborn: expose the independent repeated-choice diagnostic test entry point.
        Console.WriteLine("  sdk-instance-choices-self-test");
        // Reborn: expose consumed-marker fixtures as an independently runnable diagnostic test.
        Console.WriteLine("  sdk-instance-markers-self-test");
        // Reborn: expose the separate enum-list modifier regression command.
        Console.WriteLine("  sdk-instance-bitflags-self-test");
        Console.WriteLine("  sdk-instance-filters-self-test");
        // Reborn: expose the independent upgrade singleton characterization group.
        Console.WriteLine("  sdk-upgrade-semantics-self-test");
        // Reborn: expose the separate upgrade normalization admission regression.
        Console.WriteLine("  sdk-instance-upgrades-self-test");
        // Reborn: expose metadata-only Include regressions separately from upgrade normalization.
        Console.WriteLine("  sdk-instance-metadata-self-test");
        // Reborn: expose expression stage regressions independently of metadata-only Includes.
        Console.WriteLine("  sdk-instance-expressions-self-test");
        // Reborn: expose destructive keyed-operation regression checks without authorizing normalization.
        Console.WriteLine("  sdk-sibling-identity-semantics-self-test");
        // Reborn: expose separately admitted identical-state regression coverage.
        Console.WriteLine("  sdk-instance-identical-states-self-test");
        // Reborn: expose resolved-base ordered state command regression coverage.
        Console.WriteLine("  sdk-instance-state-readds-self-test");
        // Reborn: separate pinned read-only review from owned metadata regression tests and production preprocessing.
        Console.WriteLine("  sdk-cc32-review <absolute-Uprising-source-root> <absolute-EP1-global.manifest>");
        Console.WriteLine("  sdk-cc32-review-self-test");
        // Reborn: expose exact-target removal-only regressions separately from CC32 review.
        Console.WriteLine("  sdk-instance-cross-state-removals-self-test");
        Console.WriteLine("  sdk-instance-music-offsets-self-test");
        Console.WriteLine("  sdk-instance-audio-trees-self-test");
        Console.WriteLine("  sdk-instance-sound-offsets-self-test");
        // Reborn: expose separate singleton admission tests, not an implicit extension of the arithmetic profile.
        Console.WriteLine("  sdk-instance-sound-singletons-self-test");
        // Reborn: expose independent sound singleton characterization, not a preprocessing flag.
        Console.WriteLine("  sdk-sound-singleton-semantics-self-test");
        // Reborn: isolated complete-owner review remains explicitly separate from graph admission.
        Console.WriteLine("  sdk-sound-owner-review <absolute-Uprising-source-root>");
        Console.WriteLine("  sdk-sound-owner-review-self-test");
        Console.WriteLine("  sdk-sound-expression-review ra3ep1 <schema-root> <source-root> <source-entry.xml> <new-output-directory>");
        // Reborn: dependency evidence does not authorize resolver mutations or production readiness.
        Console.WriteLine("  sdk-dependency-review ra3ep1 <schema-root> <source-root> <source-entry.xml> <new-output-directory>");
        Console.WriteLine("  sdk-dependency-review-self-test");
        // Reborn: bounded stock observations remain separate from header recovery and production processors.
        Console.WriteLine("  pathmusic-stock-review <PathMusicEvents.xml> <global.manifest>");
        Console.WriteLine("  pathmusic-stock-review-self-test");
        // Reborn: reference/header observations are independently explicit and never production processor registration.
        Console.WriteLine("  pathmusic-reference-review <reference-audio.dll>");
        Console.WriteLine("  pathmusic-header-review <reference-audio.dll> <header.h> <event-id>");
        Console.WriteLine("  pathmusic-header-semantics-self-test");
        // Reborn: isolated runtime proof does not broaden general XML/model/processor admission.
        Console.WriteLine("  pathmusic-runtime-layout-proof <PathMusicEvents.xml> <global.manifest>");
        Console.WriteLine("  pathmusic-runtime-self-test");
        // Reborn: authored music content admission is a distinct local diagnostic profile.
        Console.WriteLine("  pathmusic-authored-preflight <events.xml/events.h-directory>");
        Console.WriteLine("  pathmusic-authored-self-test");
        // Reborn: local package commands require explicit diagnostic naming and never enable production output.
        Console.WriteLine("  pathmusic-diagnostic-package <events.xml/events.h-directory> <new-package-directory>");
        Console.WriteLine("  pathmusic-diagnostic-verify <events.xml/events.h-directory> <existing-package-directory>");
        Console.WriteLine("  pathmusic-package-self-test");
        // Reborn: read-only synthetic-domain Core evidence is distinct from diagnostic package hashes.
        Console.WriteLine("  pathmusic-core-identity <events.xml/events.h-directory>");
        Console.WriteLine("  pathmusic-core-identity-self-test");
        // Reborn: separate recovered RA3 metadata from unrecovered EP1 processing identity.
        Console.WriteLine("  pathmusic-reference-identity <reference-audio-compiler.dll>");
        Console.WriteLine("  pathmusic-reference-identity-self-test");
        // Reborn: immutable Core/native admission is independent of earlier diagnostic package commands.
        Console.WriteLine("  pathmusic-core-preflight <events.xml/events.h-directory>");
        Console.WriteLine("  pathmusic-core-preparation-self-test");
        // Reborn: explicit Core publication gating is separate from legacy diagnostic commands and production SDK output.
        Console.WriteLine("  pathmusic-core-diagnostic-package <events.xml/events.h-directory> <new-package-directory>");
        Console.WriteLine("  pathmusic-core-diagnostic-verify <events.xml/events.h-directory> <existing-package-directory>");
        Console.WriteLine("  pathmusic-core-package-self-test");
        // Reborn: expose read-only checksum evidence separately from package publication commands.
        Console.WriteLine("  pathmusic-core-checksum <events.xml/events.h-directory>");
        Console.WriteLine("  pathmusic-core-checksum-self-test");
        // Reborn: versioned command names make experimental Core identities an explicit caller choice.
        Console.WriteLine("  pathmusic-experimental-core-v1-package <events.xml/events.h-directory> <new-package-directory>");
        Console.WriteLine("  pathmusic-experimental-core-v1-verify <events.xml/events.h-directory> <existing-package-directory>");
        Console.WriteLine("  pathmusic-experimental-core-v1-self-test");
        // Reborn: expose memory-only controlled music compilation separately from versioned package publication.
        Console.WriteLine("  pathmusic-controlled-compile <events.xml/events.h-directory>");
        Console.WriteLine("  pathmusic-controlled-compiler-self-test");
        // Reborn: versioned selected command does not change the old controlled or experimental package identity policy.
        Console.WriteLine("  pathmusic-selected-compile-v2 <events.xml/events.h-directory>");
        Console.WriteLine("  pathmusic-selected-compiler-v2-self-test");
        // Reborn: explicit v2 package commands preserve older v1 and diagnostic profiles.
        Console.WriteLine("  pathmusic-experimental-core-v2-package <events.xml/events.h-directory> <new-package-directory>");
        Console.WriteLine("  pathmusic-experimental-core-v2-verify <events.xml/events.h-directory> <existing-package-directory>");
        Console.WriteLine("  pathmusic-selected-package-v2-self-test");
        // Reborn: known aliases require explicit typed singleton preparation and never apply to path-only/older profiles.
        Console.WriteLine("  --known-map-aliases (sdk-typed-source-graph with --instance-sound-singletons only)");
        Console.WriteLine("  sdk-known-map-aliases-self-test");
        // Reborn: the explicit source review remains partial and read-only even if both isolated owners validate.
        Console.WriteLine("  sdk-upgrade-semantics-review <absolute-upgrade.xml>");
        // Reborn: command self-tests own only fresh temporary inputs and outputs.
        Console.WriteLine("  diagnostic-build-self-test");
        Console.WriteLine("  diagnostic-audioevent-build-self-test [ep1-audio-manifest ...]");
        // Reborn: optional stock mappings prove actual command FX slices and concrete audio identities without rebuilding audio payloads.
        Console.WriteLine("  diagnostic-fx-build-self-test [ep1-global-manifest ep1-static-manifest ep1-audio-manifest]");
        // Reborn: watcher fixtures own only temporary files and use deterministic callback injection.
        Console.WriteLine("  watcher-cache-self-test");
        // Reborn: atomic batch fixtures test event conservation without writing game/compiler output.
        Console.WriteLine("  monitor-batch-self-test");
        // Reborn: expose retained and disk-loaded document lifecycle proof separately from fresh-session hashing.
        Console.WriteLine("  document-reuse-self-test");
        // Reborn: optional manifests add bounded golden comparisons without production registration.
        Console.WriteLine("  attribute-modifier-self-test [ep1-manifest ...]");
        // Reborn: keep experimental processor/document proof separate from production output.
        Console.WriteLine("  ep1-modifier-profile-self-test");
        // Reborn: keep imported native golden proof distinct from the no-dependency experimental profile.
        Console.WriteLine("  modifier-import-self-test [ep1-static-manifest ...]");
        Console.WriteLine("  utility-verify <manifest-or-big> [--entry <BIG entry>]");
        Console.WriteLine("  assembly-fields <managed-assembly> <type-name>");
        // Reborn: document bounded AudioFile evidence commands without implying an encoder or public asset profile.
        Console.WriteLine("  audiofile-runtime-self-test");
        // Reborn: serialization evidence is separate from production compilation and custom-data packaging.
        Console.WriteLine("  audiofile-serializer-self-test [unpacked-ep1-audio-manifest ...]");
        // Reborn: managed authored input checks do not invoke native codecs or write build output.
        Console.WriteLine("  ep1-audiofile-input-self-test");
        // Reborn: packaging proof is synthetic by default; actual encoded packaging remains an explicit encoder PoC run.
        Console.WriteLine("  audiofile-package-self-test");
        // Reborn: fixed local selectors and custom-data closure are separate from general SDK graph admission.
        Console.WriteLine("  local-audio-package-self-test");
        // Reborn: text identity compatibility must precede any claim of stock audio InstanceHash equivalence.
        Console.WriteLine("  hashing-writer-boundary-self-test");
        // Reborn: expose managed core/file identity verification separately from optional native encoding.
        Console.WriteLine("  audiofile-identity-self-test");
        // Reborn: keep real core preparation testing separate from explicit native codec execution.
        Console.WriteLine("  core-audiofile-preparation-self-test");
        // Reborn: test current source-to-package binding without native DLL execution.
        Console.WriteLine("  core-audio-package-gate-self-test");
        // Reborn: cleanup callback regression remains managed-only.
        Console.WriteLine("  audio-encoder-cleanup-self-test");
        Console.WriteLine("  audiofile-runtime-audit <unpacked-ep1-manifest>");
        // Reborn: custom framing evidence commands neither decode audio nor admit an AudioFile processor.
        Console.WriteLine("  audio-custom-self-test");
        Console.WriteLine("  audio-custom-audit <unpacked-ep1-manifest>");
        // Reborn: original-entry comparison is read-only and does not constitute codec or game-loading validation.
        Console.WriteLine("  audio-archive-self-test");
        // Reborn: a PE API inventory is read-only evidence, not permission to trust native signatures.
        Console.WriteLine("  native-audio-api-audit <native-or-reference-audio-dll>");
        Console.WriteLine("  native-audio-api-self-test");
        Console.WriteLine("  audio-encoder-wav-self-test");
        // Reborn: codec experimentation remains separate from public diagnostic-build and production output.
        Console.WriteLine("  audio-encoder-poc <absolute-audited-audio.dll>");
        // Reborn: distinguish actual core/native integration from the older authored-only experiment.
        Console.WriteLine("  core-audio-encoder-poc <absolute-audited-audio.dll>");
        // Reborn: one explicitly selected fault runs per worker process.
        Console.WriteLine("  core-audio-encoder-fault <absolute-audited-audio.dll> <scenario>");
        // Reborn: supervised native work and managed transport regressions are distinct entry points.
        Console.WriteLine("  supervised-core-audio-poc <absolute-audited-audio.dll>");
        Console.WriteLine("  audio-supervisor-self-test");
        // Reborn: native evidence corruption tests never run in the default compiler suite.
        Console.WriteLine("  supervised-audio-tamper-test <absolute-audited-audio.dll>");
        // Reborn: external authored input admission remains an explicitly opt-in narrow diagnostic command.
        Console.WriteLine("  supervised-authored-audio-poc <absolute-audited-audio.dll> <source-directory>");
        // Reborn: include caller event source only through the explicit four-file diagnostic command.
        Console.WriteLine("  supervised-authored-audio-event-poc <absolute-audited-audio.dll> <source-directory>");
        Console.WriteLine("  authored-audio-snapshot-self-test");
        // Reborn: native authored-content evidence is separate from managed snapshot admission tests.
        Console.WriteLine("  authored-audio-native-proof <absolute-audited-audio.dll>");
        // Reborn: keep caller event native execution out of all default managed regressions.
        Console.WriteLine("  authored-audio-event-native-proof <absolute-audited-audio.dll>");
        // Reborn: exercise three native list variants and their stale/tampered input rejection in separate child jobs.
        Console.WriteLine("  authored-audio-list-native-proof <absolute-audited-audio.dll>");
        // Reborn: native control-bit integration is explicit, never part of the default managed test runner.
        Console.WriteLine("  authored-audio-control-native-proof <absolute-audited-audio.dll>");
        // Reborn: variable audio pools remain a separate managed preflight boundary.
        Console.WriteLine("  authored-audio-pool-preflight <source-directory>");
        Console.WriteLine("  authored-audio-pool-self-test");
        // Reborn: variable raw encoding is supervised/opt-in, separate from managed preflight and fixed package proofs.
        Console.WriteLine("  supervised-audio-pool-preflight <source-directory>");
        Console.WriteLine("  supervised-audio-pool-encode <absolute-audited-audio.dll> <source-directory>");
        // Reborn: leaf-only variable packages are opt-in and tested separately from raw encoding.
        Console.WriteLine("  supervised-audio-pool-package <absolute-audited-audio.dll> <source-directory>");
        // Reborn: selected event closure and mixed package acceptance use a dedicated opt-in worker mode.
        Console.WriteLine("  supervised-audio-pool-event <absolute-audited-audio.dll> <source-directory>");
        // Reborn: expose only explicitly versioned leaf-only duration commands and opt-in native evidence.
        Console.WriteLine("  supervised-audio-duration-preflight <version-2-source-directory>");
        Console.WriteLine("  supervised-audio-duration-encode <absolute-audited-audio.dll> <version-2-source-directory>");
        Console.WriteLine("  supervised-audio-duration-package <absolute-audited-audio.dll> <version-2-source-directory>");
        Console.WriteLine("  audio-duration-pool-self-test");
        Console.WriteLine("  audio-duration-native-proof <absolute-audited-audio.dll>");
        // Reborn: keep mixed duration integration opt-in and distinct from leaf-only duration commands.
        Console.WriteLine("  supervised-audio-duration-event <absolute-audited-audio.dll> <version-2-source-directory>");
        Console.WriteLine("  audio-duration-event-native-proof <absolute-audited-audio.dll>");
        Console.WriteLine("  audio-pool-mixed-self-test");
        // Reborn: default vector tests never invoke the codec; native proof is opt-in.
        Console.WriteLine("  audio-event-vector-self-test");
        Console.WriteLine("  audio-event-vector-native-proof <absolute-audited-audio.dll>");
        Console.WriteLine("  audio-pool-mixed-native-proof <absolute-audited-audio.dll>");
        Console.WriteLine("  audio-pool-package-native-proof <absolute-audited-audio.dll>");
        Console.WriteLine("  audio-pool-package-self-test");
        // Reborn: event preflight consumes validated encoded worker evidence, not an unchecked arbitrary source graph.
        Console.WriteLine("  audio-pool-event-preflight <encoded-worker-directory> <event-xml>");
        Console.WriteLine("  audio-pool-event-self-test");
        Console.WriteLine("  audio-pool-event-native-proof <absolute-audited-audio.dll>");
        Console.WriteLine("  audio-pool-worker-self-test");
        Console.WriteLine("  audio-pool-native-proof <absolute-audited-audio.dll>");
        Console.WriteLine("  audio-archive-compare <unpacked-ep1-manifest> <original-EnglishAudio.big>");
        // Reborn: reconciliation is a separate explicit audit command, not an automatic error fallback or corpus repair.
        Console.WriteLine("  audio-custom-reconciled-audit <unpacked-ep1-manifest> <original-EnglishAudio.big>");
        Console.WriteLine("  assembly-methods <managed-assembly> <type-name> [method-filter]");
        Console.WriteLine("  assembly-il <managed-assembly> <method-token>");
        Console.WriteLine("  assembly-size-diff <reference-tokenizer-assembly> [--top <count>]");
        Console.WriteLine("  current-layout <SageBinaryData-type-name>");
        Console.WriteLine("  current-layout-index <SageBinaryData-type-name> [additional-type-name ...]");
        // Reborn: export the campaign names as accepted by the EP1 XML compiler.
        Console.WriteLine("  current-layout-index --ep1-campaign");
        Console.WriteLine("  layout-self-test");
        Console.WriteLine("  compiler-self-test");
        // Reborn: optional manifests add bounded sound goldens without registering audio processors.
        Console.WriteLine("  multisound-native-self-test [ep1-global-manifest ...]");
        Console.WriteLine("  audioevent-native-self-test [ep1-global-manifest ...]");
        // Reborn: optional manifests compare checked profile output and prepared sound dependencies against stock.
        Console.WriteLine("  ep1-multisound-profile-self-test [ep1-global-manifest ...]");
        Console.WriteLine("  ep1-audioevent-profile-self-test [ep1-global-manifest ep1-audio-manifest ...]");
        Console.WriteLine("  audioevent-fx-stream-self-test [ep1-audio-manifest ...]");
        // Reborn: optional mappings prove concrete leaf audio identities in a fixed mixed local stream.
        Console.WriteLine("  multisound-fx-stream-self-test [ep1-global-manifest ...]");
        // Reborn: general service sound snapshots, ordering, cycle and publication proof.
        Console.WriteLine("  diagnostic-multisound-build-self-test [ep1-global-manifest ...]");
        // Reborn: compare only selected native FX chunks while keeping FX processor registration closed.
        Console.WriteLine("  fx-native-self-test [ep1-static-manifest ...]");
        // Reborn: manifest arguments validate dependency identities without reading their BIN payloads.
        Console.WriteLine("  reference-self-test <schema-fixture> [ep1-manifest ...]");
        // Reborn: external-link checks create only tiny test manifests in the specified artifact directory.
        Console.WriteLine("  external-link-self-test <output-directory> [ep1-manifest ...]");
        Console.WriteLine("  asset-bytes <manifest-or-big> <bin-or-big> <type-name> [--entry <manifest-entry>] [--bin-entry <bin-entry>] [--asset <full-name>] [--find-u32 <hex>] [--offset <decimal-or-hex>] [--count <decimal-or-hex>] [--relo <relo-or-big>] [--relo-entry <BIG entry>] [--imp <imp-or-big>] [--imp-entry <BIG entry>]");
        Console.WriteLine("  hash <text> [additional-text ...]");
        // Reborn: inspect only manifest metadata; BIN payloads and compiler output remain untouched.
        Console.WriteLine("  type-audit <ep1-manifest ...> [--json]");
        // Reborn: optional game metadata triggers a single bounded golden-asset comparison.
        Console.WriteLine("  armor-token-self-test <output-directory> [ep1-static-or-worldbuilder-manifest]");
        // Reborn: profile verification performs no production manifest emission.
        Console.WriteLine("  ep1-armor-profile-self-test");
        // Reborn: explicitly document the bounded variable build and its required stock baseline.
        Console.WriteLine("  armor-authored-build <standalone-xml> <new-output-directory> <ep1-static-manifest>");
        Console.WriteLine("  armor-authored-build-self-test <new-output-directory> <ep1-static-manifest>");
        // Reborn: optional stock input proves the ConYard baseline; all generated override output stays isolated.
        Console.WriteLine("  ep1-armor-document-self-test <output-directory> [ep1-static-manifest]");
        // Reborn: pair commands are separately admitted diagnostics/builds, never general multi-asset production switches.
        Console.WriteLine("  armor-pair-document-self-test <output-directory> <ep1-static-manifest>");
        Console.WriteLine("  armor-pair-authoring-preflight <xml> <output-directory>");
        Console.WriteLine("  armor-pair-authored-build <xml> <output-directory> <ep1-static-manifest>");
        Console.WriteLine("  armor-pair-authored-self-test <xml> <output-directory> <ep1-static-manifest>");
        // Reborn: prepare or verify only the isolated candidate, never launch a game.
        Console.WriteLine("  armor-trial-prepare <conyard-package.big> <new-output-directory>");
        Console.WriteLine("  armor-trial-controls <conyard-package.big> <owned-output-directory>");
        // Reborn: default-reader candidate preparation is a separate offline experiment, never a runtime switch.
        Console.WriteLine("  armor-default-trial-prepare <conyard-package.big> <new-output-directory>");
        Console.WriteLine("  armor-default-trial-controls <conyard-package.big> <owned-output-directory>");
        // Reborn: admit only a GUN-only ConYard input snapshot, not arbitrary SDK assets.
        Console.WriteLine("  armor-authoring-input-self-test");
        Console.WriteLine("  armor-general-authored-build <one-armor.xml> <new-output-directory>");
        Console.WriteLine("  armor-general-set-build <armor-declaration.xml> <new-output-directory>");
        Console.WriteLine("  armor-source-build <source-root> <entry.xml> <new-output-directory>");
        Console.WriteLine("  armor-source-preflight <source-root> <entry.xml> <absent-output-directory>");
        Console.WriteLine("  armor-source-self-test <new-output-directory>");
        Console.WriteLine("  armor-general-set-self-test <new-output-directory>");
        Console.WriteLine("  armor-general-authored-self-test <new-output-directory>");
        Console.WriteLine("  armor-authoring-preflight <standalone-conyard.xml> <new-output-directory>");
    }

    private sealed record TypeFingerprint(uint TypeId, uint TypeHash, uint? Tokenized);
}
