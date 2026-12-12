using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace steamParser.entities
{
    public class steamGameAchievementsEntity : mainViewModel
    {
        private string _urlImage;
        public string urlImage
        {
            get => _urlImage;
            set
            {
                _urlImage = value;
                OnPropertyChanged(nameof(urlImage));
            }
        }

        private string _name;
        public string name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged(nameof(name));
            }
        }

        private string _description;
        public string description
        {
            get => _description;
            set
            {
                _description = value;
                OnPropertyChanged(nameof(description));
            }
        }
    }
}
