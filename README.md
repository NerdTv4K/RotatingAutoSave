# Rotating AutoSave (Cities: Skylines)

Source code of **[Rotating AutoSave](https://steamcommunity.com/sharedfiles/filedetails/?id=3851833582)**, a Cities: Skylines mod by NerdTV4K.

> The code is published so you can see exactly what the mod does. See [LICENSE](LICENSE) – reading, building for yourself and reporting bugs is welcome; re-uploading the mod or reusing the code requires permission.

## What it does

Every few minutes of play (5–60, default 15) the mod saves the current city to `"<city> – auto 1…N"` (1–5 slots, default 3). When all slots are used, the oldest one is overwritten, so files never pile up.

- **Saving** (`Licznik.cs`) – counts playing time on the main thread and calls `SavePanel.AutoSave`, the same method the game's built-in autosave uses. Never saves while loading, during another save, with the save/load window open or in editors.
- **Pause while saving** – the simulation is paused for the few seconds of saving (saving while it runs can corrupt the file in big cities) and resumed only if the mod paused it.
- **Slots and cleanup** (`Sloty` in `Licznik.cs`) – picks the first free slot or the oldest one; optional cleanup deletes only this mod's `– auto N` files of cities not played for N days. Your own saves are never touched.
- **Options** (`Mod.cs`) – stored in the game's own settings file `NerdTVAutozapis.cgs`.
- **Languages** (`Tlumaczenia.cs`) – all 9 game languages, picked from the game's language setting (never changed by the mod).

No Harmony, no patches, nothing changed in the simulation. Every step is wrapped in try/catch – an error skips one save and is logged as `[Autozapis]` in `output_log.txt`.

## Repository layout

| Folder | Contents |
|---|---|
| `mod/` | The mod itself |
| `shared/` | Code shared by all NerdTV mods (welcome window, options style) |

Comments and identifiers are mostly in Polish.

## Building

Requirements: .NET SDK (6 or newer) and Cities: Skylines.

```
dotnet build mod -c Release -p:SteamLibrary="D:\SteamLibrary\steamapps"
```

`SteamLibrary` defaults to `C:\Program Files (x86)\Steam\steamapps` (see `Directory.Build.props`). The built `Autozapis.dll` goes to `wydanie/`: copy it into a folder in `%LOCALAPPDATA%\Colossal Order\Cities_Skylines\Addons\Mods\` to test locally (disable the Workshop version first).

## Reporting bugs

Open an issue here, comment on the Workshop page or write on [Discord](https://discord.gg/3dwUujDeTG). Please include what happened, your list of enabled mods and `output_log.txt` from `Cities_Data`.

## Support

The mod is and will stay completely free. If you like it and want to support further development:

[![Buy Me a Coffee](assets/bmc_srodek.png)](https://buymeacoffee.com/NerdTV) (card, Apple/Google Pay)

[![Donate via Tipply](assets/tipply_en_c.png)](https://tipply.pl/@NerdowniaTV) (BLIK, Polish bank transfer)
