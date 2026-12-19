using Acornima;
using AngleSharp;
using AngleSharp.Dom;
using AngleSharp.Io;
using AngleSharp.Io.Cookie;
using steamParser.entities;
using steamParser.utilities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Runtime.Remoting.Contexts;
using System.Security.Policy;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Markup;


namespace steamParser.parseService
{
    public class steamParseService : IParseService<SteamGameEntity>
    {
        // ссылка на список игр
        // именно такая ссылка с параметром, потому что без по умолчанию стоит фильтр на англ язык,
        // а убрав его получается вот такая ссылочка
        private readonly string steamSearchUrl = "https://store.steampowered.com/search?hwtype=0&ndl=1";

        // токен чтобы отменять парсинг
        private CancellationTokenSource _parseTokenSource;
        private int timeBetweenParseGamesMs = 1500;
        private HashSet<int> parsedGameIds;
        private apiService.apiService apiService;
        
        // список игр которые мы не будем парсить, к таким относятся:
        // steam frame, steam controller, steam deck, steam machine и в общем все, где страница не дефолтная
        private readonly HashSet<int> blacklistGames = new HashSet<int> { 4165890 , 4165910 , 1675200 , 4165870 };

        public steamParseService()
        {
            initializeData();
        }

        private void initializeData()
        {
            getParsedGamesDb();

            apiService = new apiService.apiService();
        }

        private void getParsedGamesDb()
        {
            parsedGameIds = new HashSet<int>();
            parsedGameIds.Clear();
            foreach (var idFromDb in dataService.dbService.getDataTableGame())
            {
                parsedGameIds.Add(idFromDb);
            }
        }

        public async Task parse(ObservableCollection<SteamGameEntity> result)
        {
            parse(result, false);
        }

        /// <summary>
        /// Метод парсинга обходящий страницы поиска стим с играми.
        /// </summary>
        public async Task parse(ObservableCollection<SteamGameEntity> result, bool skipParsedGames)
        {
            // стартовое значение с которого мы начнем поиск игр
            int start = 0;
            // фиксированный шаг с которым мы будем обходить игры
            int step = 50;
            // фиксированное кол-во игр которое будет появляться
            // на странице результатов которую мы будем просить через апи
            int count = step;

            // получаем актуальные данные из бд
            getParsedGamesDb();

            // токен для отмены парсинга
            _parseTokenSource = new CancellationTokenSource();
            var token = _parseTokenSource.Token;
            try
            {
                // для игр с пеги(16-18+) стим просит подтверждение возраста, так что мы заранее его указываем через куки
                var cookieProvider = new AdvancedCookieProvider(new MemoryFileHandler());
                cookieProvider.AddCookie(WebCookie.FromString("birthtime=946684800; Domain=store.steampowered.com; Path=/"));
                cookieProvider.AddCookie(WebCookie.FromString("lastagecheckage=1-January-2000; Domain=store.steampowered.com; Path=/"));
                // создаем конфиг для нашей библиотеки парсинга
                var config = Configuration.Default.WithDefaultLoader(new LoaderOptions { IsResourceLoadingEnabled = true }).WithCookies(cookieProvider);

                // создаем контекст для библиотеки парсинга
                using (var context = BrowsingContext.New(config))
                {
                    // запускаем наш цикл бесконечности
                    while (true)
                    {
                        // проверяем отменился ли токен
                        token.ThrowIfCancellationRequested();

                        // создаем стим-апи ссылку для получения игр которые мы будем парсить
                        string searchUrl = $"https://store.steampowered.com/search/results/?query=&start={start}&count={count}&infinite=1&hwtype=0&ndl=1";
                        // получаем ответ в виде json файла где html страница с игрульками нашими
                        string responseStr = await apiService.doRequestToApi(searchUrl);
                        // проверяем не пуста ли она
                        if (string.IsNullOrEmpty(responseStr)) break;

                        // получаем нашу страницу html
                        string html = "";
                        using (JsonDocument jsonData = JsonDocument.Parse(responseStr))
                        {
                            html = jsonData.RootElement.GetProperty("results_html").GetString();
                        }

                        // проверяем не пуста ли она
                        if (string.IsNullOrEmpty(html)) break; 

                        // а далее передаем эту страницу методу который перебирая его
                        // получает ссылки на игры и получает с них данные
                        await getParseData(context, result, skipParsedGames, html);

                        // увеличиваем наш индекс игр дабы получить следующие 50
                        start += step;
                    }
                }
            }
            // отменяем парсинг
            catch (OperationCanceledException)
            {

            }
            // если ошибка какая-то
            catch (Exception ex)
            {
                string errorText = "Не удалось спарсить страницу для парсинга иг";
                onExceptionCatched(errorText, ex);
                return;
            }
        }

