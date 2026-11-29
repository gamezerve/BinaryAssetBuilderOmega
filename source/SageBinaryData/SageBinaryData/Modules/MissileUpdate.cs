using Relo;
using System.Runtime.InteropServices;

namespace SageBinaryData;

[StructLayout(LayoutKind.Sequential)]
public struct MissileUpdateModuleData
{
    public BezierProjectileBehaviorModuleData Base;
    public Time FuelLifetime;
    public Time IgnitionDelay;
    public float DistanceToTravelBeforeTurning;
    public float DistanceToTargetBeforeDiving;
    public AssetReference<FXList> IgnitionFX;
    public AssetReference<FXParticleSystemTemplate> ExhaustTemplate;
    public SageBool DetonateOnNoFuel;
}

// Reborn: Uprising has a 0x100-byte Bézier base and no legacy ExhaustTemplate slot.
[StructLayout(LayoutKind.Sequential)]
public struct Ep1MissileUpdateModuleData
{
    public const uint WireTypeId = 0x91840787u;
    public Ep1BezierProjectileBehaviorModuleData Base;
    public Time FuelLifetime;
    public Time IgnitionDelay;
    public float DistanceToTravelBeforeTurning;
    public float DistanceToTargetBeforeDiving;
    public AssetReference<FXList> IgnitionFX;
    public SageBool DetonateOnNoFuel;
}
