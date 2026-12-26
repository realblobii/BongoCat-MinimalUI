# BongoCat-MinimalUI

A cosmetic MelonLoader mod for the native Linux version of Bongo Cat. A curved, outlined counter follows the cat. Click the gear to open the game's Settings tab. The menu fits above the cat when possible and moves below it near the top edge.

![Live counter at 1.25× cat scale](screenshots/counter.png)

## Compact tap counts

Counts through 9,999 stay exact. At 10,000, the counter switches to three significant digits using lowercase k, m and b. The decimal point stays consistent across locales. Rounding carries across units, so 999,500 displays as 1.00m.

| Taps | Display |
|---:|---:|
| 10,000 | 10.0k |
| 123,456 | 123k |
| 1,234,567 | 1.23m |
| 12,345,678 | 12.3m |
| 123,456,789 | 123m |
| 1,000,000,000 | 1.00b |

![In-game formatting examples with temporary display values](screenshots/formatting.jpg)

## Menu and settings

The gear sits three layout units lower and accepts clicks farther below its center. The inventory buttons share a solid backing that covers the gaps. Switching between top-level tabs keeps the panel size and hover area stable.

| Inventory | Settings |
|---|---|
| ![Inventory side strip](screenshots/inventory.png) | ![Settings grid](screenshots/settings.png) |


The seven native categories now sit in three columns above the settings controls. Quit and Restart share the last row with Other. Move the pointer straight from the gear to the panel, or diagonally to a category. An invisible area connects the cat and panel while the menu is open. This area receives pointer events, so close Settings to click the desktop underneath.

To upgrade from an earlier release, close the game and run `bash install.sh` from the extracted v1.2.0 release. Your preferences carry over.

## Compatibility

Tested with Steam AppID 3419430, game 1.1, Unity 6000.2.8f1 Mono x86-64, MelonLoader 0.7.5, X11, i3 and picom. The game must cover its selected monitor for the screen bounds to match that display. The installer leaves monitor selection and window manager rules alone.

**Runtime prerequisite for a fresh installation** — supply an unstripped Linux Unity Mono pair, `mscorlib.dll` and `System.dll`, from a compatible local installation you can use. The tested pair came from a native Linux Unity player. These files are excluded from the download. The stripped Bongo Cat copies and Windows versions do not work. Check the tested SHA-256 values with `sha256sum` if unsure.

| Library | Tested SHA-256 |
|---|---|
| mscorlib.dll | `79295380f6d0d93ccf3cd4b59dd002faf900fba78f3c2e90b3ffa2c55b91b7a4` |
| System.dll | `3806bcf55d8adee7fc7ca304fb35eb98151d1ebf582312705a09396cc1520ae4` |

## Installation

1. Close Bongo Cat. Install the .NET 8 runtime, curl, unzip and standard Linux command-line utilities.
2. Extract the [release ZIP](https://github.com/realblobii/BongoCat-MinimalUI/releases/latest) and open its directory in a terminal.
3. For a fresh install, run the following command with the path to the directory containing the two libraries.

```sh
MONO_MANAGED="/path/to/compatible/Managed" bash install.sh
```

The default game directory is `~/.local/share/Steam/steamapps/common/BongoCat`. Set `GAME_DIR` to override it. For an upgrade from this setup, run `bash install.sh`. Launch through Steam. Look for `Bound native counter and menu` in `MelonLoader/Latest.log`.

The installer downloads and verifies the [official Linux x64 MelonLoader archive](https://github.com/LavaGang/MelonLoader/releases/tag/v0.7.5), enables its Mono environment patches and configures a search path under `UserData/MonoLinux`. It adds the bootstrap beside the existing Preload.so in launch.sh. It backs up the launcher and original support module under `MinimalUI-backup-*`.

**Loader compatibility** — Bongo Cat strips Scene.name and Scene.buildIndex. The included SceneFix utility skips scene notifications in MelonLoader's Mono support module while retaining its update dispatcher. This affects other mods relying on those notifications. No game assembly is patched. If you have a custom launcher or another loader setup, review these changes before installing. With a compatible loader already running, copy only BongoCat-MinimalUI.dll to Mods.

## Preferences

Edit `UserData/MelonPreferences.cfg` under the game directory. Save in place for live reload. Restart if the editor replaces the file and the watcher misses it.

```toml
[MinimalUI]
Enabled = true
TextColor = "#FFFFFF"
OutlineColor = "#000000"
OutlineWidth = 3.0
FontSize = 32.0
CurveHeight = 12.0
CharacterSpacing = 3.0
CounterOffsetX = 0.0
CounterOffsetY = 5.0
ShowThousandsSeparator = true
ShowSettingsIcon = true
SettingsIconSize = 28.0
SettingsIconOutlineWidth = 3.0
TransparentBackground = true
FollowCatScale = true
SmartMenuPositioning = true
MenuScreenPadding = 12.0
MenuGap = 8.0
AutoHide = false
```

Positive offsets move the counter right and up. Spacing and size are measured before cat scaling. AutoHide adds proximity hiding to native visibility controls. MenuScreenPadding reserves screen space plus clearance for the close button. Extremely large UI scales can exceed the available screen area. Reduce UI scale if this happens.

## Build

Use a .NET SDK with .NET 8 targeting support. After configuring the loader and Linux runtime as above, run `./build.sh`. The result is `bin/Release/net472/BongoCat-MinimalUI.dll`. Running `./install.sh` from a source checkout also builds required tools on a fresh install. Run `dotnet run --project tools/CountTests` to check compact formatting. The precomputed glyph atlas is embedded into the mod. To regenerate it, run `python tools/atlas.py` with Pillow, NumPy and SciPy installed.

## Troubleshooting and rollback

- CharSet, BCrypt or CreateFileW errors indicate incompatible Mono libraries. Check the search path and library hashes.
- A missing Scene.get_buildIndex error indicates the loader support module needs the compatibility fix. Recheck after a loader update.
- If the counter disappears, check the game's auto-hide setting and the mod's Enabled preference.
- To uninstall, close the game and remove `Mods/BongoCat-MinimalUI.dll`. To revert an upgrade, restore the previous DLL from the backup directory.
- For complete rollback of a fresh installation, restore launch.sh from the first backup. If no other mods use them, remove the added MelonLoader directory, MelonLoader.Bootstrap.so, UserData/MonoLinux and generated UserData/Loader.cfg. Remove only the MinimalUI section from shared preferences. Keep Preload.so.

## In-game checks

These v1.0.0 corner tests show the earlier sidebar layout and spacing. In v1.1.0 the category buttons are inside the panel.

| Left | Right |
|---|---|
| ![Top left](screenshots/top-left.png) | ![Top right](screenshots/top-right.png) |
| ![Bottom left](screenshots/bottom-left.png) | ![Bottom right](screenshots/bottom-right.png) |

## Credits

Original code is licensed under [MIT](LICENSE). [Fredoka](https://github.com/google/fonts/tree/main/ofl/fredoka) and its rendered glyphs are covered by the [SIL Open Font License](assets/OFL.txt). Game artwork in screenshots belongs to its respective owners. This is an independent community project.
