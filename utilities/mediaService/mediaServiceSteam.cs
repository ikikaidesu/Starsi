using AngleSharp.Dom;
using LibVLCSharp.Shared;
using steamParser.entities;
using steamParser.utilities.entities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;

namespace steamParser.utilities.mediaService
{
    public class mediaServiceSteam : IMediaService<SteamGameEntity>
    {
        // название директории где медиа игр
        private readonly string mediaDirName = "steam_media";
        // временная директория
        private string tempDir;
        // директория с директориями файлов игр внутри временной
        private string mediaDir;
        // текущая директория
        private string currentGameDir;
        // клиент для скачивания медиа
        private HttpClient httpClient;
        // токен для отмены скачивания
        private CancellationTokenSource cancelToken;
        //private LibVLC _libVLC;
        // список игровых директорий
        private HashSet<string> gameDirs = new HashSet<string>();
        // лимит на кол-во одновременно существующих директорий
        private readonly int gameDirsLimit = 4;

        public mediaServiceSteam()
        {

        }

        /// <summary>
        /// Метод инициализации данных
        /// </summary>
        public void initializeData()
        {
            tempDir = dataService.tempDir;
            mediaDir = createMediaDir();
            httpClient = new HttpClient();
            cancelToken = new CancellationTokenSource();
            //_libVLC = new LibVLC();

            fillGameDirs();
        }

        /// <summary>
        /// Метод заполнения списка игровых директорий
        /// </summary>
        private void fillGameDirs()
        {
            string[] gameDirPaths = dataService.dirService.getAllDirPathsInDir(mediaDir);
            foreach (var gameDir in gameDirPaths)
            {
                gameDirs.Add(gameDir);
            }    

        }

        
        /// <summary>
        /// Метод Скачки медиа файлов игры
        /// </summary>
        /// <param name="entity"></param>
        public async void downloadMedias(SteamGameEntity entity)
        {
            try
            {
                // создание папки для игры
                currentGameDir = createMediaGameDir(entity.id);

                // добавляем в список игровых директорий
                if (gameDirs.Contains(currentGameDir) == false)
                {
                    gameDirs.Add(currentGameDir);
                }
                // проверка достижения лимита
                if (isMediaDirOverLodaded())
                {
                    // если лимит пробит -> удаляем старую
                    string dirToDelete = gameDirs.First();
                    deleteGameDir(dirToDelete);
                }

                // иконка
                if (entity.iconMedia == null && string.IsNullOrEmpty(entity.icon) == false)
                {
                    string iconPath = await downloadMedia(nameof(entity.icon), entity.icon, "png");
                    entity.iconMedia = loadImage(iconPath);
                }
                cancelToken.Token.ThrowIfCancellationRequested();

                // лого
                if (entity.logoMedia == null && string.IsNullOrEmpty(entity.logo) == false)
                {
                    string logoPath = await downloadMedia(nameof(entity.logo), entity.logo, "png");
                    entity.logoMedia = loadImage(logoPath);
                }
                cancelToken.Token.ThrowIfCancellationRequested();

                // горизонтальное лого
                if (entity.widthLogoMedia == null && string.IsNullOrEmpty(entity.widthLogo) == false)
                {
                    string widthLogoPath = await downloadMedia(nameof(entity.widthLogo), entity.widthLogo, "png");
                    entity.widthLogoMedia = loadImage(widthLogoPath);
                }
                cancelToken.Token.ThrowIfCancellationRequested();

                // все картинки
                if (entity.imagesMedia == null && entity.images != null && entity.images.Length > 0)
                {
                    List<mediaData> imagePaths = new List<mediaData>();
                    foreach (var image in entity.images)
                    {
                        string imagePath = await downloadMedia(nameof(image) + $"_{imagePaths.Count + 1}", image, "png");
                        var bitmapImage = loadImage(imagePath);
                        mediaData media = new mediaData()
                        {
                            image = bitmapImage,
                            urlPath = image

                        };
                        imagePaths.Add(media);

                        cancelToken.Token.ThrowIfCancellationRequested();
                    }
                    entity.imagesMedia = imagePaths.ToArray();
                }


                // трейлер
                //if (entity.trailerMedia == null)
                //{
                //    string trailerPath = await downloadMedia(nameof(entity.trailer), entity.trailer, "hls");
                //    entity.trailerMedia = loadVideo(trailerPath);
                //}
                //cancelToken.Token.ThrowIfCancellationRequested();
            }
            // отменяем парсинг
            catch (OperationCanceledException)
            {

            }
            catch (Exception ex)
            {
                string errorMessage = $"Не удалось скачать все медиа для игры {entity.id}";
                MessageBox.Show(errorMessage + "\n" + ex);
            }
        }

