using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic_Maze
{
    public class Database
    {
        public static int KullaniciId { get; set; }
        public static string KullaniciAdi { get; set; }

        public static class Veritabani
        {
            public static string ConnectionString = "Data Source=logic_maze.db";
           
            public static void Initialize()
            {
                if(!File.Exists("logic_maze.db"))
                {
                    SQLiteConnection.CreateFile("logic_maze.db");
                
                }

                using( SQLiteConnection connection = new SQLiteConnection(ConnectionString) )
                {
                    connection.Open();
                    string sqlKullanici = @"
                        CREATE TABLE IF NOT EXISTS Kullanicilar (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            KullaniciAdi TEXT NOT NULL,
                            Sifre TEXT NOT NULL
                        );";
                    string sqlSkor = @"
                        CREATE TABLE IF NOT EXISTS Skor (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            KullaniciId INTEGER NOT NULL,
                            Seviye INTEGER NOT NULL, 
                            Puan INTEGER NOT NULL,
                            HamleSayisi INTEGER NOT NULL,
                            Yildiz INTEGER NOT NULL DEFAULT 0,
                            Tarih DATETIME DEFAULT CURRENT_TIMESTAMP,
                            FOREIGN KEY (KullaniciId) REFERENCES Kullanicilar(Id)
                        );";
                    using( SQLiteCommand cmd = new SQLiteCommand(sqlKullanici, connection) )
                    {
                        cmd.ExecuteNonQuery();
                    }
                    using( SQLiteCommand cmd = new SQLiteCommand(sqlSkor, connection) )
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }


        }
    }
}
