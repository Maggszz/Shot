using System;
using NUnit.Framework;
using Rules.Lanes;

namespace Rules.Tests.Lanes
{
    public class LaneLayoutTests
    {
        // World Y of Lane_0..Lane_2 in MainScene.
        private static readonly float[] SceneLanes = { -1.386f, -0.636f, 0.064f };

        [TestCase(0, -1.386f)]
        [TestCase(1, -0.636f)]
        [TestCase(2, 0.064f)]
        public void NearestLane_ReturnsLaneIndex_ForEachLaneY(int lane, float y)
        {
            var layout = new LaneLayout(SceneLanes);

            Assert.AreEqual(lane, layout.NearestLane(y));
        }

        [Test]
        public void NearestLane_PicksTheCloserLane_BetweenTwoLanes()
        {
            var layout = new LaneLayout(SceneLanes);

            Assert.AreEqual(0, layout.NearestLane(-1.2f));
            Assert.AreEqual(1, layout.NearestLane(-0.8f));
        }

        [Test]
        public void NearestLane_KeepsTheGivenOrder_WhenLanesAreNotSorted()
        {
            var layout = new LaneLayout(new[] { 0.5f, -0.5f });

            Assert.AreEqual(0, layout.NearestLane(0.4f));
            Assert.AreEqual(1, layout.NearestLane(-0.4f));
        }

        [Test]
        public void LaneAt_ReturnsLane_InsideTheLaneBand()
        {
            var layout = new LaneLayout(SceneLanes);

            Assert.AreEqual(2, layout.LaneAt(0.064f + 0.3f));
            Assert.AreEqual(0, layout.LaneAt(-1.386f - 0.3f));
            Assert.AreEqual(1, layout.LaneAt(-0.6f));
        }

        [Test]
        public void LaneAt_ReturnsMinusOne_WhenYIsOutsideTheLaneBand()
        {
            var layout = new LaneLayout(SceneLanes);

            // Default padding is half the smallest spacing between lanes (0.70 / 2).
            Assert.AreEqual(-1, layout.LaneAt(0.064f + 0.4f));
            Assert.AreEqual(-1, layout.LaneAt(-1.386f - 0.4f));
        }

        [Test]
        public void LaneAt_UsesTheGivenPadding()
        {
            var layout = new LaneLayout(SceneLanes, edgePadding: 1f);

            Assert.AreEqual(2, layout.LaneAt(0.064f + 0.9f));
            Assert.AreEqual(-1, layout.LaneAt(0.064f + 1.1f));
        }

        [Test]
        public void YOf_ReturnsTheLaneY()
        {
            var layout = new LaneLayout(SceneLanes);

            Assert.AreEqual(3, layout.Count);
            Assert.AreEqual(-0.636f, layout.YOf(1));
        }

        [Test]
        public void Constructor_Throws_WhenThereAreNoLanes()
        {
            Assert.Throws<ArgumentException>(() => new LaneLayout(Array.Empty<float>()));
        }
    }
}
