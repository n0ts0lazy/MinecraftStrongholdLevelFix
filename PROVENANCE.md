# Source provenance for MinecraftStrongholdLevelFix 0.3.0

Recovered source. ILSpy 9.1 decompilation of the published plug-in and preloader DLLs in recovered/. Each input DLL matches the corresponding Thunderstore member by SHA-256. The original authoring project is missing. The separately preserved editable plug-in reconstruction is in src/plugin/.

The [editable plug-in and preloader](editable/) both compile against the archived R.E.P.O. API, REPOLib 4.2.0 and BepInEx core. For each project under editable/, run `dotnet build -c Release` with `-p:HistoricalGameAssemblies=path` (game Managed directory), `-p:HistoricalREPOLib=path` (directory containing REPOLib.dll) and `-p:BepInExCore=path`. The recovered/ tree preserves the decompiler output with portable project paths. See [binary provenance](PROVENANCE.md) for the original assembly hashes.

[Original download](https://gcdn.thunderstore.io/live/repository/packages/nezzy-MinecraftStrongholdLevelFix-0.3.0.zip) Â· [Thunderstore version](https://thunderstore.io/c/repo/p/nezzy/MinecraftStrongholdLevelFix/v/0.3.0/) Â· [Archive checksum](release/SHA256SUMS) Â· [SHA-256 for every package file](release/contents.sha256)

The tag identifies this source snapshot and its verified package. It makes no claim of a byte-identical source rebuild. The archived manifest and its original dependency list are in [package/manifest.json](package/manifest.json).


| Assembly | Released SHA-256 | Rebuilt binary comparison |
|---|---|---|
| MinecraftStrongholdLevelFix | f2a15dc5cf2e555da3da1506bfec587ff49121edf6e4764fe30da280112721b9 | Different |
| MinecraftStrongholdLevelFix.Patcher | 4eb8ad8ffdef9176b5d540cc90461e93165d965f94dd734f080a52a68a8c8965 | Different |

Compilation and assembly comparisons were performed locally. Gameplay was not exercised for this historical reconstruction.
