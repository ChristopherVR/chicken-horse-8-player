# UCH More Players

A mod that raises the player limit of [Ultimate Chicken Horse](https://store.steampowered.com/app/386940/) from 4 to as many as 8. Written against game version 1.13.13.

Every player picks an item from the party box, places it, runs, and gets a line on the scoreboard, in every level.

## Install

1. Download `UchMorePlayers-<version>.zip` from the [latest release](https://github.com/ChristopherVR/chicken-horse-8-player/releases/latest).
2. Unpack it into the game folder, next to `UltimateChickenHorse.exe`. In Steam: right-click the game, **Manage**, **Browse local files**.
3. Start the game.

The zip has everything, including the mod loader [BepInEx](https://github.com/BepInEx/BepInEx). Updating works the same way and keeps your settings.

To remove the mod, delete `BepInEx/plugins/MorePlayers`. If you have no other mods, you can also delete the `BepInEx` folder, `winhttp.dll`, `doorstop_config.ini` and `.doorstop_version`.

To install your own build into a game that already has BepInEx, run `./scripts/Install-Mod.ps1` (add `-GameDir` if the game is not in the default Steam folder).

## Settings

`BepInEx/config/christophervr.uch.moreplayers.cfg`, created when the game first starts with the mod:

| Setting | Values | Default |
| --- | --- | --- |
| `MaxPlayers` | 4 to 8. 4 leaves the game untouched. | 8 |

Restart the game after a change.

## Limits

- **Online play above 4 is untested.** Everyone needs the mod with the same `MaxPlayers`; other players do not see the lobby. The developer's relay servers may refuse more than 4 players.
- **More than 4 Xbox controllers** may need another connection or driver: Windows' XInput supports 4. Players can also share a controller from the couch in the treehouse.
- Challenge mode screens are extended but have not been tested with more than 4 players.
- If a game update changes code that the mod relies on, the mod switches itself off and the game stays at 4 players. The reason is in `BepInEx/LogOutput.log`.

## Development

Needs the .NET 10 SDK or newer, PowerShell 7 and the game. If the game is not in the default Steam folder, copy `Local.props.example` to `Local.props` and set the path.

```powershell
dotnet test                                                # Rules against the installed game, without starting it
./scripts/New-Sandbox.ps1                                  # Once: a separate copy of the game to test in
./scripts/Invoke-Harness.ps1 -Levels FARM,PIER             # Play two levels with 8 virtual gamepads
./scripts/Invoke-Harness.ps1 -Levels All -Instances 5      # Every level, five games side by side
./scripts/Invoke-Harness.ps1 -Players 4 -MaxPlayers 4      # The untouched game, as a baseline
```

The harness writes a report and screenshots to `.sandbox/results`. It only runs in the sandbox, which has its own save folder, so your saves and achievements stay as they are.

See [docs/architecture.md](docs/architecture.md) for how the mod works.

All work goes straight to `main`, and every push to `main` publishes a release. The build server does not have the game, so run `dotnet test` and the harness before you push.

This is a fan project. It is not made or supported by Clever Endeavour Games, and contains no files from the game. [third-party](third-party/README.md) lists the other software in a release.
