# MinecraftStrongholdLevelFix 0.4.0

Compatibility fixes for AriIcedT's Minecraft Stronghold Level on R.E.P.O. 0.5.0.

Maintained plug-in and preloader source, continued from the earlier recovered fix. The final local release ZIP is byte-for-byte identical to the public package.

[Install this version from Thunderstore](https://thunderstore.io/c/repo/p/nezzy/MinecraftStrongholdLevelFix/v/0.4.0/) Ã‚Â· [GitHub Release](https://github.com/n0ts0lazy/MinecraftStrongholdLevelFix/releases/tag/v0.4.0) Ã‚Â· [Original package guide](package/README.md)

## Source and build

Build src/MinecraftStrongholdLevelFix.csproj and src/Patcher/MinecraftStrongholdLevelFix.Patcher.csproj with dotnet build -c Release. Pass -p:GameAssemblies=path to the game Managed directory, -p:BepInExCore=path to the BepInEx core directory and -p:REPOLibDll=path to the REPOLib DLL. Supply the dependencies from the package manifest.

[Provenance and checksums](PROVENANCE.md) Ã‚Â· [MIT license for the original fix code](LICENSE)

## Version history

Each published version has a release branch named `release/<version>`, a matching `v<version>` tag and a [GitHub Release](https://github.com/n0ts0lazy/MinecraftStrongholdLevelFix/releases). The branch records the available source and package provenance for that version.

| Version | Source | Release |
|---|---|---|
| [0.1.0](https://github.com/n0ts0lazy/MinecraftStrongholdLevelFix/tree/release/0.1.0) | Recovered plug-in and preloader | [v0.1.0](https://github.com/n0ts0lazy/MinecraftStrongholdLevelFix/releases/tag/v0.1.0) |
| [0.2.0](https://github.com/n0ts0lazy/MinecraftStrongholdLevelFix/tree/release/0.2.0) | Recovered plug-in and preloader | [v0.2.0](https://github.com/n0ts0lazy/MinecraftStrongholdLevelFix/releases/tag/v0.2.0) |
| [0.3.0](https://github.com/n0ts0lazy/MinecraftStrongholdLevelFix/tree/release/0.3.0) | Recovered plug-in and preloader | [v0.3.0](https://github.com/n0ts0lazy/MinecraftStrongholdLevelFix/releases/tag/v0.3.0) |
| [0.4.0](https://github.com/n0ts0lazy/MinecraftStrongholdLevelFix/tree/release/0.4.0) | Maintained plug-in and preloader | [v0.4.0](https://github.com/n0ts0lazy/MinecraftStrongholdLevelFix/releases/tag/v0.4.0) |

The published source layout was compiled in a clean temporary copy with zero warnings and zero errors.
