using System;
using System.Collections.Generic;
using UnityEngine;
using ConvoyClash.Cards;
using ConvoyClash.Battle;

namespace ConvoyClash.Units
{
    public abstract class UnitBase : MonoBehaviour
    {
        protected UnitCardData Data { get; private set; }
        protected Lane Lane { get; private set; }
        public string OwnerId { get; private set; }

        float _currentHP;
        int _waypointIndex;
        Transform[] _waypoints;
        bool _isMoving = true;

        protected UnitBase _currentTarget;

        float _attackCooldown;

        public bool IsAlive => _currentHP > 0;
        public float HPPercent => _currentHP / Data.MaxHP;

        public event Action<UnitBase> OnDied;

        public virtual void Initialize(UnitCardData data, Lane lane, string ownerId)
        {
            Data = data;
            Lane = lane;
            OwnerId = ownerId;
            _currentHP = data.MaxHP;
            _waypoints = lane.Waypoints;
            _waypointIndex = GetStartWaypointIndex();
        }

        void Update()
        {
            if (!IsAlive) return;

            _currentTarget = FindTarget();

            if (_currentTarget != null && InAttackRange(_currentTarget))
            {
                _isMoving = false;
                HandleAttack(Time.deltaTime);
            }
            else
            {
                _isMoving = true;
                MoveAlongWaypoints(Time.deltaTime);
            }
        }

        void MoveAlongWaypoints(float dt)
        {
            if (_waypoints == null || _waypointIndex >= _waypoints.Length) return;

            var target = _waypoints[_waypointIndex].position;
            transform.position = Vector3.MoveTowards(transform.position, target, Data.MovementSpeed * dt);

            if (Vector3.Distance(transform.position, target) < 0.1f)
                _waypointIndex++;
        }

        void HandleAttack(float dt)
        {
            _attackCooldown -= dt;
            if (_attackCooldown > 0) return;

            _attackCooldown = 1f / Data.AttackRate;
            float dps = Data.DamagePerSecond;
            float damagePerHit = dps / Data.AttackRate;
            _currentTarget.TakeDamage(damagePerHit);
        }

        public virtual void TakeDamage(float amount)
        {
            _currentHP -= amount;
            if (_currentHP <= 0)
            {
                _currentHP = 0;
                Die();
            }
        }

        public void ApplySlow(float factor, float duration)
        {
            StartCoroutine(SlowCoroutine(factor, duration));
        }

        System.Collections.IEnumerator SlowCoroutine(float factor, float duration)
        {
            var original = Data.MovementSpeed;
            // Modifying ScriptableObject directly would affect all instances — use a runtime override
            // For V1, store a local speed multiplier
            _speedMultiplier = factor;
            yield return new WaitForSeconds(duration);
            _speedMultiplier = 1f;
        }

        float _speedMultiplier = 1f;

        protected virtual UnitBase FindTarget()
        {
            UnitBase nearest = null;
            float minDist = float.MaxValue;

            foreach (var unit in Lane.ActiveUnits)
            {
                if (unit == this || unit.OwnerId == OwnerId || !unit.IsAlive) continue;
                if (!CanTarget(unit)) continue;

                float dist = Vector3.Distance(transform.position, unit.transform.position);
                if (dist < minDist) { minDist = dist; nearest = unit; }
            }
            return nearest;
        }

        protected virtual bool CanTarget(UnitBase unit)
        {
            return Data.AttackTarget switch
            {
                TargetType.Ground => unit is GroundUnit or BuildingUnit,
                TargetType.Air => unit is AirUnit,
                TargetType.Both => true,
                TargetType.BuildingsOnly => unit is BuildingUnit,
                _ => false
            };
        }

        bool InAttackRange(UnitBase target)
        {
            return Vector3.Distance(transform.position, target.transform.position) <= Data.AttackRange;
        }

        void Die()
        {
            Lane.UnregisterUnit(this);
            OnDied?.Invoke(this);
            Destroy(gameObject, 0.5f);
        }

        protected virtual int GetStartWaypointIndex() => 0;
    }
}
