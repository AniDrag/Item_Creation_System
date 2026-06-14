using AniDrag.Utility;
using System;
using UnityEditor;
using UnityEngine;
namespace REDACTED
{
    [CreateAssetMenu(menuName = "Items/Item Definition")]
    public class ItemDataSignature : ScriptableObject
    {
        [Header("item data")]
        public string ID;
        public string ItemName;
        public string Description;

        [Header("view data")]
        public GameObject WorldMesh;
        public Sprite Icon;

        [Header("Sorting data")]
        [field: SerializeField] public char letter { get; private set; }
        [field: SerializeField] public ItemType Type { get; private set; }
        [field: SerializeField] public Rarity Rarity { get; private set; }

        [Button]
        void GenerateID()
        {
            if (string.IsNullOrEmpty(ID))
                ID = Guid.NewGuid().ToString();
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            GenerateID();
            // Delay the rename to let Unity finish its current validation cycle
            EditorApplication.delayCall += () =>
            {
                if (this != null)
                    ScriptableObjectAssetRenamer.TryRenameTo(this, ItemName);
            };
        }
#endif
    }

    public enum ItemType
    {
        Debug,
        Equipment,
        Consumable,
        Material,
        Quest
    }

    public enum Rarity
    {
        Common,
        Uncommon,
        Rare,
        Epic,
        Legendary,
        Unique
    }
}