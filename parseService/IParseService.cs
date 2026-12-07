using steamParser.entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace steamParser.parseService
{
    public interface IParseService
    {
        Task<List<IParseEntity>> getParseData();
    }
}
