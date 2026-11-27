# AutoHook Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/PunishXIV/AutoHook> (remote `origin`, default branch `main`).
- Base: `081cab5559ea58aa9d0c68c334999a44ab0fa9c1` ("Merge pull request #84 from Deathbeyond87/IPC-getters", tag `v5.0.0.23`, 2025-12-03). At this commit `AutoHook/AutoHook.csproj` uses `Dalamud.NET.Sdk/13.1.0` (.NET 9 through the SDK), `Version` `5.0.0.11`, and ECommons `3.0.1.26`; `AutoHook/AutoHook.json` sets `MinimumDalamudVersion` `13.0.0.0`.
- Evidence: the next upstream commit moving `Dalamud.NET.Sdk` is `b2766c9adef2f3ced9662bba7325d5a21cbaa585` ("api14", 2025-12-18), whose first parent is the base. It moves the SDK from `13.1.0` to `14.0.0` and advances `PunishLib`.
- Submodule: `PunishLib` pinned at `72b5be8f8b49164283dc094623b3a830cad026c2`, unmodified.
- Other remotes compared: none.
- Local commits on `api13`: none.

## Changes

- `AutoHook/IPC/AutoHookIPC.cs` (uncommitted): adds `[EzIPC]` to `SetPresetAutogig`, registering it as the IPC endpoint `AutoHook.SetPresetAutogig`. Why: Not recorded.
- `AutoHook/IPC/AutoHookIPC.cs` (uncommitted): adds the `[EzIPC]` endpoint `AutoHook.DeleteSelectedAutogigPreset`, which removes the selected AutoGig preset and clears the selection, leaving normal fishing presets untouched. Why: Not recorded.

## Build and package

`$DALAMUD_HOME` (machine-local environment variable) points at the Taiwan Dalamud API 13 installation. AutoHook and `PunishLib` both receive an explicit `DalamudLibPath` so they resolve the same assembly set.

```bash
dotnet restore AutoHook/AutoHook.csproj --locked-mode \
  "-p:DalamudLibPath=${DALAMUD_HOME}\\" --nologo

dotnet build AutoHook/AutoHook.csproj -c Release --no-restore \
  "-p:DalamudLibPath=${DALAMUD_HOME}\\" --nologo
```

Last verified (date: Not recorded; whether that build included the uncommitted IPC change: Not recorded):

- Locked restore passed.
- Release build passed with upstream warnings and no errors.
- Package: `AutoHook/bin/Release/AutoHook/latest.zip`.
- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 5.0.0.11.
- `latest.zip` SHA-256: `9c619ecdbe430251328ddfa528d9e5159260b43de9cf9bf22ef4c87e5bf43cf3`.
- Deployment: the Release root copied to the local plugin directory, excluding the package directory `AutoHook/bin/Release/AutoHook` so no nested duplicate appears. 18 files copied and each matched to the Release output by SHA-256; no extra or nested files at the destination.

## Runtime verification

Confirmed in game: none. A build and a verified manifest do not prove game behavior.

Pending in the Taiwan client:

- Plugin load.
- Normal fishing.
- Bait selection.
- Mooching.
- Collectable handling.
- The AutoGig IPC endpoints, and any IPC consumer such as GatherBuddyReborn.

## Rebase policy

The base is the first parent of the API 14 transition `b2766c9`, so no newer upstream `main` revision stays on API 13. Take a later upstream fix only as an individual cherry-pick that builds against `$DALAMUD_HOME`, and keep `PunishLib` at the pinned commit unless the cherry-pick needs otherwise. Carry the IPC change above across any rebuild of the branch.
