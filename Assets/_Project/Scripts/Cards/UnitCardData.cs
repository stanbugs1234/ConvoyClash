using UnityEngine;

namespace ConvoyClash.Cards
{
    public enum TargetType { Ground, Air, Both, BuildingsOnly }

    [CreateAssetMenu(menuName = "ConvoyClash/Cards/Unit Card")]
    public class UnitCardData : CardData
    {
        public float MaxHP;
        public float DamagePerSecond;
        public float MovementSpeed;
        public float AttackRange;
        public TargetType AttackTarget;
        public float AttackRate;
        public int SpawnCount = 1;
        public string SpecialAbilityId;
        public bool IsVehicle;
    }
}