        private async Task getParseData(IBrowsingContext context, ObservableCollection<SteamGameEntity> result, bool skipParsedGames, string htmlString) 
        {
            var token = _parseTokenSource.Token;

            try
            {
                // получаем наш html-огрызок страницы результатов состоящий только из игр
                using (var searchPage = await context.OpenAsync(ch => ch.Content(htmlString)))
                {
                    // залезаем в тело
                    var searchResultsBlock = searchPage.Children[0];
                    // а оттуда в контейнер где хранятся игры
                    var containerGameList = searchResultsBlock.Children[1];

                    // найдя контейнер где находится список игр в виде элементов обходим его
                    // в этом контейнере все игры идут элементами </a> c ссылкой на себя
                    foreach (var gameElement in containerGameList.Children)
                    {
                        // проверяем отменился ли токен
                        token.ThrowIfCancellationRequested();

                        // получаем эту ссылку
                        string gameUrl = gameElement.GetAttribute("href");

                        // делаем проверку нужно ли эту игру пропускать?
                        int gameId = await getGameId(gameUrl);
                        // проверяем находится ли игра в черном списке
                        if (blacklistGames.Contains(gameId))
                        {
                            continue;
                        }

                        // если эта игра уже была спаршена, то возвращаем null
                        // потому что в цикле обхода игр мы проверяем если не null, то добавляем
                        if (skipParsedGames == true)
                        {
                            if (parsedGameIds.Contains(gameId))
                            {
                                continue;
                            }
                        }

                        // передаем ссылку в метод получения данных об игре и получаем результат
                        SteamGameEntity game = (SteamGameEntity)await getGameData(context, gameUrl, skipParsedGames);

                        // проверяем не нужно ли скипать и если нужно,
                        // то проверяем пришла ли нам игра или ничего
                        if (game != null)
                        {
                            // добавляем наш результат в список
                            result.Add(game);

                            // обновляем бд и добавляем в список спаршенных
                            if (parsedGameIds.Contains(game.id) == false)
                            {
                                dataService.dbService.addGame(game.id);
                                parsedGameIds.Add(game.id);
                            }    
                        }

                        // создаем небольшую искусственную задержку
                        // дабы стим не посчитал нас слишком наглыми и не заблокировал нас
                        await Task.Delay(timeBetweenParseGamesMs);
                    }
                }
            }
            // отменяем парсинг
            catch (OperationCanceledException)
            {

            }
            // если ошибка какая-то
            catch (Exception ex)
            {
                string errorText = "Не удалось спарсить данные игр на странице результатов";
                onExceptionCatched(errorText, ex);
                return;
            }
        }

        private void releaseParseToken()
        {
            _parseTokenSource?.Cancel();
            _parseTokenSource?.Dispose();
        }

        public void stopGetParseData()
        {
            releaseParseToken();
        }

        /// <summary>
        /// Метод парсинга данных об игре
        /// </summary>
        /// <param name="context"></param>
        /// <param name="gameUrl">Ссылка на игру</param>
        /// <returns>Сущность игры с данными</returns>
        private async Task<IParseEntity> getGameData(IBrowsingContext context, string gameUrl, bool skipParsedGames)
        {
            // создаем возвращаемую сущность которую будем заполнять
            SteamGameEntity game = new SteamGameEntity();
            try
            {
                // открываем нашу страницу
                using (var gamePage = await context.OpenAsync(gameUrl))
                {
                    game.steamUrl = gameUrl;
                    game.id = await getGameId(gameUrl);

                    game.type = await getGameType(gamePage);
                    // если это не игра или длс - скипаем
                    if (game.type == enumSteamType.other || game.type == enumSteamType.program) return null;


                    game.name = await getGameName(gamePage);
                    game.description = await getGameDescription(gamePage);
                    game.releaseDate = await getGameReleaseDate(gamePage);
                    game.developers = await getGameDevelopers(gamePage);
                    game.publishers = await getGamePublishers(gamePage);
                    game.icon = await getGameIcon(gamePage);
                    game.widthLogo = await getGameWidthLogo(gamePage);
                    game.tags = await getGamesTags(gamePage);

                    // на странице игры есть блок где выводятся картинки и там в div в запросе большой json-файл
                    // который хранит в себе всю медиа, что там выводится, поэтому мы просто один раз ее получаем
                    // и по чуть-чуть ковыряем доставая постепенно что нам нужно
                    JsonNode mediaJson = await getGameMedia(gamePage);
                    game.trailer = await getGameTrailer(mediaJson);
                    game.videos = await getGameVideos(mediaJson);
                    game.images = await getGameImages(mediaJson);

                    game.genres = await getGameGenres(gamePage);
                    game.languages = await getGameLanguages(gamePage);
                    game.minRequirements = await getGameMinRequirements(gamePage);
                    game.recRequirements = await getGameRecRequirements(gamePage);
                    game.awards = await getGamesAwards(gamePage);
                    game.OS = await getGameOs(gamePage);
                    game.similarGames = await getGameSimilarGames(gamePage);

                    // к сожалению на сайте есть не вся нужная информация,
                    // так что для некоторой нам придется прибегнуть к апи стима
                    apiSteamGameEntity apiGameData = await apiService.getGameDataById(game.id);
                    game.heightLogo = apiGameData.heightLogo;
                    game.logo = apiGameData.gameLogo;
                    game.playerMode = apiGameData.playerMode;
                    game.controllers = apiGameData.controllers;
                    game.achievements = apiGameData.achievements;
                    game.ageLimit = apiGameData.ageLimit;
                    game.dlcs = apiGameData.dlcs;
                }
            }
            catch (Exception ex)
            {
                string errorText = "Не удалось спарсить игру";
                onExceptionCatched(errorText, ex);
            }

            return game;
        }

