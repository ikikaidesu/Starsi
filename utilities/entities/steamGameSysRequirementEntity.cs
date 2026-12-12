using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace steamParser.entities
{
    public class steamGameSysRequirementEntity : mainViewModel
    {
        private string _OS;
        public string OS
        {
            get => _OS;
            set
            {
                _OS = value;
                OnPropertyChanged(nameof(OS));
            }
        }

        private string _processor;
        public string processor
        {
            get => _processor;
            set
            {
                _processor = value;
                OnPropertyChanged(nameof(processor));
            }
        }

        private string _memory;
        public string memory
        {
            get => _memory;
            set
            {
                _memory = value;
                OnPropertyChanged(nameof(memory));
            }
        }

        private string _graphics;
        public string graphics
        {
            get => _graphics;
            set
            {
                _graphics = value;
                OnPropertyChanged(nameof(graphics));
            }
        }

        private string _storage;
        public string storage
        {
            get => _storage;
            set
            {
                _storage = value;
                OnPropertyChanged(nameof(storage));
            }
        }

        private string _additionalNotes;
        public string additionalNotes
        {
            get => _additionalNotes;
            set
            {
                _additionalNotes = value;
                OnPropertyChanged(nameof(additionalNotes));
            }
        }
    }
}
