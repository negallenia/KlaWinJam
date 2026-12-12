using System;

namespace KluJam.Core
{
    //  shared countdown. It moves in ticks so the dial and the enemy can step along with it.
    public class RunClock
    {
        public readonly float total, tickLength;
        public float elapsed;
        public int Ticks { get; private set; }

        public RunClock(float total, float tickLength)
        {
            this.total = total;
            this.tickLength = tickLength > 0 ? tickLength : 1f;
        }

        public int TotalTicks => Math.Max(1, (int)Math.Ceiling(total / tickLength));
        public float Remaining => Math.Max(0f, total - elapsed);
        public float Progress => Math.Min(1f, Ticks / (float)TotalTicks);
        public bool Done => elapsed >= total;

        // returns how many ticks happened during dt
        public int Advance(float dt)
        {
            elapsed = Math.Min(total, elapsed + dt);
            int ticks = Done ? TotalTicks : Math.Min(TotalTicks, (int)(elapsed / tickLength));
            int fired = ticks - Ticks;
            Ticks = ticks;
            return fired;
        }
    }
}
