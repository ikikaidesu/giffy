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


        public void getApiKey()
        {
            _apiKey = serviceLocator.serviceLocator.instance.txtService.getFileContent();
        }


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

        public async Task<List<e_gif>> getPopularGifsAsync()
        {
            List<e_gif> result = new List<e_gif>();

            List<string> urls = new List<string>();


            string url = $"http://api.giphy.com/v1/gifs/trending?api_key={_apiKey}&limit={gifRequestLimit}";
            string jsonData = await doRequestToApiAsync(url);
            JsonNode json = JsonNode.Parse(jsonData);
            JsonArray JsonData = (JsonArray)json[0];

            foreach (var i in JsonData)
            {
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

        public async Task<List<e_gif>> getGifsBySearchAsync(string search)
        {
            List<e_gif> result = new List<e_gif>();

            List<string> urls = new List<string>();


            string url = $"http://api.giphy.com/v1/gifs/search?api_key={_apiKey}&q={search}&limit={gifRequestLimit}";
            string jsonData = await doRequestToApiAsync(url);
            JsonNode json = JsonNode.Parse(jsonData);
            JsonArray JsonData = (JsonArray)json[0];

            foreach (var i in JsonData)
            {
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


        public bool checkIfReturnedDataCorrect(object data)
        {


            return false;
        }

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
