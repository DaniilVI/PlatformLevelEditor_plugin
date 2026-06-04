using UnityEngine;

namespace PlatformerLevelEditor.LevelEditor
{
    public enum PlacementMode
    {
        Single,
        Line,
        Paint,
        Erase
    }

    public enum LineAnchorMode
    {
        FirstBlock,
        Center
    }

    public static class LevelEditorSession
    {
        public static bool IsActive;
        public static LevelObjectCatalog Catalog;
        public static LevelObjectDefinition SelectedDefinition;
        public static PlacementMode Mode = PlacementMode.Single;
        public static LineAnchorMode LineAnchor = LineAnchorMode.FirstBlock;
        public static float GridCellSize = 1f;
        public static string LevelName = "NewLevel";
        public static Transform LevelRoot;
        public static bool ShowGhostPreview = true;
        public static bool SnapToGrid = true;

        public static void Reset()
        {
            IsActive = false;
            Catalog = null;
            SelectedDefinition = null;
            Mode = PlacementMode.Single;
            LineAnchor = LineAnchorMode.FirstBlock;
            GridCellSize = 1f;
            LevelName = "NewLevel";
            LevelRoot = null;
            ShowGhostPreview = true;
            SnapToGrid = true;
        }
    }
}
