# UnityExplorerTLD - Cursor Management Fix

## Version 1.1.1 (Latest)

### What's Fixed
Fixed cursor flashing in UnityExplorer UI that occurred after the v1.1.0 update.

### The Problem
After fixing the gameplay cursor visibility issue in v1.1.0, the cursor would flash when the UnityExplorer UI was open. This was caused by disabling the `CursorPatch` that tells The Long Dark's game engine to allow the mouse pointer.

### Root Cause
The `CursorPatch` in `TLDInputDisablerPatch.cs` was disabled in v1.1.0, removing the patch that tells The Long Dark's `InterfaceManager.ShouldEnableMousePointer()` to allow the cursor when UnityExplorer is open. This caused:
- UniverseLib trying to show the cursor (correct)
- The Long Dark game engine trying to hide it (game's normal behavior)
- They were fighting each other → flashing cursor

### The Fix
Re-enabled `CursorPatch` at `src/TLDInputDisablerPatch.cs`. This patch works **in conjunction** with UniverseLib's fix:
- UniverseLib manages the Unity cursor API (`Cursor.visible`, `Cursor.lockState`)
- CursorPatch tells The Long Dark's game-specific `InterfaceManager` to allow the cursor when UE UI is open
- Together they prevent conflicts

### Changes
- `src/TLDInputDisablerPatch.cs` - Re-enabled CursorPatch with clarifying comments
- `src/ExplorerCore.cs` - Version bumped to 1.1.1

---

## Version 1.1.0

### What's Fixed
Fixed issue where the mouse cursor remained visible during gameplay even when UnityExplorer UI was not displayed.

### The Problem
After game updates, the cursor would remain visible during gameplay immediately after loading, before UnityExplorer UI was opened. This interfered with normal gameplay in The Long Dark.

### Root Cause
Two issues in UniverseLib's `CursorUnlocker.cs`:
1. The coroutine was updating cursor state even when no UI was showing due to the `|| !EventSystemHelper.lastEventSystem` condition
2. When no UI was locked, it was restoring a "last cursor state" that could be visible

### The Fix
Updated UniverseLib to v2.0.1 with cursor management fixes:
- Only update cursor when UI is actually showing
- Only restore cursor state when closing UI
- Don't touch cursor at all when no UI is active - let game manage it

### Changes
- `lib/net6/UniverseLib.IL2CPP.Interop.ML.dll` - Updated to v2.0.1 with cursor fix
- `src/Config/ConfigManager.cs` - Force_Unlock_Mouse default changed to false
- `src/ExplorerCore.cs` - Version bumped to 1.1.0
- `src/UnityExplorer.csproj` - Dependency paths updated to relative paths

---

## Testing

Verified in The Long Dark v2.44 with:
- MelonLoader v0.6.6
- Il2CppInterop v1.4.6

Results:
- ✅ Cursor properly hidden during gameplay
- ✅ Cursor appears correctly when opening UnityExplorer UI (F7)
- ✅ Cursor hides correctly when closing UnityExplorer UI
- ✅ No "fighting", flashing, or gradual transitions

## Installation

1. Download `UnityExplorerTLD_v1.1.1.zip` from releases
2. Extract the zip file
3. Copy the `Mods` folder to your game's MelonLoader directory
4. Copy the `UserLibs` folder to your game's MelonLoader directory
5. Press F7 in-game to toggle UnityExplorer

**Package Contents:**
- `Mods/UnityExplorerTLD.dll` - Main mod file (v1.1.1)
- `UserLibs/UniverseLib.IL2CPP.Interop.ML.dll` - Fixed UniverseLib v2.0.1
- `UserLibs/mcs.dll` - Required dependency

---

**Note**: This release includes fixes to the upstream UniverseLib library (v2.0.1).
