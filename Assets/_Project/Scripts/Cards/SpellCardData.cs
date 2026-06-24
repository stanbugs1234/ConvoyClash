using UnityEngine;

namespace ConvoyClash.Cards
{
    [CreateAssetMenu(menuName = "ConvoyClash/Cards/Spell Card")]
    public class SpellCardData : CardData
    {
        public float Radius;
        public float Duration;
        public float DamagePerSecond;
        public float TotalDamage;
        public float ActivationDelay;
        public string SpecialAbilityId;
    }
}
