using AngleSharp;
using AngleSharp.Dom;
using AngleSharp.Io;
using steamParser.apiService;


//using AngleSharp.Io.Network;
using steamParser.entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Text;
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


                // к сожалению на сайте есть не вся нужная информация,
                // так что для некоторой нам придется прибегнуть к апи стима
                apiService.apiService apiService = new apiService.apiService();
                apiSteamGameEntity apiGameData = await apiService.getGameDataById(game.id);

                game.heightLogo = apiGameData.heightLogo;
            }

            return game;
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
                var dlcBlock = gamePage.GetElementsByClassName("game_area_bubble game_area_dlc_bubble ");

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
    }
}
