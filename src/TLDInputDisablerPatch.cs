using MelonLoader;
using UnityEngine;
using Il2Cpp;
using UnityExplorer.UI;

namespace UnityEplorer
{
    // This patch tells The Long Dark's game engine to allow the mouse pointer
    // when UnityExplorer UI is open. Works in conjunction with UniverseLib's
    // cursor management to prevent cursor flashing.
    [HarmonyLib.HarmonyPatch(typeof(InterfaceManager), "ShouldEnableMousePointer")]
    public class CursorPatch
    {
        public static void Postfix(InterfaceManager __instance, ref bool __result)
        {
            if (TLDInputDisabler.isLocked && UIManager.ShowMenu)
            {
                __result = true;
            }
        }
    }
}
