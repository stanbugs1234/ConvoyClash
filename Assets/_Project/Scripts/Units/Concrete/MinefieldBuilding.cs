using System.Collections;
using UnityEngine;
using ConvoyClash.Cards;
using ConvoyClash.Battle;

namespace ConvoyClash.Units.Concrete
{
    public class MinefieldBuilding : BuildingUnit
    {
        const float TriggerRadius = 0.8f;
        const float AfterburnRadius = 1.5f;
        const float AfterburnDps = 30f;
        const float AfterburnDuration = 2f;

        int _chargesLeft = 3;
        float _lifetime = 60f;

        public override void Initialize(UnitCardData data, Lane lane, string ownerId)
        {
            base.Initialize(data, lane, ownerId);
            InitializeHidden();
            StartCoroutine(LifetimeCountdown());
            StartCoroutine(TriggerCheck());
        }

        IEnumerator TriggerCheck()
        {
            while (_chargesLeft > 0 && IsAlive)
            {
                yield return new WaitForSeconds(0.1f);

                var hits = Physics.OverlapSphere(transform.position, TriggerRadius);
                foreach (var hit in hits)
                {
                    if (hit.TryGetComponent<UnitBase>(out var unit) && unit.OwnerId != OwnerId && unit.IsAlive)
                    {
                        Trigger(unit);
                        break;
                    }
                }
            }
        }

        void Trigger(UnitBase triggeringUnit)
        {
            if (!IsRevealed) Reveal();
            _chargesLeft--;
            triggeringUnit.TakeDamage(350f);

            if (_chargesLeft <= 0)
            {
                StartCoroutine(AfterburnEffect());
                TakeDamage(float.MaxValue);
            }
        }

        IEnumerator AfterburnEffect()
        {
            float elapsed = 0f;
            while (elapsed < AfterburnDuration)
            {
                var hits = Physics.OverlapSphere(transform.position, AfterburnRadius);
                foreach (var hit in hits)
                    if (hit.TryGetComponent<UnitBase>(out var u) && u.OwnerId != OwnerId)
                        u.TakeDamage(AfterburnDps * 0.1f);
                yield return new WaitForSeconds(0.1f);
                elapsed += 0.1f;
            }
        }

        IEnumerator LifetimeCountdown()
        {
            yield return new WaitForSeconds(_lifetime);
            TakeDamage(float.MaxValue);
        }
    }
}
