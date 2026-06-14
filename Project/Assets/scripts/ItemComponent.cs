using UnityEngine;
namespace ItemSystem
{
    [System.Serializable]
    public abstract class ItemComponent : ScriptableObject
    {
        [TextArea(2, 4)]
        public string description = "Component description";

        // Override this to add custom validation in derived classes
        public virtual bool Validate(out string error)
        {
            error = null;
            return true;
        }
    }
}