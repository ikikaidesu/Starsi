using steamParser.entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Windows.Markup;

namespace steamParser.apiService
{
    public class apiService
    {
        // Начало пути для получения ссылки на картинку
        public readonly string gameImageUrl = "https://shared.fastly.steamstatic.com/store_item_assets/steam/apps/";

        /// <summary>
        /// Метод запроса у апи данных
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        private async Task<string> doRequestToApi(string url)
        {
            string data = "";

            await Task.Run(() =>
            {
                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = client.GetAsync(url).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        data = response.Content.ReadAsStringAsync().Result;
                    }
                }
            });

            return data;
        }

        /// <summary>
        /// Метод получения дефолтных данных для запроса ассетов. Дефолтные данные гдя для нас важно передать только айди игры дабы получить по ней результаты.
        /// </summary>
        /// <param name="gameId"></param>
        /// <returns></returns>
        private string getInputJsonDefaultForGame(int gameId)
        {
            string result = $@"{{
                                ""ids"": [{{ ""appid"": {gameId} }}],
                                ""context"": {{
                                ""language"": ""english"",
                                ""country_code"": ""US"",
                                ""steam_realm"": 1
                                }},
                                ""data_request"": {{
                                ""include_assets"": true
                                }}
                                }}";
            return result;
        }

        /// <summary>
        /// Метод получения данных об игре по апи. 
        /// Нужен только для тех данных, которых нет на сайте
        /// </summary>
        /// <param name="gameId"></param>
        /// <returns></returns>
        public async Task<apiSteamGameEntity> getGameDataById(int gameId)
        {
            apiSteamGameEntity game = new apiSteamGameEntity();

            // основная информация игры
            //string gameUrl = $"https://store.steampowered.com/api/appdetails?appids={gameId}";
            //string jsonString = await doRequestToApi(gameUrl);
            //JsonNode json = JsonNode.Parse(jsonString)[0];
            //JsonNode jsonData = json[1];

            // картинки
            string inputJsonGetItems = getInputJsonDefaultForGame(gameId);
            string GetItemstUrl = $"https://api.steampowered.com/IStoreBrowseService/GetItems/v1?input_json={inputJsonGetItems}";
            string jsonGetItemsString = await doRequestToApi(GetItemstUrl);
            JsonNode jsonGetItemsData = JsonNode.Parse(jsonGetItemsString)[0];
            JsonNode jsonGetItemsItems = jsonGetItemsData[0];
            JsonNode jsonGetItemsItemsData = jsonGetItemsItems[0];
            JsonNode jsonGetItemsAssets = jsonGetItemsItemsData["assets"];
            // вертикальный постер
            string gameHeightLogoRelativePath = jsonGetItemsAssets["library_capsule"]?.GetValue<string>() ?? "";
            string fullPath = gameImageUrl + gameId.ToString() + "/" + gameHeightLogoRelativePath;

            game.heightLogo = fullPath;

            return game;
        }
    }
}
