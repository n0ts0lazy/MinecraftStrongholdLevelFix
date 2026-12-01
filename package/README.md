# Minecraft Stronghold Level Fix

Compatibility patch for **Minecraft Stronghold Level** by AriIcedT on R.E.P.O. `0.4.4.3`.

This is one of my favorite custom maps, so I wanted to help keep it playable after the game updates.

## Fixes

- Attempts to prevent the duplicate Iron Pickaxe / Iron Sword map error, which can sometimes crash the game when more than one exists.
- Replaces each malformed Stronghold Minecart with a dedicated Minecart-sized network prefab. The host creates the replacement and clients receive that exact Photon object.
- Keeps the Minecart visual synchronized from the locally loaded map object without packaging any Minecraft Stronghold mesh, material, or texture assets. It does not load or fall back to a Small Cart at runtime.
- Prevents multiplayer inventory warning floods from legacy Stronghold items when they are equipped or unequipped.
- Repairs the Carved Pumpkin's missing inventory icon.
- Fixed audio issues after the Cosmetics update in R.E.P.O. `0.4.4.3`.

## Compatibility

- R.E.P.O. `0.4.4.3`
- Minecraft Stronghold Level `1.14.0`
- REPOLib `4.2.0`

Install on the host and all clients. This package is a patch only: install the original Minecraft Stronghold Level separately.

## Credits

- Original Minecraft Stronghold Level map by AriIcedT.
- REPOLib by Zehs / CritHaxXoG.
- Compatibility fix by nezzy.

AI-assisted development. Tested on R.E.P.O. `0.4.4.3`.
