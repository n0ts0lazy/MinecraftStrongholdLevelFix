# MinecraftStrongholdLevelFix 0.3.0

Compatibility fixes for AriIcedT's Minecraft Stronghold Level on R.E.P.O. 0.4.4.3.

Recovered source. ILSpy 9.1 decompilation of the published plug-in and preloader DLLs in recovered/. Each input DLL matches the corresponding Thunderstore member by SHA-256. The original authoring project is missing. The separately preserved editable plug-in reconstruction is in src/plugin/.

[Install this version from Thunderstore](https://thunderstore.io/c/repo/p/nezzy/MinecraftStrongholdLevelFix/v/0.3.0/) Â· [GitHub Release](https://github.com/n0ts0lazy/MinecraftStrongholdLevelFix/releases/tag/v0.3.0) Â· [Original package guide](package/README.md)

## Source and build

The [editable plug-in and preloader](editable/) both compile against the archived R.E.P.O. API, REPOLib 4.2.0 and BepInEx core. For each project under editable/, run `dotnet build -c Release` with `-p:HistoricalGameAssemblies=path` (game Managed directory), `-p:HistoricalREPOLib=path` (directory containing REPOLib.dll) and `-p:BepInExCore=path`. The recovered/ tree preserves the decompiler output with portable project paths. See [binary provenance](PROVENANCE.md) for the original assembly hashes.

[Provenance and checksums](PROVENANCE.md) Â· [MIT license for the original fix code](LICENSE)

## Version history

Each published version has a release branch named `release/<version>`, a matching `v<version>` tag and a [GitHub Release](https://github.com/n0ts0lazy/MinecraftStrongholdLevelFix/releases). The branch records the available source and package provenance for that version.
