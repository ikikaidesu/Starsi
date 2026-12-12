using steamParser.entities;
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

        private bool _controllerGamepad;

        public ICommand closeCommand { get; set; }

        public vm_gameDetails()
        {
            
        }

        public void initializeData(ICommand closeCommand)
        {
            this.closeCommand = closeCommand;
            game = new SteamGameEntity();
        }

        public void updateData(SteamGameEntity newGame)
        {
            game = newGame;
        }
    }
}
