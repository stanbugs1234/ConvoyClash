using System.Threading.Tasks;
using UnityEngine;

namespace ConvoyClash.Player
{
    public class AuthService : MonoBehaviour
    {
        public string CurrentUserId { get; private set; }
        public bool IsSignedIn => !string.IsNullOrEmpty(CurrentUserId);

        public async Task SignInAnonymously()
        {
#if FIREBASE_AVAILABLE
            var result = await Firebase.Auth.FirebaseAuth.DefaultInstance.SignInAnonymouslyAsync();
            CurrentUserId = result.User.UserId;
            Debug.Log($"[Auth] Signed in: {CurrentUserId}");
#else
            await Task.Delay(100);
            CurrentUserId = "dev-user-" + System.Guid.NewGuid().ToString()[..8];
            Debug.Log($"[Auth] Dev sign-in: {CurrentUserId}");
#endif
        }
    }
}
