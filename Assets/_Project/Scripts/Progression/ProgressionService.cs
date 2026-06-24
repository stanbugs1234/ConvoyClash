using UnityEngine;
using ConvoyClash.Cards;
using ConvoyClash.Player;

namespace ConvoyClash.Progression
{
    public class ProgressionService : MonoBehaviour
    {
        [SerializeField] CardLevelData _levelData;

        public float GetScaledHP(UnitCardData card, int level)
            => card.MaxHP * _levelData.GetStatMultiplier(level);

        public float GetScaledDPS(UnitCardData card, int level)
            => card.DamagePerSecond * _levelData.GetStatMultiplier(level);

        public bool CanLevelUp(CardEntry entry)
        {
            int copiesNeeded = _levelData.CopiesNeededForNextLevel(entry.Level);
            return entry.Copies >= copiesNeeded;
        }

        public void ApplyLevelUp(CardEntry entry)
        {
            if (!CanLevelUp(entry)) return;
            int copiesNeeded = _levelData.CopiesNeededForNextLevel(entry.Level);
            entry.Copies -= copiesNeeded;
            entry.Level++;
        }
    }
}
