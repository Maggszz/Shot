using System;

namespace Rules.Lanes
{
    /// <summary>
    /// Decides which lane the hand is on from the finger position. When the finger
    /// lifts or leaves the lanes, the hand stays on the last selected lane.
    /// </summary>
    public sealed class LaneSelector
    {
        private readonly LaneLayout layout;

        public LaneSelector(LaneLayout layout, int initialLane)
        {
            this.layout = layout ?? throw new ArgumentNullException(nameof(layout));

            if (initialLane < 0 || initialLane >= layout.Count)
                throw new ArgumentOutOfRangeException(nameof(initialLane));

            Current = initialLane;
        }

        public int Current { get; private set; }

        /// <param name="pointerY">World Y of the finger, or null when nothing is pressed.</param>
        /// <returns>The lane the hand should be on.</returns>
        public int Update(float? pointerY)
        {
            if (pointerY.HasValue)
            {
                int lane = layout.LaneAt(pointerY.Value);
                if (lane >= 0)
                    Current = lane;
            }

            return Current;
        }
    }
}
