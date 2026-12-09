using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using WebApiPoliMusicRestXMLV4.Models;

namespace WebApiPoliMusicRestXMLV4.Repositories
{
    public class SongRepository : ISongRepository
    {
        private readonly string _connectionString;

        public SongRepository()
        {
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["BDD_PoliMusicConnectionString"];
            if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
            {
                throw new InvalidOperationException("Connection string 'BDD_PoliMusicConnectionString' was not found in Web.config.");
            }

            _connectionString = settings.ConnectionString;
        }

        public SongRepository(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new ArgumentException("Connection string cannot be null or empty.", nameof(connectionString));
            }

            _connectionString = connectionString;
        }

        public List<Song> GetAll()
        {
            const string sql = @"
                SELECT [ID_SONG], [SONG_NAME], [SONG_PATH], [PLAYS]
                FROM [TBL_SONG]
                ORDER BY [ID_SONG]";

            var songs = new List<Song>();

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        songs.Add(MapSong(reader));
                    }
                }
            }

            return songs;
        }

        public Song GetById(int id)
        {
            const string sql = @"
                SELECT [ID_SONG], [SONG_NAME], [SONG_PATH], [PLAYS]
                FROM [TBL_SONG]
                WHERE [ID_SONG] = @ID_SONG";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@ID_SONG", SqlDbType.Int).Value = id;

                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapSong(reader);
                    }
                }
            }

            return null;
        }

        public Song Create(Song song)
        {
            const string sql = @"
                INSERT INTO [TBL_SONG] ([SONG_NAME], [SONG_PATH], [PLAYS])
                VALUES (@SONG_NAME, @SONG_PATH, @PLAYS);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@SONG_NAME", SqlDbType.VarChar, 50).Value = song.SongName;
                command.Parameters.Add("@SONG_PATH", SqlDbType.VarChar, 255).Value = song.SongPath;
                command.Parameters.Add("@PLAYS", SqlDbType.Int).Value = (object)song.Plays ?? DBNull.Value;

                connection.Open();
                object result = command.ExecuteScalar();
                song.IdSong = Convert.ToInt32(result);
            }

            return song;
        }

        public bool Update(Song song)
        {
            const string sql = @"
                UPDATE [TBL_SONG]
                SET [SONG_NAME] = @SONG_NAME,
                    [SONG_PATH] = @SONG_PATH,
                    [PLAYS] = @PLAYS
                WHERE [ID_SONG] = @ID_SONG";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@ID_SONG", SqlDbType.Int).Value = song.IdSong;
                command.Parameters.Add("@SONG_NAME", SqlDbType.VarChar, 50).Value = song.SongName;
                command.Parameters.Add("@SONG_PATH", SqlDbType.VarChar, 255).Value = song.SongPath;
                command.Parameters.Add("@PLAYS", SqlDbType.Int).Value = (object)song.Plays ?? DBNull.Value;

                connection.Open();
                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public bool Delete(int id)
        {
            const string sql = @"
                DELETE FROM [TBL_SONG]
                WHERE [ID_SONG] = @ID_SONG";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@ID_SONG", SqlDbType.Int).Value = id;

                connection.Open();
                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        private static Song MapSong(SqlDataReader reader)
        {
            int idOrdinal = reader.GetOrdinal("ID_SONG");
            int nameOrdinal = reader.GetOrdinal("SONG_NAME");
            int pathOrdinal = reader.GetOrdinal("SONG_PATH");
            int playsOrdinal = reader.GetOrdinal("PLAYS");

            return new Song
            {
                IdSong = reader.GetInt32(idOrdinal),
                SongName = reader.GetString(nameOrdinal),
                SongPath = reader.GetString(pathOrdinal),
                Plays = reader.IsDBNull(playsOrdinal) ? (int?)null : reader.GetInt32(playsOrdinal)
            };
        }
    }
}
