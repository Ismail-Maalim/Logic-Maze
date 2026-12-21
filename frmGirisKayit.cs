using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;
using System.IO;

namespace Logic_Maze
{
    public partial class frmGirisKayit : Form
    {
        public frmGirisKayit()
        {
            InitializeComponent();
        }

        private void frmGirisKayit_Load(object sender, EventArgs e)
        {
            //when the form loads, check if the database file exists, if not create it and prepare the tables
            Database.Veritabani.Hazirla();
        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            string kullaniciAdi = txtGirisKullaniciAdi.Text.Trim();
            string sifre = txtGirisSifre.Text.Trim();

            if (string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifreyi giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SQLiteConnection con = new SQLiteConnection(Database.Veritabani.ConnectionString))
            {
                con.Open();
                string sql = "SELECT Id, KullaniciAdi FROM Kullanicilar WHERE KullaniciAdi = @KullaniciAdi AND Sifre = @Sifre";
                SQLiteCommand cmd = new SQLiteCommand(sql, con);
                cmd.Parameters.AddWithValue("@KullaniciAdi", kullaniciAdi);
                cmd.Parameters.AddWithValue("@Sifre", sifre);

                bool girisBasarili = false;
                using (SQLiteDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        Database.KullaniciId = int.Parse(dr["Id"].ToString());
                        Database.KullaniciAdi = dr["KullaniciAdi"].ToString();
                        girisBasarili = true;
                    }
                }

                if (girisBasarili)
                {
                    FrmAnaMenu frmAnaMenu = new FrmAnaMenu();
                    frmAnaMenu.Show();
                    this.Hide();
                    MessageBox.Show("Hosgeldiniz, " + Database.KullaniciAdi + "!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Kullanıcı adı veya şifre yanlış.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }



        }



        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            string kullaniciAdi = txtKayitKullaniciAdi.Text.Trim();
            string sifre = txtKayitSifre.Text.Trim();
            string sifreTekrar = txtKayitSifreTekrar.Text.Trim();

            if(string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(sifre) || string.IsNullOrEmpty(sifreTekrar))
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (sifre != sifreTekrar)
            {
                MessageBox.Show("Şifreler eşleşmiyor.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SQLiteConnection con = new SQLiteConnection(Database.Veritabani.ConnectionString))
                {
                    con.Open();

                    var kontrol = new SQLiteCommand("SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi = @KullaniciAdi", con);
                    kontrol.Parameters.AddWithValue("@KullaniciAdi", kullaniciAdi);
                    if (Convert.ToInt32(kontrol.ExecuteScalar()) > 0)
                    {
                        MessageBox.Show("Bu kullanıcı adı zaten kullanılıyor.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string sql = "INSERT INTO Kullanicilar (KullaniciAdi, Sifre) VALUES (@KullaniciAdi, @Sifre)";
                    SQLiteCommand cmd = new SQLiteCommand(sql, con);
                    cmd.Parameters.AddWithValue("@KullaniciAdi", kullaniciAdi);
                    cmd.Parameters.AddWithValue("@Sifre", sifre);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Kayıt başarılı! Giriş yapabilirsiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtKayitKullaniciAdi.Clear();
                txtKayitSifre.Clear();
                txtKayitSifreTekrar.Clear();
                tabGirisKayit.SelectedTab = tabPage1; // Switch to the login tab after successful registration
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("Kayıt yapılamadı: " + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }





    }
}
