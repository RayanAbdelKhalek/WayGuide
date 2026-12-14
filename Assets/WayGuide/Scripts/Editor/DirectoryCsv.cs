using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using WayGuide.Buildings;
using WayGuide.Data;
using WayGuide.Navigation;

namespace WayGuide.Editor
{
    /// <summary>CSV is metadata only. Preview is pure and Apply repeats validation against current references.</summary>
    public static class DirectoryCsv
    {
        public const string Header = "buildingId,poiId,floorId,code,displayName,english,turkish,categoryId,aliases,professors,description,searchable,publiclyTraversable";
        public static IEnumerable<string[]> Parse(string csv)
        {
            var row = new List<string>();
            var cell = new StringBuilder();
            bool quoted = false, closed = false;
            csv = csv.TrimStart('\uFEFF');
            for (int i = 0; i <= csv.Length; i++)
            {
                char c = i == csv.Length ? '\n' : csv[i];
                if (quoted)
                {
                    if (c != '"') cell.Append(c);
                    else if (i + 1 < csv.Length && csv[i+1] == '"') { cell.Append('"'); i++; }
                    else { quoted = false; closed = true; }
                    continue;
                }
                if (c == ',' || c == '\n' || c == '\r')
                {
                    row.Add(cell.ToString());
                    cell.Clear();
                    closed = false;
                    if (c == ',') continue;
                    if (row.Count > 1 || row[0].Length > 0) yield return row.ToArray();
                    row.Clear();
                    if (c == '\r' && i+1 < csv.Length && csv[i+1] == '\n') i++;
                }
                else if (closed) throw new FormatException("Unexpected text after closing quote.");
                else if (c == '"' && cell.Length == 0) quoted = true;
                else if (c == '"') throw new FormatException("Quote inside unquoted field.");
                else cell.Append(c);
            }
            if (quoted) throw new FormatException("Unclosed quoted field.");
        }

        // Escape only nested list punctuation. Spreadsheet cells retain readable Turkish names.
        private static string Encode(string s) => (s ?? "").Replace("%","%25").Replace("|","%7C").Replace("~","%7E").Replace(";","%3B");
        private static string Decode(string s) => s.Replace("%3B",";").Replace("%7E","~").Replace("%7C","|").Replace("%25","%");
        private static string Aliases(string[] items) => string.Join("|", (items ?? Array.Empty<string>()).Select(Encode));
        private static string[] Values(string s) => s.Length == 0 ? Array.Empty<string>() : s.Split('|').Select(Decode).ToArray();
        private static string Staff(Professor p) => string.Join("~", Encode(p.personId), Encode(p.displayName), Encode(p.title), Aliases(p.aliases));
        private static Professor ReadStaff(string value)
        {
            var parts = value.Split('~');
            if (parts.Length != 4 || string.IsNullOrWhiteSpace(parts[0]) || string.IsNullOrWhiteSpace(parts[1]))
                throw new FormatException("Professor requires id~name~title~aliases.");
            return new Professor { personId = Decode(parts[0]), displayName = Decode(parts[1]), title = Decode(parts[2]), aliases = Values(parts[3]) };
        }
        private static string Line(string building, Poi p, bool walkable)
        {
            var fields = new[] { building, p.stableId, p.floorId, p.code, p.displayName, p.english, p.turkish,
                p.category ? p.category.stableId : "", Aliases(p.aliases), string.Join(";", (p.professors ?? Array.Empty<Professor>()).Select(Staff)),
                p.description, p.searchable.ToString(), walkable.ToString() };
            return string.Join(",", fields.Select(s => "\"" + (s ?? "").Replace("\"","\"\"") + "\""));
        }

        public static string Export(BuildingDefinition building, BuildingNavigation nav)
        {
            var lines = new List<string> { Header };
            foreach (var p in building.directory.entries)
            {
                var room = nav.Rooms.Single(r => r && r.Id == p.stableId);
                lines.Add(Line(building.Id, p, room.PubliclyTraversable));
            }
            return string.Join("\r\n", lines);
        }

        public sealed class Plan
        {
            public readonly List<string> Messages = new();
            public readonly List<string> Errors = new();
            internal readonly List<(Poi entry, bool walkable, int index, FloorNavigation floor)> Changes = new();
            internal string Source, Snapshot;
            public int Count => Changes.Count;
            public bool Valid => Errors.Count == 0;
        }

