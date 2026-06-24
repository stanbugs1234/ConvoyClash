using UnityEngine;
using ConvoyClash.Cards;

namespace ConvoyClash.Units.Concrete
{
    public class AirStrikeBomberSpell : SpellBase
    {
        const float BuildingBonusDamage = 1200f;
        const float BuildingProximityThreshold = 1.0f;

        protected override void OnActivate()
        {
            float damage = IsNearBuilding() ? BuildingBonusDamage : Data.TotalDamage;
            var hits = Physics.OverlapSphere(transform.position, Data.Radius);
            foreach (var hit in hits)
            {
                if (hit.TryGetComponent<UnitBase>(out var unit) && unit.OwnerId != OwnerId)
                    unit.TakeDamage(damage);
                if (hit.TryGetComponent<Towers.TowerBase>(out var tower) && tower.OwnerId != OwnerId)
                    tower.TakeDamage(damage);
            }
        }

        bool IsNearBuilding()
        {
            var hits = Physics.OverlapSphere(transform.position, BuildingProximityThreshold);
            foreach (var hit in hits)
                if (hit.TryGetComponent<Towers.TowerBase>(out _)) return true;
            return false;
        }
    }
}
