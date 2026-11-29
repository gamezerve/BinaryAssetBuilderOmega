using System.Buffers.Binary;
using System.Diagnostics;
using System.Globalization;

namespace BinaryAssetBuilder.ManifestInspector;

// Reborn: run the user-selected sndconvert out of process and feed its PC SND through the normal AudioFile validator.
internal static class Ep1ExternalAudioEncoder
{
    internal const string EnvironmentKey = "REBORN_EXTERNAL_AUDIO_ENCODER";

    //-------------------------------------------------------------------------------------------------
    /** Reborn: prefer an explicit choice, then the package-local default. Never find an encoder via PATH. */
    //-------------------------------------------------------------------------------------------------
    internal static string? ResolveExecutable()
    {
        string? configured = Environment.GetEnvironmentVariable(EnvironmentKey);
        if (!string.IsNullOrEmpty(configured)) return configured;
        string bundled = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "audio", "sndconvert.exe"));
        return File.Exists(bundled) ? bundled : null;
    }

    //-------------------------------------------------------------------------------------------------
    /** Reborn: honor the authored codec, sample rate, quality and play location without shell parsing or modifying source WAVs. */
    //-------------------------------------------------------------------------------------------------
    internal static Ep1AudioFileCompiler.Encoded Encode(string executable, string job, Ep1AudioFileCompiler.Request request, Ep1AudioFileCompiler.Wave wave)
    {
        if (!Path.IsPathFullyQualified(executable) || !Path.GetExtension(executable).Equals(".exe", StringComparison.OrdinalIgnoreCase)
            || !File.Exists(executable))
            throw new InvalidDataException("Configured external audio encoder was not found or is not an executable. Choose sndconvert.exe in BuildStudio > Audio Encoder.");

        string stem = Path.GetFileNameWithoutExtension(request.Input) + "-external";
        string codec = request.Codec switch { 1 => "-s16b_int", 29 => "-xas_int", 31 => "-ealayer3pcm_int", _ => throw new InvalidDataException("Unsupported external WAV codec.") };
        var start = new ProcessStartInfo(executable)
        {
            WorkingDirectory = job, UseShellExecute = false, CreateNoWindow = true,
            RedirectStandardError = true, RedirectStandardOutput = true
        };
        // Reborn: the executable receives relative ASCII job filenames, even if the SDK path contains non-ANSI characters.
        foreach (var arg in new[] { "-in", request.Input, "-out", stem, "-sndplayer", codec, "-playloc", request.Streamed ? "stream" : "ram" })
            start.ArgumentList.Add(arg);
        if (request.Codec == 31)
        {
            start.ArgumentList.Add("-vbr");
            start.ArgumentList.Add(request.Quality.ToString(CultureInfo.InvariantCulture));
        }
        if (request.Rate != wave.Rate)
        {
            start.ArgumentList.Add("-rs");
            start.ArgumentList.Add(request.Rate.ToString(CultureInfo.InvariantCulture));
        }
        using var process = Process.Start(start) ?? throw new InvalidDataException("External audio encoder could not start.");
        var standardError = process.StandardError.ReadToEndAsync();
        var standardOutput = process.StandardOutput.ReadToEndAsync();
        int timeout = checked((int)Math.Min(300000, 30000 + (double)wave.Samples / wave.Rate * wave.Channels * 1000));
        if (!process.WaitForExit(timeout))
        {
            process.Kill(true);
            process.WaitForExit();
            throw new InvalidDataException("External audio encoder timed out.");
        }
        string snr = Path.Combine(job, stem + ".snr"), sns = Path.Combine(job, stem + ".sns");
        if (process.ExitCode != 0 || !File.Exists(snr) || (request.Streamed && !File.Exists(sns)))
        {
            string detail = standardError.GetAwaiter().GetResult() + standardOutput.GetAwaiter().GetResult();
            throw new InvalidDataException("sndconvert failed to produce the requested PC SND files (exit " + process.ExitCode + "). " + detail[..Math.Min(2048, detail.Length)].Trim());
        }

        byte[] header = new byte[8];
        using (var input = File.OpenRead(snr))
        {
            input.ReadExactly(header);
            if (request.Streamed && input.Length != header.Length)
                throw new InvalidDataException("Streamed SNR must contain only its eight-byte header.");
        }
        uint sampleWord = BinaryPrimitives.ReadUInt32BigEndian(header.AsSpan(4));
        int samples = (int)(sampleWord & 0x3FFFFFFFu);
        int rate = BinaryPrimitives.ReadUInt16BigEndian(header.AsSpan(2));
        byte channels = (byte)((header[1] >> 2) + 1);
        var tag = request.Codec switch { 1 => 2, 29 => 4, 31 => 6, _ => -1 };
        if (header[0] != tag || (header[1] & 3) != 0 || sampleWord >> 30 != (request.Streamed ? 1u : 0u))
            throw new InvalidDataException("sndconvert output codec or play location differs from the requested AudioFile settings.");

        // Reborn: retain the PC header inline only for streaming; RAM carries the full SNR in CDATA.
        return new(request.Name, stem + (request.Streamed ? ".sns" : ".snr"), samples, rate, channels, request.Streamed ? header : Array.Empty<byte>());
    }
}