        /// <summary>
        /// Метод получения айди игры по ссылке. Айди берется из самой ссылки.
        /// </summary>
        /// <param name="gameUrl">ссылка на игру</param>
        /// <returns>айди игры</returns>
        private async Task<int> getGameId(string gameUrl)
        {
            // так как айди на странице нигде не выводится, то мы будем брать его из ссылки
            int result = -1;

            try
            {
                // отсекаем всю левую часть от айди из ссылки(убираем из строки "https://store.steampowered.com/app/")
                string textSkipLeftPart = String.Concat(gameUrl.Skip(35).ToArray());
                // получаем айди первого вхождения / дабы понять размер айди игры
                // ведь раз у нас айди сначала идет, то закрывающий его / будет
                // указывать на длину айди своей позицией
                int textIdGameEnds = textSkipLeftPart.IndexOf('/');
                // благодаря индексу берем из текста только айдишник
                string textSkipRightPart = String.Concat(textSkipLeftPart.Take(textIdGameEnds).ToArray());

                result = int.Parse(textSkipRightPart);
            }
            catch (Exception ex)
            {
                string errorText = "Не удалось получить айди игры";
                onExceptionCatched(errorText, ex);
            }

            return result;
        }

        /// <summary>
        /// Метод получения типа программы. 
        /// Метод основывается на надписи в навигационном меню над названием программы на странице программы
        /// </summary>
        /// <param name="gamePage"></param>
        /// <returns></returns>
        private async Task<enumSteamType> getGameType(IDocument gamePage)
        {
            enumSteamType result = enumSteamType.game;

            try
            {
                // получаем этот самый элемент
                var upNav = gamePage.GetElementsByClassName("page_title_area game_title_area page_content")[0];
                // находим блок где текст
                var upNavBlock = upNav.Children[0];
                // получаем текст из блока
                var upNavBlockText = upNavBlock.Children[0].TextContent.Trim();

                // сверяем его
                // если в тексте есть что-то связанное с All Software, то программа
                if (upNavBlockText.Contains("All Software"))
                {
                    result = enumSteamType.program;
                }
                // иначе игра или длс
                else if (upNavBlockText.Contains("All Games"))
                {
                    // длс или нет определяем по блоку который появляется только у длс
                    // блок в котором написано, что это доп. контент к основной игре, а не полноценная игра
                    var dlcBlock = gamePage.GetElementsByClassName("game_area_bubble game_area_dlc_bubble");

                    if (dlcBlock.Length == 0)
                    {
                        result = enumSteamType.game;
                    }
                    else
                    {
                        result = enumSteamType.dlc;
                    }
                }
                else
                {
                    result = enumSteamType.other;
                }
            }
            catch (Exception ex)
            {
                string errorText = "Не удалось получить тип игры";
                onExceptionCatched(errorText, ex);
            }

            return result;
        }

        /// <summary>
        /// Метод получения названия игры. Название берется над карточкой игры
        /// </summary>
        /// <param name="gamePage">Страница игры</param>
        /// <returns>Название игры</returns>
        private async Task<string> getGameName(IDocument gamePage)
        {
            string result = "";

            try
            {
                // открывая на странице игры f12 находим класс "apphub_AppName"
                var headerContentAppName = gamePage.GetElementsByClassName("apphub_AppName")[0];
                // где внутри этого же элемента в качестве текста и написано название
                result = headerContentAppName.TextContent;
            }
            catch (Exception ex)
            {
                string errorText = "Не удалось получить название игры";
                onExceptionCatched(errorText, ex);
            }

            return result;
        }

        /// <summary>
        /// Метод получения описания игры. Описание берется с карточки игры в правой части
        /// </summary>
        /// <param name="gamePage">Страница игры</param>
        /// <returns>описание</returns>
        private async Task<string> getGameDescription(IDocument gamePage)
        {
            string result = "";

            try
            {
                // находим и получаем правый блок информации в карточке игры который содержит описание
                var headerContent = gamePage.GetElementsByClassName("game_header_ctn")[0];
                // тут обращаемся к блоку который содержит описание
                var descContent = headerContent.Children[1];
                // описание находится в самом элементе в качестве текста
                result = descContent.TextContent.Trim();
            }
            catch (Exception ex)
            {
                string errorText = "Не удалось получить описание игры";
                onExceptionCatched(errorText, ex);
            }

            return result;
        }

