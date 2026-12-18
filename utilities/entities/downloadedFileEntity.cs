using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace steamParser.utilities.entities
{
    /// <summary>
    /// Сущность для передачи данных при скачивании файла в поток.
    /// <br/>
    /// Содержит:
    /// <br/>
    /// _response - ответ на запрос апи,
    /// <br/>
    /// _httpClient - клиент через которого это все проходит
    /// <br/>
    /// stream - сам поток для сохранения в него гифки
    /// </summary>
    public class downloadedFileEntity : IDisposable
    { 
        private HttpResponseMessage _response;

        public Stream stream { get; private set; }

        public downloadedFileEntity(Stream stream, HttpResponseMessage response)
        {
            this.stream = stream;
            _response = response;
        }

        public void Dispose()
        {
            stream?.Dispose();
            _response?.Dispose();
        }
    }
}
