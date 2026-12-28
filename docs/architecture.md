# Architecture

## How the mod gets in

The game is a Unity 2021.3 game that runs on Mono, so its code is plain .NET in `UltimateChickenHorse_Data/Managed/Assembly-CSharp.dll`. BepInEx starts with the game through `winhttp.dll`, loads the plugins in `BepInEx/plugins` before the first scene, and calls `Plugin.Awake`. That is the entry point. From there the mod changes methods in memory with MonoMod, which comes with BepInEx. No game file is modified.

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
| `MorePlayers` | `Plugin`, which puts the parts together; `Features`, one per part of the game; `Hooks`, the only code that knows MonoMod | GameRules |
| `MorePlayers.Harness` | A second plugin that plays the game and reports | MorePlayers |
| `MorePlayers.Tests` | Tests that run without the game | GameRules |

The build merges Core and GameRules into `UchMorePlayers.dll`, so the mod is one file.

A feature implements `IFeature` and gets what it needs through its constructor. It changes the game only through `IGameHooks`. If any feature throws while installing, `Plugin` disposes the hooks, which undoes all of them.

## Building without the game

The game's assemblies may not be shared, so the build server compiles against `stubs`: the names and signatures of the few members that the mod uses, without any code. `-p:UseGameStubs=true` selects them. Members that the mod only names with `nameof` have no parameters or result there.

`StubTests` compares the stubs with the installed game. When the mod starts to use another member of the game, the normal build works and the build with stubs fails until the member is added to `stubs`.

`scripts/New-Package.ps1` makes the zip of a release. `.github/workflows/release.yml` runs it on every push to `main`, after the tests that do not need the game. `Invoke-Harness.ps1 -Package <zip>` plays a release.

## After a game update

1. `dotnet test`. A renamed method is a compile error. `Rule_fits` shows methods whose constants moved, and `No_other_limit_of_four_is_left` lists new code with a 4 in it. Give a real limit a rule; add anything else to `ReviewedMethods.txt`.
2. Run `New-Sandbox.ps1` again, then the harness on all levels, and look at the screenshots.
