using System.Threading.Tasks;
using UnityEngine;

namespace ConvoyClash.Player
{
    public class PlayerCollection : MonoBehaviour
    {
        PlayerProfile _profile;

        public PlayerProfile Profile => _profile;

        public async Task LoadProfile(string userId)
        {
#if FIREBASE_AVAILABLE
            var snapshot = await Firebase.Firestore.FirebaseFirestore.DefaultInstance
                .Collection("players").Document(userId).GetSnapshotAsync();
            _profile = snapshot.ConvertTo<PlayerProfile>();
#else
            await Task.Delay(100);
            _profile = CreateDefaultProfile(userId);
#endif
        }

        public async Task SaveDeck(System.Collections.Generic.List<string> cardIds)
        {
            _profile.Deck = cardIds;
#if FIREBASE_AVAILABLE
            await Firebase.Firestore.FirebaseFirestore.DefaultInstance
                .Collection("players").Document(_profile.UserId)
                .UpdateAsync("deck", cardIds);
#else
            await Task.Delay(50);
            Debug.Log("[Profile] Deck saved (stub)");
#endif
        }

        PlayerProfile CreateDefaultProfile(string userId)
        {
            return new PlayerProfile
            {
                UserId = userId,
                DisplayName = "Convoy Commander",
                Trophies = 0,
                Deck = new() { "tank", "scout_biker", "road_warriors", "rocket_launcher_truck",
                                "mechanic", "armored_van", "gunship_drone", "emp_blast" },
                CardCollection = new()
                {
                    { "tank", new CardEntry { Level = 1, Copies = 1 } },
                    { "scout_biker", new CardEntry { Level = 1, Copies = 1 } },
                    { "road_warriors", new CardEntry { Level = 1, Copies = 1 } },
                    { "rocket_launcher_truck", new CardEntry { Level = 1, Copies = 1 } },
                    { "mechanic", new CardEntry { Level = 1, Copies = 1 } },
                    { "armored_van", new CardEntry { Level = 1, Copies = 1 } },
                    { "gunship_drone", new CardEntry { Level = 1, Copies = 1 } },
                    { "emp_blast", new CardEntry { Level = 1, Copies = 1 } },
                }
            };
        }
    }
}
