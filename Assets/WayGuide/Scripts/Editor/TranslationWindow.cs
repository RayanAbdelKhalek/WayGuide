using UnityEditor;
using UnityEngine;
using UnityEngine.Localization.Tables;

namespace WayGuide.Editor
{
    /// <summary>Edit the two directly referenced offline tables without registering remote groups.</summary>
    public sealed class TranslationWindow : EditorWindow
    {
        private StringTable english, turkish;
        private Vector2 positionInList;
        private string filter = "";

        [MenuItem("WayGuide/Interface translations")]
        public static void Open() => GetWindow<TranslationWindow>("WayGuide text");

        private void OnEnable()
        {
            english = AssetDatabase.LoadAssetAtPath<StringTable>("Assets/WayGuide/Mobile/Interface_en.asset");
            turkish = AssetDatabase.LoadAssetAtPath<StringTable>("Assets/WayGuide/Mobile/Interface_tr.asset");
        }

        private void OnGUI()
        {
            if (!english || !turkish) return;
            filter = EditorGUILayout.TextField("Find key", filter);
            if (GUILayout.Button("Save translations")) AssetDatabase.SaveAssets();
            positionInList = EditorGUILayout.BeginScrollView(positionInList);
            foreach (var key in english.SharedData.Entries)
            {
                if (!key.Key.Contains(filter,System.StringComparison.OrdinalIgnoreCase)) continue;
                EditorGUILayout.LabelField(key.Key,EditorStyles.boldLabel);
                Edit(english,key.Id);
                Edit(turkish,key.Id);
                EditorGUILayout.Space();
            }
            EditorGUILayout.EndScrollView();
        }

        private static void Edit(StringTable table,long id)
        {
            var entry = table.GetEntry(id);
            EditorGUILayout.BeginHorizontal();
            GUILayout.Label(table.LocaleIdentifier.Code,GUILayout.Width(26));
            EditorGUI.BeginChangeCheck();
            string value = EditorGUILayout.TextArea(entry?.Value ?? "");
            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(table,"Edit translation");
                table.AddEntry(id,value);
                EditorUtility.SetDirty(table);
            }
            EditorGUILayout.EndHorizontal();
        }
    }
}
