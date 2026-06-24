using System.Collections;
using UnityEngine;

namespace ConvoyClash.Units.Concrete
{
    public class EMPBlastSpell : SpellBase
    {
        const float RecoverySpeedFactor = 0.5f;
        const float RecoveryDuration = 1f;

        protected override void OnActivate()
        {
            var hits = Physics.OverlapSphere(transform.position, Data.Radius);
            foreach (var hit in hits)
            {
                if (hit.TryGetComponent<UnitBase>(out var unit) && unit.OwnerId != OwnerId)
                    StartCoroutine(DisableUnit(unit));
            }
        }

        IEnumerator DisableUnit(UnitBase unit)
        {
            unit.SetDisabled(true);
            yield return new WaitForSeconds(Data.Duration);
            unit.SetDisabled(false);
            unit.ApplySlow(RecoverySpeedFactor, RecoveryDuration);
        }
    }
}
