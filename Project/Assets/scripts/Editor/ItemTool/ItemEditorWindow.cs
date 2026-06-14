using ItemSystem;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
namespace ItemSystem
{
    public class ItemEditorWindow : EditorWindow
    {
        private ItemDefinition currentItem;
        private Vector2 scrollPos;
        private string savePath = "Assets/Items";
        private bool showValidationErrors = false;
        private string lastValidationError = "";

        // Layout variants
        private enum LayoutVariant { HorizontalDashboard, VerticalDetailed }
        private LayoutVariant currentVariant = LayoutVariant.HorizontalDashboard;
        private string[] variantNames = { "Horizontal Dashboard", "Vertical Detailed" };

        // Item browser state
        private bool showItemBrowser = true;
        private Vector2 browserScroll;
        private string searchFilter = "";
        private List<ItemDefinition> allItems = new List<ItemDefinition>();
        private float browserWidth = 220;
        private bool isResizing = false;

        // Styles
        private GUIStyle headerStyle;
        private GUIStyle subheaderStyle;
        private GUIStyle tooltipStyle;

        [MenuItem("Tools/Item Creator Tool", priority = 100)]
        public static void ShowWindow()
        {
            var window = GetWindow<ItemEditorWindow>("Item Creator (Iterative Layouts)");
            window.minSize = new Vector2(600, 550);
            window.Show();
        }

        private void OnEnable()
        {
            EnsureSaveFolder();
            currentVariant = (LayoutVariant)EditorPrefs.GetInt("ItemEditorLayoutVariant", 0);
            showItemBrowser = EditorPrefs.GetBool("ItemBrowserVisible", true);
            browserWidth = EditorPrefs.GetFloat("ItemBrowserWidth", 220);

            RefreshItemList();

            // Styles
            headerStyle = new GUIStyle(EditorStyles.boldLabel) { fontSize = 13, margin = new RectOffset(0, 0, 10, 5) };
            subheaderStyle = new GUIStyle(EditorStyles.label) { fontSize = 11, fontStyle = FontStyle.Italic, normal = { textColor = new Color(0.7f, 0.7f, 0.7f) } };
            tooltipStyle = new GUIStyle(EditorStyles.miniLabel) { normal = { textColor = new Color(0.8f, 0.8f, 0.5f) } };
        }

        private void OnDisable()
        {
            EditorPrefs.SetBool("ItemBrowserVisible", showItemBrowser);
            EditorPrefs.SetFloat("ItemBrowserWidth", browserWidth);
        }

        private void EnsureSaveFolder()
        {
            if (!AssetDatabase.IsValidFolder(savePath))
                AssetDatabase.CreateFolder("Assets", "Items");
            if (!AssetDatabase.IsValidFolder(savePath + "/Components"))
                AssetDatabase.CreateFolder(savePath, "Components");
        }

        private void RefreshItemList()
        {
            allItems.Clear();
            string[] guids = AssetDatabase.FindAssets("t:ItemDefinition");
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var item = AssetDatabase.LoadAssetAtPath<ItemDefinition>(path);
                if (item != null)
                    allItems.Add(item);
            }
            allItems = allItems.OrderBy(i => i.displayName).ToList();
        }

        private void OnGUI()
        {
            DrawTopToolbar();

            // Split view: left = item browser, right = editor
            EditorGUILayout.BeginHorizontal();

            if (showItemBrowser)
                DrawItemBrowser();

            // Resizer
            if (showItemBrowser)
            {
                EditorGUILayout.BeginVertical(GUILayout.Width(4));
                Rect resizeRect = GUILayoutUtility.GetRect(4f, 20f);
                EditorGUI.DrawRect(resizeRect, new Color(0.3f, 0.3f, 0.3f));
                EditorGUILayout.EndVertical();
                HandleResize(resizeRect);
            }

            // Right panel: item editor
            EditorGUILayout.BeginVertical();

            if (currentItem == null)
            {
                DrawNoItemSelected();
            }
            else
            {
                scrollPos = EditorGUILayout.BeginScrollView(scrollPos);
                switch (currentVariant)
                {
                    case LayoutVariant.HorizontalDashboard:
                        DrawHorizontalDashboardLayout();
                        break;
                    case LayoutVariant.VerticalDetailed:
                        DrawVerticalDetailedLayout();
                        break;
                }
                EditorGUILayout.EndScrollView();
                DrawFooter();
            }

            EditorGUILayout.EndVertical();
            EditorGUILayout.EndHorizontal();
        }

