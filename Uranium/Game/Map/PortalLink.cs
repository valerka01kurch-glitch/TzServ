namespace Uranium.Game.Map
{
    public class PortalLink
    {
        public int Id { get; set; }
        public MapBuilding From { get; set; }
        public MapBuilding To { get; set; }
        public double Cost { get; set; }

        public void Save()
        {
            using (var mySqlCommand = Database.DatabaseManager.GetMySqlCommand())
            {
                mySqlCommand.CommandText = "UPDATE map_portals SET Cost = @Cost WHERE Id = @Id";
                mySqlCommand.Parameters.AddWithValue("@Cost", Cost);
                mySqlCommand.Parameters.AddWithValue("@Id", Id);
                Database.DatabaseManager.PrepareMySqlCommand(mySqlCommand);
                mySqlCommand.ExecuteNonQuery();
            }
        }
    }
}