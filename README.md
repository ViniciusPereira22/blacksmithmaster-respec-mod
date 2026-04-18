# BlacksmithMaster.RespecMod

BepInEx + Harmony mod that adds a reset button for a staff member skills.

## What it does
- Adds a dedicated `R` button in `StaffInfoPopup` (below the visual customization button area).
- On click, moves all applied skill points (`Stat.Points`) back to `FreePoints` for that staff member.
- Charges a fixed cost per reset (not per point).
- Uses the game's default "not enough money" popup when needed.

## Notes
- This mod does not change level caps or per-skill caps by itself.

## Config file
`BepInEx\\config\\vinic.blacksmithmaster.respec.cfg`

Keys:
- `Respec.EnableResetButton` (default `true`)
- `Respec.ResetCost` (default `5000`)

## Compatibility
- Game version tested: around **Update #13: Staff management improvements** (published on **2026-02-23**) and close hotfixes.
- BepInEx version used: `5.4.23.5`.
- Harmony dependency: uses `0Harmony.dll` provided by BepInEx (no separate install required).

## Build
```powershell
dotnet build .\\ModProjects\\BlacksmithMaster.RespecMod\\BlacksmithMaster.RespecMod.csproj -c Release
```

If NuGet restore is blocked, use the Roslyn offline compile flow already documented in `AGENTS.md`.

## Install
Copy:
`ModProjects\\BlacksmithMaster.RespecMod\\bin\\Release\\net48\\BlacksmithMaster.RespecMod.dll`

To:
`BepInEx\\plugins\\BlacksmithMaster.RespecMod.dll`

## Author note
This mod was originally made for personal use and was later shared with the Blacksmith Master community.

At this time, I do not plan to actively maintain or frequently update it.
The repository is public so other people can update/fork it for future game versions, as long as they reference the original mod/author.

## License
MIT. See `LICENSE`.

