using KluJam.Core;
using KluJam.UI;
using NUnit.Framework;

namespace KluJam.Tests
{
    public class RunClockTests
    {
        [Test]
        public void TicksOncePerTickLength()
        {
            var c = new RunClock(10, 1);
            Assert.AreEqual(0, c.Advance(0.5f));
            Assert.AreEqual(1, c.Advance(0.6f));
            Assert.AreEqual(2, c.Advance(2.1f));
            Assert.AreEqual(3, c.Ticks);
            Assert.AreEqual(10 - 3.2f, c.Remaining, 1e-4);
        }

        [Test]
        public void SlowerTicksForTheSameDuration()
        {
            var c = new RunClock(300, 5);
            Assert.AreEqual(60, c.TotalTicks);
            c.Advance(12);
            Assert.AreEqual(2, c.Ticks);
            Assert.AreEqual(2 / 60f, c.Progress, 1e-4);
        }

        [Test]
        public void EndsAtFullProgressAndStops()
        {
            var c = new RunClock(3, 1);
            c.Advance(10);
            Assert.IsTrue(c.Done);
            Assert.AreEqual(0, c.Remaining);
            Assert.AreEqual(1f, c.Progress);
            Assert.AreEqual(0, c.Advance(1));
        }

        [Test]
        public void TimeFormat()
        {
            Assert.AreEqual("05:00", GameHud.TimeString(300));
            Assert.AreEqual("01:05", GameHud.TimeString(64.2f));
            Assert.AreEqual("00:00", GameHud.TimeString(0));
            Assert.AreEqual("III", GameHud.Roman(3));
        }
    }
}
