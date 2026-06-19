# Sts2SilkenTressBackport

> ## ⚠️ Deprecated — no longer needed (as of game `0.107`)
> Slay the Spire 2's stable branch reached **`0.107` (Steam build `23811903`)**, and **Silken Tress now ships in the stable build natively**. This backport is therefore obsolete. If left installed on `0.107+`, the mod **detects the vanilla relic and disables itself automatically** (no-op — safe to keep or remove). No further updates are planned; the repo is kept for historical reference and for players still on pre-`0.107` builds.

A Slay the Spire 2 mod that backports the **Silken Tress** relic — added in the beta branch (`v0.105.x`) — to the current stable build, so stable players can pick it up at Neow.

🇰🇷 [한국어 README](README.ko.md)

## What it does

Beta `v0.105.x` introduced a new Ancient-rarity relic called **Silken Tress** (Korean: 비단 머리칼) that enchants every card in your next card reward with **Glam** (한국어: 호화). The relic class exists only in the beta `sts2.dll`, so stable players cannot encounter it.

This mod re-implements the relic (`SilkenTressBackport`) against stable's public API, registers it with the game's `ModelDb` via reflection auto-discovery, adds it to the `EventRelicPool`, and adds an extra option to Neow's positive-option pool so the relic can roll at Neow at the same probability as in beta.

The `Glam` enchantment itself already exists in stable, so the mod uses the vanilla `Glam` directly — no re-implementation needed.

## Compatibility

| Build | Behavior |
|---|---|
| Stable (no `SilkenTress`) | Mod injects the backport relic + Neow option. |
| Beta (`SilkenTress` present) | Mod detects the vanilla type via `Type.GetType(...)` and **skips all Harmony patches automatically** — no-op, no duplicate option. Safe to leave installed when switching branches. |

## Run modes (`MainFile.ForceTestMode`)

The mod ships with one toggle in `Sts2SilkenTressBackportCode/MainFile.cs`:

```csharp
public const bool ForceTestMode = false;
```

- **`false`** (default, natural mode) — Adds `Silken Tress` to Neow's `PositiveOptions` candidate pool. Game shuffles and picks 2 of the now-15 candidates as usual, so it appears at the natural beta probability (~2/15). This is the intended mode and matches how beta plays.
- **`true`** (test mode) — Adds `Silken Tress` as a **guaranteed extra option** at Neow on every run. Useful for verifying the relic works end-to-end without rerolling Neow.

Change the value, rebuild (`dotnet build -c Debug`), and the new mode applies on next game launch.

## Install

1. Download the latest release zip.
2. Extract the `Sts2SilkenTressBackport` folder into `<Slay the Spire 2 install>/mods/`.
3. Launch the game on the **stable** branch. New run → Neow → eventually rolls the "Take the Silken Tress" option.

## Repository layout

```
Sts2SilkenTressBackport/
├── Sts2SilkenTressBackport.csproj       # Builds DLL, copies DLL + JSON + PCK to <sts2>/mods/
├── Sts2SilkenTressBackport.json         # Mod manifest (has_pck: true, has_dll: true)
├── Sts2SilkenTressBackport.pck          # Pre-built PCK with beta-extracted silken_tress assets
├── Sts2SilkenTressBackportCode/
│   ├── MainFile.cs                       # Mod initializer; ForceTestMode toggle; vanilla detection
│   ├── Models/SilkenTressBackport.cs    # RelicModel implementation, Ancient rarity
│   └── Patches/
│       ├── NeowPositiveOptionsPatch.cs  # Postfix on Neow.PositiveOptions getter — pool extension
│       ├── NeowForceOptionPatch.cs      # Postfix on Neow.GenerateInitialOptions — force test mode
│       └── LocPatch.cs                  # LocManager.SetLanguage postfix; injects ko/en strings
├── extracted/                            # Raw beta-pck-extracted .ctex + .import (input for build_pck.py)
└── scripts/
    ├── extract_pck.py                   # Walks SlayTheSpire2.pck v3 and dumps silken_tress assets
    └── build_pck.py                     # Packs extracted assets back into the mod's PCK
```

