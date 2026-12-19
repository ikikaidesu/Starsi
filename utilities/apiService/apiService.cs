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
using System.Windows;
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
        // задержка после запроса апи дабы не наседать на нее сильно
        private readonly int requestDelayMs = 750;

        /// <summary>
        /// Метод запроса у апи данных
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        public async Task<string> doRequestToApi(string url)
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

            await Task.Delay(requestDelayMs);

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

            await Task.Delay(requestDelayMs);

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

            try
            {
                //основная информация игры
                JsonNode jsonData = await getAppDetailJsonData(gameId);
                // получаем возрастное ограничение
                game.ageLimit = await getGameAgeLimit(jsonData);
                // получаем dlc
                game.dlcs = await getGameDlcs(jsonData);

                // картинки
                JsonNode jsonGetItemsItemsData = await getGameBrowseData(gameId);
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
            }
            catch (Exception ex)
            {
                string errorText = "Не удалось получить все данные игры из апи";
                onExceptionCatched(errorText, ex);
            }

            return game;
        }

        /// <summary>
        /// Метод получения данных по апи запросу получения основных данных игры
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        private async Task<JsonNode> getAppDetailJsonData(int id)
        {
            JsonNode result = null;

            try
            {
                string gameUrl = $"https://store.steampowered.com/api/appdetails?appids={id}";
                string jsonString = await doRequestToApi(gameUrl);
                if (string.IsNullOrEmpty(jsonString) == false)
                {
                    JsonNode json = JsonNode.Parse(jsonString)[$"{id.ToString()}"];
                    result = json["data"];
                }
            }
            catch (Exception ex)
            {
                string errorText = "Не удалось получить основные данные игры из апи";
                onExceptionCatched(errorText, ex);
            }

            return result;
        }

        /// <summary>
        /// Метод получения возрастного ограничения из json данных
        /// </summary>
        /// <param name="jsonData"></param>
        /// <returns></returns>
        private async Task<int> getGameAgeLimit(JsonNode jsonData)
        {
            int result = 0;

            try
            {
                result = int.Parse(jsonData["required_age"].ToString());
            }
            catch (Exception ex)
            {
                string errorText = "Не удалось получить возрастное ограничение игры из апи";
                onExceptionCatched(errorText, ex);
            }

            return result;
        }

        /// <summary>
        /// Метод получения длс из json данных
        /// </summary>
        /// <param name="jsonData"></param>
        /// <returns></returns>
        private async Task<int[]> getGameDlcs(JsonNode jsonData)
        {
            List<int> dlcIds = new List<int>();

            try
            {
                if ((JsonArray)jsonData["dlc"] != null)
                {
                    // обходим длс
                    foreach (var dlcIdObject in (JsonArray)jsonData["dlc"])
                    {
                        // получаем айди
                        int dlcId = int.Parse(dlcIdObject.ToString());
                        // делаем запрос по длс дабы получить тип этого длс
                        JsonNode jsonDlcData = await getAppDetailJsonData(dlcId);
                        if (jsonDlcData != null)
                        {
                            string dlcType = jsonDlcData["type"].GetValue<string>();
                            // если музыка - скипаем
                            if (dlcType != "music")
                            {
                                dlcIds.Add(dlcId);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string errorText = "Не удалось получить все длс игры из апи";
                onExceptionCatched(errorText, ex);
            }

            return dlcIds.ToArray();
        }

        /// <summary>
        /// Метод получения доп. данных игрока
        /// </summary>
        /// <param name="gameId"></param>
        /// <returns></returns>
        private async Task<JsonNode> getGameBrowseData(int gameId)
        {
            JsonNode result = null;

            try
            {
                // получаем стандартные json данные где меняем только айди игры
                string inputJsonGetItems = getInputJsonDefaultForGame(gameId);
                // создаем ссылку
                string GetItemstUrl = $"https://api.steampowered.com/IStoreBrowseService/GetItems/v1?input_json={inputJsonGetItems}";
                // получаем данные json в виде строки
                string jsonGetItemsString = await doRequestToApi(GetItemstUrl);
                // преобразуем в json
                JsonNode jsonGetItemsData = JsonNode.Parse(jsonGetItemsString)[0];
                JsonNode jsonGetItemsItems = jsonGetItemsData[0];
                return jsonGetItemsItems[0];
            }
            catch (Exception ex)
            {
                string errorText = "Не удалось получить доп. данные игры из апи";
                onExceptionCatched(errorText, ex);
            }

            return result;
        }

        /// <summary>
        /// Метод получения вертикального постера из данных запроса.
        /// </summary>
        private string getGameHeightPoster(JsonNode jsonData, int gameId)
        {
            string result = "";
            try
            {
                // получаем блок с картинками
                // к сожалению переодинечески стим не отправляет данные  так что проверяем на нуль :)
                JsonNode jsonGetItemsAssets = jsonData["assets"];
                if (jsonGetItemsAssets == null) return result;

                // берем оттуда относительный путь до вертикальной картинки
                string gameHeightLogoRelativePath = jsonGetItemsAssets["library_capsule"]?.GetValue<string>() ?? "";
                // собираем полный путь
                result = gameImageUrl + gameId.ToString() + "/" + gameHeightLogoRelativePath;
            }
            catch (Exception ex)
            {
                string errorText = "Не удалось получить вертикальный постер игры из апи";
                onExceptionCatched(errorText, ex);
            }

            return result;
        }

        /// <summary>
        /// Метод получения типов поддержки игроков из данных запроса.
        /// </summary>
        private string[] getGamePlayerModes(JsonNode jsonData)
        {
            string[] result = new string[] { };

            try
            {
                // получаем блок с категроиями
                // к сожалению переодинечески стим не отправляет данные  так что проверяем на нуль :)
                JsonNode jsonGetItemsCategories = jsonData["categories"];
                if (jsonGetItemsCategories == null) return result;
                // получаем айди типов поддержки игроков
                JsonArray jsonPlayerCategories = (JsonArray)jsonGetItemsCategories["supported_player_categoryids"];
                if (jsonPlayerCategories == null || jsonPlayerCategories.Count == 0) return result;

                List<string> playerMode = new List<string>();

                // обходим список айди типов поддержки игроков
                foreach (var modeId in jsonPlayerCategories)
                {
                    string mode = playerModes[int.Parse(modeId.ToString())];
                    playerMode.Add(mode);

                }

                result = playerMode.ToArray();
            }
            catch (Exception ex)
            {
                string errorText = "Не удалось получить типы поддержки игроков игры из апи";
                onExceptionCatched(errorText, ex);
            }

            return result;
        }

        /// <summary>
        /// Метод получения возможности играть на геймпаде из данных запроса.
        /// </summary>
        private bool getGameIsGamepadEnabled(JsonNode jsonData)
        {
            bool result = false;

            try
            {
                // получаем блок с категроиями
                // к сожалению переодинечески стим не отправляет данные  так что проверяем на нуль :)
                JsonNode jsonGetItemsCategories = jsonData["categories"];
                if (jsonGetItemsCategories == null) return result;

                // получаем блок поддержки контролелров(если есть, то в целом играть на геймпаде можно)
                JsonArray jsoncontrollerCategories = (JsonArray)jsonGetItemsCategories["controller_categoryids"] ?? null;
                result = jsoncontrollerCategories != null;
            }
            catch (Exception ex)
            {
                string errorText = "Не удалось получить поддержку геймпада игры из апи";
                onExceptionCatched(errorText, ex);
            }

            return result;
        }

        /// <summary>
        /// Метод получения возможности играть на вр из данных запроса.
        /// </summary>
        private bool getGameIsVrEnabled(JsonNode jsonData)
        {
            bool result = false;

            try
            {
                // получаем блок с категроиями
                // к сожалению переодинечески стим не отправляет данные  так что проверяем на нуль :)
                JsonNode jsonGetItemsCategories = jsonData["categories"];
                if (jsonGetItemsCategories == null) return result;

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
                            result = true;
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string errorText = "Не удалось получить поддержку вр игры из апи";
                onExceptionCatched(errorText, ex);
            }

            return result;
        }

        /// <summary>
        /// Метод получения данных об ачивках. 
        /// </summary>
        private async Task<steamGameAchievementsEntity[]> getGameAchievments(int gameId)
        {
            List<steamGameAchievementsEntity> result = new List<steamGameAchievementsEntity>();

            try
            {
                // создаем запрос
                string GetItemstUrl = $"https://api.steampowered.com/ISteamUserStats/GetSchemaForGame/v2/?appid={gameId}&key={steamApiKey}&l=ru";
                // доходим до статов
                string jsonGetItemsString = await doRequestToApi(GetItemstUrl);
                JsonNode jsonGetItemsData = JsonNode.Parse(jsonGetItemsString)[0];
                JsonNode jsonGameStats = jsonGetItemsData["availableGameStats"];
                // игра может быть без достижений
                if (jsonGameStats == null) return result.ToArray();

                // получаем массив объектов-ачивок
                JsonArray jsonGameAchievements = (JsonArray)jsonGameStats["achievements"] ?? null;
                if (jsonGameAchievements == null) return result.ToArray();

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
            catch (Exception ex)
            {
                string errorText = "Не удалось получить все ачивки игры из апи";
                onExceptionCatched(errorText, ex);
            }

            return result.ToArray();
        }

        /// <summary>
        /// Метод получения логотипа игры. Метод основан на получении логотипа из апи steamGrid
        /// </summary>
        private async Task<string> getGameLogo(int gameId)
        {
            string result = "";

            try
            {
                string GetItemstUrl = $"https://www.steamgriddb.com/api/v2/logos/steam/{gameId}";
                // отправляем запрос с авторизацией
                string jsonGetItemsString = await doRequestWithAuthorizationToApi(GetItemstUrl, "Bearer", steamgridApiKey);
                // к сожалению не все лого там есть...
                if (jsonGetItemsString.Length == 0) return result;

                JsonNode jsonGetItemsData = JsonNode.Parse(jsonGetItemsString);
                // получаем массив с логотипами
                JsonArray jsonLogos = (JsonArray)jsonGetItemsData["data"];

                if (jsonLogos.Count == 0) return result;

                JsonObject jsonLogo;
                // проверяем размер данных ведь нам нужен второй по счету постер
                if (jsonLogos.Count < 2)
                {
                    jsonLogo = (JsonObject)jsonLogos.First();
                }
                else
                {
                    // преимущественно хочется получить большой постер именно из-за того,
                    // что как по мне их лучше делают и красивее
                    jsonLogo = (JsonObject)jsonLogos[1];
                }
                // но если его нет, то берем хоть какое-то(в нашем случае это официальное прост лого)
                string LogoUrl = jsonLogo["url"].GetValue<string>() ?? "";
                result = LogoUrl;
            }
            catch (Exception ex)
            {
                string errorText = "Не удалось получить логотип игры из апи";
                onExceptionCatched(errorText, ex);
            }


            return result;
        }

        private void onExceptionCatched(string methodExText, Exception e)
        {
            MessageBox.Show(methodExText + "\n" + e);
        }
    }
}
