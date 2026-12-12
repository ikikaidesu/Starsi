using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace steamParser.entities
{
    public class steamGameAwardEntity : mainViewModel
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

        private string _url;
        public string url
        {
            get => _url;
            set
            {
                _url = value;
                OnPropertyChanged(nameof(url));
            }
        }
    }
}
