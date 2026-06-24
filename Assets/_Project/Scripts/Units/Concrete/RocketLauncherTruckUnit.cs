using UnityEngine;
using ConvoyClash.Cards;
using ConvoyClash.Battle;

namespace ConvoyClash.Units.Concrete
{
    public class RocketLauncherTruckUnit : GroundUnit
    {
        const float BarrageAoeBonus = 0.4f;
        const float AoeRadius = 2.5f;
        int _shotsFired;

        protected override void OnAttackHit(UnitBase target, float damage)
        {
            _shotsFired++;
            bool isBarrage = _shotsFired % 4 == 0;
            float radius = isBarrage ? AoeRadius * (1f + BarrageAoeBonus) : AoeRadius;

            var hits = Physics.OverlapSphere(target.transform.position, radius);
            foreach (var hit in hits)
            {
                if (hit.TryGetComponent<UnitBase>(out var unit) && unit.OwnerId != OwnerId && unit.IsAlive)
                    unit.TakeDamage(damage * (isBarrage ? 1.3f : 1f));
            }
        }
    }
}
