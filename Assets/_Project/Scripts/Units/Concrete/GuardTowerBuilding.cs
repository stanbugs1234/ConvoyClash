using System.Collections;
using UnityEngine;
using ConvoyClash.Cards;
using ConvoyClash.Battle;

namespace ConvoyClash.Units.Concrete
{
    public class GuardTowerBuilding : BuildingUnit
    {
        const float GroundDamageReduction = 0.15f;

        float _lifetime;
        float _elapsed;

        public override void Initialize(UnitCardData data, Lane lane, string ownerId)
        {
            base.Initialize(data, lane, ownerId);
            _lifetime = (data as BuildingCardData)?.Lifetime ?? 40f;
            StartCoroutine(LifetimeCountdown());
        }

        public override void TakeDamage(float amount)
        {
            if (IsAttackedByGround())
                amount *= (1f - GroundDamageReduction);
            base.TakeDamage(amount);
        }

        bool IsAttackedByGround() => true;

        IEnumerator LifetimeCountdown()
        {
            yield return new WaitForSeconds(_lifetime);
            TakeDamage(float.MaxValue);
        }
    }
}
