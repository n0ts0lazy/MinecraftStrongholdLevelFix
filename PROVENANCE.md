# Source provenance for MinecraftStrongholdLevelFix 0.4.0

Maintained plug-in and preloader source, continued from the earlier recovered fix. The final local release ZIP is byte-for-byte identical to the public package.

Build src/MinecraftStrongholdLevelFix.csproj and src/Patcher/MinecraftStrongholdLevelFix.Patcher.csproj with dotnet build -c Release. Pass -p:GameAssemblies=path to the game Managed directory, -p:BepInExCore=path to the BepInEx core directory and -p:REPOLibDll=path to the REPOLib DLL. Supply the dependencies from the package manifest.

[Original download](https://gcdn.thunderstore.io/live/repository/packages/nezzy-MinecraftStrongholdLevelFix-0.4.0.zip) Â· [Thunderstore version](https://thunderstore.io/c/repo/p/nezzy/MinecraftStrongholdLevelFix/v/0.4.0/) Â· [Archive checksum](release/SHA256SUMS) Â· [SHA-256 for every package file](release/contents.sha256)

The tag identifies this source snapshot and its verified package. It makes no claim of a byte-identical source rebuild. The archived manifest and its original dependency list are in [package/manifest.json](package/manifest.json).

The published source layout was compiled in a clean temporary copy with zero warnings and zero errors.
