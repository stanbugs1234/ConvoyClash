using UnityEngine;

namespace ConvoyClash.Cards
{
    [CreateAssetMenu(menuName = "ConvoyClash/Cards/Building Card")]
    public class BuildingCardData : CardData
    {
        public float MaxHP;
        public float DamagePerSecond;
        public float AttackRange;
        public float AttackRate;
        public float Lifetime;
        public int Charges;
        public bool StartsHidden;
        public string SpecialAbilityId;
    }
}
