using System.IO;
using NUnit.Framework;

namespace FireDrill.Tests
{
    public class SmokeAndAirTests
    {
        [Test]
        public void SmokeHeightFactor_At0_40_100Seconds()
        {
            Assert.AreEqual(1.05f, DrillMath.SmokeHeightFactor(0f), 1e-4f);
            Assert.AreEqual(0.70f, DrillMath.SmokeHeightFactor(40f), 1e-4f);
            Assert.AreEqual(0.70f, DrillMath.SmokeHeightFactor(100f), 1e-4f);
        }

        [Test]
        public void AirModel_FullToEmptyIn12Seconds_AndRefillsAtOneSixthRate()
        {
            var air = new AirModel(12f, 1f / 6f);
            Assert.AreEqual(1.0f, air.Air, 1e-4f);

            // 6 seconds of smoke exposure -> 0.5 remaining
            air.Update(true, 6f);
            Assert.AreEqual(0.5f, air.Air, 1e-4f);

            // Another 6 seconds -> 0.0 (depleted)
            air.Update(true, 6f);
            Assert.AreEqual(0.0f, air.Air, 1e-4f);
            Assert.IsTrue(air.IsDepleted);

            // Clamped at 0 even with extra exposure
            air.Update(true, 5f);
            Assert.AreEqual(0.0f, air.Air, 1e-4f);

            // Refill for 12 seconds at 1/6 of loss rate -> +1/6 of full = 0.166667
            air.Update(false, 12f);
            Assert.AreEqual(1f / 6f, air.Air, 1e-4f);

            // Clamped at 1.0 even after long recovery
            air.Update(false, 120f);
            Assert.AreEqual(1.0f, air.Air, 1e-4f);
            Assert.AreEqual(0.0f, air.MinAir, 1e-4f);
        }

        [Test]
        public void DrillLogger_WritesValidCsvRow()
        {
            string tempCsv = Path.Combine(Path.GetTempPath(), "firedrill_test_log.csv");
            if (File.Exists(tempCsv)) File.Delete(tempCsv);

            var result = new DrillResultData
            {
                passed = true,
                failReason = string.Empty,
                elapsedSeconds = 42.5f,
                score = 90f,
                hazardContacts = 1,
                minAir = 0.85f,
                stars = 3,
                fpsAvg = 59.4f,
                fpsMin = 52.1f
            };

            DrillLogger.Append("classroom_fire", result, 7, 8, tempCsv);
            string[] lines = File.ReadAllLines(tempCsv);
            File.Delete(tempCsv);

            Assert.AreEqual(2, lines.Length);
            Assert.IsTrue(lines[0].StartsWith("time,scenario,result,seconds,score"));
            Assert.IsTrue(lines[1].Contains(",classroom_fire,pass,42.50,90.0,1,0.85,3,59.4,52.1,7,8"));
        }
    }
}
