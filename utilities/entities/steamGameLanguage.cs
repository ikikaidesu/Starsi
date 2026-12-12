using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace steamParser.entities
{
    public class steamGameLanguage : mainViewModel
    {
        private string _language;
        public string language
        {
            get => _language;
            set
            {
                _language = value;
                OnPropertyChanged(nameof(language));
            }
        }

        private bool _gameInterface;
        public bool gameInterface
        {
            get => _gameInterface;
            set
            {
                _gameInterface = value;
                OnPropertyChanged(nameof(gameInterface));
            }
        }

        private bool _gameAudio;
        public bool gameAudio
        {
            get => _gameAudio;
            set
            {
                _gameAudio = value;
                OnPropertyChanged(nameof(gameAudio));
            }
        }

        private bool _gameSubtitles;
        public bool gameSubtitles
        {
            get => _gameSubtitles;
            set
            {
                _gameSubtitles = value;
                OnPropertyChanged(nameof(gameSubtitles));
            }
        }
    }
}