        /// <summary>
        /// Метод получения даты релиза игры. Дата релиза берется с карточки игры в правой части
        /// </summary>
        /// <param name="gamePage"></param>
        /// <returns></returns>
        private async Task<DateTime> getGameReleaseDate(IDocument gamePage)
        {
            DateTime date = DateTime.MinValue;

            try
            {
                // находим правый блок под описанием
                var GameCardRightBlock = gamePage.GetElementsByClassName("glance_ctn_responsive_left")[0];
                // лезем до даты
                var dateRow = GameCardRightBlock.Children[1];
                var dateElement = dateRow.Children[1];
                // получаем дату
                string dateString = dateElement.TextContent.Replace(",", "");
                // форматируем в нужный нам формат
                date = DateTime.ParseExact(dateString, "d MMM yyyy", CultureInfo.InvariantCulture);
            }
            catch (Exception ex)
            {
                string errorText = "Не удалось получить дату релиза игры";
                onExceptionCatched(errorText, ex);
            }

            return date;
        }

        /// <summary>
        /// Метод получения всех разрабов игры. Разработчики берутся с карточки игры в правой части
        /// </summary>
        /// <param name="gamePage">Страница игры</param>
        /// <returns>Список разработчиков</returns>
        private async Task<string[]> getGameDevelopers(IDocument gamePage)
        {
            List<string> developers = new List<string>();

            try
            {
                // находим и получаем правый блок информации в карточке игры который содержит разработчиков
                var GameCardRightBlock = gamePage.GetElementsByClassName("glance_ctn_responsive_left")[0];
                // проверяем есть ли там блок с издателями
                List<IElement> devRows = new List<IElement>();
                foreach (var element in GameCardRightBlock.Children)
                {
                    if (element.ClassName == "dev_row")
                    {
                        devRows.Add(element);
                    }
                }
                // обычно разработчиков пишут всегда в отличие от издателей, так что проверяем есть ли там хоть что-то
                if (devRows.Count > 0)
                {
                    return developers.ToArray();
                }
                // получаем строку издателей
                var devRow = devRows.First();
                // берем оттуда список элементов где указаны разработчики
                var devList = devRow.Children[1];

                // обходим его
                foreach (var devElement in devList.Children)
                {
                    // название разработчиков указано прямо в элементе
                    string devName = devElement.TextContent;
                    developers.Add(devName);
                }
            }
            catch (Exception ex)
            {
                string errorText = "Не удалось получить разрабов игры";
                onExceptionCatched(errorText, ex);
            }

            return developers.ToArray();
        }

        /// <summary>
        /// Метод получения всех издателей игры. Издатели берутся с карточки игры в правой части
        /// </summary>
        /// <param name="gamePage">Страница игры</param>
        /// <returns>Список издателей</returns>
        private async Task<string[]> getGamePublishers(IDocument gamePage)
        {
            List<string> publishers = new List<string>();

            try
            {
                // находим и получаем правый блок информации в карточке игры который содержит издателей
                var GameCardRightBlock = gamePage.GetElementsByClassName("glance_ctn_responsive_left")[0];
                // проверяем есть ли там блок с издателями
                List<IElement> devRows = new List<IElement>();
                foreach (var element in GameCardRightBlock.Children)
                {
                    if (element.ClassName == "dev_row")
                    {
                        devRows.Add(element);
                    }
                }
                // если меньше двух - блока с издателями точно нет
                if (devRows.Count < 2)
                {
                    return publishers.ToArray();
                }
                // получаем строку издателей
                var pubRow = devRows.Last();
                // берем оттуда список элементов где указаны издатели
                var pubList = pubRow.Children[1];

                // обходим его
                foreach (var pubElement in pubList.Children)
                {
                    // название издателей указано прямо в элементе
                    string pubName = pubElement.TextContent;
                    publishers.Add(pubName);
                }
            }
            catch (Exception ex)
            {
                string errorText = "Не удалось получить издателей игры";
                onExceptionCatched(errorText, ex);
            }

            return publishers.ToArray();
        }

        /// <summary>
        /// Метод получения иконки игры. Иконка берется над карточкой игры слева от названия
        /// </summary>
        /// <param name="gamePage"></param>
        /// <returns></returns>
        private async Task<string> getGameIcon(IDocument gamePage)
        {
            string result = "";

            try
            {
                // находим иконку около названия и находим ее класс
                var headerContentAppIcon = gamePage.GetElementsByClassName("apphub_AppIcon")[0];
                // получаем элемент изображение
                var iconElement = headerContentAppIcon.Children[0];
                // вытаскиваем из его параметров данные из источника(тоесть забираем ссылку которая указана в картинке)
                result = iconElement.GetAttribute("src");
            }
            catch (Exception ex)
            {
                string errorText = "Не удалось получить иконку игры";
                onExceptionCatched(errorText, ex);
            }

            return result;
        }

        /// <summary>
        /// Метод получения горизонтального постера игры. Постер берется с карточки игры в правой части
        /// </summary>
        /// <param name="gamePage"></param>
        /// <returns></returns>
        private async Task<string> getGameWidthLogo(IDocument gamePage)
        {
            string result = "";

            try
            {
                // находим и получаем правый блок информации в карточке игры который содержит горизонтальное лого
                var headerContent = gamePage.GetElementsByClassName("game_header_ctn")[0];
                // тут обращаемся к блоку который содержит картинку
                var imgContent = headerContent.Children[0];
                // получаем из блока именно элемент картинки
                var imgElement = imgContent.Children[0];
                // вытаскиваем из его параметров данные из источника(тоесть забираем ссылку которая указана в картинке)
                result = imgElement.GetAttribute("src");
            }
            catch (Exception ex)
            {
                string errorText = "Не удалось получить горизонтальное лого игры";
                onExceptionCatched(errorText, ex);
            }

            return result;
        }

