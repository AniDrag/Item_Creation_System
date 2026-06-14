using UnityEngine;

namespace ItemSystem
{

    [CreateAssetMenu(fileName = "Equippable_", menuName = "Item System/Components/Equippable Component")]
    public class EquippableComponent : ItemComponent
    {
        public enum EquipmentSlot { Head, Chest, Weapon, Shield, Accessory }

        public EquipmentSlot slot;
        public int requiredLevel = 1;
    }
}
