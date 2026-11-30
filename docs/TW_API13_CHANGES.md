# JustBackup Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/NightmareXIV/JustBackup> (remote `upstream`, default branch `master`). The fork is remote `origin`.
- Base: `abcd0319039660bcc3b9a079b8bb24d4ba8b09e6` ("7.3", committed 2025-08-07). No tag. At this commit `JustBackup/JustBackup.csproj` uses `Microsoft.NET.Sdk` with `DalamudPackager` 13.0.0, `ECommons` 3.0.0.18-api13, and `Version` 1.1.1.2. The repository names neither `Dalamud.NET.Sdk` nor `DalamudApiLevel`.
- Evidence: `git log <base>..upstream/master -G'Dalamud.NET.Sdk|DalamudApiLevel'` finds nothing, so the API move shows in `DalamudPackager` instead. The next upstream commit, `265f14849d0a7a98859e934b0fbf3a51d2157ddf` ("7.4", 2025-12-18), whose parent is the base, moves `DalamudPackager` from 13.0.0 to 14.0.0 and `ECommons` from 3.0.0.18-api13 to 3.1.0.2.
- Other remotes compared: none.
- Local commits on `api13`: none.

## Changes

- Traditional Chinese (Taiwan) interface localization: added `JustBackup/Loc.cs`, embedded `JustBackup/Localization/zh-TW.json` (49 catalog entries) in `JustBackup/JustBackup.csproj`, recorded the string audit in `docs/zh-TW-inventory.tsv`, and wrapped player-facing UI, tab, tooltip, modal, notification, and command help strings in `JustBackup/JustBackup.cs`, `JustBackup/ConfigWindow.cs`, and `JustBackup/ModalWindowAskBackup.cs` with `Loc.T`/`Loc.F` (active only when Dalamud's `UiLanguage == "tw"`, falling back to English otherwise). Hard-coded the two manifest fields the catalog cannot reach: `Punchline` and `Description` in `JustBackup/JustBackup.json`.

## Build and package

Build command, run from the repository root:

```bash
dotnet restore JustBackup/JustBackup.csproj --locked-mode "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
dotnet build JustBackup/JustBackup.csproj -c Release --no-restore "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
```

Last verified build: 2026-11-27, commit `a1ac4ac85`:

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 1.1.1.2.
- Package: `JustBackup/bin/Release/JustBackup/latest.zip`.
- `latest.zip` SHA-256: `3531cf7358b54d3069fab3d7bf11464ab6e08419a57f8eb3b7db1b59ed47179c`.

Earlier deployed copy (manifest file dated 2026-08-04; not redeployed on 2026-11-27):

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 1.1.1.2.

## Runtime verification

Confirmed in game: Not recorded.

Pending:
- Plugin load in the Taiwan client.
- With Dalamud language set to `tw`, open the JustBackup configuration window and verify all tabs (Settings, Tools, Ignored pathes, Expert options), tooltips, modal prompt, notifications, and `/justbackup` help message display in Traditional Chinese; then switch Dalamud to English and verify the interface reverts to English.

## Rebase policy

The base is the parent of the API 14 transition `265f148`, so no newer upstream `master` revision stays on API 13. Take a later upstream fix only as an individual cherry-pick that keeps `DalamudPackager` 13.0.0 and an API 13 `ECommons` (`3.0.0.18-api13`). Before replacing or rebasing, list local commits with `git log --oneline HEAD --not --remotes`.
