using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ConvoyClash.Core;
using ConvoyClash.Networking;
using ConvoyClash.Player;

namespace ConvoyClash.UI.MainMenu
{
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] TMP_Text _playerNameLabel;
        [SerializeField] TMP_Text _trophyLabel;
        [SerializeField] Button _battleButton;
        [SerializeField] Button _cancelButton;
        [SerializeField] GameObject _matchmakingOverlay;
        [SerializeField] TMP_Text _searchingLabel;

        MatchmakingService _matchmaking;
        PlayerCollection _playerCollection;

        async void Start()
        {
            _matchmaking = FindObjectOfType<MatchmakingService>();
            _playerCollection = FindObjectOfType<PlayerCollection>();

            _matchmaking.OnMatchFound += OnMatchFound;
            _battleButton.onClick.AddListener(StartMatchmaking);
            _cancelButton.onClick.AddListener(CancelMatchmaking);

            await RefreshProfile();
        }

        async Task RefreshProfile()
        {
            var auth = FindObjectOfType<AuthService>();
            if (!auth.IsSignedIn) await auth.SignInAnonymously();
            await _playerCollection.LoadProfile(auth.CurrentUserId);

            _playerNameLabel.text = _playerCollection.Profile.DisplayName;
            _trophyLabel.text = _playerCollection.Profile.Trophies.ToString();
        }

        async void StartMatchmaking()
        {
            _battleButton.gameObject.SetActive(false);
            _matchmakingOverlay.SetActive(true);

            var profile = _playerCollection.Profile;
            await _matchmaking.StartMatchmaking(profile.Trophies, string.Join(",", profile.Deck));
        }

        void CancelMatchmaking()
        {
            _matchmaking.CancelMatchmaking();
            _matchmakingOverlay.SetActive(false);
            _battleButton.gameObject.SetActive(true);
        }

        void OnMatchFound(string roomName)
        {
            _matchmakingOverlay.SetActive(false);
            FindObjectOfType<NetworkManager>().JoinRoom(roomName);
            GameManager.Instance.StartMatchmaking();
        }

        void OnDestroy()
        {
            if (_matchmaking != null)
                _matchmaking.OnMatchFound -= OnMatchFound;
        }
    }
}
