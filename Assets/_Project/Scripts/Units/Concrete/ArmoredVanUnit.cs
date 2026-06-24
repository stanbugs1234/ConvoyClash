using UnityEngine;

namespace ConvoyClash.Units.Concrete
{
    public class ArmoredVanUnit : GroundUnit
    {
        const float KnockbackDistance = 0.5f;
        const float StunDuration = 0.3f;
        const float EMPResistFactor = 0.8f;

        protected override void OnAttackHit(UnitBase target, float damage)
        {
            base.OnAttackHit(target, damage);

            var dir = (target.transform.position - transform.position).normalized;
            target.ApplyKnockback(dir * KnockbackDistance, StunDuration);
        }

        public override void ApplySlow(float factor, float duration)
        {
            base.ApplySlow(Mathf.Lerp(1f, factor, EMPResistFactor), duration);
        }
    }
}
