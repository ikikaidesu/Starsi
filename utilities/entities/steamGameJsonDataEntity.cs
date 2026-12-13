using steamParser.entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace steamParser.utilities.entities
{
    public class steamGameJsonDataEntity
    {
        public SteamGameEntity[] games { get; set; }
    }
}
