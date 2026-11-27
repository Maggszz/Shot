using NUnit.Framework;
using Rules.Lanes;

namespace Rules.Tests.Lanes
{
    public class LaneSelectorTests
    {
        private static readonly LaneLayout Layout = new LaneLayout(new[] { -1.386f, -0.636f, 0.064f });

        [Test]
        public void MovesToTheLane_UnderTheFinger()
        {
            var selector = new LaneSelector(Layout, initialLane: 1);

            Assert.AreEqual(2, selector.Update(0.05f));
            Assert.AreEqual(2, selector.Current);
        }

        [Test]
        public void KeepsLastLane_WhenFingerLifts()
        {
            var selector = new LaneSelector(Layout, initialLane: 1);
            selector.Update(-1.3f);

            Assert.AreEqual(0, selector.Update(null));
        }

        [Test]
        public void KeepsLastLane_WhenFingerLeavesTheLanes()
        {
            var selector = new LaneSelector(Layout, initialLane: 1);
            selector.Update(0.05f);

            Assert.AreEqual(2, selector.Update(3f));
            Assert.AreEqual(2, selector.Update(-4f));
        }

        // 2026-11-02, bug "La mano salta al tocar": every new touch moved the hand
        // relative to where the previous touch ended. The lane must come from where
        // the finger is now, never from earlier touches.
        [Test]
        public void DoesNotJump_OnNewTouchAfterLift()
        {
            var selector = new LaneSelector(Layout, initialLane: 1);
            selector.Update(0.05f);
            selector.Update(null);

            Assert.AreEqual(0, selector.Update(-1.39f));
        }

        [Test]
        public void StartsOnTheInitialLane()
        {
            var selector = new LaneSelector(Layout, initialLane: 2);

            Assert.AreEqual(2, selector.Current);
        }
    }
}
