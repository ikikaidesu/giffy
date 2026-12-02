using giffy.utilities.entities;
using giffy.utilities.Services.serviceLocator;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;

using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Windows;
using txtServ =  giffy.utilities.Services.txtService.txtService;

namespace giffy.utilities.Services.apiService
{
    /// <summary>
    /// Сервис для взаимодействия с апи giphy
    /// </summary>
    public abstract class apiServiceAbstract : IApiService
    {
        private string _apiKey;
        private int gifRequestLimit = 25;
        private int maxWidth = 1920;
        private int defaultWidth = 100;
        private int maxHeight = 1080;
        private int defaultHeight = 100;
        private readonly HttpClient httpClient = new HttpClient();

        public apiServiceAbstract()
        {

        }


        /// <summary>
        /// Метод получения апи ключа пользователя из .txt файла.
        /// </summary>
        public void getApiKey()
        {
            _apiKey = serviceLocator.serviceLocator.instance.txtService.getFileContent();
        }

        /// <summary>
        /// Метод запроса к апи
        /// </summary>
        /// <param name="url">Ссылка запрос</param>
        /// <returns>Json-ответ</returns>
        private async Task<string> doRequestToApiAsync(string url)
        {
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0");

                HttpResponseMessage response = await client.GetAsync(url);

                string data = await response.Content.ReadAsStringAsync();

                return data;
            }
        }

        /// <summary>
        /// Метод получения популярных гифок от апи
        /// </summary>
        /// <returns>Список из гифок</returns>
        public async Task<List<e_gif>> getPopularGifsAsync()
        {
            List<e_gif> result = new List<e_gif>();

            // запрос 
            string url = $"http://api.giphy.com/v1/gifs/trending?api_key={_apiKey}&limit={gifRequestLimit}";
            string jsonData = await doRequestToApiAsync(url);
            JsonNode json = JsonNode.Parse(jsonData);
            JsonArray JsonData = (JsonArray)json[0];

            foreach (var i in JsonData)
            {
                // вытаскивание из объекта данных для гифки
                string gifName = i[9].ToString();
                JsonObject gifImages = (JsonObject)i[17];
                JsonObject gifOriginalImage = (JsonObject)gifImages[0];
                int height = int.Parse(gifOriginalImage[0].ToString());
                if (height > maxHeight)
                {
                    height = defaultHeight;
                }
                int width = int.Parse(gifOriginalImage[1].ToString());
                if (width > maxWidth)
                {
                    width = defaultWidth;
                }
                string gifHttpPath = gifOriginalImage[3].ToString();
                Vector gifSize = new Vector()
                {
                    X = width,
                    Y = height
                };
                e_gif gif = new e_gif()
                {
                    name = gifName,
                    path = gifHttpPath,
                    size = gifSize
                };

                result.Add(gif);
            }

            return result;
        }

        /// <summary>
        /// Метод получения гифок по запросу
        /// </summary>
        /// <param name="search">Запрос</param>
        /// <returns>Список с гифками</returns>
        public async Task<List<e_gif>> getGifsBySearchAsync(string search)
        {
            List<e_gif> result = new List<e_gif>();

            // запрос
            string url = $"http://api.giphy.com/v1/gifs/search?api_key={_apiKey}&q={search}&limit={gifRequestLimit}";
            string jsonData = await doRequestToApiAsync(url);
            JsonNode json = JsonNode.Parse(jsonData);
            JsonArray JsonData = (JsonArray)json[0];

            foreach (var i in JsonData)
            {
                // вытаскивание из объекта данных для гифки
                string gifName = i[9].ToString();
                JsonObject gifImages = (JsonObject)i[17];
                JsonObject gifOriginalImage = (JsonObject)gifImages[0];
                int height = int.Parse(gifOriginalImage[0].ToString());
                if (height > maxHeight)
                {
                    height = defaultHeight;
                }
                int width = int.Parse(gifOriginalImage[1].ToString());
                if (width > maxWidth)
                {
                    width = defaultWidth;
                }
                string gifHttpPath = gifOriginalImage[3].ToString();
                Vector gifSize = new Vector()
                {
                    X = width,
                    Y = height
                };
                e_gif gif = new e_gif()
                {
                    name = gifName,
                    path = gifHttpPath,
                    size = gifSize
                };

                result.Add(gif);
            }

            return result;
        }


        /// <summary>
        /// Метод скачивания гифки по ссылке в поток для дальнейшего скачивания в папку кеша программы.
        /// </summary>
        /// <param name="url">прямая ссылка на гиф</param>
        /// <returns>Данные файла для работы с ними</returns>
        public async Task<e_downloadedFile> downloadFileAsync(string url)
        {
            HttpResponseMessage response = await httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
            response.EnsureSuccessStatusCode();

            try
            {
                response.EnsureSuccessStatusCode();
                Stream contentStream = await response.Content.ReadAsStreamAsync();
                return new e_downloadedFile(contentStream, response, httpClient);
            }
            catch
            {
                response.Dispose();
                return null;
            }
        }
    }
}
