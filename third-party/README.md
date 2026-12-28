# Third-party software in the releases

The licenses are in this folder, and in `UchMorePlayers.licenses.txt` in a release.

| Part | In the main zip | In the BepInEx zip | License |
| --- | --- | --- | --- |
| [Unity Doorstop 4.6.0](https://github.com/NeighTools/UnityDoorstop/tree/v4.6.0) | `winhttp.dll` | `winhttp.dll` | LGPL 2.1 |
| [MonoMod](https://github.com/MonoMod/MonoMod) | Merged into `UchMorePlayers.dll` | `BepInEx/core/MonoMod.*.dll` | MIT |
| [Mono.Cecil](https://github.com/jbevain/cecil) | Merged into `UchMorePlayers.dll` | `BepInEx/core/Mono.Cecil*.dll` | MIT |
| [BepInEx 5.4.23.6](https://github.com/BepInEx/BepInEx/tree/v5.4.23.6) | | `BepInEx/core/BepInEx*.dll` | MIT |
| [HarmonyX](https://github.com/BepInEx/HarmonyX) | | `BepInEx/core/*Harmony*.dll` | MIT |
| [Harmony](https://github.com/pardeike/Harmony), the basis of HarmonyX | | `BepInEx/core/*Harmony*.dll` | MIT |

`winhttp.dll` and the files in `BepInEx/core` are as [the BepInEx release](https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.6) has them.
