# BongoCat-MinimalUI

A free UI and input mod for Bongo Cat on native Linux. The outlined tap counter follows your cat and scales with it. Counts stay exact through 9,999, then shorten to `10.0k`, `123k`, `1.23m` or `2.15b`. Rounding only changes the display.

![Bongo Cat with a curved counter and settings gear](screenshots/counter.png)

## Install or update

1. Install [MelonLoader](https://github.com/LavaGang/MelonLoader/releases/latest) for Bongo Cat. Launch the game once through Steam, check that MelonLoader starts, then close the game.
2. [Download BongoCat-MinimalUI.dll](https://github.com/realblobii/BongoCat-MinimalUI/releases/latest/download/BongoCat-MinimalUI.dll).
3. Place the DLL in the game's `Mods` folder and launch Bongo Cat.

In Steam, right-click **Bongo Cat → Manage → Browse local files** to find the game folder. The finished path should be `BongoCat/Mods/BongoCat-MinimalUI.dll`.

**Updating?** Close the game and replace the old DLL. Your preferences carry over.

> **Native Linux compatibility:** This mod needs a working MelonLoader setup. On Bongo Cat 1.1 (Unity 6000.2.8f1), stock MelonLoader 0.7.5 needed runtime and scene-loading fixes before it could run mods. If the loader fails at step 1, check `MelonLoader/Latest.log` first. The mod DLL cannot fix loader startup errors.

## Using the menu

Click the gear to open Settings. The panel stays on the cat’s monitor and moves below the cat when space is tight. You can cross the gaps between buttons without closing the menu. Close it to click the desktop underneath.

The usual shortcuts sit at the bottom left. **Quit** and **Restart** are at the bottom right on every tab.

| Settings | Inventory |
|---|---|
| ![Settings categories and footer](screenshots/settings.png) | ![Inventory with continuous side tabs](screenshots/inventory.png) |

## Controller and Discord

**Controller taps** work with one Linux joystick at a time. Buttons, the D-pad, bumpers and triggers each register once per press. Stick movement and stick clicks are ignored. Tested with a PowerA wired Switch controller. Set `ControllerTaps = false` to return to the game’s input handling.

**Discord Rich Presence** is off by default, including Discord lobby invites. To restore the game’s own setting, set `HideDiscordActivity = false` and restart Bongo Cat. Steam multiplayer is unchanged.

Discord clients can detect running games separately. If the game still appears, disable sharing for Bongo Cat in your client. In Vesktop, use IgnoreActivities in blacklist mode with `1348052742240735252, 1480978256919265390`. The DLL does not edit your Discord settings.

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
ControllerTaps = true
HideDiscordActivity = true
```

Positive offsets move the counter right and up. Spacing and size are measured before cat scaling. AutoHide adds proximity hiding to native visibility controls. MenuScreenPadding reserves screen space plus clearance for the close button. Extremely large UI scales can exceed the available screen area. Reduce UI scale if this happens.

</details>

## Check or remove the mod

Look for `Bound native counter and menu` in `MelonLoader/Latest.log` to confirm the mod loaded. To uninstall, close the game and remove `Mods/BongoCat-MinimalUI.dll`.

[Release history](CHANGELOG.md)

## Credits

Original code is licensed under [MIT](LICENSE). [Fredoka](https://github.com/google/fonts/tree/main/ofl/fredoka) and its rendered glyphs are covered by the [SIL Open Font License](assets/OFL.txt). Game artwork in screenshots belongs to its respective owners. This is an independent community project.
