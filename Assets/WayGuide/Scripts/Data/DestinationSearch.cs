using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace WayGuide.Data
{
    /// <summary>One cached row per destination, even when several names or professors match.</summary>
    public sealed class DestinationSearch
    {
        public sealed class Row
        {
            public BuildingDefinition Building;
            public Poi Room;
            internal readonly List<(string text, bool alias, bool person, bool code, int priority)> fields = new();
            public string Caption => Room == null ? Building.DisplayName + (Building.Supported ? " · Indoor map" : " · Unavailable")
                : $"{Room.code}  {Room.displayName} · {Room.category.displayName}\n{Building.DisplayName} · {Room.floorName}" +
                  (Room.professors?.Length > 0 ? "\n" + string.Join(", ", Room.professors.Select(p => $"{p.title} {p.displayName}")) : "");
        }

        private readonly List<Row> rows = new();
        private readonly int fuzzyMinimum;
        public IEnumerable<PoiCategory> Categories => rows.Where(r => r.Room != null).Select(r => r.Room.category).Distinct();
        private static readonly HashSet<string> Titles = new() { "prof", "professor", "profesor", "dr", "doktor", "doc", "docent", "yrd", "yardimci", "ogr", "uyesi", "ogretim", "gör", "gor" };

        // Fold dotted and dotless I before invariant casing. Preserve original display text on the asset.
        public static string Normalize(string input)
        {
            var result = new StringBuilder();
            bool gap = false;
            foreach (char c in (input ?? "").Replace('ı','i').Replace('İ','i').ToLowerInvariant().Normalize(NormalizationForm.FormD))
            {
                if (char.GetUnicodeCategory(c) == System.Globalization.UnicodeCategory.NonSpacingMark) continue;
                if (!char.IsLetterOrDigit(c)) { gap = result.Length > 0; continue; }
                if (gap) result.Append(' ');
                result.Append(c);
                gap = false;
            }
            return result.ToString();
        }

        private static string Person(string text) => string.Join(" ", text.Split(' ').SkipWhile(Titles.Contains));
        private static string Confusions(string code) => code.Replace('o','0').Replace('i','1').Replace('l','1');

        public DestinationSearch(IEnumerable<BuildingDefinition> buildings, bool campus, int fuzzyMinimum = 5)
        {
            this.fuzzyMinimum = Math.Max(4, fuzzyMinimum);
            var all = buildings.ToArray();
            foreach (var building in all)
            {
                if (!building || !building.IsValid || all.Count(b => b && b.Id == building.Id) != 1)
                    throw new ArgumentException("Missing or duplicate building identity.");
                if (campus)
                {
                    var row = new Row { Building = building };
                    Add(row, false, false, false, 1, building.DisplayName, building.english, building.turkish);
                    Add(row, true, false, false, 1, building.aliases);
                    rows.Add(row);
                }
                if (!building.Supported) continue;
                if (!building.directory) throw new ArgumentException("Missing directory for " + building.DisplayName);
                string error = building.directory.ValidateMetadata();
                if (error != null) throw new ArgumentException(error);
                foreach (var room in building.directory.entries)
                {
                    if (!room.searchable || room.awaitingPlacement) continue;
                    var row = new Row { Building = building, Room = room };
                    Add(row, false, false, true, 0, room.code);
                    Add(row, false, false, false, 1, room.displayName, room.english, room.turkish);
                    Add(row, true, false, false, 1, room.aliases);
                    var category = room.category;
                    Add(row, false, false, false, 3, category.displayName, category.english, category.turkish);
                    Add(row, true, false, false, 3, category.aliases);
                    if (room.professors != null)
                        foreach (var person in room.professors)
                        {
                            Add(row, false, true, false, 2, person.displayName);
                            Add(row, true, true, false, 2, person.aliases);
                        }
                    rows.Add(row);
                }
            }
        }

        private static void Add(Row row, bool alias, bool person, bool code, int priority, params string[] values)
        {
            if (values == null) return;
            foreach (string value in values)
            {
                string text = Normalize(value);
                if (person) text = Person(text);
                if (code) text = text.Replace(" ", "");
                if (text.Length > 0) row.fields.Add((text, alias, person, code, priority));
            }
        }

        public List<Row> Find(string input, PoiCategory filter = null)
        {
            string query = Normalize(input);
            if (query.Length == 0) return new List<Row>();
            string person = Person(query), compact = query.Replace(" ", "");
            bool codeLike = Regex.IsMatch(compact, @"^[a-z]{0,3}\d[a-z0-9]*$");
            var scores = new List<(Row row, int score)>();
            foreach (var row in rows)
            {
                if (filter && row.Room?.category != filter) continue;
                int best = int.MaxValue;
                foreach (var field in row.fields)
                {
                    string key = field.code ? compact : field.person ? person : query;
                    if (key.Length == 0) continue;
                    int tier = Rank(field.text, key, field.alias, field.code, codeLike);
                    if (tier >= 0) best = Math.Min(best, tier * 10 + field.priority);
                }
                if (best < int.MaxValue) scores.Add((row, best));
            }
            return scores.OrderBy(x => x.score).ThenBy(x => x.row.Building.Id, StringComparer.Ordinal)
                .ThenBy(x => x.row.Room?.stableId, StringComparer.Ordinal).Select(x => x.row).ToList();
        }

        private int Rank(string text, string key, bool alias, bool code, bool codeLike)
        {
            if (text == key) return alias ? 1 : 0;
            if (text.StartsWith(key, StringComparison.Ordinal)) return 2;
            if (code) return key.Length >= 3 && Confusions(text) == Confusions(key) ? 5 : -1;
            if (codeLike) return -1;
            if (text.Contains(key)) return 3;
            if (key.Contains(' ') && key.Split(' ').All(token => text.Split(' ').Any(word => word.StartsWith(token, StringComparison.Ordinal)))) return 4;
            if (key.Length < fuzzyMinimum || key.Length > 64 || key.Any(char.IsDigit)) return -1;
            return OneEdit(text, key) || text.Split(' ').Any(word => OneEdit(word, key)) ? 6 : -1;
        }

        // Bounded distance one. At the first mismatch only one skip, substitution or adjacent swap is possible.
        public static bool OneEdit(string a, string b)
        {
            if (Math.Abs(a.Length - b.Length) > 1) return false;
            if (a.Length > b.Length) (a,b) = (b,a);
            int i = 0;
            while (i < a.Length && a[i] == b[i]) i++;
            if (i == a.Length) return true;
            if (a.Length != b.Length) return a.AsSpan(i).SequenceEqual(b.AsSpan(i + 1));
            return a.AsSpan(i + 1).SequenceEqual(b.AsSpan(i + 1)) ||
                (i + 1 < a.Length && a[i] == b[i + 1] && a[i + 1] == b[i] && a.AsSpan(i + 2).SequenceEqual(b.AsSpan(i + 2)));
        }
    }
}
