using System;
using System.Collections.Generic;
using UnityEngine;
using ConvoyClash.Cards;

namespace ConvoyClash.Battle
{
    public class HandManager : MonoBehaviour
    {
        const int HandSize = 4;

        readonly List<CardData> _hand = new(HandSize);
        DeckManager _deck;

        public IReadOnlyList<CardData> Hand => _hand;
        public event Action OnHandChanged;

        public void Initialize(DeckManager deck)
        {
            _deck = deck;
            for (int i = 0; i < HandSize; i++)
                DrawNext();
        }

        public bool TryPlayCard(CardData card)
        {
            int index = _hand.IndexOf(card);
            if (index < 0) return false;

            _hand.RemoveAt(index);
            DrawNext();
            OnHandChanged?.Invoke();
            return true;
        }

        void DrawNext()
        {
            if (_deck.TryDrawNext(out var next))
                _hand.Add(next);
        }
    }
}