        /// <summary>
        /// Метод получения медиа-контента игры в формате json. 
        /// Реализовано получение медиа-контента именно так, потому что он весь хранится в атрибуте у дива в формате json-файла
        /// Поэтому мы берем его 1 раз и просто разбираем по кусочкам доставая нужное.
        /// </summary>
        private async Task<JsonNode> getGameMedia(IDocument gamePage)
        {
            // находим блок где в атрибуте 'data-props' передается json-файл с всем медиа который там выводится
            var mediaContent = gamePage.GetElementsByClassName("gamehighlight_desktopcarousel")[0];
            // получаем этот json-файл в виде строки
            string mediaContentJsonStringData = mediaContent.GetAttribute("data-props");
            // преобразуем в json
            JsonNode mediaContentJsonData = JsonNode.Parse(mediaContentJsonStringData);

            return mediaContentJsonData;
        }

        /// <summary>
        /// Метод получения трейлера из медиа-контента.
        /// Трейлер ставится самым первым, поэтому мы просто обращаемся к блоку с трейлерами и берем оттуда первый.
        /// </summary>
        private async Task<string> getGameTrailer(JsonNode jsonData)
        {
            string result = "";

            try
            {
                // получаем блок trailers где объекты с трейлерами
                JsonArray JsonDataTrailers = (JsonArray)jsonData["trailers"] ?? null;
                if (JsonDataTrailers == null || JsonDataTrailers.Count == 0) return result;

                // получаем первый трейлер
                JsonNode JsonTrailer = JsonDataTrailers[0] ?? null;
                if (JsonTrailer == null) return result;

                // получаем ссылку
                string trailerUrl = JsonTrailer["hlsManifest"].GetValue<string>() ?? "";
                result = trailerUrl;
            }
            catch (Exception ex)
            {
                string errorText = "Не удалось получить трейлер игры";
                onExceptionCatched(errorText, ex);
            }

            return result;
        }

        /// <summary>
        /// Метод получения всех видео из медиа-контента.
        /// Получаем массив по ключу trailers как с трейлером и обходим уже все объекты.
        /// </summary>
        private async Task<string[]> getGameVideos(JsonNode jsonData)
        {
            List<string> result = new List<string>();

            try
            {
                // получаем блок trailers где объекты с трейлерами
                JsonArray JsonDataTrailers = (JsonArray)jsonData["trailers"];
                if (JsonDataTrailers == null || JsonDataTrailers.Count == 0) return result.ToArray();

                // обходим массив объектов-трейлеров
                foreach (JsonObject trailer in JsonDataTrailers)
                {
                    // получаем ссылку
                    string trailerUrl = trailer["hlsManifest"].GetValue<string>() ?? "";
                    result.Add(trailerUrl);
                }
            }
            catch (Exception ex)
            {
                string errorText = "Не удалось получить все видео игры";
                onExceptionCatched(errorText, ex);
            }

            return result.ToArray();
        }

        /// <summary>
        /// Метод получения всех картинок из медиа-контента.
        /// Получаем массив по ключу screenshots и как с трейлерами обходим получая по ключу ссылку на картинку.
        /// </summary>
        /// <param name="jsonData"></param>
        /// <returns></returns>
        private async Task<string[]> getGameImages(JsonNode jsonData)
        {
            List<string> result = new List<string>();

            try
            {
                // получаем блок screenshots где объекты с картинками
                JsonArray JsonDataImages = (JsonArray)jsonData["screenshots"];
                if (JsonDataImages == null || JsonDataImages.Count == 0) return result.ToArray();

                // обходим массив объектов-картинок
                foreach (JsonObject trailer in JsonDataImages)
                {
                    // получаем ссылку
                    string imageUrl = trailer["full"].GetValue<string>() ?? "";
                    result.Add(imageUrl);
                }
            }
            catch (Exception ex)
            {
                string errorText = "Не удалось получить все изображения игры";
                onExceptionCatched(errorText, ex);
            }

            return result.ToArray();
        }

        /// <summary>
        /// Метод получения тегов игры.
        /// Теги берутся с карточки игры в правой части.
        /// </summary>
        private async Task<string[]> getGamesTags(IDocument gamePage)
        {
            List<string> result = new List<string>();

            try
            {
                // Получаем блок внутри которого все теги
                var mediaContent = gamePage.GetElementsByClassName("glance_tags popular_tags")[0];

                // обходим теги
                foreach (var tag in mediaContent.Children)
                {
                    // получаем из них текст где сам тег
                    string tagString = tag.TextContent.Trim();
                    result.Add(tagString);
                }

                // помимо тегов там еще +(добавить от себя тег игре), он нам не нужен, удаляем
                if (result.Count > 0) result.Remove(result.Last());
            }
            catch (Exception ex)
            {
                string errorText = "Не удалось получить все теги игры";
                onExceptionCatched(errorText, ex);
            }

            return result.ToArray();
        }

