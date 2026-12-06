# 1.0.6

- Fix: hotbar weapon switches while sprinting (including holding a rebound run key such as S) now equip immediately. Valheim still clears the equip bar every sprint tick, so a normal queued equip never finished unless you were already mid-swing.

# 1.0.5

- Re-verified against Valheim 1.0.21 (local `assembly_valheim.dll` dated 2026-10-28; `Player.ToggleEquipped` / `HideHandItems` still compile).
- Faster idle frames: skip queue ticks when nothing is pending; check sheath keys before `TakeInput`; skip Harmony and Update on dedicated servers.

# 1.0.4

- Verified against Valheim 1.0.21 (Release build).
- BepInEx dependency set to `denikson-BepInExPack_Valheim-5.4.2360`.

# 1.0.3

- Fix: a queued weapon switch still applies while you are sprinting. Valheim clears its equip bar on every sprint tick, so the switch was wiped before it finished. Standing still is unchanged.

# 1.0.2

- Fix: the queue is drained from the plugin's own update loop. 1.0.0 and 1.0.1 attached every patch to `Player.ToggleEquipped`, so a queued switch was never applied.
- Queue remembers whether the press meant equip or unequip, and drops it if the item leaves your inventory or the attack never ends (`QueueSeconds`).
- New: `InstantEquip` (off) and `DebugLogging` (off).

# 1.0.1

- Fix: patch Player.ToggleEquipped (not Humanoid). Hotbar switches during attacks are queued again.

# 1.0.0

- Queue hotbar weapon changes during attacks; apply on next FixedUpdate after the swing ends.
- Optional queued hide (sheath) with instant or animated hide.
