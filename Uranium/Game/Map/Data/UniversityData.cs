using System.Collections.Generic;
using Newtonsoft.Json;

namespace Uranium.Game.Map.Data
{
    public class UniversityData : BuildingData
    {
        public int QuestPrice { get; set; } = 0;
        public Dictionary<int, int> ProPrices { get; } = new Dictionary<int, int>();
    }
}