        /// <summary>
        /// Метод получения жанров игры. Жанры берутся в блоке снизу справа над блоком с категориями.
        /// </summary>
        /// <param name="gamePage"></param>
        /// <returns></returns>
        private async Task<string[]> getGameGenres(IDocument gamePage)
        {
            List<string> result = new List<string>();

            try
            {
                // находим блок где написаны жанры
                var dataMediaContent = gamePage.GetElementsByClassName("block responsive_apppage_details_left game_details underlined_links")[0];
                // переходим из дивов до блока с жанрами
                var dataInnerContent = dataMediaContent.Children[0];
                var genresAndManufacturerContent = dataInnerContent.Children[0];
                var dataContent = genresAndManufacturerContent.Children[0];
                // получаем блок где жанры
                var genresContent = dataContent.Children[3];

                // перебираем элементы и вытаскиваем оттуда жанры
                foreach (var genreElement in genresContent.Children)
                {
                    string genre = genreElement.TextContent;
                    result.Add(genre);
                }
            }
            catch (Exception ex)
            {
                string errorText = "Не удалось получить все жанры игры";
                onExceptionCatched(errorText, ex);
            }

            return result.ToArray();
        }

        /// <summary>
        /// Метод получения языков и их поддержки элементов. Языки берутся в блоке снизу справа под блоком с жанром.
        /// </summary>
        /// <param name="gamePage"></param>
        /// <returns></returns>
        private async Task<steamGameLanguage[]> getGameLanguages(IDocument gamePage)
        {
            List<steamGameLanguage> result = new List<steamGameLanguage>();

            try
            {
                var dataMediaContent = gamePage.GetElementsByClassName("block responsive_apppage_details_right")[0];
                var languageTableBlock = dataMediaContent.Children[2];
                var languageTableElement = languageTableBlock.Children[0];
                var languageTable = languageTableElement.Children[0];

                foreach (var languageElement in languageTable.Children.Skip(1))
                {
                    steamGameLanguage language = new steamGameLanguage();
                    // проверяем можем ли спарсить блок с языком
                    if (languageElement.Children.Length == 4)
                    {
                        // если да, то просто поочередно проверяем компоненты
                        language.language = languageElement.Children[0].TextContent.Trim();

                        language.gameInterface = languageElement.Children[1].TextContent.Trim().Length > 0;
                        language.gameAudio = languageElement.Children[2].TextContent.Trim().Length > 0;
                        language.gameSubtitles = languageElement.Children[3].TextContent.Trim().Length > 0;
                    }

                    result.Add(language);
                }
            }
            catch (Exception ex)
            {
                string errorText = "Не удалось получить все языки игры";
                onExceptionCatched(errorText, ex);
            }

            return result.ToArray();
        }

        /// <summary>
        /// Метод получения настроек из таблицы настроек. 
        /// Минимальные настройки и рекомендованные имеют один скелет и из-за этого из них обоих можно вытягивать данные по одному алгоритму
        /// </summary>
        private async Task<steamGameSysRequirementEntity> getGameRequirements(IElement table)
        {
            steamGameSysRequirementEntity result = new steamGameSysRequirementEntity();

            // обходим элементы таблицы
            foreach (var tableElement in table.Children)
            {
                // форматируем текст в что-то более нормальное
                string tableText = tableElement.TextContent.Trim();
                // отсекаем текст комплектующей от самой комплектующей
                int skipPartText = tableText.IndexOf(':');
                string requirementText = string.Concat(tableText.Skip(skipPartText + 1));
                // узнаем к какой комплектующей мы относимся и записываем данные

                if (tableText.Contains("OS") || 
                    tableText.Contains("operating system"))
                {
                    result.OS = requirementText;
                }
                else if(tableText.Contains("Processor") || 
                        tableText.Contains("CPU"))
                {
                    result.processor = requirementText;
                }
                else if (tableText.Contains("Video") || 
                         tableText.Contains("Graphics") || 
                         tableText.Contains("Video Card"))
                {
                    result.graphics = requirementText;
                }
                else if (tableText.Contains("Memory") || 
                         tableText.Contains("RAM"))
                {
                    result.memory = requirementText;
                }
                else if (tableText.Contains("Storage") || 
                         tableText.Contains("Hard Drive Space"))
                {
                    result.storage = requirementText;
                }
                else
                {
                    bool addLineBreak = tableElement == table.Children.Last();
                    result.additionalNotes += tableText + (addLineBreak == false ? "\n" : "");
                }
            }


            return result;
        }

