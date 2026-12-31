# Lilly - Fully Automatic Defaults

RimWorld 1.7 compatibility mod for:

- FullyAutomaticGrowingZone — `Jeremie.Fully.Automatic.GrowingZone`
- FullyAutomaticHydroponics — `Jeremie.Fully.Automatic.Hydroponics`

Adds six independent settings in the Mod Settings window. All six are enabled by default:

| Original mod | Setting | Default |
|---|---|---:|
| FullyAutomaticGrowingZone | Auto Sow | On |
| FullyAutomaticGrowingZone | Auto Harvest | On |
| FullyAutomaticGrowingZone | Auto Store | On |
| FullyAutomaticHydroponics | Auto Sow | On |
| FullyAutomaticHydroponics | Auto Harvest | On |
| FullyAutomaticHydroponics | Auto Store | On |

The settings are defaults for newly created growing zones and newly constructed hydroponics components. Previously saved settings on existing zones and buildings are preserved. The original mods are not modified. Sync Sow is intentionally left unchanged.

## Requirements

- RimWorld 1.7
- Harmony 3.0
- FullyAutomaticGrowingZone
- FullyAutomaticHydroponics

## Build

Run `Build.bat` from this repository's root. The output is:

`Assemblies/Lilly.FullyAutomaticDefaults.dll`

The project uses the RimWorld 1.7 game-root `Assembly-CSharp.dll`, `UnityStubs.dll`, and the Harmony 3.0 assembly. It uses reflection to integrate with the two optional-feature source types; their DLLs do not need to be compile-time references.

See `AI_WORK_GUIDE.md` for implementation notes and handoff instructions.
## Automated build

Every push runs the Windows/.NET SDK 10 GitHub Actions build. Successful builds update `Assemblies/Lilly.FullyAutomaticDefaults.dll` and the mod version/changelog metadata.
