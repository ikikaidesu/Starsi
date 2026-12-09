using AngleSharp;
using AngleSharp.Dom;
using AngleSharp.Io;
using AngleSharp.Text;
using steamParser.apiService;


//using AngleSharp.Io.Network;
using steamParser.entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace steamParser.parseService
{
    public class steamParseService : IParseService
    {
        // ссылка на список игр
        // именно такая ссылка с параметром, потому что без по умолчанию стоит фильтр на англ язык,
        // а убрав его получается вот такая ссылочка
        private readonly string steamSearchUrl = "https://store.steampowered.com/search?hwtype=0&ndl=1";
        public async Task<List<IParseEntity>> getParseData() 
        {
            List<IParseEntity> result = new List<IParseEntity>();

            var config = Configuration.Default.WithDefaultLoader();
            using (var context = BrowsingContext.New(config))
            {
                // открываем получается сайт
                using (var searchPage = await context.OpenAsync(steamSearchUrl))
                {
                    // Находим на странице через ф12 класс где находится список игр
                    // далее я буду упираться на html код страницы с поиском игр
                    // фундоментальный див где игры называется search_results,
                    // находим и получаем его для дальнейшей работы
                    var searchResults = searchPage.GetElementsByClassName("search_results")[0];
                    // игры находятся в диве под названием search_result_container,
                    // он в дочерних элементах нашего блока с списком идет третьим 
                    var searchResultsContainer = searchResults.Children[3];
                    // внутри контейнера у нас 5 элементов где 3 по счету это контейнер
                    // с блоками </a> который соответственно хранит ссылку на игру
                    var containerGameList = searchResultsContainer.Children[2];

                    // найдя контейнер где находится список игр в виде элементов обходим его
                    // в этом контейнере все игры идут элементами </a> c ссылкой на себя
                    foreach (var gameElement in containerGameList.Children)
                    {
                        // получаем эту ссылку
                        string gameUrl = gameElement.GetAttribute("href");
                        // передаем ссылку в метод получения данных об игре и получаем результат
                        SteamGameEntity game = (SteamGameEntity)await getGameData(context, gameUrl);
                        // добавляем наш результат в список
                        result.Add(game);
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Метод парсинга данных об игре
        /// </summary>
        /// <param name="context"></param>
        /// <param name="gameUrl">Ссылка на игру</param>
        /// <returns>Сущность игры с данными</returns>
        private async Task<IParseEntity> getGameData(IBrowsingContext context, string gameUrl)
        {
            // создаем возвращаемую сущность которую будем заполнять
            SteamGameEntity game = new SteamGameEntity();

            // открываем нашу страницу
            using (var gamePage = await context.OpenAsync(gameUrl))
            {
                if (checkIfAgeVerificationEnabled(gamePage) == true)
                {
                    completeAgeVerification(gamePage);
                }
                game.steamUrl = gameUrl;
                game.id = await getIdGame(gameUrl);

                game.type = await getGameType(gamePage);
                game.name = await getGameName(gamePage);
                game.description = await getGameDescription(gamePage);
                game.releaseDate = await getGameReleaseDate(gamePage);
                game.developers = await getGameDevelopers(gamePage);
                game.publishers = await getGamePublishers(gamePage);
                game.icon = await getGameIcon(gamePage);
                game.widthLogo = await getGameWidthLogo(gamePage);
                game.tags = await getGamesTags(gamePage);
                game.genres = await getGameGenres(gamePage);
                game.languages = await getGameLanguages(gamePage);

                // на странице игры есть блок где выводятся картинки и там в div в запросе большой json-файл
                // который хранит в себе всю медиа, что там выводится, поэтому мы просто один раз ее получаем
                // и по чуть-чуть ковыряем доставая постепенно что нам нужно
                JsonNode mediaJson = await getGameMedia(gamePage);
                game.trailer = await getGameTrailer(mediaJson);
                game.videos = await getGameVideos(mediaJson);
                game.images = await getGameImages(mediaJson);


                // к сожалению на сайте есть не вся нужная информация,
                // так что для некоторой нам придется прибегнуть к апи стима
                apiService.apiService apiService = new apiService.apiService();
                apiSteamGameEntity apiGameData = await apiService.getGameDataById(game.id);

                game.heightLogo = apiGameData.heightLogo;
                game.playerMode = apiGameData.playerMode;
                game.controllers = apiGameData.controllers;
            }

            return game;
        }

        /// <summary>
        /// Метод проверки запрашивается ли подтверждение возраста.
        /// </summary>
        /// <param name="gamePage"></param>
        /// <returns></returns>
        private bool checkIfAgeVerificationEnabled(IDocument gamePage)
        {
            // блок в котором просят ввести возраст
            var verificationBlock = gamePage.GetElementsByClassName("-BS81QkqCE4- Panel");
            return verificationBlock.Length > 0;
        }

        /// <summary>
        /// Метод подтверждения возраста.
        /// </summary>
        /// <param name="gamePage"></param>
        /// <returns></returns>
        private async Task completeAgeVerification(IDocument gamePage)
        {
            var verificationSpan = gamePage.GetElementsByClassName("h9k0m4mdzeY- NWgTAn1-iiQ- IokSIloSPlA-");


            return;
        }


        /// <summary>
        /// Метод получения айди игры по ссылке. Айди берется из самой ссылки.
        /// </summary>
        /// <param name="gameUrl">ссылка на игру</param>
        /// <returns>айди игры</returns>
        private async Task<int> getIdGame(string gameUrl)
        {
            // так как айди на странице нигде не выводится, то мы будем брать его из ссылки
            int result = -1;

            // отсекаем всю левую часть от айди из ссылки(убираем из строки "https://store.steampowered.com/app/")
            string textSkipLeftPart = String.Concat(gameUrl.Skip(35).ToArray());
            // получаем айди первого вхождения / дабы понять размер айди игры
            // ведь раз у нас айди сначала идет, то закрывающий его / будет
            // указывать на длину айди своей позицией
            int textIdGameEnds = textSkipLeftPart.IndexOf('/');
            // благодаря индексу берем из текста только айдишник
            string textSkipRightPart = String.Concat(textSkipLeftPart.Take(textIdGameEnds).ToArray());

            result = int.Parse(textSkipRightPart);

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
                return enumSteamType.program;
            }
            // иначе игра или длс
            else
            {
                // длс или нет определяем по блоку который появляется только у длс
                // блок в котором написано, что это доп. контент к основной игре, а не полноценная игра
                var dlcBlock = gamePage.GetElementsByClassName("game_area_bubble game_area_dlc_bubble");

                if (dlcBlock.Length == 0)
                {
                    return enumSteamType.game;
                }
                else
                {
                    return enumSteamType.dlc;
                }
            }
        }

        /// <summary>
        /// Метод получения названия игры. Название берется над карточкой игры
        /// </summary>
        /// <param name="gamePage">Страница игры</param>
        /// <returns>Название игры</returns>
        private async Task<string> getGameName(IDocument gamePage)
        {
            string result = "";

            // открывая на странице игры f12 находим класс "apphub_AppName"
            var headerContentAppName = gamePage.GetElementsByClassName("apphub_AppName")[0];
            // где внутри этого же элемента в качестве текста и написано название
            result = headerContentAppName.TextContent;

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

            // находим и получаем правый блок информации в карточке игры который содержит описание
            var headerContent = gamePage.GetElementsByClassName("game_header_ctn")[0];
            // тут обращаемся к блоку который содержит описание
            var descContent = headerContent.Children[1];
            // описание находится в самом элементе в качестве текста
            result = descContent.TextContent.Trim();

            return result;
        }

        private async Task<DateTime> getGameReleaseDate(IDocument gamePage)
        {
            DateTime date = DateTime.MinValue;
            var GameCardRightBlock = gamePage.GetElementsByClassName("glance_ctn_responsive_left")[0];
            var dateRow = GameCardRightBlock.Children[1];
            var dateElement = dateRow.Children[1];

            return date;
        }

        /// <summary>
        /// Метод получения всех разрабов игры. Разработчики берутся с карточки игры в правой части
        /// </summary>
        /// <param name="gamePage">Страница игры</param>
        /// <returns>Список разработчиков</returns>
        private async Task<List<string>> getGameDevelopers(IDocument gamePage)
        {
            List<string> developers = new List<string>();

            // находим и получаем правый блок информации в карточке игры который содержит разработчиков
            var GameCardRightBlock = gamePage.GetElementsByClassName("glance_ctn_responsive_left")[0];
            // получаем строку разработчики
            var devRow = GameCardRightBlock.Children[2];
            // берем оттуда список элементов где указаны разработчики
            var devList = devRow.Children[1];

            // обходим его
            foreach (var devElement in devList.Children)
            {
                // название разработчиков указано прямо в элементе
                string devName = devElement.TextContent;
                developers.Add(devName);
            }

            return developers;
        }

        /// <summary>
        /// Метод получения всех издателей игры. Издатели берутся с карточки игры в правой части
        /// </summary>
        /// <param name="gamePage">Страница игры</param>
        /// <returns>Список издателей</returns>
        private async Task<List<string>> getGamePublishers(IDocument gamePage)
        {
            List<string> publishers = new List<string>();

            // находим и получаем правый блок информации в карточке игры который содержит издателей
            var GameCardRightBlock = gamePage.GetElementsByClassName("glance_ctn_responsive_left")[0];
            // получаем строку издателей
            var pubRow = GameCardRightBlock.Children[3];
            // берем оттуда список элементов где указаны издатели
            var pubList = pubRow.Children[1];

            // обходим его
            foreach (var pubElement in pubList.Children)
            {
                // название издателей указано прямо в элементе
                string pubName = pubElement.TextContent;
                publishers.Add(pubName);
            }

            return publishers;
        }

        /// <summary>
        /// Метод получения иконки игры. Иконка берется над карточкой игры слева от названия
        /// </summary>
        /// <param name="gamePage"></param>
        /// <returns></returns>
        private async Task<string> getGameIcon(IDocument gamePage)
        {
            string result = "";

            // находим иконку около названия и находим ее класс
            var headerContentAppIcon = gamePage.GetElementsByClassName("apphub_AppIcon")[0];
            // получаем элемент изображение
            var iconElement = headerContentAppIcon.Children[0];
            // вытаскиваем из его параметров данные из источника(тоесть забираем ссылку которая указана в картинке)
            result = iconElement.GetAttribute("src");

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

            // находим и получаем правый блок информации в карточке игры который содержит горизонтальное лого
            var headerContent = gamePage.GetElementsByClassName("game_header_ctn")[0];
            // тут обращаемся к блоку который содержит картинку
            var imgContent = headerContent.Children[0];
            // получаем из блока именно элемент картинки
            var imgElement = imgContent.Children[0];
            // вытаскиваем из его параметров данные из источника(тоесть забираем ссылку которая указана в картинке)
            result = imgElement.GetAttribute("src");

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

            // получаем блок trailers где объекты с трейлерами
            JsonNode JsonDataTrailers = jsonData["trailers"] ?? null;
            if (JsonDataTrailers == null) return result;

            // получаем первый трейлер
            JsonNode JsonTrailer = JsonDataTrailers[0] ?? null;
            if (JsonTrailer == null) return result;

            // получаем ссылку
            string trailerUrl = JsonTrailer["hlsManifest"].GetValue<string>() ?? "";
            result = trailerUrl;

            return result;
        }

        /// <summary>
        /// Метод получения всех видео из медиа-контента.
        /// Получаем массив по ключу trailers как с трейлером и обходим уже все объекты.
        /// </summary>
        private async Task<string[]> getGameVideos(JsonNode jsonData)
        {
            List<string> result = new List<string>();

            // получаем блок trailers где объекты с трейлерами
            JsonArray JsonDataTrailers = (JsonArray)jsonData["trailers"];
            if (JsonDataTrailers == null) return result.ToArray();

            // обходим массив объектов-трейлеров
            foreach (JsonObject trailer in JsonDataTrailers)
            {
                // получаем ссылку
                string trailerUrl = trailer["hlsManifest"].GetValue<string>() ?? "";
                result.Add(trailerUrl);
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

            // получаем блок screenshots где объекты с картинками
            JsonArray JsonDataImages = (JsonArray)jsonData["screenshots"];
            if (JsonDataImages == null) return result.ToArray();

            // обходим массив объектов-картинок
            foreach (JsonObject trailer in JsonDataImages)
            {
                // получаем ссылку
                string imageUrl = trailer["full"].GetValue<string>() ?? "";
                result.Add(imageUrl);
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
            result.Remove(result.Last());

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

            var dataMediaContent = gamePage.GetElementsByClassName("block responsive_apppage_details_right")[0];
            var languageTableBlock = dataMediaContent.Children[2];
            var languageTableElement = languageTableBlock.Children[0];
            var languageTable = languageTableElement.Children[0];

            foreach (var languageElement in languageTable.Children.Skip(1))
            {
                // Довольно топорное решение из-за того,
                // что в случае если вместо галочки ничего нет, то туда ничего не вставляется,
                // поэтому и явно указать проверку этого блока не получится из-за чего
                // приходится вот так вот резать строки
                steamGameLanguage language = new steamGameLanguage();
                string text = languageElement.TextContent.Trim();
                int languageEndId = text.IndexOf('\t');
                language.language = string.Concat(text.Take(languageEndId));
                // убираем строку с языком и пустую строку под ним, а также весь воздух по бокам от текста
                text = string.Concat(text.Skip(languageEndId + 18));
                if (text.First() == '✔')
                {
                    language.gameInterface = true;
                    text = string.Concat(text.Skip(1));
                }
                // убираем пустоту между первой и второй галочкой
                text = string.Concat(text.Skip(17));
                if (text.First() == '✔')
                {
                    language.gameAudio = true;
                }
                // убираем все остальные не нужные символы благодаря чему
                // останется либо ничего либо только галочка
                text = string.Concat(text.Skip(1)).Trim();
                if (text.Length > 0)
                {
                    language.gameSubtitles = true;
                }
                result.Add(language);
            }

            return result.ToArray();
        }
    }
}
