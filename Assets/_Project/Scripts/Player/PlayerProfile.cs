using System;
using System.Collections.Generic;

namespace ConvoyClash.Player
{
    [Serializable]
    public class PlayerProfile
    {
        public string UserId;
        public string DisplayName;
        public int Trophies;
        public int Wins;
        public int Losses;
        public List<string> Deck = new();
        public Dictionary<string, CardEntry> CardCollection = new();
    }

    [Serializable]
    public class CardEntry
    {
        public int Level;
        public int Copies;
    }
}
