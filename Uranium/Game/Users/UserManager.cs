using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Serilog;

namespace Uranium.Game.Users
{
    public static class UserManager
    {
        private static readonly Dictionary<int, User> UsersById = new Dictionary<int, User>();
        private static readonly Dictionary<string, User> UsersByLogin = new Dictionary<string, User>();

        public static void Initialize()
        {
            using (var mySqlCommand = Database.DatabaseManager.GetMySqlCommand())
            {
                mySqlCommand.CommandText = "SELECT * FROM users WHERE Id = @Id";
                //mySqlCommand.Parameters.AddWithValue("@Id", id);

                DateTime taskStarted = DateTime.Now;
                var unloader = new Task(Unloader);
                unloader.Start();

                Log.Information("[{0}] Loaded in {1}. Игроков в базе: {2}", "UserManager", DateTime.Now - taskStarted, "@Id");

            }
        }

        public static void Shutdown()
        {
            DateTime taskStarted = DateTime.Now;
            
            UnloadUsers(UsersById.Values.ToList());

            Log.Information("[{0}] Shut down in {1}", "UserManager", DateTime.Now - taskStarted);
        }

        private static void Unloader()
        {
            while (true)
            {
                var usersToUnload = UsersById.Values.Where(u => u.Connection == null).ToList();

                UnloadUsers(usersToUnload);

                Thread.Sleep(15 * 60 * 1000); // 15 минут
            }
        }

        public static User UserGetVK(int id)
        {
            User user;

                using (var mySqlCommand = Database.DatabaseManager.GetMySqlCommand())
                {
                    mySqlCommand.CommandText = "SELECT * FROM users WHERE vk = @Id";
                    mySqlCommand.Parameters.AddWithValue("@Id", id);

                    Database.DatabaseManager.PrepareMySqlCommand(mySqlCommand);
                    using (var reader = mySqlCommand.ExecuteReader())
                    {
                        if (!reader.HasRows) return null;

                        reader.Read();
                        user = new User(reader);

                        UsersById[user.Id] = user;
                        UsersByLogin[user.Login] = user;
                    }
                }

            return user;
        }


        public static User UserGet(int id)
        {
            User user;

            if (UsersById.ContainsKey(id))
                user = UsersById[id];
            else
                using (var mySqlCommand = Database.DatabaseManager.GetMySqlCommand())
                {
                    mySqlCommand.CommandText = "SELECT * FROM users WHERE Id = @Id";
                    mySqlCommand.Parameters.AddWithValue("@Id", id);

                    Database.DatabaseManager.PrepareMySqlCommand(mySqlCommand);
                    using (var reader = mySqlCommand.ExecuteReader())
                    {
                        if (!reader.HasRows) return null;

                        reader.Read();
                        user = new User(reader);

                        UsersById[user.Id] = user;
                        UsersByLogin[user.Login] = user;
                    }
                }

            return user;
        }

        public static User UserGet(string login)
        {
            User user;

            if (UsersByLogin.ContainsKey(login))
                user = UsersByLogin[login];
            else
                using (var mySqlCommand = Database.DatabaseManager.GetMySqlCommand())
                {
                    mySqlCommand.CommandText = "SELECT * FROM users WHERE login = @login";
                    mySqlCommand.Parameters.AddWithValue("@login", login);

                    Database.DatabaseManager.PrepareMySqlCommand(mySqlCommand);
                    using (var reader = mySqlCommand.ExecuteReader())
                    {
                        if (!reader.HasRows) return null;

                        reader.Read();
                        user = new User(reader);

                        UsersById[user.Id] = user;
                        UsersByLogin[user.Login] = user;
                    }
                }

            return user;
        }

        public static void UnloadUsers(List<User> usersToUnload)
        {
            foreach (var user in usersToUnload)
            {
                user.Shutdown();
                UsersById.Remove(user.Id);
                UsersByLogin.Remove(user.Login);
            }
        }
    }
}