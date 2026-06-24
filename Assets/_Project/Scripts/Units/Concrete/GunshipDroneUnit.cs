using UnityEngine;

namespace ConvoyClash.Units.Concrete
{
    public class GunshipDroneUnit : AirUnit
    {
        protected override UnitBase FindTarget()
        {
            UnitBase highest = null;
            float maxHP = 0f;

            foreach (var unit in Lane.ActiveUnits)
            {
                if (unit == this || unit.OwnerId == OwnerId || !unit.IsAlive) continue;
                if (unit is AirUnit) continue;
                if (Vector3.Distance(transform.position, unit.transform.position) > Data.AttackRange) continue;
                if (unit.CurrentHP > maxHP) { maxHP = unit.CurrentHP; highest = unit; }
            }
            return highest;
        }
    }
}
