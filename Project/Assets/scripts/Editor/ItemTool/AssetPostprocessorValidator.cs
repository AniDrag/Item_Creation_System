using UnityEditor;
using UnityEngine;
namespace ItemSystem.Editors
{
    public class AssetPostprocessorValidator : AssetPostprocessor
    {
        private static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths)
        {
            foreach (string assetPath in importedAssets)
            {
                var item = AssetDatabase.LoadAssetAtPath<ItemDefinition>(assetPath);
                if (item != null)
                {
                    if (!item.ValidateAll(out string error))
                    {
                        UnityEngine.Debug.LogWarning($"Validation warning for {assetPath}: {error}");
                    }
                }
            }
        }
    }

}