        public static Plan Preview(string csv, BuildingView view, BuildingNavigation nav, PoiCategory[] categories)
        {
            var plan = new Plan { Source = csv };
            var building = view.Definition;
            var entries = building.directory.entries;
            var seen = new HashSet<string>();
            var newRows = new HashSet<string>();
            int record = 0;
            try
            {
                if (string.IsNullOrWhiteSpace(building.Id)) throw new FormatException("Missing building ID.");
                if (entries.Any(e => string.IsNullOrWhiteSpace(e.stableId)) || entries.GroupBy(e => e.stableId).Any(g => g.Count() > 1))
                    throw new FormatException("Repair duplicate or missing directory IDs first.");
                plan.Snapshot = Export(building, nav) + JsonUtility.ToJson(building.directory);
                foreach (var fields in Parse(csv))
                {
                    record++;
                    if (record == 1)
                    {
                        if (!fields.SequenceEqual(Header.Split(','))) throw new FormatException("Expected " + Header);
                        continue;
                    }
                    try
                    {
                        if (fields.Length != 13 || fields[0] != building.Id) throw new FormatException("Expected 13 columns and matching building ID.");
                        string id = fields[1];
                        if (id == "NEW")
                        {
                            if (!newRows.Add(string.Join("\u001F",fields))) throw new FormatException("Repeated NEW row.");
                            id = BuildingAuthoring.Id("poi");
                        }
                        if (string.IsNullOrWhiteSpace(id) || id != id.Trim() || !seen.Add(id)) throw new FormatException("Blank or duplicate ID " + id);
                        var floor = nav.Floors.SingleOrDefault(f => f && f.Floor && f.Floor.Id == fields[2]);
                        var category = categories.SingleOrDefault(c => c && c.stableId == fields[7]);
                        if (!floor || !category || string.IsNullOrWhiteSpace(fields[4]) || string.IsNullOrWhiteSpace(fields[2]) ||
                            string.IsNullOrWhiteSpace(fields[7]) || string.IsNullOrWhiteSpace(category.displayName))
                            throw new FormatException("Invalid floor, category or display name.");
                        int index = Array.FindIndex(entries, e => e.stableId == id);
                        var room = nav.Rooms.SingleOrDefault(r => r && r.Id == id);
                        if (index >= 0 ? !room || room.Floor != floor : room != null)
                            throw new FormatException("Physical ID or floor mismatch. Move or repair in Rooms first.");
                        var p = new Poi { stableId = id, floorId = fields[2], floorName = floor.Floor.DisplayName,
                            code = fields[3], displayName = fields[4], english = fields[5], turkish = fields[6], category = category,
                            aliases = Values(fields[8]), professors = fields[9] == "" ? Array.Empty<Professor>() : fields[9].Split(';').Select(ReadStaff).ToArray(),
                            description = fields[10], searchable = bool.Parse(fields[11]), awaitingPlacement = index < 0 || entries[index].awaitingPlacement };
                        if (p.professors.GroupBy(person => person.personId).Any(g => g.Count() > 1))
                            throw new FormatException("Duplicate professor assignment.");
                        bool walkable = bool.Parse(fields[12]);
                        if (index >= 0 && Line(building.Id, entries[index], room.PubliclyTraversable) == Line(building.Id,p,walkable) && entries[index].floorName == p.floorName)
                            plan.Messages.Add("Unchanged " + id);
                        else
                        {
                            plan.Changes.Add((p, walkable, index, floor));
                            plan.Messages.Add((index < 0 ? "Create " : "Update ") + id + " · " + p.displayName);
                        }
                        if (p.awaitingPlacement) plan.Messages.Add("Warning · physical setup required for " + id);
                        if (room && room.PubliclyTraversable != walkable) plan.Messages.Add("Warning · review walkable geometry for " + id);
                        if (index >= 0 && !(entries[index].professors ?? Array.Empty<Professor>()).Select(Staff).SequenceEqual(p.professors.Select(Staff)))
                            plan.Messages.Add("Warning · replace professor assignments on " + id);
                    }
                    catch (Exception ex) { plan.Errors.Add("Record " + record + " · " + ex.Message); }
                }
                if (record == 0) throw new FormatException("Empty CSV.");
            }
            catch (Exception ex) { plan.Errors.Add("Preview failed · " + ex.Message); }
            return plan;
        }

        public static void Apply(Plan plan, BuildingView view, BuildingNavigation nav, PoiCategory[] categories)
        {
            if (!plan.Valid || EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Import blocked.");
            var directory = view.Definition.directory;
            var current = Preview(plan.Source, view, nav, categories);
            if (!current.Valid || current.Snapshot != plan.Snapshot || current.Count != plan.Count ||
                !current.Changes.Select(c => c.entry.category).SequenceEqual(plan.Changes.Select(c => c.entry.category)) ||
                plan.Changes.Any(c => !c.floor || !nav.Floors.Contains(c.floor) || c.floor.Floor.Id != c.entry.floorId ||
                    c.floor.Floor.DisplayName != c.entry.floorName || !c.entry.category || !categories.Contains(c.entry.category)))
                throw new InvalidOperationException("Data changed. Preview again.");
            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            try
            {
                Undo.RegisterCompleteObjectUndo(directory, "Import directory");
                foreach (var change in plan.Changes)
                {
                    RoomLocation room;
                    if (change.index < 0) room = BuildingAuthoring.AddRoom(view, nav, change.floor, change.entry, Vector3.zero);
                    else
                    {
                        directory.entries[change.index] = change.entry;
                        room = nav.Rooms.Single(r => r.Id == change.entry.stableId);
                    }
                    BuildingAuthoring.Set(room, "publiclyTraversable", change.walkable);
                }
                EditorUtility.SetDirty(directory);
                Undo.CollapseUndoOperations(group);
            }
            catch { Undo.RevertAllDownToGroup(group); throw; }
        }
    }
}
