# BongoCat-MinimalUI

A free cosmetic mod for Bongo Cat on native Linux. The outlined tap counter follows your cat and scales with it. Counts stay exact through 9,999, then shorten to `10.0k`, `123k`, `1.23m` or `2.15b`. Only the display changes.

![Bongo Cat with a curved counter and settings gear](screenshots/counter.png)

## Using the menu

Click the gear to open Settings. The panel stays on the cat’s monitor and moves below the cat when space is tight. You can cross the gaps between buttons without closing the menu. Close it to click the desktop underneath.

The usual shortcuts sit at the bottom left. **Quit** and **Restart** are at the bottom right on every tab.

| Settings | Inventory |
|---|---|
| ![Settings categories and footer](screenshots/settings.png) | ![Inventory with continuous side tabs](screenshots/inventory.png) |

## Install or update

[Download the latest Linux x64 ZIP](https://github.com/realblobii/BongoCat-MinimalUI/releases/latest) · [Release history](CHANGELOG.md)

Close Bongo Cat, extract the ZIP and open its folder in a terminal.

**Updating an existing MinimalUI installation?** Run `bash install.sh` and launch through Steam. Your preferences carry over.

**First install** requires the .NET 8 runtime, curl, unzip and two compatible, unstripped Linux Unity Mono libraries, `mscorlib.dll` and `System.dll`. Supply these from a local installation you can use. They are excluded from the ZIP. The copies bundled with Bongo Cat are stripped and will not work.

```sh
MONO_MANAGED="/path/to/compatible/Managed" bash install.sh
```

The default game directory is `~/.local/share/Steam/steamapps/common/BongoCat`. Set `GAME_DIR` to override it. Start the game through Steam.

**Using other mods?** The installer adapts MelonLoader to this Unity build by disabling scene notifications. Other mods that depend on those events may stop working. If you already have a compatible loader, copy only `BongoCat-MinimalUI.dll` into `Mods/`.

<details>
<summary>Compatibility, installer changes and tested library hashes</summary>

Tested on Bongo Cat 1.1 (Steam 3419430), Unity 6000.2.8f1 Mono x86-64, MelonLoader 0.7.5, X11, i3 and picom. For correct edge placement, the game window should cover its selected monitor.

The installer verifies the [MelonLoader archive](https://github.com/LavaGang/MelonLoader/releases/tag/v0.7.5), enables the Mono environment patches, and points the loader at `UserData/MonoLinux`. It adds the bootstrap alongside Preload.so in launch.sh. The original launcher and loader support module are backed up under `MinimalUI-backup-*`. Game assemblies and window manager rules stay intact.

Compare your files with these values using `sha256sum`.

| Library | Tested SHA-256 |
|---|---|
| mscorlib.dll | `79295380f6d0d93ccf3cd4b59dd002faf900fba78f3c2e90b3ffa2c55b91b7a4` |
| System.dll | `3806bcf55d8adee7fc7ca304fb35eb98151d1ebf582312705a09396cc1520ae4` |

</details>

## Preferences

Edit `UserData/MelonPreferences.cfg` in the game directory. Save in place for live reload. Restart if the change does not appear.

<details>
<summary>All settings and defaults</summary>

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

</details>

## Troubleshooting and uninstall

- Check `MelonLoader/Latest.log` for `Bound native counter and menu`. CharSet, BCrypt or CreateFileW errors usually indicate incompatible Mono libraries.
- If a loader update causes a `Scene.get_buildIndex` error, check the Mono support module compatibility fix.
- To uninstall, close the game and remove `Mods/BongoCat-MinimalUI.dll`. To revert an update, restore the previous DLL from the backup directory.

<details>
<summary>Full rollback and source build</summary>

For a fresh installation, restore launch.sh from the first backup. If no other mods use them, remove the added MelonLoader directory, MelonLoader.Bootstrap.so, UserData/MonoLinux and generated UserData/Loader.cfg. Remove only the MinimalUI section from shared preferences. Keep Preload.so.

Use a .NET SDK with .NET 8 targeting support. After configuring the loader and Linux runtime as above, run `./build.sh`. The result is `bin/Release/net472/BongoCat-MinimalUI.dll`. Running `./install.sh` from a source checkout also builds required tools on a fresh install. Run `dotnet run --project tools/CountTests` to check compact formatting. The precomputed glyph atlas is embedded into the mod. To regenerate it, run `python tools/atlas.py` with Pillow, NumPy and SciPy installed.

</details>

## Credits

Original code is licensed under [MIT](LICENSE). [Fredoka](https://github.com/google/fonts/tree/main/ofl/fredoka) and its rendered glyphs are covered by the [SIL Open Font License](assets/OFL.txt). Game artwork in screenshots belongs to its respective owners. This is an independent community project.
