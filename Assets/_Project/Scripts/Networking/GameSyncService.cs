using System;
using UnityEngine;

namespace ConvoyClash.Networking
{
    public class GameSyncService : MonoBehaviour
    {
        public event Action<DeployCardCommand> OnRemoteDeployCard;
        public event Action<TowerDamageCommand> OnRemoteTowerDamage;

        public void SendDeployCard(string cardId, Vector3 position, int laneIndex)
        {
            var cmd = new DeployCardCommand
            {
                CardId = cardId,
                Position = position,
                LaneIndex = laneIndex,
                PlayerId = Core.ServiceLocator.Get<Core.BattleContext>().LocalPlayerId,
                Timestamp = Time.timeAsDouble
            };

#if PHOTON_FUSION_AVAILABLE
            SendViaPhoton(cmd);
#else
            Debug.Log($"[Sync] DeployCard: {cardId} at {position}");
#endif
        }

        public void SendTowerDamage(string towerId, float damage, float resultingHP)
        {
            var cmd = new TowerDamageCommand
            {
                TowerId = towerId,
                Damage = damage,
                ResultingHP = resultingHP,
                PlayerId = Core.ServiceLocator.Get<Core.BattleContext>().LocalPlayerId,
                Timestamp = Time.timeAsDouble
            };

#if PHOTON_FUSION_AVAILABLE
            SendViaPhoton(cmd);
#else
            Debug.Log($"[Sync] TowerDamage: {towerId} -{damage} HP");
#endif
        }

        public void HandleRemoteDeployCard(DeployCardCommand cmd) => OnRemoteDeployCard?.Invoke(cmd);
        public void HandleRemoteTowerDamage(TowerDamageCommand cmd) => OnRemoteTowerDamage?.Invoke(cmd);

#if PHOTON_FUSION_AVAILABLE
        void SendViaPhoton(IGameCommand cmd)
        {
            // RPC call to Photon Fusion NetworkRunner
        }
#endif
    }
}
