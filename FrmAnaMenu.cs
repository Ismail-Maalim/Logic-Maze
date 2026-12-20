using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;
using Logic_Maze;

namespace Logic_Maze
{
    public partial class FrmAnaMenu : Form
    {
        public FrmAnaMenu()
        {
            InitializeComponent();
        }

        private void FrmAnaMenu_Load(object sender, EventArgs e)
        {
            lblHosGeldin.Text = "Hoşgeldin, Oyuncu " + Database.KullaniciAdi + "!";
            kuralDosyasi();
            skorYukle(); // Grid'i doldur
        }


        public void kuralDosyasi()
        {
            string filePath = "Kurallar.txt";
            if (!File.Exists(filePath))
            {
                using(StreamWriter sw = new StreamWriter(filePath, false))
                {
                    sw.WriteLine("=== KOD KAŞİFİ: ALGORİTMA LABİRENTİ KURALLARI ===");
                    sw.WriteLine("1. Robotu yön komutlarıyla çıkış kapısına ulaştırın.");
                    sw.WriteLine("2. Duvara çarparsanız veya tuzağa düşerseniz oyun biter.");
                    sw.WriteLine("3. Yol üzerindeki altınlar +50 ekstra puan kazandırır.");
                    sw.WriteLine("4. Seviye 2'de tuzaklar aktiftir."); 
                }
            }
        }

        public void skorYukle()
        {
            using (SQLiteConnection con = new SQLiteConnection(Database.Veritabani.ConnectionString))
            {
                con.Open();
                string sql = "SELECT Seviye, Puan, HamleSayisi AS 'Hamle Sayısı' FROM Skor " +
                    "WHERE KullaniciId = @KullaniciId " +
                    "ORDER BY Puan DESC";
                SQLiteCommand cmd = new SQLiteCommand(sql, con);
                cmd.Parameters.AddWithValue("@KullaniciId", Database.KullaniciId);
                SQLiteDataAdapter da = new SQLiteDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvSonSkorlar.DataSource = dt;
            }
        }

        private void btnOyunaBasla_Click(object sender, EventArgs e)
        {
            int seviye = rbSeviye2.Checked ? 2 : 1;// Determine the selected level based on the radio button
            
            FrmOyun frmOyun = new FrmOyun(seviye); // Pass the selected level to the FrmOyun constructor
            frmOyun.Show();
            this.Hide(); // Hide the main menu form when the game starts

            MessageBox.Show("Seçilen Seviye: " + seviye, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnYeniOyun_Click(object sender, EventArgs e)
        {
            btnOyunaBasla.Enabled = true;// Enable the "Oyuna Başla" button when "Yeni Oyun" is clicked
            btnOyunaBasla.PerformClick();// 
        }

        private void btnIstatistikler_Click(object sender, EventArgs e)
        {

            FrmIstatistik istatistikForm = new FrmIstatistik();
            istatistikForm.ShowDialog();
            MessageBox.Show("Skorlar ve Grafikler formu açıldı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
        }

        private void btnKural_Click(object sender, EventArgs e)
        {
            using (StreamReader sr = new StreamReader("Kurallar.txt"))
            {
                string kurallar = sr.ReadToEnd();
                MessageBox.Show(kurallar, "Oyun Kuralları", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnCikisYap_Click(object sender, EventArgs e)
        {
            Database.KullaniciId = 0;
            Database.KullaniciAdi = null;

            frmGirisKayit girisForm = new frmGirisKayit();
            girisForm.Show();
            this.Close();
        }
    }   
}
