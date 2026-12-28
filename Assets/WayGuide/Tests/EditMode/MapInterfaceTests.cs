using NUnit.Framework;
using AssetDatabase = UnityEditor.AssetDatabase;
using UnityEngine;
using WayGuide.UI;
using WayGuide.Navigation;

namespace WayGuide.Tests.EditMode
{
    public sealed class MapInterfaceTests
    {
        [TestCase(720,1280),TestCase(1080,1920),TestCase(1080,2340),TestCase(1080,2400),TestCase(1200,1600)]
        public void OccupancyIsRelativeToSafeArea(int width,int height)
        {
            var size = new Vector2(width,height);
            var safe = SafeArea.Normalize(new Rect(12,40,width-24,height-100),size);
            var usable = new Vector2(width-24,height-100);
            var compact = MapContentArea.Available(safe,usable,140,152,90);
            var expanded = MapContentArea.Available(safe,usable,140,440,90);
            Assert.That(compact.yMin*height,Is.EqualTo(192).Within(.001f));
            Assert.That(expanded.yMin*height,Is.EqualTo(480).Within(.001f));
            Assert.That(expanded.yMax*height,Is.EqualTo(height-200).Within(.001f));
            Assert.That(expanded.xMax*width,Is.EqualTo(width-102).Within(.001f));
        }

        [Test]
        public void InvalidSizesAndInsetsRemainUsable()
        {
            var area=MapContentArea.Available(default,Vector2.zero,0,0,0);
            Assert.That(area,Is.EqualTo(new Rect(0,0,1,1)));
            Assert.That(MapContentArea.Available(area,Vector2.one,999,999,float.NaN).height,Is.Positive);
        }

        [TestCase(149,SheetState.Collapsed),TestCase(300,SheetState.Collapsed),TestCase(301,SheetState.Expanded)]
        public void HandleUsesPredictableMidpoint(float height,SheetState expected) =>
            Assert.That(BottomSheet.Snap(height,150,450,.5f),Is.EqualTo(expected));

        [Test]
        public void BrowsingInspectionAndPlacementAreDistinct()
        {
            var session = new NavigationSession();
            Assert.That(NavigationSheet.DefaultState(session,false),Is.EqualTo(SheetState.Hidden));
            Assert.That(NavigationSheet.DefaultState(session,true),Is.EqualTo(SheetState.Expanded));
            session.Begin(SelectionMode.Origin);
            Assert.That(NavigationSheet.DefaultState(session,false),Is.EqualTo(SheetState.Collapsed));
        }

        [Test]
        public void ThemeAndSearchAssetsAreBound()
        {
            var theme=AssetDatabase.LoadAssetAtPath<MobileTheme>("Assets/WayGuide/Mobile/Theme.asset");
            Assert.That(theme.rounded.border.x,Is.Positive);
            Assert.That(theme.shadow,Is.Not.Null);
            Assert.That(theme.touchSize,Is.GreaterThan(theme.iconSize));
            foreach(string name in new[]{"search","settings","layers","directions","arrow_back","check"})
                Assert.That(AssetDatabase.LoadAssetAtPath<Sprite>("Assets/WayGuide/Art/SymbolsRounded/"+name+".png"),Is.Not.Null);
            var row=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/WayGuide/Prefabs/UI/SearchResult.prefab");
            foreach(string name in new[]{"Badge","Label","Details","Tint"})
                Assert.That(row.transform.Find(name),Is.Not.Null);
        }
    }
}
