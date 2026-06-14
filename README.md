# Unity Item Creator Tool

**Editor extension** that streamlines game item creation – modular components, validation, and asset persistence – all without writing code.

## Features
- 🧩 **Modular components** – add Damage, Consumable, or Equippable pieces via dropdown
- 🔄 **Two layouts** – switch between *Horizontal Dashboard* (compact) and *Vertical Detailed* (tooltips + help boxes)
- 📁 **Item browser** – resizable sidebar shows all saved items; click to edit, search, or delete
- ✅ **Validation & safe saving** – checks for empty IDs, duplicate IDs, missing references, component errors
- 🎨 **IMGUI based** – works in Unity 6.2, no external dependencies

## How to Use
1. Open `Tools > Item Creator Tool`
2. Click **New Item** or load an existing one from the left browser
3. Fill basic info (ID auto‑generates from name)
4. Click **+ Add Component** to attach functionality
5. Press **Validate** to check for errors
6. Click **Save Item** – asset saved to `Assets/Items/`

## Installation
Copy all scripts into your Unity project:
- Runtime scripts → `Assets/Scripts/Runtime/Items/`
- Editor scripts → `Assets/Editor/ItemTool/`

## Requirements
- Unity 2022.3 or newer (tested on Unity 6.2)

## License
MIT – free to use and modify.
