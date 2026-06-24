using UnityEngine;

namespace ConvoyClash.Units
{
    public class AirUnit : UnitBase
    {
        [SerializeField] float _flyHeight = 2f;

        public override void Initialize(Cards.UnitCardData data, Battle.Lane lane, string ownerId)
        {
            base.Initialize(data, lane, ownerId);
            var pos = transform.position;
            pos.y = _flyHeight;
            transform.position = pos;
        }
    }
}
