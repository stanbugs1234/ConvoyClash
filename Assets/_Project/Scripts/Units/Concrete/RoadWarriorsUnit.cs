using System.Collections.Generic;
using UnityEngine;
using ConvoyClash.Cards;
using ConvoyClash.Battle;

namespace ConvoyClash.Units.Concrete
{
    public class RoadWarriorsUnit : GroundUnit
    {
        const float SuppressionSlowFactor = 0.8f;

        static readonly Dictionary<UnitBase, int> s_warriorsTargeting = new();

        protected override void OnAttackHit(UnitBase target, float damage)
        {
            base.OnAttackHit(target, damage);

            if (!s_warriorsTargeting.TryGetValue(target, out var count))
                count = 0;

            if (count >= 2)
                target.SetSpeedMultiplier(SuppressionSlowFactor);
        }

        void OnEnable()
        {
            OnDied += _ => CleanupTargetTracking();
        }

        void CleanupTargetTracking()
        {
            if (_currentTarget != null && s_warriorsTargeting.ContainsKey(_currentTarget))
            {
                s_warriorsTargeting[_currentTarget]--;
                if (s_warriorsTargeting[_currentTarget] <= 0)
                {
                    s_warriorsTargeting.Remove(_currentTarget);
                    _currentTarget?.SetSpeedMultiplier(1f);
                }
            }
        }
    }
}
