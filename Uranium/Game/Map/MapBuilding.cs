using System.Collections.Generic;
using System.Linq;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using Uranium.Game.Enum;
using Uranium.Game.Items;
using Uranium.Game.Map.Data;
using Uranium.Game.Users;

namespace Uranium.Game.Map
{
    public class MapBuilding
    {
        public MapBuilding()
        {
        }

        public MapBuilding(MySqlDataReader reader)
        {
            Z = reader.GetInt16("Z");
            X = reader.GetInt16("X");
            Y = reader.GetInt16("Y");
            Txt = reader.GetString("Txt");
            Name = reader.GetInt16("Name");
            Type = (BuildingEnum) System.Enum.ToObject(typeof(BuildingEnum), reader.GetInt16("Type"));
            Xpos = reader.GetInt16("Xpos");
            Ypos = reader.GetInt16("Ypos");
            Layer = reader.GetInt16("Layer");
            Func = reader.GetString("Func");
            Data = reader.GetString("Data");
            Cash = reader.GetInt32("Cash");
            Cash2 = reader.GetInt32("Cash2");

            switch (Type)
            {
                case BuildingEnum.Arena:
                    BuildingData = string.IsNullOrEmpty(Data)
                        ? new ArenaData()
                        : JsonConvert.DeserializeObject<ArenaData>(Data);
                    break;
                case BuildingEnum.Arsenal:
                    BuildingData = string.IsNullOrEmpty(Data)
                        ? new ArsenalData()
                        : JsonConvert.DeserializeObject<ArsenalData>(Data);
                    break;
                case BuildingEnum.Shop:
                    BuildingData = string.IsNullOrEmpty(Data)
                        ? new ShopData()
                        : JsonConvert.DeserializeObject<ShopData>(Data);
                    break;
                case BuildingEnum.Bank:
                    BuildingData = string.IsNullOrEmpty(Data)
                        ? new BankData()
                        : JsonConvert.DeserializeObject<BankData>(Data);
                    break;
                case BuildingEnum.Hospital:
                    BuildingData = string.IsNullOrEmpty(Data)
                        ? new HospitalData()
                        : JsonConvert.DeserializeObject<HospitalData>(Data);
                    break;
                case BuildingEnum.Cityhall:
                    BuildingData = string.IsNullOrEmpty(Data)
                        ? new CityhallData()
                        : JsonConvert.DeserializeObject<CityhallData>(Data);
                    break;
                case BuildingEnum.Post:
                    BuildingData = string.IsNullOrEmpty(Data)
                        ? new PostData()
                        : JsonConvert.DeserializeObject<PostData>(Data);
                    break;
                case BuildingEnum.Lab:
                    BuildingData = string.IsNullOrEmpty(Data)
                        ? new LabData()
                        : JsonConvert.DeserializeObject<LabData>(Data);
                    break;
                case BuildingEnum.Portal:
                    BuildingData = string.IsNullOrEmpty(Data)
                        ? new PortalData()
                        : JsonConvert.DeserializeObject<PortalData>(Data);
                    break;
                case BuildingEnum.Factory:
                    BuildingData = string.IsNullOrEmpty(Data)
                        ? new FactoryData()
                        : JsonConvert.DeserializeObject<FactoryData>(Data);
                    break;
                case BuildingEnum.Mine:
                    BuildingData = string.IsNullOrEmpty(Data)
                        ? new MineData()
                        : JsonConvert.DeserializeObject<MineData>(Data);
                    break;
                case BuildingEnum.Mine2:
                case BuildingEnum.Mine3:
                case BuildingEnum.Mine4:
                case BuildingEnum.Mine5:
                case BuildingEnum.Mine6:
                    BuildingData = string.IsNullOrEmpty(Data)
                        ? new Mine2Data()
                        : JsonConvert.DeserializeObject<Mine2Data>(Data);
                    break;
                case BuildingEnum.Pub:
                    BuildingData = string.IsNullOrEmpty(Data)
                        ? new PubData()
                        : JsonConvert.DeserializeObject<PubData>(Data);
                    break;
                case BuildingEnum.CourtOffice:
                case BuildingEnum.ClanOffice:
                case BuildingEnum.PoliceOffice:
                    BuildingData = string.IsNullOrEmpty(Data)
                        ? new OfficeData()
                        : JsonConvert.DeserializeObject<OfficeData>(Data);
                    break;
                case BuildingEnum.University:
                    BuildingData = string.IsNullOrEmpty(Data)
                        ? new UniversityData()
                        : JsonConvert.DeserializeObject<UniversityData>(Data);
                    break;
                case BuildingEnum.Greenhouse:
                    BuildingData = string.IsNullOrEmpty(Data)
                        ? new GreenhouseData()
                        : JsonConvert.DeserializeObject<GreenhouseData>(Data);
                    break;
                case BuildingEnum.Refinery:
                    BuildingData = string.IsNullOrEmpty(Data)
                        ? new RefineryData()
                        : JsonConvert.DeserializeObject<RefineryData>(Data);
                    break;
                case BuildingEnum.Military:
                    BuildingData = string.IsNullOrEmpty(Data)
                        ? new MilitaryData()
                        : JsonConvert.DeserializeObject<MilitaryData>(Data);
                    break;
                case BuildingEnum.PublicPlant:
                    BuildingData = string.IsNullOrEmpty(Data)
                        ? new PublicPlantData()
                        : JsonConvert.DeserializeObject<PublicPlantData>(Data);
                    break;
                case BuildingEnum.RatingShop:
                    BuildingData = string.IsNullOrEmpty(Data)
                        ? new RatingShopData()
                        : JsonConvert.DeserializeObject<RatingShopData>(Data);
                    break;
                case BuildingEnum.Pharmancy:
                    BuildingData = string.IsNullOrEmpty(Data)
                        ? new PharmancyData()
                        : JsonConvert.DeserializeObject<PharmancyData>(Data);
                    break;
                case BuildingEnum.Casino:
                    BuildingData = string.IsNullOrEmpty(Data)
                        ? new CasinoData()
                        : JsonConvert.DeserializeObject<CasinoData>(Data);
                    break;
                case BuildingEnum.TPK:
                    BuildingData = string.IsNullOrEmpty(Data)
                        ? new TPKData()
                        : JsonConvert.DeserializeObject<TPKData>(Data);
                    break;
                case BuildingEnum.OfficeCenter:
                    BuildingData = string.IsNullOrEmpty(Data)
                        ? new OfficeCenterData()
                        : JsonConvert.DeserializeObject<OfficeCenterData>(Data);
                    break;
                case BuildingEnum.Auction:
                    BuildingData = string.IsNullOrEmpty(Data)
                        ? new AuctionData()
                        : JsonConvert.DeserializeObject<AuctionData>(Data);
                    break;
            }
        }

