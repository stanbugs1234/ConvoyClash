using System.Linq;
using UnityEngine;
using ConvoyClash.Units;

namespace ConvoyClash.Towers
{
    public class CommandHQ : TowerBase
    {
        [SerializeField] GuardPost[] _adjacentGuardPosts;
        [SerializeField] Battle.Lane[] _lanes;

        bool _isTargetable;

        protected override void Awake()
        {
            base.Awake();
            foreach (var post in _adjacentGuardPosts)
                post.OnDestroyed += _ => CheckIfTargetable();
        }

        void CheckIfTargetable()
        {
            _isTargetable = _adjacentGuardPosts.Any(p => !p.IsAlive);
        }

        public override void TakeDamage(float amount)
        {
            if (!_isTargetable) return;
            base.TakeDamage(amount);
        }

        protected override UnitBase FindTarget()
        {
            UnitBase nearest = null;
            float minDist = float.MaxValue;

            foreach (var lane in _lanes)
            {
                foreach (var unit in lane.ActiveUnits)
                {
                    if (unit.OwnerId == OwnerId || !unit.IsAlive) continue;
                    float dist = Vector3.Distance(transform.position, unit.transform.position);
                    if (dist <= 7.0f && dist < minDist) { minDist = dist; nearest = unit; }
                }
            }
            return nearest;
        }
    }
}
