using System.IO;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public static class ScriptableObjectAssetRenamer
{
    /// <summary>
    /// Renames the asset file of a ScriptableObject to the desired name.
    /// Returns true if successful or not needed.
    /// </summary>
    public static bool TryRenameTo(ScriptableObject so, string desiredName)
    {
#if UNITY_EDITOR
        // Avoid renaming during play mode
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return false;

        if (so == null || string.IsNullOrEmpty(desiredName))
            return false;

        string assetPath = AssetDatabase.GetAssetPath(so);
        if (string.IsNullOrEmpty(assetPath))
            return false; // Not a saved asset

        string currentName = Path.GetFileNameWithoutExtension(assetPath);
        string sanitized = SanitizeFileName(desiredName);

        if (currentName == sanitized)
            return true;

        string error = AssetDatabase.RenameAsset(assetPath, sanitized);
        if (string.IsNullOrEmpty(error))
        {
            EditorUtility.SetDirty(so);
            return true;
        }
        else
        {
            Debug.LogWarning($"Rename failed: {error}");
            return false;
        }
#else
        return false; // Do nothing in builds
#endif
    }

    private static string SanitizeFileName(string name)
    {
        foreach (char c in Path.GetInvalidFileNameChars())
            name = name.Replace(c, '_');
        return name.Replace(' ', '_').Replace('\t', '_');
    }
}