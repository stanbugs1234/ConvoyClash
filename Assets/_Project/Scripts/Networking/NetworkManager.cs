using System;
using System.Threading.Tasks;
using UnityEngine;

namespace ConvoyClash.Networking
{
    public class NetworkManager : MonoBehaviour
    {
        public static NetworkManager Instance { get; private set; }

        public event Action<string> OnPlayerJoined;
        public event Action<string> OnPlayerLeft;

        void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Core.ServiceLocator.Register(this);
        }

        public async Task JoinRoom(string roomName)
        {
            Debug.Log($"[Network] Joining room: {roomName}");

#if PHOTON_FUSION_AVAILABLE
            var runner = gameObject.AddComponent<Fusion.NetworkRunner>();
            runner.ProvideInput = true;

            var result = await runner.StartGame(new Fusion.StartGameArgs
            {
                GameMode = Fusion.GameMode.Shared,
                SessionName = roomName,
                Scene = UnityEngine.SceneManagement.SceneRef.None,
            });

            if (!result.Ok)
                Debug.LogError($"[Network] Failed to join room: {result.ShutdownReason}");
#else
            await Task.Delay(500);
            Debug.Log("[Network] Stub: room joined (no Photon SDK)");
#endif
        }

        public void LeaveRoom()
        {
#if PHOTON_FUSION_AVAILABLE
            var runner = FindObjectOfType<Fusion.NetworkRunner>();
            runner?.Shutdown();
#endif
        }

        void OnDestroy()
        {
            Core.ServiceLocator.Unregister<NetworkManager>();
        }
    }
}
