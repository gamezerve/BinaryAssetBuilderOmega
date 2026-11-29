using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.Schema;
using BinaryAssetBuilder.XmlCompiler;
using Relo;
using SageBinaryData;

namespace BinaryAssetBuilder.ManifestInspector;

internal static class MissileUpdateContract
{
    //-------------------------------------------------------------------------------------------------
    /** Reborn: qualify the allocation and tail independently of the authored source and compose the linked EP1 metadata. */
    //-------------------------------------------------------------------------------------------------
    internal static Chunk Verify(XmlElement element, Chunk native, XmlSchemaSet schemas, AssetId[] references)
    {
        var type = typeof(Ep1MissileUpdateModuleData);
        if (Marshal.SizeOf<Ep1BezierProjectileBehaviorModuleData>() != 0x100 ||
            Marshal.SizeOf<Ep1MissileUpdateModuleData>() != 0x118 ||
            Marshal.OffsetOf(type, nameof(Ep1MissileUpdateModuleData.FuelLifetime)).ToInt32() != 0x100 ||
            Marshal.OffsetOf(type, nameof(Ep1MissileUpdateModuleData.IgnitionFX)).ToInt32() != 0x110 ||
            Marshal.OffsetOf(type, nameof(Ep1MissileUpdateModuleData.DetonateOnNoFuel)).ToInt32() != 0x114)
            throw new InvalidDataException("EP1 retail MissileUpdate layout differs.");

        SchemaNativeContract.Verify(element, type, Ep1MissileUpdateModuleData.WireTypeId, native, references);
        return Ep1BehaviorMetadataTokenizer.Tokenize(native, schemas, nameof(MissileUpdateModuleData), type);
    }
}
