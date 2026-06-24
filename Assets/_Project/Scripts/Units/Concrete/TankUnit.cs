using UnityEngine;

namespace ConvoyClash.Units.Concrete
{
    public class TankUnit : GroundUnit
    {
        const float DamageReduction = 0.30f;
        const float SplashRadius = 1.0f;

        public override void TakeDamage(float amount)
        {
            base.TakeDamage(amount * (1f - DamageReduction));
        }

        protected override void ApplySplashDamage(float damagePerHit)
        {
            var hits = Physics.OverlapSphere(_currentTarget.transform.position, SplashRadius);
            foreach (var hit in hits)
            {
                if (hit.TryGetComponent<UnitBase>(out var unit) && unit.OwnerId != OwnerId && unit.IsAlive)
                    unit.TakeDamage(damagePerHit);
            }
        }
    }
}
