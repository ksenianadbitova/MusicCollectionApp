using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MusicCollectionApp
{
    public class DatabaseHelper
    {
        // Измените строку подключения на ваш сервер
        private string connectionString = "Server=DESKTOP-D4DHQ0Q;Database=MusicDB;Integrated Security=True;";

        public DatabaseHelper()
        {
            // Можно добавить проверку подключения
        }

        // Получение всех треков
        public DataTable GetTracks()
        {
            DataTable dataTable = new DataTable();

            string query = @"
                SELECT 
                    Id,
                    Artist,
                    Album,
                    TrackName,
                    Duration,
                    PlayCount,
                    CAST(Duration AS NVARCHAR(8)) + ' (' + 
                    CAST(PlayCount AS NVARCHAR(10)) + 'x)' AS TrackInfo
                FROM Tracks";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    adapter.Fill(dataTable);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке данных: " + ex.Message);
                }
            }

            return dataTable;
        }

        // Получение топ-10 треков по прослушиваниям
        public DataTable GetTop10()
        {
            DataTable dataTable = new DataTable();

            string query = @"
                SELECT TOP 10 
                    Id,
                    Artist,
                    Album,
                    TrackName,
                    Duration,
                    PlayCount
                FROM Tracks 
                ORDER BY PlayCount DESC";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    adapter.Fill(dataTable);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке топ-10: " + ex.Message);
                }
            }

            return dataTable;
        }

        // Получение плейлиста альбома
        public DataTable GetAlbumPlaylist(string album)
        {
            DataTable dataTable = new DataTable();

            string query = @"
                SELECT 
                    Id,
                    Artist,
                    Album,
                    TrackName,
                    Duration,
                    PlayCount
                FROM Tracks 
                WHERE Album = @album
                ORDER BY TrackName";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@album", album);

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dataTable);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке плейлиста: " + ex.Message);
                }
            }

            return dataTable;
        }

        // Получение общего времени коллекции
        public TimeSpan GetTotalDuration()
        {
            TimeSpan totalDuration = TimeSpan.Zero;

            string query = @"
                SELECT 
                    SUM(DATEDIFF(SECOND, '00:00:00', Duration)) AS TotalSeconds
                FROM Tracks";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand(query, connection);
                    object result = command.ExecuteScalar();

                    if (result != DBNull.Value && result != null)
                    {
                        int totalSeconds = Convert.ToInt32(result);
                        totalDuration = TimeSpan.FromSeconds(totalSeconds);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при подсчете общего времени: " + ex.Message);
                }
            }

            return totalDuration;
        }

        // Получение списка всех альбомов для ComboBox
        public DataTable GetAlbums()
        {
            DataTable dataTable = new DataTable();

            string query = "SELECT DISTINCT Album FROM Tracks ORDER BY Album";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    adapter.Fill(dataTable);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке альбомов: " + ex.Message);
                }
            }

            return dataTable;
        }
    }
}