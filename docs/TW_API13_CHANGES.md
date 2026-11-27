# JustBackup Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/NightmareXIV/JustBackup> (remote `origin`, default branch `master`).
- Base: `abcd0319039660bcc3b9a079b8bb24d4ba8b09e6` ("7.3", committed 2025-08-07). No tag. At this commit `JustBackup/JustBackup.csproj` uses `Microsoft.NET.Sdk` with `DalamudPackager` 13.0.0, `ECommons` 3.0.0.18-api13, and `Version` 1.1.1.2. The repository names neither `Dalamud.NET.Sdk` nor `DalamudApiLevel`.
- Evidence: `git log <base>..origin/master -G'Dalamud.NET.Sdk|DalamudApiLevel'` finds nothing, so the API move shows in `DalamudPackager` instead. The next upstream commit, `265f14849d0a7a98859e934b0fbf3a51d2157ddf` ("7.4", 2025-12-18), whose parent is the base, moves `DalamudPackager` from 13.0.0 to 14.0.0 and `ECommons` from 3.0.0.18-api13 to 3.1.0.2.
- Other remotes compared: none.
- Local commits on `api13`: none.

## Changes

None. The branch is the upstream base unchanged.

## Build and package

Build command: Not recorded.

Last verified build: Not recorded.

Deployed copy (manifest file dated 2026-08-04):

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 1.1.1.2.

## Runtime verification

Confirmed in game: Not recorded.

Pending: plugin load in the Taiwan client.

## Rebase policy

The base is the parent of the API 14 transition `265f148`, so no newer upstream `master` revision stays on API 13. Take a later upstream fix only as an individual cherry-pick that keeps `DalamudPackager` 13.0.0 and an API 13 `ECommons` (`3.0.0.18-api13`). Before replacing or rebasing, list local commits with `git log --oneline HEAD --not --remotes`.