        /// <summary>
        /// Метод создания папки временных файлов для стим медиа
        /// </summary>
        private string createMediaDir()
        {
            string fullDirPath = Path.Combine(tempDir, mediaDirName);
            dataService.dirService.createDirectory(fullDirPath);
            return fullDirPath;
        }

        /// <summary>
        /// Метод создания директории медиа стим
        /// </summary>
        /// <param name="gameId"></param>
        /// <returns></returns>
        private string createMediaGameDir(int gameId)
        {
            string fullPath = Path.Combine(mediaDir, gameId.ToString());
            dataService.dirService.createDirectory(fullPath);

            return fullPath;
        }


        /// <summary>
        /// Метод остановки скачивания медиа игры
        /// </summary>
        public void stopDownloadMedia()
        {
            cancelToken?.Cancel();
            cancelToken?.Dispose();
            cancelToken = new CancellationTokenSource();
        }

        /// <summary>
        /// Метод установки файла медиа в папку игры
        /// </summary>
        /// <param name="http"></param>
        /// <returns></returns>
        private async Task<downloadedFileEntity> downloadFile(string http)
        {
            HttpResponseMessage response = null;

            try
            {
                response = await httpClient.GetAsync(http, HttpCompletionOption.ResponseHeadersRead);

                response.EnsureSuccessStatusCode();
                Stream contentStream = await response.Content.ReadAsStreamAsync();
                return new downloadedFileEntity(contentStream, response);
            }
            catch (Exception ex)
            {
                string errorMessage = $"Не удалось скачать медиа файл - {http}";
                MessageBox.Show(errorMessage + "\n" + ex);
                response.Dispose();
                return null;
            }
        }

        /// <summary>
        /// Метод установки медиа.
        /// </summary>
        /// <param name="mediaName">Название файла</param>
        /// <param name="mediaHttp">Ссылка на файл для скачки</param>
        /// <param name="type">тип файла</param>
        /// <returns>путь полный к файлу</returns>
        private async Task<string> downloadMedia(string mediaName, string mediaHttp, string type)
        {
            string result = "";
            try
            {
                // иконка
                string iconFileName = $"{mediaName}.{type}";
                string fullPath = Path.Combine(currentGameDir, iconFileName);
                if (dataService.fileService.isFileExist(fullPath) == false && string.IsNullOrEmpty(mediaHttp) == false)
                {
                    using (downloadedFileEntity file = await downloadFile(mediaHttp))
                    {
                        if (file != null)
                        {
                            await dataService.fileService.createFile(file.stream, fullPath);
                        }
                    }
                }
                result = fullPath;
            }
            catch (Exception ex)
            {
                string errorMessage = $"Не удалось скачать медиа - {mediaName} \nпо ссылке - {mediaHttp}";
                MessageBox.Show(errorMessage + "\n" + ex);
            }

            return result;
        }

        /// <summary>
        /// Метод создания битмапизображения для вставления в ui элемент
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        private BitmapImage loadImage(string path)
        {
            BitmapImage bitmap = new BitmapImage();

            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
            bitmap.UriSource = new Uri(path);
            bitmap.DecodePixelWidth = 500;
            bitmap.EndInit();

            bitmap.Freeze();

            return bitmap;
        }

        //private videoData loadVideo(string path)
        //{
        //    videoData data = new videoData();

        //    MediaPlayer player = new MediaPlayer(_libVLC);
        //    data.player = player;

        //    using (var media = new Media(_libVLC, new Uri(path)))
        //    {
        //        data.media = media;
        //    }

        //    return data;
        //}

        /// <summary>
        /// Метод проверки не перегружена ли файлами директория временных файлов. 
        /// Дабы не скачивать все картинки мы будем отслеживать размер нашей очереди и как только он достигнет определенного размера удалим первую добавленную папку.
        /// Таким образом мы будем держать всегда лишь определенное кол-во скачанных файлов
        /// </summary>
        /// <returns></returns>
        private bool isMediaDirOverLodaded()
        {
            return gameDirs.Count > gameDirsLimit;
        }

        /// <summary>
        /// Метод удаления игровой директории
        /// </summary>
        /// <param name="path"></param>
        private void deleteGameDir(string path)
        {
            dataService.dirService.deleteDirectory(path);
        }
    }
}