        private void HandleResize(Rect rect)
        {
            EditorGUIUtility.AddCursorRect(rect, MouseCursor.ResizeHorizontal);
            if (Event.current.type == EventType.MouseDown && rect.Contains(Event.current.mousePosition))
                isResizing = true;
            if (isResizing && Event.current.type == EventType.MouseDrag)
            {
                browserWidth += Event.current.delta.x;
                browserWidth = Mathf.Clamp(browserWidth, 150, 400);
                Repaint();
            }
            if (Event.current.type == EventType.MouseUp)
                isResizing = false;
        }

        private void DrawItemBrowser()
        {
            EditorGUILayout.BeginVertical("box", GUILayout.Width(browserWidth));
            GUIContent folderIcon = EditorGUIUtility.IconContent("Folder Icon");
            folderIcon.text = " Saved Items";
            EditorGUILayout.LabelField(folderIcon, EditorStyles.boldLabel);

            // Search bar
            EditorGUILayout.BeginHorizontal();
            searchFilter = EditorGUILayout.TextField("Search", searchFilter);
            if (GUILayout.Button("X", GUILayout.Width(20)))
                searchFilter = "";
            EditorGUILayout.EndHorizontal();

            if (GUILayout.Button("Refresh List", GUILayout.Height(22)))
                RefreshItemList();

            EditorGUILayout.Space(5);
            browserScroll = EditorGUILayout.BeginScrollView(browserScroll);

            var filtered = string.IsNullOrEmpty(searchFilter) ? allItems : allItems.Where(i => i.displayName.ToLower().Contains(searchFilter.ToLower()) || i.itemID.ToLower().Contains(searchFilter.ToLower())).ToList();

            foreach (var item in filtered)
            {
                EditorGUILayout.BeginHorizontal();
                if (GUILayout.Button(item.displayName, currentItem == item ? "Button" : "ButtonLeft"))
                {
                    currentItem = item;
                    showValidationErrors = false;
                    GUIUtility.keyboardControl = 0; // release focus
                }
                GUIContent trashIcon = EditorGUIUtility.IconContent("TreeEditor.Trash");
                if (GUILayout.Button(trashIcon, GUILayout.Width(25), GUILayout.Height(18)))
                {
                    if (EditorUtility.DisplayDialog("Delete", $"Delete '{item.displayName}'? This cannot be undone.", "Delete", "Cancel"))
                    {
                        string path = AssetDatabase.GetAssetPath(item);
                        AssetDatabase.DeleteAsset(path);
                        RefreshItemList();
                        if (currentItem == item)
                            currentItem = null;
                    }
                }
                EditorGUILayout.EndHorizontal();
            }

            if (filtered.Count == 0)
                EditorGUILayout.HelpBox("No items found.", MessageType.Info);

            EditorGUILayout.EndScrollView();

            EditorGUILayout.Space();
            if (GUILayout.Button("Create New Item"))
                CreateNewItem();

            EditorGUILayout.EndVertical();
        }

