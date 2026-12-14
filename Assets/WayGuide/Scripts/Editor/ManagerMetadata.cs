using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using WayGuide.Buildings;
using WayGuide.Campus;
using WayGuide.Data;
using WayGuide.Navigation;
using Object = UnityEngine.Object;
using static WayGuide.Editor.BuildingAuthoring;

namespace WayGuide.Editor
{
    public sealed partial class BuildingManager : EditorWindow
    {
        private PoiCategory editing, replacement;
        private string personId, repairValue = "";
        private DirectoryCsv.Plan plan;
        private int severity;

        private void PeopleTab()
        {
            if (Button("Create category"))
            {
                var asset = CreateAsset<PoiCategory>("Category");
                if (asset) { editing = asset; Refresh(); }
            }
            editing = Pick("Category asset",editing,false);
            if (editing)
            {
                Fields(editing,"stableId","displayName","english","turkish","aliases","color","icon");
                replacement = Pick("Reassign to",replacement,false);
                if (Directory)
                {
                    var used = Directory.entries.Where(e => e.category == editing).ToArray();
                    foreach (var e in used) EditorGUILayout.LabelField(e.stableId,e.displayName);
                    if (replacement && replacement != editing && used.Length > 0 && Button("Reassign listed rooms") &&
                        Confirm("Replace category on " + used.Length + " listed rooms in this directory?"))
                    {
                        Undo.RecordObject(Directory,"Reassign categories");
                        foreach (var p in used) p.category = replacement;
                        EditorUtility.SetDirty(Directory);
                    }
                }
            }
            if (!Directory) return;
            EditorGUILayout.LabelField("Professors · selected directory",EditorStyles.boldLabel);
            var people = Directory.entries.SelectMany(p => p.professors ?? Array.Empty<Professor>()).Where(p => p != null).GroupBy(p => p.personId);
            foreach (var group in people)
                if (Button(group.First().displayName + " · " + group.Key)) personId = group.Key;
            if (Entry != null && Button("New professor for " + Entry.displayName))
            {
                var person = new Professor { personId = Id("person"), displayName = "New professor", aliases = Array.Empty<string>() };
                Undo.RecordObject(Directory,"Assign new professor");
                Entry.professors = (Entry.professors ?? Array.Empty<Professor>()).Append(person).ToArray();
                personId = person.personId;
                EditorUtility.SetDirty(Directory);
            }
            if (string.IsNullOrEmpty(personId)) return;
            var source = Directory.entries.FirstOrDefault(e => e.professors?.Any(p => p.personId == personId) == true);
            if (source == null) return;
            var data = new SerializedObject(Directory);
            var assignment = data.FindProperty("entries").GetArrayElementAtIndex(Array.IndexOf(Directory.entries,source))
                .FindPropertyRelative("professors").GetArrayElementAtIndex(Array.FindIndex(source.professors,p => p.personId == personId));
            foreach (string field in new[]{"displayName","title","aliases"}) EditorGUILayout.PropertyField(assignment.FindPropertyRelative(field),true);
            data.ApplyModifiedProperties();
            var master = source.professors.First(p => p.personId == personId);
            Help("Edit the first assignment above. Synchronize by person ID after changes. Equal names remain independent.");
            if (Button("Synchronize assigned rooms") && Confirm("Copy this title, name and aliases to all assignments of " + personId + "?"))
            {
                Undo.RecordObject(Directory,"Synchronize professor");
                foreach (var e in Directory.entries)
                    if (e.professors != null)
                        for (int i=0;i<e.professors.Length;i++)
                            if (e.professors[i].personId == personId) e.professors[i] = JsonUtility.FromJson<Professor>(JsonUtility.ToJson(master));
                EditorUtility.SetDirty(Directory);
            }
            foreach (var e in Directory.entries)
            {
                bool assigned = e.professors?.Any(p => p.personId == personId) == true;
                string caption = e.displayName + " · " + e.code + " · " + e.floorName;
                if (!Button((assigned ? "Remove from " : "Assign to ") + caption)) continue;
                if (assigned && !Confirm("Remove assignment from " + caption + "? Removing the last assignment removes this inline record.")) continue;
                Undo.RecordObject(Directory,"Change professor assignment");
                e.professors = assigned ? e.professors.Where(p => p.personId != personId).ToArray() :
                    (e.professors ?? Array.Empty<Professor>()).Append(JsonUtility.FromJson<Professor>(JsonUtility.ToJson(master))).ToArray();
                EditorUtility.SetDirty(Directory);
            }
        }

