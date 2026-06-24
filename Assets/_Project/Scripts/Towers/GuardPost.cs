using System.Linq;
using UnityEngine;
using ConvoyClash.Units;

namespace ConvoyClash.Towers
{
    public class GuardPost : TowerBase
    {
        [SerializeField] Battle.Lane _lane;

        protected override UnitBase FindTarget()
        {
            UnitBase nearest = null;
            float minDist = float.MaxValue;

            foreach (var unit in _lane.ActiveUnits)
            {
                if (unit.OwnerId == OwnerId || !unit.IsAlive) continue;
                float dist = Vector3.Distance(transform.position, unit.transform.position);
                if (dist <= 5.5f && dist < minDist) { minDist = dist; nearest = unit; }
            }
            return nearest;
        }
    }
}
