using HarmonyLib;

namespace Cjayride.WeaponSwitchQueue
{
    /// <summary>
    /// Player.ToggleEquipped returns true and does nothing while InAttack() is true, so the hotbar
    /// press is silently dropped. Remember it here and apply it once the swing ends.
    /// While sprinting, vanilla queues the equip then CheckRun clears that queue every tick, so
    /// skip the bar and equip immediately.
    /// </summary>
    [HarmonyPatch(typeof(Player), "ToggleEquipped", new[] { typeof(ItemDrop.ItemData) })]
    internal static class PlayerToggleEquippedPatch
    {
        static float _savedDuration = -1f;
        static ItemDrop.ItemData _savedItem;

        static void Prefix(Player __instance, ItemDrop.ItemData item)
        {
            _savedDuration = -1f;
            _savedItem = null;

            if (!Plugin.QueueWeaponChanges.Value || __instance != Player.m_localPlayer)
            {
                return;
            }

            if (item == null || !item.IsEquipable() || __instance.InAttack())
            {
                return;
            }

            if (!__instance.IsRunning())
            {
                return;
            }

            _savedItem = item;
            _savedDuration = item.m_shared.m_equipDuration;
            item.m_shared.m_equipDuration = 0f;
        }

        static void Postfix(Player __instance, bool __result, ItemDrop.ItemData item)
        {
            if (_savedItem != null && _savedDuration >= 0f)
            {
                _savedItem.m_shared.m_equipDuration = _savedDuration;
                _savedItem = null;
                _savedDuration = -1f;
            }

            if (!Plugin.QueueWeaponChanges.Value || __instance != Player.m_localPlayer)
            {
                return;
            }

            if (!__result || item == null || !item.IsEquipable())
            {
                return;
            }

            if (!__instance.InAttack())
            {
                return;
            }

            WeaponQueue.Enqueue(__instance, item);
        }
    }
}
