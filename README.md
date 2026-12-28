# UCH More Players

A mod that raises the player limit of [Ultimate Chicken Horse](https://store.steampowered.com/app/386940/) from 4 to as many as 8. Written against game version 1.13.13.

Every player picks an item from the party box, places it, runs, and gets a line on the scoreboard, in every level.

## Install

Download one of the two zips from the [latest release](https://github.com/ChristopherVR/chicken-horse-8-player/releases/latest). The mod in them is the same.

| Zip | For |
| --- | --- |
| `UchMorePlayers-<version>.zip` | Most players. One folder and two files, and nothing else to install. |
| `UchMorePlayers-BepInEx-<version>.zip` | Players who use other mods for [BepInEx](https://github.com/BepInEx/BepInEx). Includes BepInEx. |

1. Open the game folder. In Steam: right-click the game, **Manage**, **Browse local files**.
2. Unpack everything in the zip into it, so that `winhttp.dll` is next to `UltimateChickenHorse.exe`.
3. Start the game.

Updating works the same way and keeps your settings. If you already have BepInEx, you only need the `BepInEx/plugins/MorePlayers` folder from the BepInEx zip.

Use one edition at a time. The first zip replaces the `winhttp.dll` and `doorstop_config.ini` of BepInEx, so other BepInEx mods no longer start.

To remove the mod, delete the files that came from the zip.

If a virus scanner objects, do not turn it off. Check that the zip comes from the releases page here, and [open an issue](https://github.com/ChristopherVR/chicken-horse-8-player/issues) with the name of the file and the warning. Version 0.1.4 of the main zip was reported as `Wacatac.B!ml`; use a newer one.

## Settings

The game makes the settings file when it first starts with the mod. Restart the game after a change.

| Edition | Settings | Log |
| --- | --- | --- |
| Main | `UchMorePlayers/UchMorePlayers.cfg` | `UchMorePlayers/UchMorePlayers.log` |
| BepInEx | `BepInEx/config/christophervr.uch.moreplayers.cfg` | `BepInEx/LogOutput.log` |

| Setting | Values | Default |
| --- | --- | --- |
| `MaxPlayers` | 4 to 8. 4 leaves the game untouched. | 8 |

## Limits

- **Online play above 4 is untested.** Everyone needs the mod with the same `MaxPlayers`; other players do not see the lobby. The developer's relay servers may refuse more than 4 players.
- **More than 4 Xbox controllers** may need another connection or driver: Windows' XInput supports 4. Players can also share a controller from the couch in the treehouse.
- Challenge mode screens are extended but have not been tested with more than 4 players.
- If a game update changes code that the mod relies on, the mod switches itself off and the game stays at 4 players. The reason is in the log.

## Development

Needs the .NET 10 SDK or newer, PowerShell 7 and the game. If the game is not in the default Steam folder, copy `Local.props.example` to `Local.props` and set the path.

```powershell
dotnet test                                                # Rules against the installed game, without starting it
./scripts/New-Sandbox.ps1                                  # Once: a separate copy of the game to test in
./scripts/Invoke-Harness.ps1 -Levels FARM,PIER             # Play two levels with 8 virtual gamepads
./scripts/Invoke-Harness.ps1 -Levels All -Instances 5      # Every level, five games side by side
./scripts/Invoke-Harness.ps1 -Edition BepInEx              # The BepInEx edition instead of the main one
./scripts/Invoke-Harness.ps1 -Players 4 -MaxPlayers 4      # The untouched game, as a baseline
./scripts/Install-Mod.ps1                                  # Put your own build in the game
```

The harness writes a report and screenshots to `.sandbox/results`. It only runs in the sandbox, which has its own save folder, so your saves and achievements stay as they are.

See [docs/architecture.md](docs/architecture.md) for how the mod works.

All work goes straight to `main`, and every push to `main` publishes a release. The build server does not have the game, so run `dotnet test` and the harness before you push.

This is a fan project. It is not made or supported by Clever Endeavour Games, and contains no files from the game. [third-party](third-party/README.md) lists the other software in a release.
