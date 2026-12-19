<p align="center">
      <img src="readme media/poster.png" alt="Project Logo">
</p>

<p align="center">
    <img src="https://img.shields.io/badge/CSharp-7.3-blueviolet" alt="Csharp version">
    <img src="https://img.shields.io/badge/.NET-4.8-blueviolet" alt=".Net version">
    <img src="https://img.shields.io/badge/api-steamApi-blueviolet" alt=".Net version">
    <img src="https://img.shields.io/badge/api-steamgridApi-blueviolet" alt=".Net version">
    <img src="https://img.shields.io/badge/db-sqlite-blueviolet" alt=".Net version">
</p>

## About

**St\~\_\~rsi** is a tool designed to collect detailed information about games from Steam. It combines Steam store page parsing with various APIs to retrieve additional game data. The application is designed for long-running tasks, allowing you to launch it and leave it running in the background while it collects information about thousands of games. Once the process is complete, you can export all collected data in **JSON** or **CSV** format.

## Getting Started

Before using the application, launch it and follow these steps:

1. Navigate to the following directory:
   `%appdata%/roaming/ikikaidesu/Starsi/`

2. Obtain your Steam API key from the [Steam Web API Key page](https://steamcommunity.com/dev/apikey) and paste it into:
   `steamApiKey.txt`

3. Obtain your SteamGridDB API key from the [SteamGridDB API Preferences page](https://www.steamgriddb.com/profile/preferences/api) and paste it into:
   `steamgridApiKey.txt`

## Game Entity

Each collected game is represented by a `GameEntity` object containing the following information:
<details><summary>Entity</summary>
  
| Property | Data Type | Description |
|---|---|---|
| `steamUrl` | `string` | Steam store page URL |
| `id` | `int` | Steam game ID |
| `type` | `enumSteamType` | Type of application |
| `name` | `string` | Game title |
| `description` | `string` | Game description |
| `releaseDate` | `DateTime` | Game release date |
| `developers` | `string[]` | List of game developers |
| `publishers` | `string[]` | List of game publishers |
| `icon` | `string` | icon URL |
| `logo` | `string` | logo URL |
| `widthLogo` | `string` | Horizontal poster URL |
| `heightLogo` | `string` | Vertical poster URL |
| `trailer` | `string` | Main trailer URL |
| `videos` | `string[]` | List of all videos URLs |
| `images` | `string[]` | List of all images URLs|
| `tags` | `string[]` | List of Steam user-defined tags |
| `playerMode` | `string[]` | Supported multiplayer modes |
| `controllers` | `steamGameControllers` | Supported controllers and input devices (gamepads, VR, steering wheels) |
| `genres` | `string[]` | List of game genres |
| `languages` | `steamGameLanguage[]` | Supported languages and their availability for interface, audio, and subtitles |
| `achievements` | `steamGameAchievementsEntity[]` | List of game achievements |
| `minRequirements` | `steamGameSysRequirementEntity` | Minimum system requirements |
| `recRequirements` | `steamGameSysRequirementEntity` | Recommended system requirements |
| `awards` | `steamGameAwardEntity[]` | List of game awards |
| `OS` | `string[]` | Supported operating systems |
| `ageLimit` | `int` | Age rating |
| `similarGames` | `int[]` | Steam IDs of similar games |
| `dlcs` | `int[]` | Steam IDs of downloadable content (DLCs) |

</details>

## used stuff
<details><summary>Stuff i used while make it</summary>

- c#
- wpf
- mvvm
- steam api
- steamgrid api
- sqlite
- anglesharp
- LibVLCSharp
- "lazy download" method / json,csv format-data 

</details>


## some screens
<details><summary>Screens with description</summary>
<div align="center">
  <div>
      <img src="readme media/screen_1.jpg" alt="Csharp version">
      <p>Just some parsing...(just wanna show how much times it takes to reach a certain number)</p>
  </div>
  <div>
      <img src="readme media/screen_2.jpg" alt="Csharp version">
      <p>Downloading data</p>
  </div>
  <div>
      <img src="readme media/screen_5.png" alt="Csharp version">
      <p>downloaded data</p>
  </div>
  <div>
      <img src="readme media/screen_3.jpg" alt="Csharp version">
      <p>Some parsing again...</p>
  </div>
  <div>
      <img src="readme media/screen_4.png" alt="Csharp version">
      <p>game details</p>
  </div>
</p>
</details>

## Author
- [ikikaidesu](https://github.com/ikikaidesu)

## 📌 Comment

Another journey has come to an end. It was an absolute pleasure working on St~_~rsi! 
Throughout this project, I finally got to dive deeper into web scraping and learn much more about it. 
Before this, my experience was limited to a small Python project that checked a single file for changes once an hour...
I also discovered the Steam Web API and how much information Steam actually makes available to developers. That's really awesome!!!
On top of that, I got to experiment with something new: lazy loading. Instead of loading all game media in advance, I implemented a system that downloads images and other media files only when they are actually needed. When the game details are opened, its media files are downloaded into a temporary directory and automatically deleted once they are no longer needed.
I also ran into an interesting problem that, for some reason, doesn't seem to have a proper library-based solution yet. Maybe I'll create my own library someday!
(Who knows, who knows...)
