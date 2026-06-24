using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ConvoyClash.Core;

namespace ConvoyClash.UI.MatchResult
{
    public class MatchResultController : MonoBehaviour
    {
        [SerializeField] TMP_Text _resultLabel;
        [SerializeField] TMP_Text _trophyDeltaLabel;
        [SerializeField] GameObject _victoryEffects;
        [SerializeField] GameObject _defeatEffects;
        [SerializeField] Button _battleAgainButton;
        [SerializeField] Button _homeButton;

        const int TrophyWin = 30;
        const int TrophyLoss = 20;

        void Start()
        {
            var ctx = ServiceLocator.Get<BattleContext>();
            bool isWinner = ctx.VictoryState.WinnerPlayerId == ctx.LocalPlayerId;
            ShowResult(isWinner);

            _battleAgainButton.onClick.AddListener(BattleAgain);
            _homeButton.onClick.AddListener(GoHome);
        }

        void ShowResult(bool won)
        {
            _resultLabel.text = won ? "VICTORY" : "DEFEAT";
            int delta = won ? TrophyWin : -TrophyLoss;
            _trophyDeltaLabel.text = (delta > 0 ? "+" : "") + delta;

            _victoryEffects.SetActive(won);
            _defeatEffects.SetActive(!won);
        }

        void BattleAgain()
        {
            GameManager.Instance.StartMatchmaking();
        }

        void GoHome()
        {
            GameManager.Instance.GoToMainMenu();
        }
    }
}
