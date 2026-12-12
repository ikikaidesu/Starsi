using steamParser.entities;
using steamParser.parseService;
using steamParser.utilities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Input;
using System.Windows.Threading;

namespace steamParser
{
    public class vm_navigation : mainViewModel
    {
        private ObservableCollection<SteamGameEntity> _games;
        public ObservableCollection<SteamGameEntity> games
        {
            get { return _games; }
            set
            {
                _games = value;
                OnPropertyChanged(nameof(games));
            }
        }

        private int _gamesAmount;
        public int gamesAmount
        {
            get { return _gamesAmount; }
            set
            {
                _gamesAmount = value;
                OnPropertyChanged(nameof(gamesAmount));
            }
        }

        private string _parseTime;
        public string parseTime
        {
            get { return _parseTime; }
            set
            {
                _parseTime = value;
                OnPropertyChanged(nameof(parseTime));
            }
        }

        private DispatcherTimer timer;

        private bool _isButtonStartParseEnable;
        public bool isButtonStartParseEnable
        {
            get { return _isButtonStartParseEnable; }
            set
            {
                _isButtonStartParseEnable = value;
                OnPropertyChanged(nameof(isButtonStartParseEnable));
            }
        }

        private bool _isButtonStopParseEnable;
        public bool isButtonStopParseEnable
        {
            get { return _isButtonStopParseEnable; }
            set
            {
                _isButtonStopParseEnable = value;
                OnPropertyChanged(nameof(isButtonStopParseEnable));
            }
        }

        private bool _isButtonDonwloadJsonEnable;
        public bool isButtonDownloadJsonEnable
        {
            get { return _isButtonDonwloadJsonEnable; }
            set
            {
                _isButtonDonwloadJsonEnable = value;
                OnPropertyChanged(nameof(isButtonDownloadJsonEnable));
            }
        }

        private bool _isButtonDonwloadCsvEnable;
        public bool isButtonDownloadCsvEnable
        {
            get { return _isButtonDonwloadCsvEnable; }
            set
            {
                _isButtonDonwloadCsvEnable = value;
                OnPropertyChanged(nameof(isButtonDownloadCsvEnable));
            }
        }

        private parseService.steamParseService steamParseService;

        public vm_navigation()
        {
            steamParseService = new steamParseService();

            initializeData();

            startParseCommand = new relayCommand(startParse);
            stopParseCommand = new relayCommand(stopParse);
            downloadJsonCommand = new relayCommand(downloadJson);
            downloadCsvCommand = new relayCommand(downloadCsv);
        }

        public ICommand startParseCommand { get; set; }
        public ICommand stopParseCommand { get; set; }
        public ICommand downloadJsonCommand { get; set; }
        public ICommand downloadCsvCommand { get; set; }


        private void initializeData()
        {
            games = new ObservableCollection<SteamGameEntity>();
            gamesAmount = 0;
            parseTime = "";

            isButtonStartParseEnable = true;
            isButtonStopParseEnable = false;
            checkIfDownloadButtonShow();
        }

        private void clearData()
        {
            games.Clear();
            parseTime = "";
        }

        private void checkIfDownloadButtonShow()
        {
            isButtonDownloadJsonEnable = games.Count > 0;
            isButtonDownloadCsvEnable = games.Count > 0;
        }

        private void startParse(object obj)
        {
            clearData();

            isButtonStartParseEnable = false;
            isButtonStopParseEnable = true;
            checkIfDownloadButtonShow();

            steamParseService.getParseData(games);

            startParseTimer();
        }

        private void stopParse(object obj)
        {
            isButtonStartParseEnable = true;
            isButtonStopParseEnable = false;

            steamParseService.stopGetParseData();

            checkIfDownloadButtonShow();

            stopParseTimer();
        }

        private void downloadJson(object obj)
        {

        }

        private void downloadCsv(object obj)
        {

        }

        private void startParseTimer()
        {
            DateTime startTime = DateTime.Now;

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);

            timer.Tick += (s, e) =>
            {
                TimeSpan elapsed = DateTime.Now - startTime;
                parseTime = elapsed.ToString(@"hh\:mm\:ss");
            };

            timer.Start();
        }

        private void stopParseTimer()
        {
            timer.Stop();
        }
    }
}
