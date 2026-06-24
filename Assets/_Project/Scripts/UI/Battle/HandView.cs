using System.Collections.Generic;
using UnityEngine;
using ConvoyClash.Cards;
using ConvoyClash.Battle;

namespace ConvoyClash.UI.Battle
{
    public class HandView : MonoBehaviour
    {
        [SerializeField] CardView[] _cardSlots;
        [SerializeField] CardView _nextCardSlot;

        public void Bind(IReadOnlyList<CardData> hand, CardDeploymentSystem deploySystem, FuelSystem fuelSystem)
        {
            for (int i = 0; i < _cardSlots.Length; i++)
            {
                bool hasCard = i < hand.Count;
                _cardSlots[i].gameObject.SetActive(hasCard);
                if (hasCard)
                {
                    _cardSlots[i].Bind(hand[i], deploySystem);
                    _cardSlots[i].SetFuelInsufficient(fuelSystem.CurrentFuel < hand[i].FuelCost);
                }
            }
        }
    }
}
