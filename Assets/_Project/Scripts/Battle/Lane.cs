using System.Collections.Generic;
using UnityEngine;
using ConvoyClash.Units;
using ConvoyClash.Towers;

namespace ConvoyClash.Battle
{
    public class Lane : MonoBehaviour
    {
        [SerializeField] Transform[] _waypoints;
        [SerializeField] GuardPost _guardPostPlayer1;
        [SerializeField] GuardPost _guardPostPlayer2;

        readonly List<UnitBase> _activeUnits = new();

        public bool IsBridgeOpenForPlayer1 => !_guardPostPlayer1.IsAlive;
        public bool IsBridgeOpenForPlayer2 => !_guardPostPlayer2.IsAlive;

        public IReadOnlyList<UnitBase> ActiveUnits => _activeUnits;
        public Transform[] Waypoints => _waypoints;

        public void RegisterUnit(UnitBase unit) => _activeUnits.Add(unit);

        public void UnregisterUnit(UnitBase unit) => _activeUnits.Remove(unit);

        public GuardPost GetGuardPost(string playerId)
        {
            return playerId == "player1" ? _guardPostPlayer1 : _guardPostPlayer2;
        }
    }
}
