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
        
        public ICommand closePageCommand { get; set; }
        public ICommand closeCommand { get; set; }

        public vm_gameDetails()
        {
            closeCommand = new relayCommand(close);
        }

        public void initializeData(ICommand closeCommand)
        {
            this.closePageCommand = closeCommand;
            game = new SteamGameEntity();
        }

        private void close(object obj)
        {
            game.iconMedia = null;
            game.logoMedia = null;
            game.widthLogoMedia = null;
            game.imagesMedia = null;
            game = new SteamGameEntity();

            GC.Collect();
            GC.WaitForPendingFinalizers();

            dataService.mediaSteam.stopDownloadMedia();

            closePageCommand.Execute(obj);
        }

        public void updateData(SteamGameEntity newGame)
        {
            game = newGame;
            dataService.mediaSteam.downloadMedias(newGame);

        }
    }
}
