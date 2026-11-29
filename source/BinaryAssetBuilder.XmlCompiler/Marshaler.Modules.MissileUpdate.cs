using Relo;
using SageBinaryData;

public static partial class Marshaler
{
    //-------------------------------------------------------------------------------------------------
    /** Reborn: serialize the EP1 flight, ignition and fuel fields over its reviewed Bézier base. */
    //-------------------------------------------------------------------------------------------------
    public static unsafe void Marshal(Node node, Ep1MissileUpdateModuleData* target, Tracker state)
    {
        Marshal(node, &target->Base, state);
        Marshal(node.GetAttributeValue(nameof(Ep1MissileUpdateModuleData.FuelLifetime), "0s"), &target->FuelLifetime, state);
        Marshal(node.GetAttributeValue(nameof(Ep1MissileUpdateModuleData.IgnitionDelay), "0s"), &target->IgnitionDelay, state);
        Marshal(node.GetAttributeValue(nameof(Ep1MissileUpdateModuleData.DistanceToTravelBeforeTurning), "0.0"), &target->DistanceToTravelBeforeTurning, state);
        Marshal(node.GetAttributeValue(nameof(Ep1MissileUpdateModuleData.DistanceToTargetBeforeDiving), "0"), &target->DistanceToTargetBeforeDiving, state);
        Marshal(node.GetAttributeValue(nameof(Ep1MissileUpdateModuleData.IgnitionFX), null), &target->IgnitionFX, state);
        Marshal(node.GetAttributeValue(nameof(Ep1MissileUpdateModuleData.DetonateOnNoFuel), "false"), &target->DetonateOnNoFuel, state);
    }

    public static unsafe void Marshal(Node node, MissileUpdateModuleData* objT, Tracker state)
    {
        if (node is null)
        {
            return;
        }
        Marshal(node.GetAttributeValue(nameof(MissileUpdateModuleData.FuelLifetime), "0s"), &objT->FuelLifetime, state);
        Marshal(node.GetAttributeValue(nameof(MissileUpdateModuleData.IgnitionDelay), "0s"), &objT->IgnitionDelay, state);
        Marshal(node.GetAttributeValue(nameof(MissileUpdateModuleData.DistanceToTravelBeforeTurning), "0.0"), &objT->DistanceToTravelBeforeTurning, state);
        Marshal(node.GetAttributeValue(nameof(MissileUpdateModuleData.DistanceToTargetBeforeDiving), "0"), &objT->DistanceToTargetBeforeDiving, state);
        Marshal(node.GetAttributeValue(nameof(MissileUpdateModuleData.IgnitionFX), null), &objT->IgnitionFX, state);
        Marshal(node.GetAttributeValue(nameof(MissileUpdateModuleData.DetonateOnNoFuel), "false"), &objT->DetonateOnNoFuel, state);
        Marshal(node.GetAttributeValue(nameof(MissileUpdateModuleData.ExhaustTemplate), null), &objT->ExhaustTemplate, state);
        Marshal(node, (BezierProjectileBehaviorModuleData*)objT, state);
    }
}
