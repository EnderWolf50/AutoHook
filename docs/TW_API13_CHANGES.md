# AutoHook Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/PunishXIV/AutoHook> (remote `upstream`, default branch `main`). The fork is remote `origin`.
- Base: `081cab5559ea58aa9d0c68c334999a44ab0fa9c1` ("Merge pull request #84 from Deathbeyond87/IPC-getters", tag `v5.0.0.23`, 2025-12-03). At this commit `AutoHook/AutoHook.csproj` uses `Dalamud.NET.Sdk/13.1.0` (.NET 9 through the SDK), `Version` `5.0.0.11`, and ECommons `3.0.1.26`; `AutoHook/AutoHook.json` sets `MinimumDalamudVersion` `13.0.0.0`.
- Evidence: the next upstream commit moving `Dalamud.NET.Sdk` is `b2766c9adef2f3ced9662bba7325d5a21cbaa585` ("api14", 2025-12-18), whose first parent is the base. It moves the SDK from `13.1.0` to `14.0.0` and advances `PunishLib`.
- Submodule: `PunishLib` pinned at `72b5be8f8b49164283dc094623b3a830cad026c2`, unmodified.
- Other remotes compared: none.
- Local commits on `api13`: `b55fc06` (the changes below) and the record commits.

## Changes

- Automatically named presets display their stored `Auto - ` names in the preset list and command confirmation. The preset creator keeps the `Auto - ` prefix in its name hint. The fishing status translates hook and bite names at draw time.

- `AutoHook/IPC/AutoHookIPC.cs` (`b55fc06`): adds `[EzIPC]` to `SetPresetAutogig`, registering it as the IPC endpoint `AutoHook.SetPresetAutogig`. Why: Not recorded.
- `AutoHook/IPC/AutoHookIPC.cs` (`b55fc06`): adds the `[EzIPC]` endpoint `AutoHook.DeleteSelectedAutogigPreset`, which removes the selected AutoGig preset and clears the selection, leaving normal fishing presets untouched. Why: Not recorded.
- Traditional Chinese (Taiwan) interface: `AutoHook/Resources/Localization/UIStrings.zh-TW.resx` translates every `UIStrings` key except the unused `EditMe`; `AutoHook/Loc.cs` with the embedded catalog `AutoHook/Localization/zh-TW.json` covers the literals outside the resx (status line, chat messages, notifications, preset generator, community tab, debug tab, changelog window). The Language selector in Settings gains `tw`, which `AutoHook.cs` and `Ui/TabSettings.cs` map to `zh-TW`; the catalog follows Dalamud's language (`tw`), as `Loc.cs` does in every plugin. `CommandHelp` is now built when read, so command help follows the selected culture. The manifest `Punchline` and `Description` are hard-coded in Chinese. Game terms come from the Taiwan client data; the inventory is `docs/zh-TW-inventory.tsv`.
- Language follows Dalamud until chosen: `Configuration.LanguageChosen` (nullable) records whether the player picked a language in AutoHook's Language selector. While it is not true, `AutoHook.ApplyLanguage` takes Dalamud's `UiLanguage` (and re-applies on `LanguageChanged`); once picked, `CurrentLanguage` wins. An old config without the field counts as chosen unless `CurrentLanguage` is `en`, the old default, which cannot be told apart from a deliberate pick and so follows Dalamud. The resx culture and the catalog (`Loc.SetLanguage`) now follow the same language, and the commands are (re)registered after the culture is set, so the installer's command help follows it. Every Preset rendering in the zh-TW resx and catalog is 「預設組」, so it no longer collides with 「預設」 (Default). The status line draws `UIStrings.GlobalPreset` instead of the stored preset name `Global Preset`.
- Traditional Chinese, review fixes: the commands register once, in the constructor after the config window exists, and a language change re-registers them by removing only what was registered (`AutoHook.cs`). Until a language is picked in AutoHook, only a Dalamud language of `tw` overrides the stored `CurrentLanguage`, so every other Dalamud language shows what upstream showed. `Utils/TwText.cs` keeps saved and compared text English under zh-TW: new preset names (`DrawUtil.DrawAddNewPresetButton`) and the old-config fallback name use the neutral `NewPreset`/`New_Preset`, and the status line shows the stored global preset name again (`FishingManager.GetPresetName`), drawn as 「全域預設組」 under zh-TW only when it is the built-in `Global Preset`. Under zh-TW, IDs no longer follow the translation: tabs and sidebar entries use the tab's class name (`PluginUI.cs`), and the Preset Gen window, the preset-name fields, the Global Preset entry, the About tab and the checkbox-tree and swap popups (`DrawUtil.DrawCheckboxTree`, `DrawTreeNodeEx`, `DrawButtonPopupType0/1`, with their callers passing `TwText.Label`) take the English resource as their ID; under any other culture the IDs are upstream's. The Community tab title follows a language switch. Review suggestions applied to the zh-TW resx: the bait/mooch descriptions, the default preset description, `Swap Preset After Swimbait:` and `Preset Gen` 「預設組產生器」.
- Traditional Chinese kept-English decisions (2026-12-01): replaced `AutoGig`/`Autogig` (`自動刺魚`) and `Wiki` (`維基`) in `UIStrings.zh-TW.resx` and `AutoHook/Localization/zh-TW.json`; expanded `TwText.PresetName` to render stored preset/folder names and prefixes (`Global Preset` → `全域預設組`, `Old Preset` → `舊預設組`, `[Old Version] {0}` → `[舊版] {0}`, `anon_{0}` → `匿名_{0}`, `Auto - {0}` → `自動 - {0}`, `Copy_{0}` → `複製_{0}`) only where drawn across preset headers, combos, lists, status line, chat notices and community tab while keeping all stored config keys and comparisons English; wrapped the Preset Gen hint (`PresetCreator.cs`) and null-name rename fallback (`DrawUtil.cs`).

