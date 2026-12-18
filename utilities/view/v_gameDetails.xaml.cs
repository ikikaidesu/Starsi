using steamParser.entities;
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
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace steamParser.utilities.view
{
    /// <summary>
    /// Логика взаимодействия для v_gameDetails.xaml
    /// </summary>
    public partial class v_gameDetails : UserControl
    {
        public v_gameDetails()
        {
            InitializeComponent();
        }

        private void UserControl_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if ((bool)e.NewValue == false)
            {
                loading_video.stopVideo();
            }
        }
    }
}
