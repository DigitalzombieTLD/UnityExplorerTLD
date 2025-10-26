using MelonLoader;
using UnityEngine;
using Il2Cpp;
using UnityExplorer.UI;

namespace UnityEplorer
{
    // Patch disabled - root cause fixed in UniverseLib (CursorUnlocker.cs)
    // UniverseLib now only touches cursor when a UI is actually showing
    /*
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
    */
}
