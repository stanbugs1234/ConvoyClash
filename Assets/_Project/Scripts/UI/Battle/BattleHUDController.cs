using UnityEngine;
using ConvoyClash.Battle;
using ConvoyClash.Core;

namespace ConvoyClash.UI.Battle
{
    public class BattleHUDController : MonoBehaviour
    {
        [SerializeField] FuelBarView _fuelBar;
        [SerializeField] TimerView _timer;
        [SerializeField] HandView _handView;
        [SerializeField] TowerHPView _localTowerHP;
        [SerializeField] TowerHPView _opponentTowerHP;

        FuelSystem _fuelSystem;
        HandManager _handManager;

        void Start()
        {
            var ctx = ServiceLocator.Get<BattleContext>();
            _fuelSystem = ctx.FuelSystem;
            _handManager = FindObjectOfType<HandManager>();

            _fuelSystem.OnFuelChanged += _fuelBar.SetFuel;
            _handManager.OnHandChanged += RefreshHand;

            ctx.StateMachine.OnStateChanged += OnStateChanged;

            RefreshHand();
        }

        void OnStateChanged(IState prev, IState next)
        {
            if (next is OvertimeState)
                _timer.SetOvertimeMode(true);
        }

        void RefreshHand()
        {
            _handView.Bind(_handManager.Hand, FindObjectOfType<CardDeploymentSystem>(), _fuelSystem);
        }

        void OnDestroy()
        {
            if (_fuelSystem != null) _fuelSystem.OnFuelChanged -= _fuelBar.SetFuel;
        }
    }
}
