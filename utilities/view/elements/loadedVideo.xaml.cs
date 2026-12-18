using LibVLCSharp.Shared;
using LibVLCSharp.WPF;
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

namespace steamParser.utilities.view.elements
{
    /// <summary>
    /// Логика взаимодействия для loadedVideo.xaml
    /// </summary>
    public partial class loadedVideo : UserControl
    {
        private LibVLC _libVLC;
        private MediaPlayer _mediaPlayer;
        public loadedVideo()
        {
            InitializeComponent();

            _libVLC = new LibVLC();
            _mediaPlayer = new MediaPlayer(_libVLC);
            trailer_media.MediaPlayer = _mediaPlayer;
        }

        public string url
        {
            get => (string)GetValue(urlProperty);
            set => SetValue(urlProperty, value);
        }
        public static readonly DependencyProperty urlProperty = DependencyProperty.Register(nameof(url), typeof(string), typeof(loadedVideo), new PropertyMetadata(default));

        private void start_video_button(object sender, RoutedEventArgs e)
        {
            Media media = new Media(_libVLC, new Uri(url));

            trailer_media.MediaPlayer.Play(media);
        }

        public void stop_video_button(object sender, RoutedEventArgs e)
        {
            stopVideo();
        }

        public void stopVideo()
        {
            if (trailer_media.MediaPlayer.IsPlaying)
            {
                trailer_media.MediaPlayer.Stop();
            }
        }
    }
}
