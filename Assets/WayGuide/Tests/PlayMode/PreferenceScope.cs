using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using WayGuide.Core;

namespace WayGuide.Tests.PlayMode
{
    /// <summary>Legacy suites start after language selection. Restore even absent keys after the run.</summary>
    [SetUpFixture]
    public sealed class PreferenceScope
    {
        private readonly List<System.Action> restore = new();
        [OneTimeSetUp]
        public void Save()
        {
            foreach (var name in new[] { "Language", "LanguageChosen", "Haptics", "BuildingLabels",
                "RoomLabels", "Sensitivity", "RouteStyle", "RouteAnimation" })
            {
                string key = AppSettings.Prefix + name;
                if (!PlayerPrefs.HasKey(key)) restore.Add(() => PlayerPrefs.DeleteKey(key));
                else if (name == "Language")
                {
                    var value = PlayerPrefs.GetString(key);
                    restore.Add(() => PlayerPrefs.SetString(key,value));
                }
                else if (name == "Sensitivity")
                {
                    var value = PlayerPrefs.GetFloat(key);
                    restore.Add(() => PlayerPrefs.SetFloat(key,value));
                }
                else
                {
                    var value = PlayerPrefs.GetInt(key);
                    restore.Add(() => PlayerPrefs.SetInt(key,value));
                }
                PlayerPrefs.DeleteKey(key);
            }
            PlayerPrefs.SetInt("WayGuide.LanguageChosen",1);
            PlayerPrefs.SetString("WayGuide.Language","en");
        }

        [OneTimeTearDown]
        public void Restore()
        {
            foreach (var action in restore) action();
            PlayerPrefs.Save();
        }
    }
}
