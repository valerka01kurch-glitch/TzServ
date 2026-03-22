namespace Uranium.Game.Map.Data
{
    public class BankData : BuildingData
    {
        public int CellCost { get; set; } = 0;
        public int MonthlyCost { get; set; } = 0;
        public int FreeCells { get; set; }
    }
}