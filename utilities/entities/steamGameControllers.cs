using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace steamParser.entities
{
    public class steamGameControllers : mainViewModel
    {
        private bool _gamepad;
        public bool gamepad
        {
            get => _gamepad;
            set
            {
                _gamepad = value;
                OnPropertyChanged(nameof(gamepad));
            }
        }
        private bool _vr;
        public bool vr
        {
            get => _vr;
            set
            {
                _vr = value;
                OnPropertyChanged(nameof(vr));
            }
        }

        private bool _steeringWheel;
        public bool steeringWheel
        {
            get => _steeringWheel;
            set
            {
                _steeringWheel = value;
                OnPropertyChanged(nameof(steeringWheel));
            }
        }
    }
}
