using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using ConvoyClash.Cards;
using ConvoyClash.Player;

namespace ConvoyClash.UI.DeckBuilder
{
    public class DeckBuilderController : MonoBehaviour
    {
        [SerializeField] Transform _deckSlotContainer;
        [SerializeField] Transform _collectionContainer;
        [SerializeField] Button _saveDeckButton;
        [SerializeField] CardView _cardViewPrefab;
        [SerializeField] CardData[] _allCards;

        readonly List<string> _currentDeck = new();
        PlayerCollection _playerCollection;

        const int DeckSize = 8;

        void Start()
        {
            _playerCollection = FindObjectOfType<PlayerCollection>();
            _saveDeckButton.onClick.AddListener(SaveDeck);
            LoadCurrentDeck();
            PopulateCollection();
        }

        void LoadCurrentDeck()
        {
            _currentDeck.Clear();
            _currentDeck.AddRange(_playerCollection.Profile.Deck);
            RefreshDeckSlots();
        }

        void PopulateCollection()
        {
            foreach (Transform child in _collectionContainer)
                Destroy(child.gameObject);

            foreach (var card in _allCards)
            {
                bool owned = _playerCollection.Profile.CardCollection.ContainsKey(card.CardId);
                var view = Instantiate(_cardViewPrefab, _collectionContainer);
                view.Bind(card, null);
                view.GetComponent<Button>().onClick.AddListener(() => ToggleCard(card.CardId));
                view.GetComponent<CanvasGroup>().alpha = owned ? 1f : 0.4f;
                view.GetComponent<Button>().interactable = owned;
            }
        }

        void ToggleCard(string cardId)
        {
            if (_currentDeck.Contains(cardId))
            {
                _currentDeck.Remove(cardId);
            }
            else if (_currentDeck.Count < DeckSize)
            {
                _currentDeck.Add(cardId);
            }
            RefreshDeckSlots();
        }

        void RefreshDeckSlots()
        {
            foreach (Transform child in _deckSlotContainer)
                Destroy(child.gameObject);

            foreach (var cardId in _currentDeck)
            {
                var card = System.Array.Find(_allCards, c => c.CardId == cardId);
                if (card == null) continue;
                var view = Instantiate(_cardViewPrefab, _deckSlotContainer);
                view.Bind(card, null);
                view.GetComponent<Button>().onClick.AddListener(() => ToggleCard(cardId));
            }

            _saveDeckButton.interactable = _currentDeck.Count == DeckSize;
        }

        async void SaveDeck()
        {
            _saveDeckButton.interactable = false;
            await _playerCollection.SaveDeck(_currentDeck);
            _saveDeckButton.interactable = true;
        }
    }
}
