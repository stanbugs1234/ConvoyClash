using System;
using System.Threading.Tasks;
using UnityEngine;

namespace ConvoyClash.Networking
{
    public class MatchmakingService : MonoBehaviour
    {
        public event Action<string> OnMatchFound;
        public event Action OnMatchmakingCancelled;

        bool _isSearching;

        public async Task StartMatchmaking(int trophies, string deckHash)
        {
            if (_isSearching) return;
            _isSearching = true;

            Debug.Log("[Matchmaking] Joining queue...");

#if FIREBASE_AVAILABLE
            await WriteToMatchmakingQueue(trophies, deckHash);
            ListenForMatchResult();
#else
            await Task.Delay(2000);
            OnMatchFound?.Invoke("test-room-" + UnityEngine.Random.Range(1000, 9999));
            _isSearching = false;
#endif
        }

        public void CancelMatchmaking()
        {
            _isSearching = false;
            OnMatchmakingCancelled?.Invoke();

#if FIREBASE_AVAILABLE
            RemoveFromQueue();
#endif
        }

#if FIREBASE_AVAILABLE
        async Task WriteToMatchmakingQueue(int trophies, string deckHash)
        {
            var userId = Firebase.Auth.FirebaseAuth.DefaultInstance.CurrentUser?.UserId;
            var entry = new { userId, trophies, deckHash, timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds() };
            await Firebase.Database.FirebaseDatabase.DefaultInstance
                .GetReference($"matchmaking/queue/{userId}")
                .SetValueAsync(entry);
        }

        void ListenForMatchResult()
        {
            var userId = Firebase.Auth.FirebaseAuth.DefaultInstance.CurrentUser?.UserId;
            Firebase.Database.FirebaseDatabase.DefaultInstance
                .GetReference($"matchmaking/queue/{userId}/photonRoomName")
                .ValueChanged += (_, args) =>
                {
                    if (args.Snapshot.Value is string roomName && !string.IsNullOrEmpty(roomName))
                    {
                        _isSearching = false;
                        OnMatchFound?.Invoke(roomName);
                    }
                };
        }

        void RemoveFromQueue()
        {
            var userId = Firebase.Auth.FirebaseAuth.DefaultInstance.CurrentUser?.UserId;
            Firebase.Database.FirebaseDatabase.DefaultInstance
                .GetReference($"matchmaking/queue/{userId}")
                .RemoveValueAsync();
        }
#endif
    }
}
