using LibVLCSharp.Shared;
using steamParser.utilities.entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace steamParser.entities
{
    public class SteamGameEntity : mainViewModel, IParseEntity
    {
        // стим ссылка на игру
        private string _steamUrl;
        public string steamUrl
        {
            get { return _steamUrl; }
            set
            {
                _steamUrl = value;
                OnPropertyChanged(nameof(steamUrl));
            }
        }

        // айди игры
        private int _id;
        public int id
        {
            get { return _id; }
            set
            {
                _id = value;
                OnPropertyChanged(nameof(id));
            }
        }

        // тип игры
        private enumSteamType _type;
        public enumSteamType type
        {
            get { return _type; }
            set
            {
                _type = value;
                OnPropertyChanged(nameof(type));
            }
        }

        // название игры
        private string _name;
        public string name
        {
            get { return _name; }
            set
            {
                _name = value;
                OnPropertyChanged(nameof(name));
            }
        }

        // описание игры
        private string _description;
        public string description
        {
            get { return _description; }
            set
            {
                _description = value;
                OnPropertyChanged(nameof(description));
            }
        }

        // дата выпуска игры
        private DateTime _releaseDate;
        public DateTime releaseDate
        {
            get { return _releaseDate; }
            set
            {
                _releaseDate = value;
                OnPropertyChanged(nameof(releaseDate));
            }
        }

        // список разработчиков
        private string[] _developers;
        public string[] developers
        {
            get { return _developers; }
            set
            {
                _developers = value;
                OnPropertyChanged(nameof(developers));
            }
        }

        // список издателей
        private string[] _publishers;
        public string[] publishers
        {
            get { return _publishers; }
            set
            {
                _publishers = value;
                OnPropertyChanged(nameof(publishers));
            }
        }

        // иконка игры
        private string _icon;
        public string icon
        {
            get { return _icon; }
            set
            {
                _icon = value;
                OnPropertyChanged(nameof(icon));
            }
        }

        // локальный путь файла иконки
        private BitmapImage _iconMedia;
        [JsonIgnore]
        public BitmapImage iconMedia
        {
            get { return _iconMedia; }
            set
            {
                _iconMedia = value;
                OnPropertyChanged(nameof(iconMedia));
            }
        }

        // логотип игры
        private string _logo;
        public string logo
        {
            get { return _logo; }
            set
            {
                _logo = value;
                OnPropertyChanged(nameof(logo));
            }
        }

        // локальный путь файла лого
        private BitmapImage _logoMedia;
        [JsonIgnore]
        public BitmapImage logoMedia
        {
            get { return _logoMedia; }
            set
            {
                _logoMedia = value;
                OnPropertyChanged(nameof(logoMedia));
            }
        }

        // горизонтальное лого игры
        private string _widthLogo;
        public string widthLogo
        {
            get { return _widthLogo; }
            set
            {
                _widthLogo = value;
                OnPropertyChanged(nameof(widthLogo));
            }
        }

        // локальный путь файла горизонтального постера
        private BitmapImage _widthLogoMedia;
        [JsonIgnore]
        public BitmapImage widthLogoMedia
        {
            get { return _widthLogoMedia; }
            set
            {
                _widthLogoMedia = value;
                OnPropertyChanged(nameof(widthLogoMedia));
            }
        }

        // вертикальное лого игры
        private string _heightLogo;
        public string heightLogo
        {
            get { return _heightLogo; }
            set
            {
                _heightLogo = value;
                OnPropertyChanged(nameof(heightLogo));
            }
        }

        // трейлер игры
        private string _trailer;
        public string trailer
        {
            get { return _trailer; }
            set
            {
                _trailer = value;
                OnPropertyChanged(nameof(trailer));
            }
        }

        // вывод трейлера в ui
        //private videoData _trailerMedia;
        //public videoData trailerMedia
        //{
        //    get { return _trailerMedia; }
        //    set
        //    {
        //        _trailerMedia = value;
        //        OnPropertyChanged(nameof(trailerMedia));
        //    }
        //}

        // все видео с страницы
        private string[] _videos;
        public string[] videos
        {
            get { return _videos; }
            set
            {
                _videos = value;
                OnPropertyChanged(nameof(videos));
            }
        }

        // изображения игры
        private string[] _images;
        public string[] images
        {
            get { return _images; }
            set
            {
                _images = value;
                OnPropertyChanged(nameof(images));
            }
        }

        private mediaData[] _imagesMedia;
        [JsonIgnore]
        public mediaData[] imagesMedia
        {
            get { return _imagesMedia; }
            set
            {
                _imagesMedia = value;
                OnPropertyChanged(nameof(imagesMedia));
            }
        }

        // теги игры
        private string[] _tags;
        public string[] tags
        {
            get { return _tags; }
            set
            {
                _tags = value;
                OnPropertyChanged(nameof(tags));
            }
        }

        // режим игроков
        private string[] _playerMode;
        public string[] playerMode
        {
            get { return _playerMode; }
            set
            {
                _playerMode = value;
                OnPropertyChanged(nameof(playerMode));
            }
        }

        // список доступных контроллеров для игры
        private steamGameControllers _controllers;
        public steamGameControllers controllers
        {
            get { return _controllers; }
            set
            {
                _controllers = value;
                OnPropertyChanged(nameof(controllers));
            }
        }

        // жанры игры
        private string[] _genres;
        public string[] genres
        {
            get { return _genres; }
            set
            {
                _genres = value;
                OnPropertyChanged(nameof(genres));
            }
        }

        // языки и как используются
        private steamGameLanguage[] _languages;
        public steamGameLanguage[] languages
        {
            get { return _languages; }
            set
            {
                _languages = value;
                OnPropertyChanged(nameof(languages));
            }
        }

        // достижения
        private steamGameAchievementsEntity[] _achievements;
        public steamGameAchievementsEntity[] achievements
        {
            get { return _achievements; }
            set
            {
                _achievements = value;
                OnPropertyChanged(nameof(achievements));
            }
        }

        // мин. системные требования
        private steamGameSysRequirementEntity _minRequirements;
        public steamGameSysRequirementEntity minRequirements
        {
            get { return _minRequirements; }
            set
            {
                _minRequirements = value;
                OnPropertyChanged(nameof(minRequirements));
            }
        }

        // рек. системные требования
        private steamGameSysRequirementEntity _recRequirements;
        public steamGameSysRequirementEntity recRequirements
        {
            get { return _recRequirements; }
            set
            {
                _recRequirements = value;
                OnPropertyChanged(nameof(recRequirements));
            }
        }

        // награды
        private steamGameAwardEntity[] _awards;
        public steamGameAwardEntity[] awards
        {
            get { return _awards; }
            set
            {
                _awards = value;
                OnPropertyChanged(nameof(awards));
            }
        }

        // оперативные системы
        private string[] _OS;
        public string[] OS
        {
            get { return _OS; }
            set
            {
                _OS = value;
                OnPropertyChanged(nameof(OS));
            }
        }

        // возрастное ограничение
        private int _ageLimit;
        public int ageLimit
        {
            get { return _ageLimit; }
            set
            {
                _ageLimit = value;
                OnPropertyChanged(nameof(ageLimit));
            }
        }

        // похожие игры
        private int[] _similarGames;
        public int[] similarGames
        {
            get { return _similarGames; }
            set
            {
                _similarGames = value;
                OnPropertyChanged(nameof(similarGames));
            }
        }

        // длс (если есть)
        private int[] _dlcs;
        public int[] dlcs
        {
            get { return _dlcs; }
            set
            {
                _dlcs = value;
                OnPropertyChanged(nameof(dlcs));
            }
        }
    }
}
