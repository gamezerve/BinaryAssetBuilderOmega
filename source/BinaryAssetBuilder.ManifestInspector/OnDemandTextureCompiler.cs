
using System.Buffers.Binary;
using System.Xml;
using Relo;

namespace BinaryAssetBuilder.ManifestInspector;

internal static class OnDemandTextureCompiler
{
    internal static Chunk Compile(XmlElement source, byte[] payload, string path)
    {
        if (source.LocalName != "OnDemandTexture")
            throw new InvalidDataException("Expected OnDemandTexture.");

        if (!path.EndsWith(".dds", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("OnDemandTexture currently requires a precompiled DDS.");

        var info = Ep1DdsTexture.Inspect(payload, path);

        if (source.GetAttribute("OutputFormat") != info.Format)
            throw new InvalidDataException("OnDemandTexture DDS format mismatch: " + path);
        if (source.GetAttribute("Type") != info.Kind)
            throw SdkXmlDiagnostics.At(new InvalidDataException(
                "OnDemandTexture Type differs from DDS kind " + info.Kind + ": " + path), source.GetAttributeNode("Type"));

        // Reborn: the retail eight-byte record stores the EP1 TextureType enum at +0x04.
        uint type = info.Kind switch
        {
            "StandardTexture" => 0,
            "VolumeTexture" => 1,
            "CubeTexture" => 2,
            _ => throw new InvalidDataException("Unknown OnDemandTexture DDS kind: " + path)
        };
        var instance = new byte[8];
        BinaryPrimitives.WriteUInt32LittleEndian(instance.AsSpan(4), type);
        return new Chunk
        {
            InstanceBuffer = instance,
            RelocationBuffer = Array.Empty<byte>(),
            ImportsBuffer = Array.Empty<byte>()
        };
    }
}
