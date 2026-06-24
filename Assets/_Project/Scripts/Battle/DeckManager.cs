using System.Collections.Generic;
using ConvoyClash.Cards;

namespace ConvoyClash.Battle
{
    public class DeckManager
    {
        readonly Queue<CardData> _deck = new();

        public int Remaining => _deck.Count;

        public void LoadDeck(IEnumerable<CardData> cards)
        {
            _deck.Clear();
            foreach (var card in cards)
                _deck.Enqueue(card);
        }

        public bool TryDrawNext(out CardData card)
        {
            if (_deck.Count == 0) { card = null; return false; }
            card = _deck.Dequeue();
            _deck.Enqueue(card);
            return true;
        }
    }
}
