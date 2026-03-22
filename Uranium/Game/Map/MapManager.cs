using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Linq;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using MySql.Data.MySqlClient;
using Serilog;
using TimeZero1.Game.Map;
using Uranium.Database;
using Uranium.Game.Items;
using Uranium.Messages.Incoming.MainServer;
using Uranium.Messages.Outgoing.ChatServer;
using Uranium.Net;

namespace Uranium.Game.Map
{
    public static class MapManager
    {
        private static readonly Location[,] LocationMap = new Location[360, 360];
        public static List<MapBuilding> Cities = new List<MapBuilding>();
        public static List<MapBuilding> Portals = new List<MapBuilding>();
        public static Dictionary<int, PortalLink> PortalLinks = new Dictionary<int, PortalLink>();


        public static void Initialize()
        {
            DateTime taskStarted = DateTime.Now;
            DataTable dataTable = new DataTable();

            using (var mySqlCommand = Database.DatabaseManager.GetMySqlCommand())
            {
                
                mySqlCommand.CommandText = "SELECT * FROM fz_map_locations";
                Database.DatabaseManager.PrepareMySqlCommand(mySqlCommand);
                using (var reader = mySqlCommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var location = new Location()
                        {
                            X = reader.GetInt16("X"),
                            Y = reader.GetInt16("Y"),
                            T = reader.GetChar("T"),
                            b = reader.GetBoolean("b"),
                            namez = reader.GetString("namez"),
                            flags = reader.GetString("flags"),
                            o = reader.GetInt32("o"),
                            z = reader.GetInt32("z"),
                            danger = reader.GetInt32("danger"),
                            timez = reader.GetInt32("timez"),
                            n = reader.GetInt32("n"),
                            //m = reader.GetString("m"),
                        };
                      
                        LocationMap[MapUtils.NormalizeLoc(location.X), MapUtils.NormalizeLoc(location.Y)] = location;
                    }
                }

                mySqlCommand.CommandText = "SELECT * FROM map_objects";
                Database.DatabaseManager.PrepareMySqlCommand(mySqlCommand);
                using (var reader = mySqlCommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var mapObject = new MapObject()
                        {
                            Lib = reader.GetString("Lib"),
                            Name = reader.GetInt32("Name"),
                            X = reader.GetInt32("PosX"),
                            Y = reader.GetInt32("PosY"),
                            Layer = reader.GetInt32("Layer"),
                        };

                        LocationMap[MapUtils.NormalizeLoc(reader.GetInt32("X")),
                                MapUtils.NormalizeLoc(reader.GetInt32("Y"))]?.MapObjects
                            .Add(mapObject);
                    }
                }

                mySqlCommand.CommandText = "SELECT * FROM map_users";
                Database.DatabaseManager.PrepareMySqlCommand(mySqlCommand);
                using (var reader = mySqlCommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var mapUser = new MapUser()
                        {
                            X = reader.GetInt32("X"),
                            Y = reader.GetInt32("Y"),
                            Z = reader.GetInt32("Z"),
                            Text = reader.GetString("Text"),
                            posX = reader.GetInt32("PosX"),
                            posY = reader.GetInt32("PosY"),
                            Layer = reader.GetInt32("Layer"),
                            N = reader.GetInt32("N"),
                            Func = reader.GetString("Func"),
                        };

                        LocationMap[MapUtils.NormalizeLoc(reader.GetInt32("X")),
                                MapUtils.NormalizeLoc(reader.GetInt32("Y"))]?.MapUsers
                            .Add(mapUser);
                    }
                }

                mySqlCommand.CommandText = "SELECT * FROM map_buildings";
                Database.DatabaseManager.PrepareMySqlCommand(mySqlCommand);

                using (var reader = mySqlCommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var building = new MapBuilding(reader);

                        LocationMap[MapUtils.NormalizeLoc(building.X), MapUtils.NormalizeLoc(building.Y)]?.MapBuildings
                            .Add(building);

                        switch (building.Type)
                        {
                            case BuildingEnum.Cityhall:
                                Cities.Add(building);
                                break;
                            case BuildingEnum.Portal:
                                Portals.Add(building);
                                break;
                        }
                    }
                }

                mySqlCommand.CommandText =
                    "SELECT items.*, items_buildings.* FROM items_buildings JOIN items ON items.Id = items_buildings.Id";
                Database.DatabaseManager.PrepareMySqlCommand(mySqlCommand);

                using (var reader = mySqlCommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Item item = ItemManager.ItemCreateFromDb(reader);

                        BuildingGet(reader.GetInt32("X"), reader.GetInt32("Y"), reader.GetInt16("Z"))
                            ?.ItemAdd(item, false);
                    }
                }

                mySqlCommand.CommandText = "SELECT * FROM map_portals";
                Database.DatabaseManager.PrepareMySqlCommand(mySqlCommand);

                using (var reader = mySqlCommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        MapBuilding from = BuildingGet(reader.GetInt16("FromX"), reader.GetInt16("FromY"),
                            reader.GetInt16("FromZ"));
                        MapBuilding to = BuildingGet(reader.GetInt16("ToX"), reader.GetInt16("ToY"),
                            reader.GetInt16("ToZ"));

                        PortalLinks.Add(reader.GetInt32("Id"), new PortalLink()
                        {
                            Id = reader.GetInt32("Id"),
                            From = from,
                            To = to,
                            Cost = reader.GetDouble("Cost")
                        });
                    }
                }

            }

            

            Log.Information("[{0}] Loaded in {1} | Локаций на сервере: [{2}]", "MapManager", DateTime.Now - taskStarted, (object)((InternalDataCollectionBase)dataTable.Rows).Count);
            //Log.Information(string.Format("[{0}] Loaded in {1} | Локаций на сервере: [{2}]", "MapManager", DateTime.Now - taskStarted, (object)((InternalDataCollectionBase)dataTable.Rows).Count), false);
        }

        public static void Shutdown()
        {
            DateTime taskStarted = DateTime.Now;
            Log.Information("[{0}] Shut down in {1}", "MapManager", DateTime.Now - taskStarted);
        }

        public static Location LocationGet(int x, int y)
        {
            x = MapUtils.NormalizeLoc(x);
            y = MapUtils.NormalizeLoc(y);

            var location = LocationMap[x, y];
            return location;
        }

        public static MapBuilding BuildingGet(int x, int y, short z)
        {
            x = MapUtils.NormalizeLoc(x);
            y = MapUtils.NormalizeLoc(y);
            var location = LocationMap[x, y];

            var building = location.BuildingGet(z);
            return building;
        }
    }
}