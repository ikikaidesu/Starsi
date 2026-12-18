using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace steamParser.utilities.entities
{
    public class mediaData : mainViewModel
    {
        private string _urlPath;
        public string urlPath
        {
            get => _urlPath;
            set
            {
                _urlPath = value;
                OnPropertyChanged(nameof(urlPath));
            }
        }

        private BitmapImage _image;
        public BitmapImage image
        {
            get => _image;
            set
            {
                _image = value;
                OnPropertyChanged(nameof(image));
            }
        }
    }
}
