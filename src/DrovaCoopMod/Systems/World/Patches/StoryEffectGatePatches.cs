using Il2CppDrova.GlobalVarSystem;

namespace DrovaCoopMod.Systems.World.Patches
{
    /// <summary>Harmony entry points of <see cref="StoryEffectGate"/>.</summary>
    internal static class StoryEffectGatePatches
    {
        /// <summary>
        /// Does what the game's listener does, so that one never runs behind the hook. It starts with a short jump, see
        /// <see cref="AnyPlayerReachPatches"/>.
        /// </summary>
        internal static bool SkipWhileSuppressed(GlobalObserverBhvr_ChangePlayerInventory __instance, bool arg0)
        {
            if (StoryEffectGate.SkipWhileSuppressed() && arg0) __instance.Trigger();
            return false;
        }
    }
}
