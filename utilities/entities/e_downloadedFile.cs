using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace giffy.utilities.entities
{
    /// <summary>
    /// Сущность для передачи данных при скачивании файла в поток на странице discovery.
    /// <br/>
    /// Содержит:
    /// <br/>
    /// _response - ответ на запрос апи,
    /// <br/>
    /// _httpClient - клиент через которого это все проходит
    /// <br/>
    /// stream - сам поток для сохранения в него гифки
    /// </summary>
    public class e_downloadedFile : IDisposable
    {
        private HttpResponseMessage _response;
        private HttpClient _httpClient;

        public Stream stream { get; private set; }

        public e_downloadedFile(Stream stream, HttpResponseMessage response, HttpClient httpClient)
        {
            this.stream = stream;
            _response = response;
            _httpClient = httpClient;
        }

        public void Dispose()
        {
            stream?.Dispose();
            _response?.Dispose();
            _httpClient?.Dispose();
        }
    }
}
