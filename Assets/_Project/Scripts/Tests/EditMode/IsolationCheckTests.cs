using LotoSim.Devices;
using NUnit.Framework;

namespace LotoSim.Tests
{
    public class IsolationCheckTests
    {
        [Test]
        public void Record_RuleNotMet_IsRejected()
        {
            bool locked = false;
            var checks = new CheckBook();
            checks.Define("lever", () => locked);

            Assert.IsFalse(checks.Record("lever"));
            locked = true;
            Assert.IsTrue(checks.Record("lever"));
            Assert.IsTrue(checks.IsValid("lever"));
        }

        [Test]
        public void Revalidate_RuleBroken_DropsCheckAndItsDependents()
        {
            bool locked = true;
            var checks = new CheckBook();
            checks.Define("reset", () => checks.IsValid("tryout"));
            checks.Define("tryout", () => locked);
            checks.Define("other", () => true);
            checks.Record("tryout");
            checks.Record("reset");
            checks.Record("other");
            Assert.IsFalse(checks.Revalidate());

            locked = false;
            Assert.IsTrue(checks.Revalidate());
            Assert.IsFalse(checks.IsValid("tryout"));
            Assert.IsFalse(checks.IsValid("reset"));
            Assert.IsTrue(checks.IsValid("other"));

            locked = true;
            Assert.IsFalse(checks.IsValid("tryout"), "Hay que repetir la comprobación");
        }

        [Test]
        public void VoltageCheck_ProveMeasureProve_IsComplete()
        {
            var check = new VoltageCheck();
            Assert.AreEqual(VoltageReading.Proven, check.Prove());
            Assert.AreEqual(VoltageReading.Zero, check.Measure(false));
            Assert.AreEqual(VoltageReading.Complete, check.Prove());
        }

        [Test]
        public void VoltageCheck_NotProvenBefore_NeverCompletes()
        {
            var check = new VoltageCheck();
            Assert.AreEqual(VoltageReading.ZeroUnproven, check.Measure(false));
            Assert.AreEqual(VoltageReading.Proven, check.Prove());
        }

        [Test]
        public void VoltageCheck_LiveOrDiscarded_DoesNotCount()
        {
            var check = new VoltageCheck();
            check.Prove();
            Assert.AreEqual(VoltageReading.Live, check.Measure(true));
            Assert.AreEqual(VoltageReading.Proven, check.Prove());

            check.Measure(false);
            check.DiscardMeasurement();
            Assert.AreEqual(VoltageReading.Proven, check.Prove());
        }
    }
}
