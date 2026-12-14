using System;
using System.Collections.Generic;
using UnityEngine;

namespace WayGuide.Data
{
    [Serializable]
    public sealed class Professor
    {
        public string personId;
        public string displayName, title;
        public string[] aliases;
    }

    [Serializable]
    public sealed class Poi
    {
        public string stableId, floorId, floorName, displayName, english, turkish, code;
        public PoiCategory category;
        public string[] aliases;
        public Professor[] professors;
        [TextArea] public string description;
        public bool searchable = true;
        [HideInInspector] public bool awaitingPlacement;
    }

    /// <summary>Scene-independent metadata. Only the owning building and stable POI ID identify a destination.</summary>
    [CreateAssetMenu(menuName = "WayGuide/Building Directory")]
    public sealed class BuildingDirectory : ScriptableObject
    {
        public Poi[] entries = Array.Empty<Poi>();

        public Poi Find(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return null;
            Poi match = null;
            foreach (var entry in entries)
            {
                if (entry == null || entry.stableId != id) continue;
                if (match != null) return null; // Never guess between duplicate bindings.
                match = entry;
            }
            return match;
        }

        public string ValidateMetadata()
        {
            var categories = new Dictionary<string, PoiCategory>();
            foreach (var entry in entries)
            {
                if (entry == null || Find(entry.stableId) == null)
                    return "Missing or duplicate POI ID: " + entry?.stableId;
                if (string.IsNullOrWhiteSpace(entry.floorId) || string.IsNullOrWhiteSpace(entry.floorName) ||
                    string.IsNullOrWhiteSpace(entry.displayName)) return "Missing floor or name for " + entry.stableId;
                var category = entry.category;
                if (!category || string.IsNullOrWhiteSpace(category.stableId) || string.IsNullOrWhiteSpace(category.displayName) ||
                    (categories.TryGetValue(category.stableId, out var other) && other != category))
                    return "Invalid category for " + entry.stableId;
                categories[category.stableId] = category;
            }
            return null;
        }
    }
}
