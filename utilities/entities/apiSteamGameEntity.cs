using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace steamParser.entities
{
    public class apiSteamGameEntity
    {
        // вертикальный постер
        public string heightLogo;
        public string[] playerMode;
        public steamGameControllers controllers;
        public steamGameAchievementsEntity[] achievements;
        public string gameLogo;
        public int ageLimit;
        public int[] dlcs;
    }
}
