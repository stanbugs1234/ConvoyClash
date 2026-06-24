using System.Collections;
using UnityEngine;
using ConvoyClash.Cards;
using ConvoyClash.Battle;

namespace ConvoyClash.Units.Concrete
{
    public class MechanicUnit : GroundUnit
    {
        const float BaseHealPerSec = 80f;
        const float VehicleHealPerSec = 130f;
        const float HealPulseInterval = 0.5f;

        UnitBase _healTarget;

        public override void Initialize(UnitCardData data, Lane lane, string ownerId)
        {
            base.Initialize(data, lane, ownerId);
            StartCoroutine(HealLoop());
        }

        IEnumerator HealLoop()
        {
            while (IsAlive)
            {
                yield return new WaitForSeconds(HealPulseInterval);
                _healTarget = FindAllyToHeal();
                if (_healTarget != null && _healTarget.IsAlive)
                {
                    bool isVehicle = _healTarget.TryGetComponent<UnitCardData>(out var cd) && cd.IsVehicle;
                    float healAmount = (isVehicle ? VehicleHealPerSec : BaseHealPerSec) * HealPulseInterval;
                    _healTarget.Heal(healAmount);
                }
            }
        }

        UnitBase FindAllyToHeal()
        {
            UnitBase best = null;
            float lowestHpPercent = float.MaxValue;
            foreach (var unit in Lane.ActiveUnits)
            {
                if (unit == this || unit.OwnerId != OwnerId || !unit.IsAlive) continue;
                if (unit is MechanicUnit) continue;
                if (Vector3.Distance(transform.position, unit.transform.position) > Data.AttackRange) continue;
                if (unit.HPPercent < lowestHpPercent) { lowestHpPercent = unit.HPPercent; best = unit; }
            }
            return best;
        }

        protected override UnitBase FindTarget() => null;
    }
}
