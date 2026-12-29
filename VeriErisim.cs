using System;
using System.Data;
using System.Data.SQLite;

namespace Logic_Maze
{
    /// <summary>
    /// All database operations are collected in one place.
    /// Forms do not write SQL; they only call this class.
    /// </summary>
    public static class VeriErisim
    {
        private static SQLiteConnection OpenConnection()
        {
            var con = new SQLiteConnection(Database.Veritabani.ConnectionString);
            con.Open();
            return con;
        }

        // ---------- User ----------

        /// <summary>If login is correct, Database.KullaniciId/Adi are filled and true is returned.</summary>
        public static bool Login(string kullaniciAdi, string sifre)
        {
            using (var con = OpenConnection())
            using (var cmd = new SQLiteCommand(
                "SELECT Id, KullaniciAdi FROM Kullanicilar WHERE KullaniciAdi=@ad AND Sifre=@sifre", con))
            {
                cmd.Parameters.AddWithValue("@ad", kullaniciAdi);
                cmd.Parameters.AddWithValue("@sifre", sifre);

                using (var dr = cmd.ExecuteReader())
                {
                    if (!dr.Read()) return false;
                    Database.KullaniciId = Convert.ToInt32(dr["Id"]);
                    Database.KullaniciAdi = dr["KullaniciAdi"].ToString();
                    return true;
                }
            }
        }

        /// <summary>Checks username and password without logging the user in or changing Database state.</summary>
        public static bool IsUserPasswordCorrect(string kullaniciAdi, string sifre)
        {
            using (var con = OpenConnection())
            using (var cmd = new SQLiteCommand(
                "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi=@ad AND Sifre=@sifre", con))
            {
                cmd.Parameters.AddWithValue("@ad", kullaniciAdi);
                cmd.Parameters.AddWithValue("@sifre", sifre);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public static bool UserExists(string kullaniciAdi)
        {
            using (var con = OpenConnection())
            using (var cmd = new SQLiteCommand(
                "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi=@ad", con))
            {
                cmd.Parameters.AddWithValue("@ad", kullaniciAdi);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public static void AddUser(string kullaniciAdi, string sifre)
        {
            using (var con = OpenConnection())
            using (var cmd = new SQLiteCommand(
                "INSERT INTO Kullanicilar (KullaniciAdi, Sifre) VALUES (@ad, @sifre)", con))
            {
                cmd.Parameters.AddWithValue("@ad", kullaniciAdi);
                cmd.Parameters.AddWithValue("@sifre", sifre);
                cmd.ExecuteNonQuery();
            }
        }

        // ---------- Score ----------

        public static void AddScore(int kullaniciId, int level, int score, int moveCount, int stars)
        {
            using (var con = OpenConnection())
            using (var cmd = new SQLiteCommand(
                "INSERT INTO Skor (KullaniciId, Seviye, Puan, HamleSayisi, Yildiz, Tarih) " +
                "VALUES (@id, @seviye, @score, @hamleSayisi, @yildiz, @tarih)", con))
            {
                cmd.Parameters.AddWithValue("@id", kullaniciId);
                cmd.Parameters.AddWithValue("@seviye", level);
                cmd.Parameters.AddWithValue("@score", score);
                cmd.Parameters.AddWithValue("@hamleSayisi", moveCount);
                cmd.Parameters.AddWithValue("@yildiz", stars);
                cmd.Parameters.AddWithValue("@tarih", DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"));
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Returns the user's scores.
        /// kronolojik = false → highest score first, true → in game order.
        /// </summary>
        public static DataTable GetScores(int kullaniciId, bool kronolojik = false)
        {
            string sql = "SELECT Id AS 'Game No', Seviye AS 'Level', Puan AS 'Score', HamleSayisi AS 'Moves', Yildiz AS 'Stars' FROM Skor " +
                         "WHERE KullaniciId=@id ORDER BY " + (kronolojik ? "Id ASC" : "Puan DESC");

            using (var con = OpenConnection())
            using (var da = new SQLiteDataAdapter(sql, con))
            {
                da.SelectCommand.Parameters.AddWithValue("@id", kullaniciId);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