        public string coords => $"{X}/{Y}/{Z}";

        public short X { get; set; }
        public short Y { get; set; }
        public short Z { get; set; }
        public short Xpos { get; set; } = 200;
        public short Ypos { get; set; } = 200;
        public short Layer { get; set; } = 8;
        public short Name { get; set; }
        public string Txt { get; set; } = "Building";
        public string Func { get; set; } = "";
        public BuildingEnum Type { get; set; } = BuildingEnum.Arena;
        private Dictionary<long, Item> Items { get; set; } = new Dictionary<long, Item>();
        public string Data { get; set; }
        public int Cash { get; set; }
        public int Cash2 { get; set; }

        public BuildingData BuildingData;

        public void SaveData()
        {
            UpdateInDb(new Dictionary<string, object>()
            {
                {"Data", JsonConvert.SerializeObject(BuildingData, Formatting.Indented)}
            });
        }

        public void UpdateInDb(string key, object value)
        {
            UpdateInDb(new Dictionary<string, object>
            {
                {
                    key, value
                }
            });
        }

        public void UpdateInDb(Dictionary<string, object> updates)
        {
            using (var mySqlCommand = Database.DatabaseManager.GetMySqlCommand())
            {
                mySqlCommand.CommandText = "UPDATE map_buildings SET " +
                                           string.Join(", ",
                                               updates.Select(update => $"{update.Key} = @{update.Key}")) +
                                           " WHERE X = @X AND Y = @Y AND Z = @Z";
                mySqlCommand.Parameters.AddWithValue("@X", X);
                mySqlCommand.Parameters.AddWithValue("@Y", Y);
                mySqlCommand.Parameters.AddWithValue("@Z", Z);
                foreach (var update in updates)
                    mySqlCommand.Parameters.AddWithValue("@" + update.Key, update.Value);
                Database.DatabaseManager.PrepareMySqlCommand(mySqlCommand);
                mySqlCommand.ExecuteNonQuery();
            }
        }

        public Dictionary<long, Item> ItemsGet()
        {
            return Items;
        }
        
        public Item ItemCreate(ItemDesign itemDesign, bool add)
        {
            Item item = new Item
            {
                Id = ItemManager.GetItemId(),
                ItemDesign = itemDesign,
                Section = "0",
                Quality = itemDesign.MaxQuality
            };
            
            ItemManager.ItemCreateInDb(item);

            if (add)
            {
                ItemAdd(item);
            }
            
            return item;
        }

        public void ItemAdd(Item item, bool addInDb = true)
        {
            Items.Add(item.Id, item);
            
            if(!addInDb) return;
            
            using (var mySqlCommand = Database.DatabaseManager.GetMySqlCommand())
            {
                mySqlCommand.CommandText =
                    "INSERT INTO items_buildings(X, Y, Z, Id) VALUES (@X, @Y, @Z, @Id)";
                mySqlCommand.Parameters.AddWithValue("@X", X);
                mySqlCommand.Parameters.AddWithValue("@Y", Y);
                mySqlCommand.Parameters.AddWithValue("@Z", Z);
                mySqlCommand.Parameters.AddWithValue("@Id", item.Id);

                Database.DatabaseManager.PrepareMySqlCommand(mySqlCommand);

                mySqlCommand.ExecuteNonQuery();
            }
        }

        public void ItemRemove(Item item)
        {
            using (var mySqlCommand = Database.DatabaseManager.GetMySqlCommand())
            {
                mySqlCommand.CommandText = "DELETE FROM items_buildings WHERE id = @Id";
                mySqlCommand.Parameters.AddWithValue("@Id", item.Id);

                Database.DatabaseManager.PrepareMySqlCommand(mySqlCommand);

                mySqlCommand.ExecuteNonQuery();
            }

            Items.Remove(item.Id);
        }

        public Item ItemGet(long id)
        {
            return Items[id];
        }

        public bool CashEdit(int cash)
        {
            if (cash < 0 && Cash < cash) return false;

            Cash += cash;
            UpdateInDb("Cash", Cash);
            return true;
        }

        public bool Cash2Edit(int cash)
        {
            if (cash < 0 && Cash2 < cash) return false;

            Cash2 += cash;
            UpdateInDb("Cash2", Cash2);
            return true;
        }
    }
}