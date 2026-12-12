using steamParser.entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace steamParser.parseService
{
    public interface IParseService<T> where T : IParseEntity 
    {
        Task getParseData(ObservableCollection<T> result);
    }
}
