using NUnit.Framework;
using UnityEngine;
using UnityEditor;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;
using WayGuide.Core;
using WayGuide.UI;

namespace WayGuide.Tests.EditMode
{
    public sealed class MobileTests
    {
        private static T Asset<T>(string name) where T : Object =>
            AssetDatabase.LoadAssetAtPath<T>("Assets/WayGuide/Mobile/" + name + ".asset");

        [Test]
        public void LoadDefaultsValidateAndReadLegacyKeys()
        {
            var owner = new GameObject("Preferences");
            var preferences = owner.AddComponent<AppSettings>();
            string[] keys = { "WayGuide.RouteStyle", "WayGuide.RouteAnimation", "WayGuide.LanguageChosen", "WayGuide.Haptics" };
            int?[] saved = System.Array.ConvertAll(keys,k => PlayerPrefs.HasKey(k) ? (int?)PlayerPrefs.GetInt(k) : null);
            try
            {
                foreach (string key in keys) PlayerPrefs.DeleteKey(key);
                preferences.Load();
                Assert.That(preferences.Chosen || preferences.Motion,Is.False);
                Assert.That(preferences.Haptics,Is.True);
                PlayerPrefs.SetInt(keys[0],2);
                PlayerPrefs.SetInt(keys[1],1);
                preferences.Load();
                Assert.That(preferences.Motion,Is.True);
                Assert.That((int)preferences.Style,Is.EqualTo(2));
                PlayerPrefs.SetInt(keys[0],-2);
                preferences.Load();
                Assert.That((int)preferences.Style,Is.Zero);
            }
            finally
            {
                Object.DestroyImmediate(owner);
                for (int i=0;i<keys.Length;i++)
                    if (saved[i].HasValue) PlayerPrefs.SetInt(keys[i],saved[i].Value);
                    else PlayerPrefs.DeleteKey(keys[i]);
                PlayerPrefs.Save();
            }
        }

        [Test]
        public void ThemeIncludesTurkishGlyphs()
        {
            var theme = Asset<MobileTheme>("Theme");
            Assert.That(ColorUtility.ToHtmlStringRGB(theme.primary),Is.EqualTo("861F41"));
            Assert.That(theme.heading,Is.GreaterThan(theme.body));
            foreach (var face in new[] { theme.regular, theme.semibold })
                foreach (char letter in "ÇçĞğİıÖöŞşÜü")
                    Assert.That(face.HasCharacter(letter),Is.True,letter.ToString());
        }

        [TestCase("tr"),TestCase("en")]
        public void LocaleContainsEveryEntry(string code)
        {
            var table = Asset<StringTable>("Interface_" + code);
            Assert.That(table.LocaleIdentifier,Is.EqualTo(Asset<Locale>(code).Identifier));
            Assert.That(table.Count,Is.GreaterThan(70));
            foreach (var entry in table.SharedData.Entries)
            {
                var value = table.GetEntry(entry.Key)?.Value;
                Assert.That(value,Is.Not.Null.And.Not.Empty,entry.Key);
                Assert.DoesNotThrow(() => string.Format(value,1,2,3,4,5,6));
            }
        }

        [Test]
        public void MetadataFallsBackToOriginalThenAlternate()
        {
            Assert.That(AppSettings.Name("Original","","Diğer"),Is.EqualTo("Original"));
            Assert.That(AppSettings.Name("","","Diğer"),Is.EqualTo("Diğer"));
        }

        [TestCase(-1f,.5f),TestCase(float.NaN,1f),TestCase(99f,2f)]
        public void SensitivityBounds(float input,float expected) =>
            Assert.That(AppSettings.Bound(input),Is.EqualTo(expected));

        [TestCase(1280),TestCase(1560),TestCase(1600),TestCase(960)]
        public void InsetsAreNormalized(int height)
        {
            var area = SafeArea.Normalize(new Rect(0,40,720,height-100),new Vector2(720,height));
            Assert.That(area.yMin,Is.EqualTo(40f/height));
            Assert.That(area.yMax,Is.EqualTo(1-60f/height).Within(.00001));
        }

        private static void Feed(FramePolicy policy,int count,float seconds)
        {
            for (int i=0;i<count;i++) policy.Sample(seconds,false);
        }

        [Test]
        public void BriefSlowFramesAndSpikesRecover()
        {
            var policy = new FramePolicy();
            Feed(policy,300,1f/60);
            policy.Sample(18,false);
            Feed(policy,55,.05f);
            Feed(policy,600,1f/60);
            Assert.That(policy.Reduced,Is.False);
        }

        [Test]
        public void SlowWindowsLatchAndNeverOscillate()
        {
            var policy = new FramePolicy();
            Feed(policy,140,.05f);
            Assert.That(policy.Reduced,Is.True);
            policy.Interrupt();
            Feed(policy,600,1f/60);
            Assert.That(policy.Reduced,Is.True);
            Assert.That(policy.Sample(.05f,false),Is.False);
        }

        [Test]
        public void LoadingAndResumeRestartGrace()
        {
            var policy = new FramePolicy();
            for (int i=0;i<5;i++)
            {
                policy.Sample(3,true);
                Feed(policy,170,.05f);
                Assert.That(policy.Reduced,Is.False);
            }
        }

        [Test]
        public void InvalidConfigurationStillRequiresMultipleWindows()
        {
            var policy = new FramePolicy { minimumFps=float.NaN,windowSeconds=-1,slowWindows=0 };
            policy.Sample(float.NaN,false);
            Feed(policy,4,.1f);
            Assert.That(policy.Reduced,Is.False);
            Feed(policy,10,.1f);
            Assert.That(policy.Reduced,Is.True);
        }
    }
}
