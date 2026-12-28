# Architecture

## How the mod gets in

The game is a Unity 2021.3 game that runs on Mono, so its code is plain .NET in `UltimateChickenHorse_Data/Managed/Assembly-CSharp.dll`. The game has no support for mods, so something has to start one from outside. In both editions that is `winhttp.dll` ([Unity Doorstop](https://github.com/NeighTools/UnityDoorstop)): Windows loads it with the game, and it runs the .NET assembly named in `doorstop_config.ini`.

| Edition | Doorstop runs | Entry point |
| --- | --- | --- |
| Standalone, the main one | `UchMorePlayers/UchMorePlayers.dll` | `Doorstop.Entrypoint.Start`. That is before Unity works, so `EngineStart` hooks a method that the engine calls just before the first scene, and starts the mod there. |
| BepInEx | BepInEx, which loads `BepInEx/plugins` | `Plugin.Awake` |

Both only provide a log and the settings, and then call `Mod.Start`. From there the mod changes methods in memory with MonoMod. No game file is modified.

## Where the limit of 4 is

| Kind | Example | Changed by |
| --- | --- | --- |
| Constants in code | `new bool[4]`, `playerNumber > 4` | A `ConstantRule` in `MorePlayers.GameRules` |
| Arrays saved in scenes and prefabs | Labels in the treehouse, rows on the scoreboard | A feature that copies the existing objects |
| Settings | `GameSettings.MaxPlayers`, player colours | `SettingsFeature`, `LobbyFeature` |

## Projects

| Project | Contents | Depends on |
| --- | --- | --- |
| `MorePlayers.Core` | The limit, rules and how they rewrite code, layout sums | Mono.Cecil |
| `MorePlayers.GameRules` | The list of constants, one `RuleSet` per area | Core, and the game for `nameof` only |
| `MorePlayers` | `Mod`, which puts the parts together; `Features`, one per part of the game; `Hooks`, the only code that changes the game | GameRules, MonoMod |
| `MorePlayers.Standalone` | Starts the mod without a mod loader | MorePlayers |
| `MorePlayers.BepInEx` | Starts the mod as a BepInEx plugin | MorePlayers, BepInEx |
| `MorePlayers.Harness` | Plays the game and reports, with either edition | MorePlayers.Standalone |
| `MorePlayers.Tests` | Tests that run without the game | GameRules |

`src/Edition.props` and `src/Edition.targets` merge the mod's own projects into one `UchMorePlayers.dll`. Standalone also ships MonoMod and Mono.Cecil, which BepInEx otherwise provides. They stay separate files, exactly as published: merged into the mod, Microsoft Defender reported the result as `Wacatac.B!ml`.

A feature implements `IFeature` and gets what it needs through its constructor. It changes the game only through `IGameHooks`. If any feature throws while installing, `Mod` disposes the hooks, which undoes all of them.

## Building without the game

The game's assemblies may not be shared, so the build server compiles against `stubs`: the names and signatures of the few members that the mod uses, without any code. `-p:UseGameStubs=true` selects them. Members that the mod only names with `nameof` have no parameters or result there.

`StubTests` compares the stubs with the installed game. When the mod starts to use another member of the game, the normal build works and the build with stubs fails until the member is added to `stubs`.

`scripts/New-Package.ps1` makes the zips of a release. `.github/workflows/release.yml` runs it on every push to `main`, after the tests that do not need the game. `Invoke-Harness.ps1` always plays a zip: a new one, or a release with `-Package <zip>`.

## After a game update

1. `dotnet test`. A renamed method is a compile error. `Rule_fits` shows methods whose constants moved, and `No_other_limit_of_four_is_left` lists new code with a 4 in it. Give a real limit a rule; add anything else to `ReviewedMethods.txt`.
2. Run `New-Sandbox.ps1` again, then the harness on all levels, and look at the screenshots.
