# WeaponSwitchQueue — sprint hotbar switch

## Goal
- Hotbar switch while holding run actually equips. No Jotunn (this mod never used it).

## Status
- Completed (1.0.6)

## Changes
- Prefix on `Player.ToggleEquipped`: while `IsRunning()` and not `InAttack()`, set equip duration to 0 so vanilla calls `EquipItem`/`UnequipItem` instead of `QueueEquipAction` (which `CheckRun` clears every tick).
- Attack-queue path unchanged.

## Build
- `dotnet build ... -c Release` succeeded, 0 warnings.
- DLL: `D:\AI-Agent-Projects\cjaycraft\Cjayride.WeaponSwitchQueue\bin\Release\net481\Cjayride.WeaponSwitchQueue.dll`
- ZIP: `D:\AI-Agent-Projects\cjaycraft\Cjayride.WeaponSwitchQueue\dist\cjayride-WeaponSwitchQueue-1.0.6.zip` (flat: manifest.json, icon.png, README.md, CHANGELOG.md, Cjayride.WeaponSwitchQueue.dll)

## Notes
- Does not depend on Jotunn. BepInEx only: `denikson-BepInExPack_Valheim-5.4.2360`.
- Game `assembly_valheim.dll` last write 2026-12-01; `ToggleEquipped` / `CheckRun` still match.

## Next
- In-game: hold run, press hotbar 1–8; also queue a switch mid-swing then keep sprinting.
