using UnityEngine;
namespace REDACTED
{
    public abstract class ItemMold : MonoBehaviour
    {
        public ItemDataSignature Definition;

        public virtual void OnPickup(ItemDataSignature item) { }

        public virtual void OnUse(GameObject user) { }

        public virtual void OnDrop(Vector3 position) { }    

        public virtual void OnSelect() { }
    }
}