        /// <summary>
        /// Метод получения мин. системных требований. Мин. системные требования находятся снизу информации об игре
        /// </summary>
        private async Task<steamGameSysRequirementEntity> getGameMinRequirements(IDocument gamePage)
        {
            steamGameSysRequirementEntity result = new steamGameSysRequirementEntity();

            try
            {
                // получаем блок что хранит как мин. так и рек. системные требования
                var sysRequirementsBlock = gamePage.GetElementsByClassName("game_area_sys_req sysreq_content active")[0];

                // проверяем есть ли он вообще, потому что не у всех игр это настроено)
                if (sysRequirementsBlock == null || sysRequirementsBlock.Children.Length == 0) return result;

                // доходим до таблицы с текстом об системных требованиях
                var minSysRequirementsElement = sysRequirementsBlock.Children[0];
                var minSysRequirementsTableElement = minSysRequirementsElement.Children[0];
                IElement minSysRequirementsTable = null;

                foreach (var element in minSysRequirementsTableElement.Children)
                {
                    if (element.ClassName == "bb_ul")
                    {
                        minSysRequirementsTable = element;
                    }
                }

                // получаем результат
                if (minSysRequirementsTable != null)
                {
                    result = await getGameRequirements(minSysRequirementsTable);
                }
            }
            catch (Exception ex)
            {
                string errorText = "Не удалось получить мин. системные требования игры";
                onExceptionCatched(errorText, ex);
            }

            return result;
        }

        /// <summary>
        /// Метод получения рек. системных требований. Рек. системные требования находятся снизу информации об игре
        /// </summary>
        private async Task<steamGameSysRequirementEntity> getGameRecRequirements(IDocument gamePage)
        {
            steamGameSysRequirementEntity result = new steamGameSysRequirementEntity();

            try
            {
                // получаем блок что хранит как мин. так и рек. системные требования
                var sysRequirementsBlock = gamePage.GetElementsByClassName("game_area_sys_req sysreq_content active")[0];

                // проверяем есть ли он вообще, потому что не у всех игр это настроено)
                if (sysRequirementsBlock == null || sysRequirementsBlock.Children.Length == 0) return result;

                // не у всех игр есть блок с рекомендуемыми настройками...
                var recSysRequirementsElement = sysRequirementsBlock.Children[1];
                if (recSysRequirementsElement.Children.Length == 0) return result;

                // доходим до таблицы с текстом об системных требованиях
                var recSysRequirementsTableElement = recSysRequirementsElement.Children[0];
                IElement recSysRequirementsTable = null;

                foreach (var element in recSysRequirementsTableElement.Children)
                {
                    if (element.ClassName == "bb_ul")
                    {
                        recSysRequirementsTable = element;
                    }
                }

                // получаем результат
                if (recSysRequirementsTable != null)
                {
                    result = await getGameRequirements(recSysRequirementsTable);
                }
            }
            catch (Exception ex)
            {
                string errorText = "Не удалось получить рек. системные требования игры";
                onExceptionCatched(errorText, ex);
            }

            return result;
        }

        /// <summary>
        /// Метод получения наград игры.
        /// </summary>
        /// <param name="gamePage"></param>
        /// <returns></returns>
        private async Task<steamGameAwardEntity[]> getGamesAwards(IDocument gamePage)
        {
            List<steamGameAwardEntity> result = new List<steamGameAwardEntity>();

            try
            {
                // находим блок с наградами и проверяем есть ли он, ведь не у всех игр есть или вписаны награды
                var gameRightBlock = gamePage.GetElementsByClassName("rightcol game_meta_data")[0];
                IElement awardContent = null;
                // обходим элементы и находим нужный див  по его айдишнику
                foreach (var gameRightElement in gameRightBlock.Children)
                {
                    if (gameRightElement.Id == "awardsTable")
                    {
                        awardContent = gameRightElement;
                    }
                }
                // если нет, то и наград нет
                if (awardContent == null) return result.ToArray();

                // углубляемся до наград
                var awardBlock = awardContent.Children[1];
                var awardBlockBlock = awardBlock.Children[0];
                var awardElements = awardBlockBlock.Children[0];

                // обходим элементы наград
                foreach (var awardElement in awardElements.Children)
                {
                    // Отображение наград сделано довольно странно у них из-за чего награды 
                    // могут отображаеться в основном 3 способами
                    // 1 способ это через p где внутри спан и внутри картинка, нужен чтобы подписать 
                    if (awardElement.LocalName == "p")
                    {
                        // структура там такая(в глубину) р - спан - имг
                        // доходим до картинки
                        var awardSpanElements = awardElement.Children.Where(ch => ch.LocalName == "span");
                        foreach (var awardSpanElement in awardSpanElements)
                        {
                            if (awardSpanElement.Children.Any(ch => ch.LocalName == "img") == true)
                            {
                                var awardImgElement = awardSpanElement.Children.First(ch => ch.LocalName == "img");
                                string imageUrl = awardImgElement.GetAttribute("src");
                                // сохраняем только картинку ведь больше там ничего и нет такого
                                steamGameAwardEntity award = new steamGameAwardEntity();
                                award.urlImage = imageUrl;
                                result.Add(award);
                            }
                        }

                    }
                    // 2 способ это просто спан, отличается от 1 только тем, что в 1 доп. обертка в виде блока р
                    else if (awardElement.LocalName == "span")
                    {
                        // также в глубь идем до картинки
                        var awardImgElement = awardElement.Children.First(ch => ch.LocalName == "img");
                        string imageUrl = awardImgElement.GetAttribute("src");

                        // сохраняем только картинку ведь больше там ничего и нет такого
                        steamGameAwardEntity award = new steamGameAwardEntity();
                        award.urlImage = imageUrl;
                        result.Add(award);
                    }
                    // 3 споосб это их личные награды которые они оформляют по другой стуктуре
                    // вместо картинки они создают целый элемент визуальный создавая готовый результат по кусочкам
                    // так что тут вместо картинки мы забираем текст весь и ссылку
                    else if (awardElement.LocalName == "a")
                    {
                        // получаем ссылку
                        string awardUrl = awardElement.GetAttribute("href");

                        // дальше работаем с элементами дабы достать текст награды
                        // на каком ивенте участвовала
                        var awardTextblock = awardElement.Children[0];
                        string awardText = "";
                        foreach (var awardTextElement in awardTextblock.Children)
                        {
                            awardText += awardTextElement.TextContent;
                        }
                        awardText += "\n";

                        // в чем выйграла/участвовала игра
                        var awardCategoryTextblock = awardElement.Children[1];
                        var awardCategoryTextblockLeft = awardCategoryTextblock.Children[0];

                        // чтобы красивее текст оформить пришлось сделать что-то такое
                        List<string> categoryWin = awardCategoryTextblockLeft.Children.Select(ch => ch.TextContent).ToList();
                        awardText += string.Join(" - ", categoryWin);

                        // сохраняем ссылку и текст
                        steamGameAwardEntity award = new steamGameAwardEntity();
                        award.url = awardUrl;
                        award.name = awardText;
                        result.Add(award);
                    }
                }
            }
            catch (Exception ex)
            {
                string errorText = "Не удалось получить награды игры";
                onExceptionCatched(errorText, ex);
            }

            return result.ToArray();
        }

