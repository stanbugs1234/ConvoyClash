using UnityEngine;
using ConvoyClash.Cards;

namespace ConvoyClash.Battle
{
    public class CardDeploymentSystem : MonoBehaviour
    {
        [SerializeField] Lane[] _lanes;
        [SerializeField] Camera _battleCamera;

        FuelSystem _fuelSystem;
        HandManager _handManager;
        bool _deployEnabled;

        public void Initialize(FuelSystem fuelSystem, HandManager handManager)
        {
            _fuelSystem = fuelSystem;
            _handManager = handManager;
        }

        public void SetDeployEnabled(bool enabled) => _deployEnabled = enabled;

        public bool TryDeploy(CardData card, Vector2 screenPosition)
        {
            if (!_deployEnabled) return false;
            if (!_fuelSystem.TrySpendFuel(card.FuelCost)) return false;

            var worldPos = ScreenToWorld(screenPosition);
            var lane = GetNearestLane(worldPos);

            if (!_handManager.TryPlayCard(card)) return false;

            SpawnCard(card, worldPos, lane);
            SendDeployCommand(card, worldPos, lane);
            return true;
        }

        void SpawnCard(CardData card, Vector3 worldPos, Lane lane)
        {
            if (card.Prefab == null) return;
            var instance = Instantiate(card.Prefab, worldPos, Quaternion.identity);
            if (instance.TryGetComponent<Units.UnitBase>(out var unit))
            {
                unit.Initialize(card as UnitCardData, lane, "local");
                lane.RegisterUnit(unit);
            }
        }

        void SendDeployCommand(CardData card, Vector3 worldPos, Lane lane)
        {
            ServiceLocator.Get<Networking.GameSyncService>()
                          .SendDeployCard(card.CardId, worldPos, System.Array.IndexOf(_lanes, lane));
        }

        Vector3 ScreenToWorld(Vector2 screenPos)
        {
            var ray = _battleCamera.ScreenPointToRay(screenPos);
            return Physics.Raycast(ray, out var hit) ? hit.point : Vector3.zero;
        }

        Lane GetNearestLane(Vector3 worldPos)
        {
            Lane nearest = _lanes[0];
            float minDist = float.MaxValue;
            foreach (var lane in _lanes)
            {
                float dist = Vector3.Distance(lane.transform.position, worldPos);
                if (dist < minDist) { minDist = dist; nearest = lane; }
            }
            return nearest;
        }
    }
}