## Build from source

The mod's PCK ships pre-built (`Sts2SilkenTressBackport.pck` at the repo root). To rebuild it from the beta game files:

```powershell
# 1. Switch Steam → beta branch so SlayTheSpire2.pck contains silken_tress assets.
# 2. Extract:
python scripts/extract_pck.py
# Outputs to extracted/  (.ctex textures + .import metadata)

# 3. Repack into the mod's PCK:
python scripts/build_pck.py
# Overwrites Sts2SilkenTressBackport.pck

# 4. Build DLL + auto-deploy to <sts2>/mods/Sts2SilkenTressBackport/:
dotnet build -c Debug

# 5. Switch Steam → stable to test.
```

If you only want to tweak code/text and don't need to re-extract assets, just run step 4.

### PCK format notes

Godot 4.5 PCK v3 keeps the directory index at the **file tail**, and the header at offset `0x20` stores the absolute `dir_offset` pointing to it. `scripts/extract_pck.py` and `scripts/build_pck.py` both implement this layout (matching the game and Sts2IroncladFX's PCK).

## How the assets resolve at runtime

Stable's relic atlas has no `silken_tress.tres` entry, so the small atlas-based icon would normally be missing. But `RelicModel.ResolvedBigIconPath` already has a beta-fallback chain:

1. `relics/{IconBaseName}.png` (vanilla `BigIconPath`) — not in stable.
2. `relics/beta/{IconBaseName}.png` (vanilla `BigBetaIconPath`) — **shipped in this mod's `.pck`** as `images/relics/beta/silken_tress.png`.
3. `powers/missing_power.png` (final fallback).

The mod's PCK mounts at boot via `ProjectSettings.LoadResourcePack`, so the beta-fallback path resolves and the BigIcon (Neow option art, owned-relic detail panel) displays correctly. The small atlas thumbnail (owned-relic tray) is empty — same limitation as the beta build itself, which also ships no atlas entry yet.

## Localization

| Key | English | Korean |
|---|---|---|
| `SILKEN_TRESS_BACKPORT.title` | Silken Tress | 비단 머리칼 |
| `SILKEN_TRESS_BACKPORT.description` | `[gold]Enchant[/gold] your next card reward with [purple]Glam[/purple].` | `다음 카드 보상에 [purple]호화[/purple]를 [gold]인챈트[/gold]합니다.` |
| `SILKEN_TRESS_BACKPORT.flavor` | Combed at the bottom of the spire. | 탑의 가장 깊은 곳에서 빗질당한 머리칼. |
| `NEOW.pages.INITIAL.options.SILKEN_TRESS_BACKPORT` | Take the Silken Tress. | 비단 머리칼을 받는다. |

Strings follow vanilla GLITTER's BBCode pattern (`[gold]...[/gold]`, `[purple]...[/purple]`). Injected via a Harmony postfix on `LocManager.SetLanguage` (re-applies whenever the player switches language in-game).

Other languages fall back to the English entries.

## Limitations

- **Beta v0.105.x does not ship a `silken_tress.tres` atlas entry**, so the small tray icon is empty on both stable (via this mod) and beta itself. Resolves automatically when the official beta atlas update lands.
- The description uses vanilla GLITTER's wording pattern because the beta `localization/{lang}/relics.json` files **don't contain `SILKEN_TRESS.*` keys yet** (beta build also hasn't finalized the text). When official translations ship, the keys here may need updating to match.

## License

MIT — see `LICENSE`.

Code is original work targeting MegaCrit's public modding API (`AbstractModel`, `RelicModel`, `ModHelper`, Harmony). The bundled assets (`silken_tress.ctex` and related import files) are extracted from the beta `SlayTheSpire2.pck` and remain MegaCrit's IP — they are included only as a backport bridge for stable users until the beta lands officially. If MegaCrit objects, please open an issue and the assets will be removed.