        /// <summary>
        /// Метод получения поддерживаемых ос игры. поддерживаемые ос находятся снизу информации об игре
        /// </summary>
        /// <param name="gamePage"></param>
        /// <returns></returns>
        private async Task<string[]> getGameOs(IDocument gamePage)
        {
            List<string> result = new List<string>();

            try
            {
                // находим нужный блок где хранится перечисление ос
                var sysReqBlock = gamePage.GetElementsByClassName("game_page_autocollapse sys_req")[0];
                // не у всех игр есть этот блок, так что изначально надо понять есть ли он вообще
                IElement osBlock = null;
                // находим его
                foreach (var sysReqElement in sysReqBlock.Children)
                {
                    if (sysReqElement.ClassName == "sysreq_tabs")
                    {
                        osBlock = sysReqElement;
                    }
                }

                // если его нет, значит только на винде доступно
                if (osBlock == null)
                {
                    result.Add("Windows");
                    return result.ToArray();
                }
                else
                {
                    // иначе обходим элементы и добавляем в список
                    foreach (var osElement in osBlock.Children)
                    {
                        // получаем ос
                        string os = osElement.TextContent.Trim();
                        // проверяем длину потому что там переодически попадаются пустые блоки
                        if (os.Length > 0)
                        {
                            // так как они совмещают стимОс и линукс, то находим и разделяем
                            if (os.Contains("+"))
                            {
                                string[] osArray = os.Split('+');
                                foreach (var i in osArray)
                                {
                                    result.Add(i);
                                }
                            }
                            // а если это не оно, то просто добавляем
                            else
                            {
                                result.Add(os);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string errorText = "Не удалось получить поддерживаемые системы игры";
                onExceptionCatched(errorText, ex);
            }


            return result.ToArray();
        }

        private async Task<int[]> getGameSimilarGames(IDocument gamePage)
        {
            List<int> result = new List<int>();

            try
            {
                var underGameBlock = gamePage.GetElementsByClassName("page_content game_description_column")[0];

                // получаем блок похожих игр
                IElement similarGamesBlock = null;

                foreach (var underGameElement in underGameBlock.Children)
                {
                    if (underGameElement.HasAttribute("data-featuretarget") && underGameElement.GetAttribute("data-featuretarget") == "storeitems-carousel")
                    {
                        similarGamesBlock = underGameElement;
                    }
                }

                if (similarGamesBlock == null) return result.ToArray();

                // далее айди похожих игр заложены в пропсах блока, так что их надо достать
                string jsonStringSimilarGamesData = similarGamesBlock.GetAttribute("data-props");
                // преобразуем в json
                JsonNode jsonSimilarGamesData = JsonNode.Parse(jsonStringSimilarGamesData);
                JsonArray jsonSimilarGamesArray = (JsonArray)jsonSimilarGamesData["appIDs"];

                foreach (var jsonSimilarGamesElement in jsonSimilarGamesArray)
                {
                    int gameId = int.Parse(jsonSimilarGamesElement.ToString());
                    result.Add(gameId);
                }
            }
            catch (Exception ex)
            {
                string errorText = "Не удалось получить похожие игры";
                onExceptionCatched(errorText, ex);
            }

            return result.ToArray();
        }

        private void onExceptionCatched(string methodExText, Exception e)
        {
            MessageBox.Show(methodExText + "\n" + e);
        }
    }
}
