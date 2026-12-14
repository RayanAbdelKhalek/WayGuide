using System.Linq;
using NUnit.Framework;
using UnityEditor;
using WayGuide.Data;

namespace WayGuide.Tests.EditMode
{
    public sealed class DirectoryTests
    {
        private BuildingDefinition building, library;
        private DestinationSearch search;

        [SetUp]
        public void Setup()
        {
            building = AssetDatabase.LoadAssetAtPath<BuildingDefinition>("Assets/WayGuide/Data/Buildings/Prototype.asset");
            library = AssetDatabase.LoadAssetAtPath<BuildingDefinition>("Assets/WayGuide/Data/Buildings/Library.asset");
            search = new DestinationSearch(new[] { building, library }, true);
        }

        [TestCase(" d - 101 ", "D101")]
        [TestCase("D1O1", "D101")]
        [TestCase("DI01", "D101")]
        [TestCase("dl01", "D101")]
        [TestCase("Doç. Dr. Ozgur Isik", "D102")]
        [TestCase("sahin cagla", "D102")]
        [TestCase("C Sahin", "D102")]
        [TestCase("ÖZGÜR", "D102")]
        [TestCase("DERSLİK", "D101")]
        [TestCase("classrooom", "D101")]
        [TestCase("clasroom", "D101")]
        [TestCase("classroam", "D101")]
        [TestCase("calssroom", "D101")]
        [TestCase("aborat", "D104")]
        public void RankedQueries(string query, string code)
        {
            Assert.That(search.Find(query).First().Room.code, Is.EqualTo(code));
        }

        [Test]
        public void IdsCategoriesAndScope()
        {
            Assert.That(building.directory.entries.Length, Is.EqualTo(15));
            Assert.That(building.directory.ValidateMetadata(), Is.Null);
            Assert.That(search.Categories.Count(), Is.EqualTo(5));
            Assert.That(search.Find("Kütüphane").Single().Building, Is.SameAs(library));
            Assert.That(search.Find("education palace").First().Building, Is.SameAs(building));
            Assert.That(new DestinationSearch(new[] { building }, false).Find("library"), Is.Empty);
            Assert.That(search.Find("Library", search.Categories.First()), Is.Empty);
            Assert.That(search.Find("D101").Count, Is.EqualTo(1));
            Assert.That(search.Find("D109"), Is.Empty);
            Assert.That(search.Find("  "), Is.Empty);
            Assert.That(search.Find("zq"), Is.Empty);
            Assert.That(search.Find("wc").Count, Is.EqualTo(2));
            Assert.That(search.Find("Faculty Office").Count, Is.EqualTo(3));
            Assert.That(search.Find("Prof. Dr. Çağla Şahin").Select(r => r.Room.code), Is.EqualTo(new[] { "D102", "D202" }));
            Assert.That(DestinationSearch.Normalize(" Iİıi... ÇĞÖŞÜ "), Is.EqualTo("iiii cgosu"));
        }

        [Test]
        public void InvalidDataFailsClosed()
        {
            var copy = UnityEngine.Object.Instantiate(building.directory);
            try
            {
                var first = copy.entries[0];
                Assert.That(copy.Find(first.stableId), Is.SameAs(first));
                copy.entries[1].stableId = first.stableId;
                Assert.That(copy.Find(first.stableId), Is.Null);
                Assert.That(copy.ValidateMetadata(), Does.Contain("duplicate"));
                copy.entries = new[] { first };
                first.category = null;
                Assert.That(copy.ValidateMetadata(), Does.Contain("category"));
                Assert.Throws<System.ArgumentException>(() => new DestinationSearch(new[] { building, building }, true));
            }
            finally { UnityEngine.Object.DestroyImmediate(copy); }
        }

        [Test]
        public void ExactAliasPrefixPartialTokenAndTypoStayInOrder()
        {
            var copy = UnityEngine.Object.Instantiate(building);
            var directory = UnityEngine.Object.Instantiate(building.directory);
            try
            {
                copy.directory = directory;
                string[] names = { "North Hall", "Annex", "North Hall Annex", "West North Hall", "Hall North", "Nort Hall" };
                directory.entries = directory.entries.Take(names.Length).ToArray();
                for (int i = 0; i < names.Length; i++)
                {
                    var entry = directory.entries[i];
                    entry.displayName = names[i];
                    entry.aliases = i == 1 ? new[] { "North Hall" } : null;
                }
                var ranked = new DestinationSearch(new[] { copy }, false).Find("North Hall");
                Assert.That(ranked.Select(row => row.Room.displayName), Is.EqualTo(names));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(directory);
                UnityEngine.Object.DestroyImmediate(copy);
            }
        }

        [Test]
        public void MeasureCachedSearch()
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < 500; i++) search.Find(i % 2 == 0 ? "labortaory" : "D101");
            TestContext.WriteLine($"500 cached queries in {watch.Elapsed.TotalMilliseconds:F2} ms");
        }
    }
}
