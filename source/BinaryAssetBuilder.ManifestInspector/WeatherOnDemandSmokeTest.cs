using System.Buffers.Binary;
using System.Xml;

namespace BinaryAssetBuilder.ManifestInspector;

internal static class WeatherOnDemandSmokeTest
{
    //-------------------------------------------------------------------------------------------------
    /** Reborn: check the Cloud pointers and the OnDemandTexture metadata separately from runtime texture loading. */
    //-------------------------------------------------------------------------------------------------
    internal static void Run()
    {
        Require(Read(WeatherCompiler.Compile(Element("Weather", "")).InstanceBuffer, 12) == 0,
            "Omitted Cloud must retain a null outer pointer.");
        const string size = "<CloudTextureSize x='660' y='540'/>";
        const string velocity = "<CloudOffsetPerSecond x='-0.125' y='0.25'/>";
        foreach (string body in new[] { "", size, velocity })
            Reject(() => WeatherCompiler.Compile(Element("Weather", "<Cloud>" + body + "</Cloud>")),
                "Weather Cloud requires both");

        var full = WeatherCompiler.Compile(Element("Weather", "<Cloud>" + size + velocity + "</Cloud>"));
        int cloud = checked((int)Read(full.InstanceBuffer, 12));
        int sizeAt = checked((int)Read(full.InstanceBuffer, cloud));
        int speedAt = checked((int)Read(full.InstanceBuffer, cloud + 4));
        Require(cloud >= 24 && sizeAt > cloud && speedAt > cloud &&
            Read(full.InstanceBuffer, sizeAt) == BitConverter.SingleToUInt32Bits(660) &&
            Read(full.InstanceBuffer, sizeAt + 4) == BitConverter.SingleToUInt32Bits(540) &&
            Read(full.InstanceBuffer, speedAt) == BitConverter.SingleToUInt32Bits(-0.125f) &&
            Read(full.InstanceBuffer, speedAt + 4) == BitConverter.SingleToUInt32Bits(0.25f) &&
            full.RelocationBuffer.Length == 16 && full.ImportsBuffer.Length == 0, "Cloud vector bytes or relocation count differ.");

        foreach (var (kind, caps, depth, length, value) in new[]
        {
            ("StandardTexture", 0u, 1, 8, 0u),
            ("VolumeTexture", 0x200000u, 2, 16, 1u),
            ("CubeTexture", 0xFE00u, 1, 48, 2u)
        })
        {
            byte[] dds = Ep1DdsTextureSmokeTest.Fixture("DXT1", 4, 4, 1, length, caps, depth);
            var texture = Element("OnDemandTexture", "", "OutputFormat='DXT1' Type='" + kind + "'");
            var output = OnDemandTextureCompiler.Compile(texture, dds, "fixture.dds");
            Require(output.InstanceBuffer.Length == 8 && Read(output.InstanceBuffer, 0) == 0 &&
                Read(output.InstanceBuffer, 4) == value && output.RelocationBuffer.Length == 0 &&
                output.ImportsBuffer.Length == 0, "OnDemandTexture kind metadata differs: " + kind);
            if (value != 0)
            {
                texture.SetAttribute("Type", "StandardTexture");
                Reject(() => OnDemandTextureCompiler.Compile(texture, dds, "fixture.dds"), "Type differs from DDS kind");
            }
        }
        Console.WriteLine("Reborn: EP1 Weather/OnDemandTexture checks passed.");
    }

    // Reborn: read offsets independently of the production marshaler.
    private static uint Read(byte[] bytes, int offset) => BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(offset));

    // Reborn: use the same asset namespace as an authored SDK asset.
    private static XmlElement Element(string type, string body, string attributes = "") =>
        SdkXmlDiagnostics.Parse(System.Text.Encoding.UTF8.GetBytes(
            "<" + type + " xmlns='uri:ea.com:eala:asset' " + attributes + ">" + body + "</" + type + ">")).DocumentElement!;

    // Reborn: a failure must identify the rejected property, not an unrelated compiler error.
    private static void Reject(Action action, string message)
    {
        try { action(); }
        catch (InvalidDataException error) when (error.Message.Contains(message, StringComparison.Ordinal)) { return; }
        throw new InvalidDataException("Expected diagnostic: " + message);
    }

    // Reborn: fail the command if a native field differs from its independently expected value.
    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidDataException(message);
    }
}
