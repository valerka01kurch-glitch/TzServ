namespace Uranium.Game.Chat
{
    public static class ChatUtils
    {
        public static string GenerateCharRoomId(Users.User user)
        {
            return user.X + "/" + user.Y + "/" + user.Z + "/" + user.Room;
        }

        public static string GenerateUserLogin(Users.User user)
        {
            var status = 0;

            if (user.Connection != null)
                status += 1;
            
                status += 2; // sleep молчанка
                status += 4; // bandit
                status += 8; // claim персонаж в заявке
                status += 16; // battle
                status += 24; // grp
            
            if (user.Npc)
                status += 2048; // bot + синяя плашка
            /*
            status += 4096; // friend
            status += 8; // claim персонаж в заявке
            */
            if (user.Man == 0)
                status += 8192;

            /*
            status += 16384; // casino
            status += 32768; // bloodbtl
            */
            status += (int) user.Pro * 32;
            
            var group = 0;
            var minlvl = 0;
            var aggr = 0; // 1 - союзник, 2 - конкурент, 3 - враг
            var stake = 0;

            return "" + user.BattleId + "/" + group + "/" + status + "/" + user.Clan + "/" + user.Login + "/" + user.Level +
                   "/" + user.PvpPoints + "/" + minlvl + "/" + aggr + "/" + stake;
        }
    }
}