        private void CsvTab()
        {
            Help("UTF-8 CSV · NEW creates a pending physical binding. Omitted entries stay intact. Review assignments before applying.");
            if (Button("Export CSV"))
            {
                string path = EditorUtility.SaveFilePanel("Export metadata","",building.Id,"csv");
                if (path.Length > 0 && (!System.IO.File.Exists(path) || Confirm("Overwrite " + path + "?")))
                    System.IO.File.WriteAllText(path,DirectoryCsv.Export(building,nav),new System.Text.UTF8Encoding(true));
            }
            if (Button("Preview CSV"))
            {
                plan = null;
                string path = EditorUtility.OpenFilePanel("Preview metadata","","csv");
                if (path.Length > 0) plan = DirectoryCsv.Preview(System.IO.File.ReadAllText(path,new System.Text.UTF8Encoding(false,true)),view,nav,categories);
            }
            if (plan == null) return;
            foreach (var error in plan.Errors) EditorGUILayout.HelpBox(error,MessageType.Error);
            foreach (var message in plan.Messages) EditorGUILayout.LabelField(message,EditorStyles.wordWrappedLabel);
            using (new EditorGUI.DisabledScope(!plan.Valid || plan.Count == 0))
                if (Button("Apply preview") && Confirm("Apply " + plan.Count + " rows including any professor replacements? Existing omitted rows remain."))
                {
                    DirectoryCsv.Apply(plan,view,nav,Assets<PoiCategory>());
                    Refresh();
                }
        }

        private void Validate(int mode) { RunChecks(mode); tab = 6; scroll = Vector2.zero; GUIUtility.ExitGUI(); }
        private void RunChecks(int mode)
        {
            checks = new BuildingChecks();
            if (mode == 2 && Entry != null && nav) { checks.Room(Entry,nav,Directory); return; }
            if (mode == 1 && floor && nav)
            {
                checks.Floor(floor,nav);
                if (floor.Floor && Directory) foreach (var p in Directory.entries.Where(e => e.floorId == floor.Floor.Id)) checks.Room(p,nav,Directory);
                return;
            }
            var loaded = Object.FindObjectsByType<BuildingView>();
            foreach (var b in mode == 3 ? definitions : new[]{building})
            {
                if (!b) continue;
                checks.Definition(b,definitions);
                if (!campus) checks.Warn(b,"Open Campus additively to check registration.");
                else if (campus.Buildings?.Count(r => r && r.Definition == b) != 1) checks.Error(b,"Register exactly one campus representation.");
                if (!b.Supported) continue;
                var match = loaded.FirstOrDefault(v => v.Definition == b && v.gameObject.scene.path == b.ScenePath);
                if (!match)
                {
                    if (SceneManager.GetSceneByPath(b.ScenePath).isLoaded) checks.Error(b,"Assign this definition to Building View.");
                    else checks.Warn(b,"Open the building scene for physical checks.");
                }
                else if (!match.TryGetComponent<BuildingNavigation>(out var controller)) checks.Error(match,"Add Building Navigation.");
                else checks.Building(match,controller);
            }
        }

        private void ValidationTab()
        {
            if (Button("Validate building")) RunChecks(0);
            if (floor && Button("Validate floor")) RunChecks(1);
            if (nav && Entry != null && Button("Validate POI")) RunChecks(2);
            if (Button("Validate all definitions and open scenes")) RunChecks(3);
            if (checks == null) return;
            EditorGUILayout.LabelField($"{checks.Errors} errors · {checks.Warnings} warnings");
            severity = EditorGUILayout.Popup("Severity", severity,new[]{"All","Info","Warning","Error"});
            issueFilter = EditorGUILayout.TextField("Filter issues",issueFilter);
            foreach (var issue in checks.Issues)
            {
                if (severity != 0 && (int)issue.severity != severity || issue.message.IndexOf(issueFilter,StringComparison.OrdinalIgnoreCase)<0) continue;
                EditorGUILayout.HelpBox(issue.message, issue.severity);
                if (issue.target && Button("Locate " + issue.target.name)) Locate(issue.target);
            }
        }

        private void Repair(Object target, string field, string old)
        {
            repairValue = EditorGUILayout.TextField("Replacement ID",repairValue);
            if (string.IsNullOrWhiteSpace(repairValue) || old == repairValue) return;
            var affected = target is FloorPresentation && Directory ? Directory.entries.Where(e => e.floorId == old).ToArray() : Array.Empty<Poi>();
            Help("Preview " + old + " → " + repairValue + ". Object references stay bound. Update external CSV keys. " +
                string.Join(", ",affected.Select(p => p.stableId)));
            if (!Button("Repair stable ID")) return;
            if (target is RoomLocation && (Directory.entries.Any(p => p.stableId == repairValue) || nav.Rooms.Any(r => r && r.Id == repairValue)) ||
                target is BuildingDefinition && definitions.Any(b => b.Id == repairValue) ||
                target is NavigationConnector && nav.Connectors.Any(c => c && c.Id == repairValue) ||
                target is FloorPresentation && (view.Floors.Any(f => f && f.Id == repairValue) ||
                    affected.Length > 0 && view.Floors.Count(f => f && f.Id == old) != 1))
                throw new InvalidOperationException("Duplicate or ambiguous ID. Resolve ownership first.");
            if (!Confirm("Apply the displayed identity change?")) return;
            Set(target,field,repairValue);
            if (target is RoomLocation)
            {
                Undo.RecordObject(Directory,"Repair matching directory ID");
                Directory.Find(old).stableId = repairValue;
                poiId = repairValue;
                EditorUtility.SetDirty(Directory);
            }
            if (affected.Length > 0)
            {
                Undo.RecordObject(Directory,"Repair referenced floor IDs");
                foreach (var p in affected) p.floorId = repairValue;
                EditorUtility.SetDirty(Directory);
            }
            repairValue = "";
            plan = null;
        }
    }
}
