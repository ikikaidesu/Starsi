using steamParser.entities;
using steamParser.utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Windows.Markup;

namespace steamParser.apiService
{
    public class apiService
    {
        // Начало пути для получения ссылки на картинку
        private readonly string gameImageUrl = "https://shared.fastly.steamstatic.com/store_item_assets/steam/apps/";
        

        // Словарик для типов поддержки игроков
        // К сожалению стим напрямую не дает одновременно и название и что относится к этому
        // поэтому приходится получать только айди и по ним уже определяться
        // забавно кстати, что стим в целом нигде не дает названия, видимо это просто у них в бдшке данные
        private readonly Dictionary<int, string> playerModes = new Dictionary<int, string>()
                                                                    {
                                                                        { 1, "Мультиплеер" },
                                                                        { 2, "Одиночная игра" },
                                                                        { 9, "Кооператив" },
                                                                        { 20, "ММО" },
                                                                        { 24, "Общий экран / Разделённый экран" },
                                                                        { 27, "Кроссплатформенный мультиплеер" },
                                                                        { 36, "Сетевая игра PvP" },
                                                                        { 37, "Локальный PvP на одном экране" },
                                                                        { 38, "Сетевой кооператив" },
                                                                        { 39, "Локальный кооператив на одном экране" },
                                                                        { 47, "Локальный PvP по LAN" },
                                                                        { 48, "Локальный кооператив по LAN" },
                                                                        { 49, "PvP" }
                                                                    };

        // как и с типами поддержки игроков напрямую нормально получить данные об контроллерах нельзя.
        // поэтому из одной категории придется выискивать эти айди дабы понять поддерживается ли там вр
        private readonly Dictionary<int, string> vrCategories = new Dictionary<int, string>()
                                                                    {
                                                                        { 31, "Поддержка VR" },
                                                                        { 52, "Поддержка отслеживаемых контроллеров" },
                                                                        { 53, "VR поддерживается, но не обязателен" },
                                                                        { 54, "Для игры необходим VR" }
                                                                    };

