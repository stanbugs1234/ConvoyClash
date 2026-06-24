using System;
using UnityEngine;

namespace ConvoyClash.Battle
{
    public enum FuelRegenMode { Normal, Overtime }

    public class FuelSystem : MonoBehaviour
    {
        const float FuelCap = 10f;
        const float FuelStart = 5f;
        const float RegenNormal = 1.0f;
        const float RegenOvertime = 2.0f;

        float _currentFuel;
        float _regenRate;
        bool _isRegenerating;

        public float CurrentFuel => _currentFuel;
        public float FuelPercent => _currentFuel / FuelCap;

        public event Action<float> OnFuelChanged;

        void Awake()
        {
            _currentFuel = FuelStart;
        }

        public void StartRegen(FuelRegenMode mode)
        {
            _regenRate = mode == FuelRegenMode.Overtime ? RegenOvertime : RegenNormal;
            _isRegenerating = true;
        }

        public void StopRegen()
        {
            _isRegenerating = false;
        }

        void FixedUpdate()
        {
            if (!_isRegenerating) return;

            var before = _currentFuel;
            _currentFuel = Mathf.Min(_currentFuel + _regenRate * Time.fixedDeltaTime, FuelCap);

            if (!Mathf.Approximately(_currentFuel, before))
                OnFuelChanged?.Invoke(_currentFuel);
        }

        public bool TrySpendFuel(int cost)
        {
            if (_currentFuel < cost) return false;
            _currentFuel -= cost;
            OnFuelChanged?.Invoke(_currentFuel);
            return true;
        }

        public void SetFuel(float value)
        {
            _currentFuel = Mathf.Clamp(value, 0f, FuelCap);
            OnFuelChanged?.Invoke(_currentFuel);
        }
    }
}
