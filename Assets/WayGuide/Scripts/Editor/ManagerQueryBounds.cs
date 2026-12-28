using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using WayGuide.Navigation;

namespace WayGuide.Editor
{
    public sealed partial class BuildingManager
    {
        private bool showQueryBounds;
        private Vector3 queryPadding = new Vector3(.5f, 2f, .5f);

        private void QueryBoundsControls()
        {
            EditorGUI.BeginChangeCheck();
            Fields(floor,"surface","snappingTolerance","localQueryBounds");
            showQueryBounds = EditorGUILayout.Toggle("Show Query Bounds", showQueryBounds);
            if (EditorGUI.EndChangeCheck()) SceneView.RepaintAll();
            queryPadding = EditorGUILayout.Vector3Field(
                new GUIContent("Padding per side (m)", "Extra local metres on both sides of each axis. Y gives vertical clearance."),
                queryPadding);
            if (Button("Recalculate Query Bounds")) PreviewQueryBounds(new[] { floor });
            if (Button("Recalculate All Floors")) PreviewQueryBounds(nav.Floors);
        }

        private void PreviewQueryBounds(FloorNavigation[] targets)
        {
            var changes = new List<(FloorNavigation floor, Bounds bounds)>();
            var preview = new StringBuilder("Local metres, including padding.\n");
            foreach (var target in targets)
            {
                string name = target && target.Floor ? target.Floor.DisplayName : "Missing floor";
                string problem = BuildingChecks.BakeProblem(target, nav);
                if (problem == null && QueryBoundsAuthoring.TryCalculate(target, queryPadding, out var proposed, out problem))
                {
                    changes.Add((target, proposed));
                    preview.AppendLine($"{name}   Center {proposed.center:F3}   Size {proposed.size:F3}");
                }
                else preview.AppendLine($"{name} skipped — {problem}");
            }
            if (changes.Count == 0)
            {
                EditorUtility.DisplayDialog("No changes", preview.ToString(), "Close");
                return;
            }
            if (!EditorUtility.DisplayDialog("Preview Local Query Bounds", preview.ToString(), "Apply", "Cancel")) return;

            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            foreach (var change in changes) QueryBoundsAuthoring.Apply(change.floor, change.bounds);
            Undo.SetCurrentGroupName("Recalculate Local Query Bounds");
            Undo.CollapseUndoOperations(group);
            SceneView.RepaintAll();
        }

        private void DrawQueryBounds()
        {
            if (!showQueryBounds || tab != 1 || !floor || !floor.Floor || !floor.Floor.NavigationRoot) return;
            var bounds = QueryBoundsAuthoring.Read(floor);
            var depth = Handles.zTest;
            using var scope = new Handles.DrawingScope(Color.cyan, floor.Floor.NavigationRoot.localToWorldMatrix);
            try
            {
                Handles.zTest = CompareFunction.Always;
                Handles.DrawWireCube(bounds.center, bounds.size);
                Handles.Label(bounds.center + Vector3.up * bounds.extents.y,
                    $"{floor.Floor.DisplayName}   Local Query Bounds   {bounds.size:F2} m", EditorStyles.helpBox);
            }
            finally { Handles.zTest = depth; }
        }
    }
}
