using System;
using UnityEngine;

namespace ConvoyClash.Towers
{
    public abstract class TowerBase : MonoBehaviour
    {
        [SerializeField] float _maxHP;
        [SerializeField] float _damagePerSecond;
        [SerializeField] float _attackRange;
        [SerializeField] float _attackRate;

        public string OwnerId;

        float _currentHP;
        float _attackCooldown;

        public bool IsAlive => _currentHP > 0;
        public float CurrentHP => _currentHP;
        public float HPPercent => _currentHP / _maxHP;

        public event Action<TowerBase> OnDestroyed;

        protected virtual void Awake()
        {
            _currentHP = _maxHP;
        }

        protected virtual void Update()
        {
            if (!IsAlive) return;

            var target = FindTarget();
            if (target == null) return;

            _attackCooldown -= Time.deltaTime;
            if (_attackCooldown > 0) return;

            _attackCooldown = 1f / _attackRate;
            float damage = _damagePerSecond / _attackRate;
            target.TakeDamage(damage);
        }

        public virtual void TakeDamage(float amount)
        {
            _currentHP -= amount;
            if (_currentHP <= 0)
            {
                _currentHP = 0;
                OnDestroyed?.Invoke(this);
            }
        }

        protected abstract Units.UnitBase FindTarget();
    }
}
