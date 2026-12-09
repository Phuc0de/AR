using NUnit.Framework;
using UnityEngine;

namespace FireDrill.Tests
{
    public class RoomLayoutTests
    {
        [Test]
        public void ComputeFrame_And_NormalizedToWorld_AlongPositiveZ()
        {
            var s = new Vector3(1f, 0.2f, 2f);
            var e = new Vector3(1f, 0.2f, 7f); // L = 5m along +Z

            bool ok = RoomLayout.ComputeFrame(s, e, out Vector3 f, out Vector3 r, out float length);

            Assert.IsTrue(ok);
            Assert.AreEqual(5f, length, 1e-4f);
            Assert.That(Vector3.Distance(f, Vector3.forward), Is.LessThan(1e-4f));
            Assert.That(Vector3.Distance(r, Vector3.right), Is.LessThan(1e-4f));

            Vector3 world = RoomLayout.NormalizedToWorld(s, r, f, length, -0.40f, 0.40f);
            Assert.AreEqual(-1.0f, world.x, 1e-4f);
            Assert.AreEqual(0.2f, world.y, 1e-4f);
            Assert.AreEqual(4.0f, world.z, 1e-4f);
        }

        [Test]
        public void ComputeFrame_And_NormalizedToWorld_DiagonalNotAlongPositiveZ()
        {
            // S -> E is along (+3, 0, +4), so L = 5m, f = (0.6, 0, 0.8), r = up x f = (0.8, 0, -0.6)
            var s = new Vector3(2f, -0.5f, 1f);
            var e = new Vector3(5f, -0.1f, 5f); // Y differs slightly; horizontal length should ignore Y

            bool ok = RoomLayout.ComputeFrame(s, e, out Vector3 f, out Vector3 r, out float length);

            Assert.IsTrue(ok);
            Assert.AreEqual(5f, length, 1e-4f);
            Assert.AreEqual(0.6f, f.x, 1e-4f);
            Assert.AreEqual(0f, f.y, 1e-4f);
            Assert.AreEqual(0.8f, f.z, 1e-4f);
            Assert.AreEqual(0.8f, r.x, 1e-4f);
            Assert.AreEqual(0f, r.y, 1e-4f);
            Assert.AreEqual(-0.6f, r.z, 1e-4f);

            // u = 0.2, v = 0.6 -> S + r*(1.0) + f*(3.0) = (2 + 0.8 + 1.8, -0.5, 1 - 0.6 + 2.4) = (4.6, -0.5, 2.8)
            Vector3 world = RoomLayout.NormalizedToWorld(s, r, f, length, 0.2f, 0.6f);
            Assert.AreEqual(4.6f, world.x, 1e-4f);
            Assert.AreEqual(-0.5f, world.y, 1e-4f);
            Assert.AreEqual(2.8f, world.z, 1e-4f);
        }

        [Test]
        public void ItemToWorld_AppliesExtraForwardMeters_ForAssemblyPoint()
        {
            var s = Vector3.zero;
            var e = new Vector3(4f, 0f, 0f); // L = 4m along +X
            RoomLayout.ComputeFrame(s, e, out Vector3 f, out Vector3 r, out float length);

            var assembly = new ScenarioItemData
            {
                id = "assembly_point",
                u = 0f,
                v = 1.0f,
                extraForwardMeters = 1.5f
            };

            Vector3 world = RoomLayout.ItemToWorld(s, r, f, length, assembly);
            Assert.AreEqual(5.5f, world.x, 1e-4f);
            Assert.AreEqual(0f, world.y, 1e-4f);
            Assert.AreEqual(0f, world.z, 1e-4f);
        }

        [Test]
        public void RoomLengthValidation_And_RadiusScale_AreClamped()
        {
            Assert.IsFalse(RoomLayout.IsValidRoomLength(2.9f));
            Assert.IsTrue(RoomLayout.IsValidRoomLength(3.0f));
            Assert.IsTrue(RoomLayout.IsValidRoomLength(8.0f));
            Assert.IsFalse(RoomLayout.IsValidRoomLength(8.1f));

            Assert.AreEqual(0.7f, RoomLayout.RadiusScale(3.0f), 1e-4f);
            Assert.AreEqual(1.0f, RoomLayout.RadiusScale(5.0f), 1e-4f);
            Assert.AreEqual(1.4f, RoomLayout.RadiusScale(8.0f), 1e-4f);
        }

        [Test]
        public void ScenarioLoader_LoadsScenario1AndTuningFromJson()
        {
            var db = ScenarioLoader.Load(null, "Assets/Data/scenarios.json");
            Assert.IsNotNull(db);
            Assert.AreEqual(2, db.scenarios.Length);
            Assert.IsTrue(db.scenarios[0].enabled);
            Assert.IsFalse(db.scenarios[1].enabled);
            Assert.AreEqual(1.05f, db.tuning.smokeStartFactor, 1e-4f);
            Assert.AreEqual(0.70f, db.tuning.smokeEndFactor, 1e-4f);
            Assert.AreEqual(8, db.debriefQuestions.Length);
        }
    }
}
