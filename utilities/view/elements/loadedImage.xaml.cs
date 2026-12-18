using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace steamParser.utilities.view.elements
{
    /// <summary>
    /// Логика взаимодействия для loadedImage.xaml
    /// </summary>
    public partial class loadedImage : UserControl
    {
        public loadedImage()
        {
            InitializeComponent();
        }

        public BitmapImage image
        {
            get => (BitmapImage)GetValue(imageProperty);
            set => SetValue(imageProperty, value);
        }
        public static readonly DependencyProperty imageProperty = DependencyProperty.Register(nameof(image), typeof(BitmapImage), typeof(loadedImage), new PropertyMetadata(default));
    }
}
