using UnityEditor;
using UnityEngine;
namespace ItemSystem.Editors
{
    [CustomEditor(typeof(ItemDefinition))]
    public class ItemDefinitionInspector : Editor
    {
        private ItemDefinition item;

        private void OnEnable()
        {
            item = (ItemDefinition)target;
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            // Draw basic fields with better layout
            EditorGUILayout.LabelField("Basic Info", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("itemID"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("displayName"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("description"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("icon"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("baseValue"));

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Components", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("components"));

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Validation", EditorStyles.boldLabel);
            if (GUILayout.Button("Validate Item"))
            {
                if (item.ValidateAll(out string error))
                {
                    EditorUtility.DisplayDialog("Validation", "Item is valid!", "OK");
                }
                else
                {
                    EditorUtility.DisplayDialog("Validation Failed", error, "OK");
                }
            }

            // Read-only metadata
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Metadata", EditorStyles.boldLabel);
            EditorGUI.BeginDisabledGroup(true);
            EditorGUILayout.TextField("Created", serializedObject.FindProperty("creationDate").stringValue);
            EditorGUILayout.TextField("Modified", serializedObject.FindProperty("lastModified").stringValue);
            EditorGUI.EndDisabledGroup();

            serializedObject.ApplyModifiedProperties();
        }
    }
}