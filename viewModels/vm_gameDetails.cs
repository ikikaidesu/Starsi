using steamParser.entities;
using steamParser.utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace steamParser.viewModels
{
    public class vm_gameDetails : mainViewModel
    {
        // игра которую мы выводим
        private SteamGameEntity _game;
        public SteamGameEntity game
        {
            get { return _game; }
            set
            {
                _game = value;
                OnPropertyChanged(nameof(game));
            }
        }
        
        // команда закрытия из навигации которую нам передают чтобы закрыть самих себя
        public ICommand closePageCommand { get; set; }

        // собсвтенная команда где мы можем сами обрабатывать процесс закрытия
        public ICommand closeCommand { get; set; }

        public vm_gameDetails()
        {
            closeCommand = new relayCommand(close);
        }

        // метод инициализации данных
        // (вместо конструктора чтобы вызвать позже относительно или когда нужно)
        public void initializeData(ICommand closeCommand)
        {
            this.closePageCommand = closeCommand;
            game = new SteamGameEntity();
        }

        private void close(object obj)
        {
            // обнуляем все картинки и медиа дабы освободить память
            game.iconMedia = null;
            game.logoMedia = null;
            game.widthLogoMedia = null;
            game.imagesMedia = null;
            game = new SteamGameEntity();

            // намеренно вызываем сбор чтобы освободить память
            GC.Collect();
            GC.WaitForPendingFinalizers();

            // останавливаем установку медиа
            dataService.mediaSteam.stopDownloadMedia();

            // закрываем окно
            closePageCommand.Execute(obj);
        }

        public void updateData(SteamGameEntity newGame)
        {
            game = newGame;
            dataService.mediaSteam.downloadMedias(newGame);

        }
    }
}
