using LibVLCSharp.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace steamParser.utilities.entities
{
    public class videoData : mainViewModel
    {
        private MediaPlayer _player;
        public MediaPlayer player
        {
            get => _player;
            set
            {
                _player = value;
                OnPropertyChanged(nameof(player));
            }
        }

        private Media _media;
        public Media media
        {
            get => _media;
            set
            {
                _media = value;
                OnPropertyChanged(nameof(media));
            }
        }
    }
}
