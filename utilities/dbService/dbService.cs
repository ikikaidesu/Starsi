using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace steamParser.utilities.dbService
{
    public class dbService
    {
        private string _connectionString = "Data Source=";

        /// <summary>
        /// Метод установки строки подключения
        /// </summary>
        /// <param name="path"></param>
        public dbService(string path)
        {
            _connectionString += path;
        }

        /// <summary>
        /// Метод создания таблиц. 
        /// В таблице храним только айди ведь от бд на нужен лишь список тех игр, что уже были спарсены за время использования
        /// </summary>
        public void createDBTables()
        {
            string sqlGames = @"CREATE TABLE IF NOT EXISTS games (
                                steamId INTEGER PRIMARY KEY NOT NULL);";



            using (SqliteConnection connection = new SqliteConnection(_connectionString))
            {
                connection.Open();

                using (SqliteCommand command = new SqliteCommand(sqlGames, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Метод добавления игры в бд
        /// </summary>
        /// <param name="gameId"></param>
        public void addGame(int gameId)
        {
            string sqlGame = $@"INSERT INTO games (steamId)
                                VALUES 
                                (
                                @gameId
                                )";

            using (SqliteConnection connection = new SqliteConnection(_connectionString))
            {
                connection.Open();

                using (SqliteCommand command = new SqliteCommand(sqlGame, connection))
                {
                    command.Parameters.AddWithValue("@gameId", gameId);

                    command.ExecuteNonQuery();
                }
            }
        }

        public int[] getDataTableGame()
        {
            List<int> result = new List<int>();

            string sqlGame = @"SELECT * FROM games";

            using (SqliteConnection connection = new SqliteConnection(_connectionString))
            {
                connection.Open();

                using (SqliteCommand command = new SqliteCommand(sqlGame, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int gameId = reader.GetInt32(reader.GetOrdinal("steamId"));
                            result.Add(gameId);
                        }
                    }
                }
            }


            return result.ToArray();
        }

        public void clearTableGames()
        {
            string clearSql = @"DELETE FROM games; VACUUM;";

            using (SqliteConnection connection = new SqliteConnection(_connectionString))
            {
                connection.Open();

                using (SqliteCommand command = new SqliteCommand(clearSql, connection))
                {

                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