        private void DrawTopToolbar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);

            if (GUILayout.Button("New", EditorStyles.toolbarButton, GUILayout.Width(40)))
                CreateNewItem();

            // Toggle browser button
            if (GUILayout.Button(showItemBrowser ? "Hide Browser" : "Show Browser", EditorStyles.toolbarButton, GUILayout.Width(100)))
                showItemBrowser = !showItemBrowser;

            GUILayout.Space(10);
            GUILayout.Label("Layout:", GUILayout.Width(45));
            int selected = GUILayout.Toolbar((int)currentVariant, variantNames, EditorStyles.toolbarButton);
            if (selected != (int)currentVariant)
            {
                currentVariant = (LayoutVariant)selected;
                EditorPrefs.SetInt("ItemEditorLayoutVariant", selected);
            }

            if (GUILayout.Button("New Component Script", EditorStyles.toolbarButton, GUILayout.Width(130)))
                CreateComponentTemplate();

            GUILayout.FlexibleSpace();
            if (currentItem != null)
                GUILayout.Label(currentItem.name, EditorStyles.toolbarTextField);

            EditorGUILayout.EndHorizontal();
        }

        // ---------------------- HORIZONTAL DASHBOARD (FIXED) ----------------------
        private void DrawHorizontalDashboardLayout()
        {
            EditorGUILayout.LabelField("Item Dashboard", headerStyle);
            EditorGUILayout.HelpBox("Horizontal layout: key fields at a glance. Components as horizontal strips.", MessageType.None);

            // Item header card - fixed alignment using EditorGUILayout consistently
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.BeginHorizontal();

            // Icon preview
            currentItem.icon = (Sprite)EditorGUILayout.ObjectField(currentItem.icon, typeof(Sprite), false, GUILayout.Width(60), GUILayout.Height(60));
            GUILayout.Space(10);

            // Main fields in a vertical group
            EditorGUILayout.BeginVertical();
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Name", GUILayout.Width(35));
            currentItem.displayName = EditorGUILayout.TextField(currentItem.displayName, GUILayout.Width(150));
            EditorGUILayout.LabelField("Value", GUILayout.Width(35));
            currentItem.baseValue = EditorGUILayout.IntField(currentItem.baseValue, GUILayout.Width(80));
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("ID", GUILayout.Width(35));
            currentItem.itemID = EditorGUILayout.TextField(currentItem.itemID, GUILayout.Width(150));
            if (GUILayout.Button("Generate", GUILayout.Width(70)))
            {
                currentItem.itemID = GenerateID(currentItem.displayName);
                EditorUtility.SetDirty(currentItem);
            }
            EditorGUILayout.EndHorizontal();

            currentItem.description = EditorGUILayout.TextField("Description", currentItem.description);
            EditorGUILayout.EndVertical();

            EditorGUILayout.EndHorizontal();
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(10);

            // Components as horizontal strips
            EditorGUILayout.LabelField("Components (horizontal strips)", subheaderStyle);

            if (currentItem.components.Count == 0)
            {
                EditorGUILayout.HelpBox("No components. Add one using the button below.", MessageType.Info);
            }
            else
            {
                for (int i = 0; i < currentItem.components.Count; i++)
                {
                    var comp = currentItem.components[i];
                    if (comp == null)
                    {
                        EditorGUILayout.HelpBox("Missing component reference", MessageType.Error);
                        continue;
                    }

                    EditorGUILayout.BeginVertical("box");
                    EditorGUILayout.BeginHorizontal();

                    // Component type
                    GUILayout.Label($"<b>{comp.GetType().Name}</b>", new GUIStyle(EditorStyles.boldLabel) { richText = true }, GUILayout.Width(130));

                    // Show first two editable fields inline (int/float)
                    var fields = comp.GetType().GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)
                        .Where(f => f.FieldType == typeof(int) || f.FieldType == typeof(float) || f.FieldType == typeof(string))
                        .Take(2);
                    foreach (var field in fields)
                    {
                        object val = field.GetValue(comp);
                        string display = $"{field.Name}: {val}";
                        GUILayout.Label(display, EditorStyles.miniLabel, GUILayout.Width(120));
                    }

                    GUILayout.FlexibleSpace();
                    if (GUILayout.Button("Edit", GUILayout.Width(50)))
                    {
                        Selection.activeObject = comp;
                    }
                    if (GUILayout.Button("Remove", GUILayout.Width(60)))
                    {
                        if (EditorUtility.DisplayDialog("Remove", $"Remove {comp.name}?", "Yes", "No"))
                        {
                            currentItem.components.RemoveAt(i);
                            EditorUtility.SetDirty(currentItem);
                            i--;
                            EditorGUILayout.EndHorizontal();
                            EditorGUILayout.EndVertical();
                            continue;
                        }
                    }
                    EditorGUILayout.EndHorizontal();
                    EditorGUILayout.EndVertical();
                }
            }

            if (GUILayout.Button("+ Add Component", GUILayout.Height(28)))
                ShowComponentMenu();
        }

        // ---------------------- VERTICAL DETAILED LAYOUT (unchanged) ----------------------
        private void DrawVerticalDetailedLayout()
        {
            GUIContent docIcon = EditorGUIUtility.IconContent("TextAsset Icon");
            docIcon.text = " Detailed Item Editor";
            EditorGUILayout.LabelField(docIcon, headerStyle);
            EditorGUILayout.HelpBox("Each field includes a tooltip. Components show full inspectors with help messages.", MessageType.Info);

            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField("Basic Information", EditorStyles.boldLabel);

            EditorGUILayout.BeginHorizontal();
            var idContent = new GUIContent("Item ID", "Unique identifier. Used for save/load and lookups. Auto-generate recommended.");
            currentItem.itemID = EditorGUILayout.TextField(idContent, currentItem.itemID);
            if (GUILayout.Button("Generate ID", GUILayout.Width(90)))
            {
                currentItem.itemID = GenerateID(currentItem.displayName);
                EditorUtility.SetDirty(currentItem);
            }
            EditorGUILayout.EndHorizontal();

            var nameContent = new GUIContent("Display Name", "The name shown to players in UI and tooltips.");
            currentItem.displayName = EditorGUILayout.TextField(nameContent, currentItem.displayName);

            var descContent = new GUIContent("Description", "Long description. Shown in inventory or item inspection.");
            currentItem.description = EditorGUILayout.TextArea(currentItem.description, GUILayout.Height(70));

            var iconContent = new GUIContent("Icon", "2D sprite displayed in inventory slots.");
            currentItem.icon = (Sprite)EditorGUILayout.ObjectField(iconContent, currentItem.icon, typeof(Sprite), false);

            var valueContent = new GUIContent("Base Value", "Gold / currency value when selling. Used by shop systems.");
            currentItem.baseValue = EditorGUILayout.IntField(valueContent, currentItem.baseValue);

            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(8);
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField("Modular Components", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("Components add functionality. Hover over any field for help.", tooltipStyle);

            if (currentItem.components.Count == 0)
            {
                EditorGUILayout.HelpBox("This item has no components. Add a DamageComponent to make it a weapon, or ConsumableComponent for potions.", MessageType.Warning);
            }

            for (int i = 0; i < currentItem.components.Count; i++)
            {
                var comp = currentItem.components[i];
                if (comp == null) continue;

                EditorGUILayout.BeginVertical("box");
                EditorGUILayout.BeginHorizontal();
                GUILayout.Label($"- {comp.GetType().Name}", EditorStyles.boldLabel, GUILayout.Width(150));
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Remove Component", GUILayout.Width(120)))
                {
                    if (EditorUtility.DisplayDialog("Confirm", $"Remove {comp.name} from item?", "Remove", "Cancel"))
                    {
                        currentItem.components.RemoveAt(i);
                        EditorUtility.SetDirty(currentItem);
                        i--;
                        EditorGUILayout.EndHorizontal();
                        EditorGUILayout.EndVertical();
                        continue;
                    }
                }
                EditorGUILayout.EndHorizontal();
                EditorGUILayout.Space(5);
                var editor = Editor.CreateEditor(comp);
                editor.OnInspectorGUI();
                DestroyImmediate(editor);

                if (comp is DamageComponent)
                    EditorGUILayout.HelpBox("Damage component: Used by weapons. Min/Max damage rolls on hit.", MessageType.None);
                else if (comp is ConsumableComponent)
                    EditorGUILayout.HelpBox("Consumable: Restores health/mana. Destroy on use means item is removed after consuming.", MessageType.None);
                else if (comp is EquippableComponent)
                    EditorGUILayout.HelpBox("Equippable: Determines which slot the item occupies and minimum level to equip.", MessageType.None);

                EditorGUILayout.EndVertical();
                EditorGUILayout.Space(5);
            }

            if (GUILayout.Button("+ Add New Component", GUILayout.Height(32)))
                ShowComponentMenu();

            EditorGUILayout.EndVertical();
        }

        private void DrawNoItemSelected()
        {
            GUILayout.FlexibleSpace();
            GUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            GUILayout.BeginVertical();
            GUILayout.Label("No item loaded", EditorStyles.boldLabel);
            GUILayout.Space(10);
            if (GUILayout.Button("Create New Item", GUILayout.Width(150)))
                CreateNewItem();
            if (GUILayout.Button("Load Existing Item", GUILayout.Width(150)))
                LoadItem();
            GUILayout.EndVertical();
            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();
            GUILayout.FlexibleSpace();
        }

        private void DrawFooter()
        {
            EditorGUILayout.Space(5);
            EditorGUILayout.BeginHorizontal();
            if (showValidationErrors && !string.IsNullOrEmpty(lastValidationError))
                EditorGUILayout.HelpBox(lastValidationError, MessageType.Error);
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("Validate", GUILayout.Width(80)))
            {
                showValidationErrors = true;
                bool valid = currentItem.ValidateAll(out lastValidationError);
                if (valid)
                {
                    EditorUtility.DisplayDialog("Validation", "Item is valid!", "OK");
                    showValidationErrors = false;
                }
            }
            if (GUILayout.Button("Save Item", GUILayout.Width(100)))
                SaveCurrentItem();
            EditorGUILayout.EndHorizontal();
        }

        // ---------------------- DATA METHODS ----------------------
        private void CreateNewItem()
        {
            string newName = "NewItem_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var newItem = CreateInstance<ItemDefinition>();
            newItem.displayName = newName;
            newItem.itemID = GenerateID(newName);
            currentItem = newItem;
            showValidationErrors = false;
            RefreshItemList(); // so the new item appears in browser after save
        }

        private void LoadItem()
        {
            string path = EditorUtility.OpenFilePanel("Select Item Definition", savePath, "asset");
            if (string.IsNullOrEmpty(path)) return;
            if (path.StartsWith(Application.dataPath))
                path = "Assets" + path.Substring(Application.dataPath.Length);
            var loaded = AssetDatabase.LoadAssetAtPath<ItemDefinition>(path);
            if (loaded != null)
            {
                currentItem = loaded;
                showValidationErrors = false;
            }
            else
            {
                EditorUtility.DisplayDialog("Error", "Failed to load item.", "OK");
            }
        }

        private void SaveCurrentItem()
        {
            if (currentItem == null)
            {
                EditorUtility.DisplayDialog("Error", "No item to save.", "OK");
                return;
            }
            if (!currentItem.ValidateAll(out string error))
            {
                EditorUtility.DisplayDialog("Validation Failed", error, "OK");
                return;
            }
            EnsureSaveFolder();

            string folderName = string.IsNullOrEmpty(currentItem.itemID) ? currentItem.displayName.Replace(" ", "_") : currentItem.itemID;
            folderName = folderName.Replace(" ", "_").Replace("/", "_");
            string itemFolder = $"{savePath}/{folderName}";

            if (!AssetDatabase.IsValidFolder(itemFolder))
            {
                // Ensure parent Items folder exists
                if (!AssetDatabase.IsValidFolder(savePath))
                    AssetDatabase.CreateFolder("Assets", "Items");
                AssetDatabase.CreateFolder(savePath, folderName);
            }

            string assetPath = $"{itemFolder}/{folderName}.asset";

            var existing = AssetDatabase.LoadAssetAtPath<ItemDefinition>(assetPath);
            if (existing != null && existing != currentItem)
            {
                if (!EditorUtility.DisplayDialog("Overwrite?", $"Asset exists at {assetPath}. Overwrite?", "Yes", "No"))
                    return;
                AssetDatabase.DeleteAsset(assetPath);
            }

            AssetDatabase.CreateAsset(currentItem, assetPath);
            currentItem.UpdateTimestamp();
            EditorUtility.SetDirty(currentItem);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            RefreshItemList();
            EditorUtility.DisplayDialog("Success", $"Saved to {assetPath}", "OK");
            EditorUtility.FocusProjectWindow();
            Selection.activeObject = currentItem;
        }

        private void ShowComponentMenu()
        {
            var componentTypes = GetDerivedTypes<ItemComponent>();
            GenericMenu menu = new GenericMenu();
            foreach (var type in componentTypes)
                menu.AddItem(new GUIContent(type.Name), false, () => AddComponentOfType(type));
            menu.ShowAsContext();
        }

        private void AddComponentOfType(Type componentType)
        {
            if (currentItem == null)
            {
                EditorUtility.DisplayDialog("Error", "Create or load an item first.", "OK");
                return;
            }

            // Ensure item is saved so we have a folder
            string itemFolder = GetItemFolderPath();
            if (string.IsNullOrEmpty(itemFolder))
            {
                if (EditorUtility.DisplayDialog("Save First",
                    "You need to save the item before adding components.\nSave now?", "Save", "Cancel"))
                {
                    SaveCurrentItem();
                    itemFolder = GetItemFolderPath();
                }
                if (string.IsNullOrEmpty(itemFolder)) return;
            }

            var newComponent = CreateInstance(componentType) as ItemComponent;
            string componentName = $"{componentType.Name}_{Guid.NewGuid().ToString().Substring(0, 8)}";
            newComponent.name = componentName;

            string assetPath = $"{itemFolder}/{componentName}.asset";
            AssetDatabase.CreateAsset(newComponent, assetPath);
            AssetDatabase.SaveAssets();

            currentItem.components.Add(newComponent);
            EditorUtility.SetDirty(currentItem);
            Debug.Log($"Added component {componentName} to {itemFolder}");
        }

        private string GenerateID(string baseName)
        {
            string clean = baseName.ToLower().Replace(" ", "_").Replace("-", "_");
            clean = System.Text.RegularExpressions.Regex.Replace(clean, @"[^a-z0-9_]", "");
            return clean + "_" + Guid.NewGuid().ToString().Substring(0, 6);
        }

        private List<Type> GetDerivedTypes<T>()
        {
            var types = new List<Type>();
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                try
                {
                    types.AddRange(assembly.GetTypes()
                        .Where(t => t.IsClass && !t.IsAbstract && t.IsSubclassOf(typeof(T)))
                        .ToArray());
                }
                catch { }
            }
            return types;
        }

        private string GetItemFolderPath()
        {
            if (currentItem == null) return null;

            string assetPath = AssetDatabase.GetAssetPath(currentItem);
            if (!string.IsNullOrEmpty(assetPath))
            {
                return System.IO.Path.GetDirectoryName(assetPath);
            }

            return null;
        }

        private void CreateComponentTemplate()
        {
            string templatePath = EditorUtility.SaveFilePanel("Save Component Script", "Assets", "NewComponent", "cs");
            if (string.IsNullOrEmpty(templatePath)) return;

            if (!templatePath.StartsWith(Application.dataPath))
            {
                EditorUtility.DisplayDialog("Error", "Script must be inside Assets folder.", "OK");
                return;
            }

            string relativePath = "Assets" + templatePath.Substring(Application.dataPath.Length);
            string className = System.IO.Path.GetFileNameWithoutExtension(relativePath);

            string template =
                $@"using UnityEngine;

                [CreateAssetMenu(fileName = ""{className}_"", menuName = ""Item System/Components/{className}"")]
                public class {className} : ItemComponent
                {{
                    [Header(""Component Settings"")]
                    // Add your fields here
                    public int exampleValue = 0;
                    
                    public override bool Validate(out string error)
                    {{
                        if (exampleValue < 0)
                        {{
                            error = ""exampleValue cannot be negative"";
                            return false;
                        }}
                        error = null;
                        return true;
                    }}
                }}";

            System.IO.File.WriteAllText(templatePath, template);
            AssetDatabase.Refresh();
            Debug.Log($"Created component template at {relativePath}");
        }
    }


}