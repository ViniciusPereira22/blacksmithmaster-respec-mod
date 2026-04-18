# Blacksmith Master - Respec Mod

BepInEx + Harmony mod that adds a one-click skill reset button for staff in **Blacksmith Master**.

## Features

- Adds a dedicated `R` button in `StaffInfoPopup` (below the visual customization button area).
- Resets all allocated skill points (`Stat.Points`) for the selected staff member.
- Returns all reset points to `FreePoints`.
- Charges a fixed reset cost (not per point).
- Uses the game's default "not enough money" popup when needed.

## Default Values (This Release)

- `EnableResetButton = true`
- `ResetCost = 5000`

## Requirements

- Blacksmith Master (Steam)
- BepInEx `5.4.23.5` (Unity Mono x64)

## Installation

1. Extract the archive into your game root folder.
2. Confirm this file exists:
   - `BepInEx/plugins/BlacksmithMaster.RespecMod.dll`
3. Launch the game once to generate config:
   - `BepInEx/config/vinic.blacksmithmaster.respec.cfg`

## Configuration

Config file:
- `BepInEx/config/vinic.blacksmithmaster.respec.cfg`

Keys:
- `Respec.EnableResetButton`
- `Respec.ResetCost`

## Compatibility

- Tested around **Update #13 (2026-02-23)** and nearby hotfixes.
- Uses Harmony (`0Harmony.dll`) from BepInEx (no separate Harmony install required).

## Notes

- This mod does not change level caps by itself.
- This mod was originally made for personal use and later shared with the community.
- No guarantee of frequent updates.
- Source is public for community maintenance/forks.
- License: MIT

## GitHub / Source Code

- https://github.com/ViniciusPereira22/blacksmithmaster-respec-mod

## Permissions for Updates/Forks

You are allowed to fork, update, and adapt this mod for future game versions, as long as you reference me as the original mod/author.
