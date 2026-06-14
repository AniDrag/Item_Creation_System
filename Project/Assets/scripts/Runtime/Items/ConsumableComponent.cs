using UnityEngine;
namespace ItemSystem
{

    [CreateAssetMenu(fileName = "Consumable_", menuName = "Item System/Components/Consumable Component")]
    public class ConsumableComponent : ItemComponent
    {
        public int healthRestore = 0;
        public int manaRestore = 0;
        public bool destroyOnUse = true;
    }
}