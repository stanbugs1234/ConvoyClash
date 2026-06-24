using UnityEngine;

namespace ConvoyClash.Progression
{
    [CreateAssetMenu(menuName = "ConvoyClash/Progression/Card Level Data")]
    public class CardLevelData : ScriptableObject
    {
        public int[] CopiesRequired = { 4, 8, 15, 30 };
        public float StatMultiplierPerLevel = 0.08f;

        public float GetStatMultiplier(int level)
        {
            if (level <= 1) return 1f;
            return 1f + StatMultiplierPerLevel * (level - 1);
        }

        public int CopiesNeededForNextLevel(int currentLevel)
        {
            int index = currentLevel - 1;
            return index < CopiesRequired.Length ? CopiesRequired[index] : int.MaxValue;
        }
    }
}