## Build and package

`$DALAMUD_HOME` (machine-local environment variable) points at the Taiwan Dalamud API 13 installation. AutoHook and `PunishLib` both receive an explicit `DalamudLibPath` so they resolve the same assembly set.

Build command, run from the repository root:

```bash
dotnet restore AutoHook/AutoHook.csproj --locked-mode "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
dotnet build AutoHook/AutoHook.csproj -c Release --no-restore "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
```

Last verified build: 2026-11-27, commit `b55fc06d2`:

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 5.0.0.11.
- Package: `AutoHook/bin/Release/AutoHook/latest.zip`.
- `latest.zip` SHA-256: `c5978a137d5f49831f391e10b40f85a85574defffd4b6efba8490be399c3285c`.

This build supersedes the earlier `latest.zip` SHA-256 `9c619ecd…`, which no longer matched the file on disk. An earlier build passed the locked restore and the Release build with upstream warnings and no errors.

Deployed on 2026-11-27 to `<deployRoot>/AutoHook`, every file verified by SHA-256 against the Release output, with the package subfolder excluded. The package directory `AutoHook/bin/Release/AutoHook` was excluded so no nested duplicate appears; an earlier deploy copied 18 files and found no extra or nested files at the destination. `<deployRoot>` is the machine's plugin collection folder, recorded in the home repo's gitignored `.local/dalamud.json`.

## Runtime verification

- Pending in-game check: Under `tw` and English, generate an `Auto - ` preset, copy its displayed name into `/ahpreset`, and confirm it selects that preset. With `tw`, catch fish with different hook and bite types and check that the status uses Taiwan action names and Chinese bite labels. With English, check that the original enum labels appear.

Confirmed in game: none. A build and a verified manifest do not prove game behavior.

Pending in the Taiwan client:

- Plugin load.
- Normal fishing.
- Bait selection.
- Mooching.
- Collectable handling.
- The AutoGig IPC endpoints, and any IPC consumer such as GatherBuddyReborn.
- Language following Dalamud: with an existing config whose Language is `en`, and with a fresh config, AutoHook shows Traditional Chinese while Dalamud is `tw` (windows, status line, chat messages, and the `/ahbait`, `/ahcfg`, ... help in the plugin installer) and English after switching Dalamud to English, without a restart; after picking a language in AutoHook's Language selector, that language stays whatever Dalamud's is. Preset reads 「預設組」 and Default 「預設」 in the tabs, sidebar and status line.
- Traditional Chinese interface: with Dalamud's language set to `tw` and `tw` chosen in AutoHook's Language selector, the windows, status line, chat messages, notifications, command help and changelog show Traditional Chinese; after switching Dalamud to English and AutoHook to `en`, they show English again.
- Review fixes: with Dalamud in English and a stored `en`, AutoHook is English and its tabs, popups and window positions are upstream's; `/ahcfg` typed while the plugin loads does nothing harmful and the log has no failed command removals. Under `tw`, a new preset is named `New Preset <date>`, the status line names the global preset 「全域預設組」, switching tabs or opening a swap popup survives a language switch, and the Community tab title changes with the language.
- Kept-English decisions: under `tw`, verify the AutoGig tab and labels read 自動刺魚, Community tab reads 維基, and preset lists/selectors/headers display 全域預設組, 匿名_{0}, [舊版] {0}, 自動 - {0}, 複製_{0} and 舊預設組 while saved preset names and IPC `anon_` matching remain English; under English, all revert to English.

## Rebase policy

The base is the first parent of the API 14 transition `b2766c9`, so no newer upstream `main` revision stays on API 13. Take a later upstream fix only as an individual cherry-pick that builds against `$DALAMUD_HOME`, and keep `PunishLib` at the pinned commit unless the cherry-pick needs otherwise. Carry the IPC change above across any rebuild of the branch.
