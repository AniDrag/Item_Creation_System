using UnityEngine;
namespace ItemSystem
{
    [CreateAssetMenu(fileName = "Damage_", menuName = "Item System/Components/Damage Component")]
    public class DamageComponent : ItemComponent
    {
        public enum DamageType { Physical, Fire, Ice, Lightning }

        public int minDamage = 1;
        public int maxDamage = 10;
        public DamageType damageType = DamageType.Physical;

        public override bool Validate(out string error)
        {
            if (minDamage > maxDamage)
            {
                error = "Min damage cannot exceed max damage";
                return false;
            }
            error = null;
            return true;
        }
    }
}