        // поле для хранения апи ключа стима
        private string steamApiKey;
        // поле для хранения апи ключа стимгрида
        private string steamgridApiKey;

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
        /// Метод запроса у апи данных с заголовком(для апи стимгрид
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        private async Task<string> doRequestWithAuthorizationToApi(string url, string authoKey, string authoValue)
        {
            string data = "";

            await Task.Run(() =>
            {
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(authoKey, authoValue);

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

            //основная информация игры
            JsonNode jsonData = await getAppDetailJsonData(gameId);
            // получаем возрастное ограничение
            int ageLimit = int.Parse(jsonData["required_age"].ToString());
            game.ageLimit = ageLimit;
            // получаем dlc
            List<int> dlcIds = new List<int>();
            if ((JsonArray)jsonData["dlc"] != null)
            {
                // обходим длс
                foreach (var dlcIdObject in (JsonArray)jsonData["dlc"])
                {
                    // получаем айди
                    int dlcId = int.Parse(dlcIdObject.ToString());
                    // делаем запрос по длс дабы получить тип этого длс
                    JsonNode jsonDlcData = await getAppDetailJsonData(dlcId);
                    string dlcType = jsonDlcData["type"].GetValue<string>();
                    // если музыка - скипаем
                    if (dlcType != "music")
                    {
                        dlcIds.Add(dlcId);
                    }
                }
            }
            game.dlcs = dlcIds.ToArray();

            // картинки
            string inputJsonGetItems = getInputJsonDefaultForGame(gameId);
            string GetItemstUrl = $"https://api.steampowered.com/IStoreBrowseService/GetItems/v1?input_json={inputJsonGetItems}";
            string jsonGetItemsString = await doRequestToApi(GetItemstUrl);
            JsonNode jsonGetItemsData = JsonNode.Parse(jsonGetItemsString)[0];
            JsonNode jsonGetItemsItems = jsonGetItemsData[0];
            JsonNode jsonGetItemsItemsData = jsonGetItemsItems[0];
            // вертикальный постер
            game.heightLogo = getGameHeightPoster(jsonGetItemsItemsData, gameId);
            // типы поддержки игроков
            game.playerMode = getGamePlayerModes(jsonGetItemsItemsData);
            // контроллеры 
            game.controllers = new steamGameControllers()
            {
                gamepad = getGameIsGamepadEnabled(jsonGetItemsItemsData),
                vr = getGameIsVrEnabled(jsonGetItemsItemsData)

            };

            //ачивки
            steamApiKey = dataService.fileService.readAllFileText(dataService.steamApiKeyFilePath);
            game.achievements = await getGameAchievments(gameId);

            // логотип игры
            steamgridApiKey = dataService.fileService.readAllFileText(dataService.steamgridApiKeyFilePath);
            game.gameLogo = await getGameLogo(gameId);

            return game;
        }

        /// <summary>
        /// Метод получения данных по апи запросу получения основных данных игры
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        private async Task<JsonNode> getAppDetailJsonData(int id)
        {
            string gameUrl = $"https://store.steampowered.com/api/appdetails?appids={id}";
            string jsonString = await doRequestToApi(gameUrl);
            JsonNode json = JsonNode.Parse(jsonString)[0];
            JsonNode jsonData = json[1];

            return jsonData;
        }

        /// <summary>
        /// Метод получения вертикального постера из данных запроса.
        /// </summary>
        private string getGameHeightPoster(JsonNode jsonData, int gameId)
        {
            // получаем блок с картинками
            JsonNode jsonGetItemsAssets = jsonData["assets"];
            // берем оттуда относительный путь до вертикальной картинки
            string gameHeightLogoRelativePath = jsonGetItemsAssets["library_capsule"]?.GetValue<string>() ?? "";
            // собираем полный путь
            string fullPath = gameImageUrl + gameId.ToString() + "/" + gameHeightLogoRelativePath;

            return fullPath;
        }

        /// <summary>
        /// Метод получения типов поддержки игроков из данных запроса.
        /// </summary>
        private string[] getGamePlayerModes(JsonNode jsonData)
        {
            // получаем блок с категроиями
            JsonNode jsonGetItemsCategories = jsonData["categories"];
            // получаем айди типов поддержки игроков
            JsonArray jsonPlayerCategories = (JsonArray)jsonGetItemsCategories["supported_player_categoryids"];
            List<string> playerMode = new List<string>();

            // обходим список айди типов поддержки игроков
            foreach (var modeId in jsonPlayerCategories)
            {
                string mode = playerModes[int.Parse(modeId.ToString())];
                playerMode.Add(mode);

            }

            return playerMode.ToArray();
        }

        /// <summary>
        /// Метод получения возможности играть на геймпаде из данных запроса.
        /// </summary>
        private bool getGameIsGamepadEnabled(JsonNode jsonData)
        {
            // получаем блок с категроиями
            JsonNode jsonGetItemsCategories = jsonData["categories"];
            // получаем блок поддержки контролелров(если есть, то в целом играть на геймпаде можно)
            JsonArray jsoncontrollerCategories = (JsonArray)jsonGetItemsCategories["controller_categoryids"] ?? null;

            return jsoncontrollerCategories != null;
        }

        /// <summary>
        /// Метод получения возможности играть на вр из данных запроса.
        /// </summary>
        private bool getGameIsVrEnabled(JsonNode jsonData)
        {
            // получаем блок с категроиями
            JsonNode jsonGetItemsCategories = jsonData["categories"];
            // получаем блок поддержки контролелров(если есть, то в целом играть на геймпаде можно)
            JsonArray jsonVrCategories = (JsonArray)jsonGetItemsCategories["feature_categoryids"] ?? null;
            if (jsonVrCategories != null)
            {
                // обходим список категорий в поисках тех, что отвечают за вр
                foreach (var modeId in jsonVrCategories)
                {
                    int modeIdint = int.Parse(modeId.ToString());
                    if (vrCategories.ContainsKey(modeIdint))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Метод получения данных об ачивках. 
        /// </summary>
        private async Task<steamGameAchievementsEntity[]> getGameAchievments(int gameId)
        {
            List<steamGameAchievementsEntity> result = new List<steamGameAchievementsEntity>();

            // создаем запрос
            string GetItemstUrl = $"https://api.steampowered.com/ISteamUserStats/GetSchemaForGame/v2/?appid={gameId}&key={steamApiKey}&l=ru";
            // доходим до статов
            string jsonGetItemsString = await doRequestToApi(GetItemstUrl);
            JsonNode jsonGetItemsData = JsonNode.Parse(jsonGetItemsString)[0];
            JsonNode jsonGameStats = jsonGetItemsData["availableGameStats"];
            // получаем массив объектов-ачивок
            JsonArray jsonGameAchievements = (JsonArray)jsonGameStats["achievements"] ?? null;
            if (jsonGameAchievements != null)
            {
                // обходим
                foreach (var achievmentObject in jsonGameAchievements)
                {
                    // заполняем данные
                    steamGameAchievementsEntity achievement = new steamGameAchievementsEntity()
                    {
                        urlImage = achievmentObject["icon"].GetValue<string>() ?? "",
                        name = achievmentObject["displayName"].GetValue<string>() ?? "",
                        // не у каждой есть описание
                        description = achievmentObject["description"] != null ? achievmentObject["description"].GetValue<string>() ?? "" : "" 
                    };
                    result.Add(achievement);
                }
            }

            return result.ToArray();
        }

        /// <summary>
        /// Метод получения логотипа игры. Метод основан на получении логотипа из апи steamGrid
        /// </summary>
        private async Task<string> getGameLogo(int gameId)
        {
            string result = "";

            string GetItemstUrl = $"https://www.steamgriddb.com/api/v2/logos/steam/{gameId}";
            // отправляем запрос с авторизацией
            string jsonGetItemsString = await doRequestWithAuthorizationToApi(GetItemstUrl, "Bearer", steamgridApiKey);
            JsonNode jsonGetItemsData = JsonNode.Parse(jsonGetItemsString);
            // получаем массив с логотипами
            JsonArray jsonLogos = (JsonArray)jsonGetItemsData["data"];
            // преимущественно хочется получить большой постер именно из-за того,
            // что как по мне их лучше делают и красивее
            JsonObject jsonLogo = (JsonObject)jsonLogos[1];
            // но если его нет, то берем хоть какое-то(в нашем случае это официальное прост лого)
            if (jsonLogo == null && jsonLogos.Count > 0)
            {
                jsonLogo = (JsonObject)jsonLogos.First();
            }
            string LogoUrl = jsonLogo["url"].GetValue<string>() ?? "";
            result = LogoUrl;


            return result;
        }

        private async Task<int> getGameAgeLimit(int gameId)
        {
            int result = 0;




            return result;
        }
    }
}
