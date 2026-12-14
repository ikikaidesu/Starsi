using steamParser.entities;
using steamParser.models;
using steamParser.parseService;
using steamParser.utilities;
using steamParser.viewModels;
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
        private m_navigation model;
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
        private vm_gameDetails _vm_gameDetails;
        public vm_gameDetails vm_gameDetails
        {
            get { return _vm_gameDetails; }
            set
            {
                _vm_gameDetails = value;
                OnPropertyChanged(nameof(vm_gameDetails));
            }
        }

        private bool _isGameDetailsVisible;
        public bool isGameDetailsVisible
        {
            get { return _isGameDetailsVisible; }
            set
            {
                _isGameDetailsVisible = value;
                OnPropertyChanged(nameof(isGameDetailsVisible));
            }
        }

        private bool _skipParsedGames;
        public bool skipParsedGames
        {
            get { return _skipParsedGames; }
            set
            {
                _skipParsedGames = value;
                OnPropertyChanged(nameof(skipParsedGames));
            }
        }

        private bool _skipParsedGamesVisibility;
        public bool skipParsedGamesVisibility
        {
            get { return _skipParsedGamesVisibility; }
            set
            {
                _skipParsedGamesVisibility = value;
                OnPropertyChanged(nameof(skipParsedGamesVisibility));
            }
        }
        public ICommand startParseCommand { get; set; }
        public ICommand stopParseCommand { get; set; }
        public ICommand downloadJsonCommand { get; set; }
        public ICommand downloadCsvCommand { get; set; }
        public ICommand openGameDetailsCommand { get; set; }
        public ICommand closeGameDetailsCommand { get; set; }
        public ICommand clearDbDataCommand { get; set; }


        public vm_navigation()
        {
            steamParseService = new steamParseService();

            startParseCommand = new relayCommand(startParse);
            stopParseCommand = new relayCommand(stopParse);
            downloadJsonCommand = new relayCommand(downloadJson);
            downloadCsvCommand = new relayCommand(downloadCsv);
            openGameDetailsCommand = new relayCommand(openGameDetails);
            closeGameDetailsCommand = new relayCommand(closeGameDetails);
            clearDbDataCommand = new relayCommand(clearDbData);

            initializeData();
        }


        private void initializeData()
        {
            model = new m_navigation();

            games = new ObservableCollection<SteamGameEntity>();
            gamesAmount = 0;
            parseTime = "";
            vm_gameDetails = new vm_gameDetails();
            vm_gameDetails.initializeData(closeGameDetailsCommand);

            isButtonStartParseEnable = true;
            isButtonStopParseEnable = false;
            checkIfDownloadButtonShow();
            isGameDetailsVisible = false;
            skipParsedGames = false;
            skipParsedGamesVisibility = true;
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
            skipParsedGamesVisibility = false;
            isButtonStopParseEnable = true;
            checkIfDownloadButtonShow();

            steamParseService.parse(games, skipParsedGames);

            startParseTimer();
        }

        private void stopParse(object obj)
        {
            isButtonStartParseEnable = true;
            skipParsedGamesVisibility = true;
            isButtonStopParseEnable = false;

            steamParseService.stopGetParseData();

            checkIfDownloadButtonShow();

            stopParseTimer();
        }

        private void downloadJson(object obj)
        {
            model.downloadJson(games.ToList());
        }

        private void downloadCsv(object obj)
        {
            model.downloadCsv(games.ToList());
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

        private void openGameDetails(object obj)
        {
            if (obj.GetType() == typeof(SteamGameEntity))
            {
                SteamGameEntity game = (SteamGameEntity)obj;
                vm_gameDetails.updateData(game);

                isGameDetailsVisible = true;
            }
        }

        private void closeGameDetails(object obj)
        {
            isGameDetailsVisible = false;
            vm_gameDetails.updateData(new SteamGameEntity());
        }

        private void clearDbData(object obj)
        {
            model.clearDbData();
        }
    }
}
