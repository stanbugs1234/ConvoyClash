using UnityEngine;

namespace ConvoyClash.Cards
{
    public enum CardType { Ground, Air, Spell, Building }

    public abstract class CardData : ScriptableObject
    {
        public string CardId;
        public string DisplayName;
        [TextArea] public string Description;
        public Sprite CardArt;
        public int FuelCost;
        public CardType Type;
        public GameObject Prefab;
    }
}
