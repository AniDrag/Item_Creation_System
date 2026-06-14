using System.Collections.Generic;
using UnityEngine;

namespace ItemSystem
{
    [CreateAssetMenu(fileName = "NewItem_", menuName = "Item System/Item Definition")]
    public class ItemDefinition : ScriptableObject
    {
        [Header("Basic Info")]
        public string itemID;
        public string displayName = "New Item";
        [TextArea(2, 4)]
        public string description = "";

        public Sprite icon;
        public int baseValue = 0;

        [Header("Components")]
        public List<ItemComponent> components = new List<ItemComponent>();

        [Header("Metadata (Read-only)")]
        [SerializeField] private string creationDate;
        [SerializeField] private string lastModified;

        private void OnEnable()
        {
            if (string.IsNullOrEmpty(creationDate))
                creationDate = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            lastModified = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        public void UpdateTimestamp()
        {
            lastModified = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        public T GetComponent<T>() where T : ItemComponent
        {
            foreach (var comp in components)
                if (comp is T tComp)
                    return tComp;
            return null;
        }

        public bool HasComponent<T>() where T : ItemComponent
        {
            return GetComponent<T>() != null;
        }

        // Full validation across all components
        public bool ValidateAll(out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(itemID))
            {
                errorMessage = "Item ID cannot be empty";
                return false;
            }

            if (string.IsNullOrWhiteSpace(displayName))
            {
                errorMessage = "Display name cannot be empty";
                return false;
            }

            foreach (var comp in components)
            {
                if (comp == null)
                {
                    errorMessage = "A component reference is missing (null). Remove it.";
                    return false;
                }

                if (!comp.Validate(out string compError))
                {
                    errorMessage = $"Component '{comp.name}' error: {compError}";
                    return false;
                }
            }

            errorMessage = null;
            return true;
        }
    }
}