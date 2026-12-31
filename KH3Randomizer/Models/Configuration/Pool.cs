using KH3Randomizer.Enums;
using System.Collections.Generic;

namespace KH3Randomizer.Models.Configuration
{
    public class Pool
    {
        public Dictionary<string, RandomizeOptionEnum> Selections { get; set; }
        public Dictionary<string, bool> Exceptions { get; set; }
        public Dictionary<string, int> Limiters { get; set; }
        public float EXPMultiplier { get; set; }

        // configs saved before this existed don't have it, so they get these defaults
        public Dictionary<string, string> StartingChoices { get; set; } = new()
        {
            { "Starting Path", "Warrior" }, { "Level Up Route", "Wisdom" }, { "Codes", "None" }
        };
    }
}