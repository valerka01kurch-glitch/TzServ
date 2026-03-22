using System.Collections.Generic;

namespace Uranium.Game.Map.Data
{
    public class HospitalData : BuildingData
    {
        public double Ds { get; set; } = 0;
        public int rd3 { get; set; } = 0;
        public List<int> gcost { get; set; } = new List<int>();
        public int surgeryCost { get; set; } = 0;
        public double p1 { get; set; } = 0;
        public double p2 { get; set; } = 0;
        public double p3 { get; set; } = 0;
    }
}