using NUnit.Framework;
using ConvoyClash.Battle;

namespace ConvoyClash.Tests
{
    public class FuelSystemTests
    {
        FuelSystem CreateFuelSystem()
        {
            var go = new UnityEngine.GameObject();
            return go.AddComponent<FuelSystem>();
        }

        [Test]
        public void TrySpendFuel_WithSufficientFuel_ReturnsTrueAndReducesFuel()
        {
            var fuel = CreateFuelSystem();
            float before = fuel.CurrentFuel;

            bool result = fuel.TrySpendFuel(3);

            Assert.IsTrue(result);
            Assert.AreEqual(before - 3f, fuel.CurrentFuel, 0.001f);
        }

        [Test]
        public void TrySpendFuel_WithInsufficientFuel_ReturnsFalseAndDoesNotChange()
        {
            var fuel = CreateFuelSystem();
            fuel.SetFuel(2f);

            bool result = fuel.TrySpendFuel(5);

            Assert.IsFalse(result);
            Assert.AreEqual(2f, fuel.CurrentFuel, 0.001f);
        }

        [Test]
        public void SetFuel_ClampsToZero_WhenNegativeValuePassed()
        {
            var fuel = CreateFuelSystem();
            fuel.SetFuel(-10f);
            Assert.AreEqual(0f, fuel.CurrentFuel, 0.001f);
        }

        [Test]
        public void SetFuel_ClampsToCap_WhenValueExceedsTen()
        {
            var fuel = CreateFuelSystem();
            fuel.SetFuel(99f);
            Assert.AreEqual(10f, fuel.CurrentFuel, 0.001f);
        }

        [Test]
        public void OnFuelChanged_FiresWhenFuelSpent()
        {
            var fuel = CreateFuelSystem();
            float lastValue = -1f;
            fuel.OnFuelChanged += v => lastValue = v;

            fuel.TrySpendFuel(2);

            Assert.AreNotEqual(-1f, lastValue);
            Assert.AreEqual(fuel.CurrentFuel, lastValue, 0.001f);
        }

        [Test]
        public void StopRegen_PreventsFixedUpdateFromIncreasingFuel()
        {
            var fuel = CreateFuelSystem();
            fuel.SetFuel(3f);
            fuel.StartRegen(FuelRegenMode.Normal);
            fuel.StopRegen();
            float before = fuel.CurrentFuel;

            Assert.AreEqual(before, fuel.CurrentFuel, 0.001f);
        }
    }
}
