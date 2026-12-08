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
        // горизонтальное лого игры
        public string widthLogo;
        // вертикальное лого игры
        public string heightLogo;
        // трейлер игры
        public string trailer;
        // все видео с страницы
        public string videos;
        // изображения игры
        public List<string> images;
        // теги игры
        public List<string> tags;
        // режим игроков
        public List<string> playerMode;
        // список доступных контроллеров для игры
        public List<string> controllers;
        // жанры игры(берутся под блоком озвучки(или если есть, то блок ачивок))
        public List<string> genres;
        // языки
        public List<string> languages;
        // озвучка
        public List<string> audioLanguages;
        // субтитры
        public List<string> subtitles;
        // достижения
        public List<steamGameAchivmentsEntity> achivments;
        // мин. системные требования
        public List<steamGameSysRequirementEntity> minRequirements;
        // рек. системные требования
        public List<steamGameSysRequirementEntity> recRequirements;
        // награды
        public List<steamGameAwardEntity> awards;
        // оперативные системы
        public List<string> OS;
        // возрастное ограничение
        public int ageLimit;
        // похожие игры
        public List<int> similarGames;
        // длс(если есть)
        public List<int> dlcs;
    }
}
