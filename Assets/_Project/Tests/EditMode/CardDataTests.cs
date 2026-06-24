using NUnit.Framework;
using UnityEngine;
using ConvoyClash.Cards;
using ConvoyClash.Progression;

namespace ConvoyClash.Tests
{
    public class CardDataTests
    {
        CardLevelData CreateLevelData()
        {
            var data = ScriptableObject.CreateInstance<CardLevelData>();
            data.CopiesRequired = new[] { 4, 8, 15, 30 };
            data.StatMultiplierPerLevel = 0.08f;
            return data;
        }

        [Test]
        public void GetStatMultiplier_Level1_ReturnsOne()
        {
            var levelData = CreateLevelData();
            Assert.AreEqual(1f, levelData.GetStatMultiplier(1), 0.001f);
        }

        [Test]
        public void GetStatMultiplier_Level2_Returns1Point08()
        {
            var levelData = CreateLevelData();
            Assert.AreEqual(1.08f, levelData.GetStatMultiplier(2), 0.001f);
        }

        [Test]
        public void GetStatMultiplier_Level5_Returns1Point32()
        {
            var levelData = CreateLevelData();
            Assert.AreEqual(1.32f, levelData.GetStatMultiplier(5), 0.001f);
        }

        [Test]
        public void CopiesNeededForNextLevel_Level1_Returns4()
        {
            var levelData = CreateLevelData();
            Assert.AreEqual(4, levelData.CopiesNeededForNextLevel(1));
        }

        [Test]
        public void CopiesNeededForNextLevel_Level5_ReturnsMaxInt()
        {
            var levelData = CreateLevelData();
            Assert.AreEqual(int.MaxValue, levelData.CopiesNeededForNextLevel(5));
        }

        [Test]
        public void CanLevelUp_WithEnoughCopies_ReturnsTrue()
        {
            var go = new GameObject();
            var service = go.AddComponent<ProgressionService>();
            var entry = new Player.CardEntry { Level = 1, Copies = 4 };
        }
    }
}
