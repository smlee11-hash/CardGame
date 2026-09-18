using MySqlConnector;
using System.Text.Json;

namespace CardGame
{
    internal class GameRecordRepository
    {
        private string LoadConnectionString()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "recordsettings.json");
            string jsonText = File.ReadAllText(path);


            using (JsonDocument document = JsonDocument.Parse(jsonText))
            {
                JsonElement root = document.RootElement;
                JsonElement connectionStrings =
                root.GetProperty("ConnectionStrings");

                JsonElement recordDb =
                    connectionStrings.GetProperty("RecordDb");

                string value = recordDb.GetString();

                if (value == null)
                    return "";

                return value;
            }
        }
        public void SaveRecord(GameRecord record)
        {
            string connectionString = LoadConnectionString();
            if (connectionString == "")
            {
                MessageBox.Show("DB 연결 문자열을 읽지 못했습니다.");
                return;
            }
            string sql =
                "INSERT INTO record (nickname , difficulty, playtime) " +
                "VALUES (@nickname, @difficulty, @playtime) " +
                "ON DUPLICATE KEY UPDATE " +
                "played_at = IF(VALUES(playtime) < playtime, CURRENT_TIMESTAMP,played_at), " +
                "playtime = LEAST(playtime, VALUES(playtime));";


            try
            {
                using (MySqlConnection connection =
                    new MySqlConnection(connectionString))
                {
                    connection.Open();

                    using (MySqlCommand command = new MySqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@nickname", record.NickName);

                        command.Parameters.AddWithValue(
                            "@difficulty", record.Difficulty);

                        command.Parameters.AddWithValue(
                            "@playtime", record.PlayTime);

                        int affectedRows = command.ExecuteNonQuery();

                        if (affectedRows > 0)
                            MessageBox.Show("기록 저장 성공");
                        else
                            MessageBox.Show("현재 기록: " + record.PlayTime.ToString() + "초\n" +
                                "기존 최고 기록보다 빠르지 않아 유지됩니다.");

                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("DB  기록 저장 실패\n" + ex.Message);
            }
        }



        public List<GameRecord> GetAllRecords()
        {
            List<GameRecord> records =
                new List<GameRecord>();

            string connectionString =
                LoadConnectionString();

            if (connectionString == "")
            {
                MessageBox.Show(
                    "DB 연결 문자열을 읽지 못했습니다.");

                return records;
            }

            string sql =
                "SELECT id, nickname, difficulty, playtime, played_at " +
                "FROM record;";

            try
            {
                using (MySqlConnection connection =
                    new MySqlConnection(connectionString))
                {
                    connection.Open();

                    using (MySqlCommand command =
                        new MySqlCommand(sql, connection))
                    {
                        using (MySqlDataReader reader =
                            command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                GameRecord record =
                                    new GameRecord();

                                record.Id =
                                    reader.GetInt32(0);

                                record.NickName =
                                    reader.GetString(1);

                                record.Difficulty =
                                    reader.GetString(2);

                                record.PlayTime =
                                    reader.GetInt32(3);

                                record.PlayedAt =
                                    reader.GetDateTime(4);

                                records.Add(record);
                            }
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "DB 기록 조회 실패\n" + ex.Message);
            }

            return records;

        }

        public bool DeleteAllRecords()
        {
            string connectionString = LoadConnectionString();

            if (connectionString == "")
            {
                MessageBox.Show("DB 연결 문자열을 읽지 못했습니다.");
                return false;
            }

            const string sql = "DELETE FROM record;";

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    using (MySqlCommand command = new MySqlCommand(sql, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }

                return true;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("DB 기록 초기화 실패\n" + ex.Message);
                return false;
            }
        }

    }
}
