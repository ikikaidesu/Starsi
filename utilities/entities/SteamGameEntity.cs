using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace steamParser.entities
{
    public class SteamGameEntity : IParseEntity
    {
        // стим ссылка на игру
        public string steamUrl;
        // айди игры
        public int id;
        // тип игры
        public enumSteamType type;
        // название игры
        public string name;
        // описание игры
        public string description;
        // дата выпуска игры
        public DateTime releaseDate;
        // список разработчиков
        public List<string> developers;
        // список издателей
        public List<string> publishers;
        // иконка игры
        public string icon;
        // логотип игры
        public string logo;
        // горизонтальное лого игры
        public string widthLogo;
        // вертикальное лого игры
        public string heightLogo;
        // трейлер игры
        public string trailer;
        // все видео с страницы
        public string[] videos;
        // изображения игры
        public string[] images;
        // теги игры
        public string[] tags;
        // режим игроков
        public string[] playerMode;
        // список доступных контроллеров для игры
        public steamGameControllers controllers;
        // жанры игры(берутся под блоком озвучки(или если есть, то блок ачивок))
        public string[] genres;
        // языки и как используются
        public steamGameLanguage[] languages;
        // достижения
        public steamGameAchievementsEntity[] achievements;
        // мин. системные требования
        public steamGameSysRequirementEntity minRequirements;
        // рек. системные требования
        public steamGameSysRequirementEntity recRequirements;
        // награды
        public steamGameAwardEntity[] awards;
        // оперативные системы
        public string[] OS;
        // возрастное ограничение
        public int ageLimit;
        // похожие игры
        public int[] similarGames;
        // длс(если есть)
        public int[] dlcs;
    }
}
