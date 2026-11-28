using System;
using System.Collections.Generic;

namespace Rules.Lanes
{
    /// <summary>
    /// The lanes of the table, by their world Y. The index of each lane is its position
    /// in the list, so the hand and the spawner refer to the same lane with the same index.
    /// </summary>
    public sealed class LaneLayout
    {
        private const float SingleLanePadding = 0.5f;

        private readonly float[] laneYs;
        private readonly float bandMin;
        private readonly float bandMax;

        /// <param name="laneYs">World Y of each lane, in lane index order.</param>
        /// <param name="edgePadding">
        /// How far past the outer lanes a finger still counts as being on the lanes.
        /// Defaults to half the smallest spacing between two lanes.
        /// </param>
        public LaneLayout(IReadOnlyList<float> laneYs, float? edgePadding = null)
        {
            if (laneYs == null || laneYs.Count == 0)
                throw new ArgumentException("A lane layout needs at least one lane.", nameof(laneYs));

            this.laneYs = new float[laneYs.Count];
            float min = float.MaxValue;
            float max = float.MinValue;

            for (int i = 0; i < laneYs.Count; i++)
            {
                this.laneYs[i] = laneYs[i];
                min = Math.Min(min, laneYs[i]);
                max = Math.Max(max, laneYs[i]);
            }

            float padding = edgePadding ?? DefaultPadding(this.laneYs);
            if (padding < 0f)
                throw new ArgumentException("Edge padding cannot be negative.", nameof(edgePadding));

            bandMin = min - padding;
            bandMax = max + padding;
        }

        public int Count => laneYs.Length;

        public float YOf(int lane) => laneYs[lane];

        public int NearestLane(float y)
        {
            int nearest = 0;
            float bestDistance = float.MaxValue;

            for (int i = 0; i < laneYs.Length; i++)
            {
                float distance = Math.Abs(y - laneYs[i]);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    nearest = i;
                }
            }

            return nearest;
        }

        /// <summary>The lane under <paramref name="y"/>, or -1 when it is outside the lanes.</summary>
        public int LaneAt(float y)
        {
            if (y < bandMin || y > bandMax)
                return -1;

            return NearestLane(y);
        }

        private static float DefaultPadding(float[] ys)
        {
            if (ys.Length == 1)
                return SingleLanePadding;

            var sorted = (float[])ys.Clone();
            Array.Sort(sorted);

            float smallestSpacing = float.MaxValue;
            for (int i = 1; i < sorted.Length; i++)
                smallestSpacing = Math.Min(smallestSpacing, sorted[i] - sorted[i - 1]);

            return smallestSpacing / 2f;
        }
    }
}
