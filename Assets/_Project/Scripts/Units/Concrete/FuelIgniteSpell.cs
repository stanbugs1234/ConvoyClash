using System.Collections;
using UnityEngine;

namespace ConvoyClash.Units.Concrete
{
    public class FuelIgniteSpell : SpellBase
    {
        const float ExpandedRadius = 3.5f;
        const float ExpandDelay = 2f;
        const float AfterburnDps = 30f;
        const float AfterburnDuration = 1f;

        float _currentRadius;

        protected override void OnActivate()
        {
            _currentRadius = Data.Radius;
            StartCoroutine(FireLoop());
            StartCoroutine(Expand());
        }

        IEnumerator FireLoop()
        {
            float elapsed = 0f;
            while (elapsed < Data.Duration)
            {
                ApplyTickDamage();
                yield return new WaitForSeconds(0.5f);
                elapsed += 0.5f;
            }
        }

        IEnumerator Expand()
        {
            yield return new WaitForSeconds(ExpandDelay);
            _currentRadius = ExpandedRadius;
        }

        protected override void OnExpire()
        {
            var hits = Physics.OverlapSphere(transform.position, _currentRadius);
            foreach (var hit in hits)
                if (hit.TryGetComponent<UnitBase>(out var unit) && unit.OwnerId != OwnerId)
                    unit.ApplyBurn(AfterburnDps, AfterburnDuration);
        }

        void ApplyTickDamage()
        {
            float tickDmg = Data.DamagePerSecond * 0.5f;
            var hits = Physics.OverlapSphere(transform.position, _currentRadius);
            foreach (var hit in hits)
                if (hit.TryGetComponent<UnitBase>(out var unit) && unit.OwnerId != OwnerId)
                    unit.TakeDamage(tickDmg);
        }
    }
}
