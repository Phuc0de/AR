using NUnit.Framework;

namespace FireDrill.Tests
{
    public class ScoreAndStarsTests
    {
        [Test]
        public void Score_MatchesFormula_WithHazardWrongAndOvertime()
        {
            Assert.AreEqual(65f, DrillMath.Score(1, 1, 150f, 120f), 1e-4f);
            Assert.AreEqual(75f, DrillMath.Score(1, 0, 150f, 120f), 1e-4f);
        }

        [Test]
        public void Score_NoTimePenalty_WhenElapsedBelowGraceTime()
        {
            Assert.AreEqual(90f, DrillMath.Score(1, 0, 80f, 90f), 1e-4f);
            Assert.AreEqual(100f, DrillMath.Score(0, 0, 90f, 90f), 1e-4f);
        }

        [Test]
        public void Score_NeverDropsBelowZero()
        {
            Assert.AreEqual(0f, DrillMath.Score(12, 5, 300f, 90f), 1e-4f);
        }

        [Test]
        public void PassRule_And_StarsThresholds_90_80_70()
        {
            Assert.IsTrue(DrillMath.IsPass(true, 70f, 70f));
            Assert.IsFalse(DrillMath.IsPass(true, 69.9f, 70f));
            Assert.IsFalse(DrillMath.IsPass(false, 100f, 70f));

            Assert.AreEqual(3, DrillMath.Stars(90f, true));
            Assert.AreEqual(2, DrillMath.Stars(89.9f, true));
            Assert.AreEqual(2, DrillMath.Stars(80f, true));
            Assert.AreEqual(1, DrillMath.Stars(79.9f, true));
            Assert.AreEqual(1, DrillMath.Stars(70f, true));
            Assert.AreEqual(0, DrillMath.Stars(95f, false));
        }
    }
}
