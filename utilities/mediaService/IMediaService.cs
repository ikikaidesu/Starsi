using Acornima.Ast;
using steamParser.entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace steamParser.utilities.mediaService
{
    public interface IMediaService<T> where T : IParseEntity
    {
        void downloadMedias(T entity);
    }
}
