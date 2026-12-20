using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Logic_Maze
{
    public partial class FrmOyun : Form
    {
        private int aktifSeviye;
        private int puan = 0;
        private int robotSatir = 5;
        private int robotSutun = 1;
        private int robotYon = 0; // 0: yukarı, 1: sağ, 2: aşağı, 3: sol
        private int adimIndex = 0;

        private Panel[,] hucre = new Panel[8, 8];
        private int[,] harita = new int[8, 8];

        //0 : Yol, 1: Duvar, 2 : Altın, 4: tuzak 9 : Çıkış
        private readonly int[,] seviye1 = new int[8, 8]
        {
            { 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 0, 0, 2, 1, 0, 9, 1 },
            { 1, 1, 1, 0, 1, 0, 1, 1 },
            { 1, 0, 0, 2, 0, 0, 1, 1 },
            { 1, 0, 1, 1, 1, 2, 0, 1 },
            { 1, 0, 0, 2, 0, 0, 0, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1 }
        };

        private readonly int[,] seviye2 = new int[8, 8]
        {
            { 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 0, 0, 2, 1, 0, 9, 1 },
            { 1, 4, 4, 0, 1, 0, 4, 1 },
            { 1, 0, 0, 2, 0, 0, 4, 1 },
            { 1, 0, 4, 4, 4, 2, 0, 1 },
            { 1, 0, 0, 2, 0, 4, 4, 1 },
            { 1, 4, 4, 4, 4, 4, 4 ,1 },
            { 1 ,1 ,1 ,1 ,1 ,1 ,1 ,1 }
        };

        public FrmOyun(int baslangicSeviyesi)
        {
            InitializeComponent();
            aktifSeviye = baslangicSeviyesi;
        }

        private void FrmOyun_Load(object sender, EventArgs e)
        {
            haritaKur();
            bolumYukle(aktifSeviye);
        }

        public void haritaKur()
        {
            pnlLabirent.Controls.Clear();
            int hBoyut = 50; // hücre boyutu

            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    Panel p = new Panel();
                    p.Size = new Size(hBoyut - 1, hBoyut - 1);
                    p.Location = new Point(c * hBoyut, r * hBoyut);
                    p.BorderStyle = BorderStyle.FixedSingle;
                    pnlLabirent.Controls.Add(p);
                    hucre[r, c] = p;
                }
            }
        }

        public void bolumYukle(int seviye)
        {
            aktifSeviye = seviye;
            int[,] kaynak = (seviye == 1) ? seviye1 : seviye2;
            Array.Copy(kaynak, harita, kaynak.Length); // harita dizisine kopyala
            // Array.Clear kaldırıldı — seviye1/seviye2 readonly referans, Clear içeriği siler
            robotSatir = 5;
            robotSutun = 1;
            robotYon = 1; // sağa dönük başlar
              
            haritaGorsel();
            bilgiGuncelle();
        }

        public void haritaGorsel()
        {
            string resource = Path.Combine(Application.StartupPath, "Resources");
            string[] yonler = { "▲", "▶", "▼", "◀" };

            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    Panel p = hucre[r, c];
                    p.Controls.Clear();
                    p.BackgroundImage = null;

                    int hTipi = harita[r, c];
                    
                    if(hTipi == 1)
                    {
                        string path = Path.Combine(resource, "duvar.png");
                        if(File.Exists(path))
                            p.BackgroundImage = Image.FromFile(path);
                        else
                            p.BackColor = Color.Gray;
                    }
                    else if (hTipi == 2)
                    {
                        string path = Path.Combine(resource, "altin.png");
                        if(File.Exists(path))
                            p.BackgroundImage = Image.FromFile(path);
                        else
                            p.BackColor = Color.Yellow;
                    }
                    else if (hTipi == 4)
                    {
                        string path = Path.Combine(resource, "tuzak.png");
                        if(File.Exists(path))
                            p.BackgroundImage = Image.FromFile(path);
                        else
                            p.BackColor = Color.Red;
                    }
                    else if (hTipi == 9)
                    {
                        string path = Path.Combine(resource, "cikis.png");
                        if (File.Exists(path))
                            p.BackgroundImage = Image.FromFile(path);
                        else
                            p.BackColor = Color.LimeGreen;
                    }
                    else
                    {
                        p.BackColor = Color.White;
                    }

                    if (r == robotSatir && c == robotSutun)
                    {
                        string path = Path.Combine(resource, "robot.png");
                        if (File.Exists(path))
                            p.BackgroundImage = Image.FromFile(path);
                        else
                            p.BackColor = Color.Blue;

                        Label lblYon = new Label();
                        lblYon.Text = yonler[robotYon];
                        lblYon.Font = new Font("Arial", 24, FontStyle.Bold);
                        lblYon.Dock = DockStyle.Fill;
                        lblYon.TextAlign = ContentAlignment.MiddleCenter;
                        p.Controls.Add(lblYon);
                    }
                }
            }
        }


        public void bilgiGuncelle()
        {
            lblBilgi.Text = $"Oyuncu: {Database.KullaniciAdi}| Seviye: {aktifSeviye} | Puan: {puan}";
        }

        // Butonlar ile komut ekleme
        private void btnIleri_Click(object sender, EventArgs e)
        {
            lstKomutlar.Items.Add("ILERI");
        }

        private void btnSolaDon_Click(object sender, EventArgs e)
        {
            lstKomutlar.Items.Add("SOLA DÖN");
        }

        private void btnSagDon_Click(object sender, EventArgs e)
        {
            lstKomutlar.Items.Add("SAĞA DÖN");
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            lstKomutlar.Items.Clear();
        }

        private void btnCalistir_Click(object sender, EventArgs e)
        {
            if(lstKomutlar.Items.Count == 0)
            {
                MessageBox.Show("Lütfen önce komut ekleyin.");
                return;
            }
            adimIndex = 0;
            tmrYurutucu.Start();
        }

        private void tmrYurutucu_Tick(object sender, EventArgs e)
        {
            this.Text = "Adim:" + adimIndex;
            if(adimIndex >= lstKomutlar.Items.Count)
            {
                tmrYurutucu.Stop();
                MessageBox.Show("Tüm komutlar yürütüldü.","Bilgi");
                bolumYukle(aktifSeviye); // Seviye yeniden yüklenir
                return;
            }
            lstKomutlar.SelectedIndex = adimIndex;// secilen komut seçili hale gelir
            string komut = lstKomutlar.Items[adimIndex].ToString();
            adimIndex++;// sonraki komut için index artırılır

            if(komut == "SAĞA DÖN") robotYon = (robotYon + 1) % 4; // +1 mod 4
            else if (komut == "SOLA DÖN") robotYon = (robotYon + 3) % 4; // -1 mod 4
            else if (komut == "ILERI")
            {
                int yeniSatir = robotSatir;
                int yeniSutun = robotSutun;
                if (robotYon == 0) yeniSatir--; // yukarı
                else if (robotYon == 1) yeniSutun++; // sağ
                else if (robotYon == 2) yeniSatir++; // aşağı
                else if (robotYon == 3) yeniSutun--; // sol

                // Sınır kontrolü — dizi dışına çıkmasın
                if (yeniSatir < 0 || yeniSatir >= 8 || yeniSutun < 0 || yeniSutun >= 8)
                {
                    tmrYurutucu.Stop();
                    MessageBox.Show("Harita dışına çıktınız! Bölüm sıfırlandı.", "Sınır Dışı");
                    bolumYukle(aktifSeviye);
                    return;
                }

                int hedef = harita[yeniSatir, yeniSutun];

                if(hedef == 1) // Duvar
                {
                    tmrYurutucu.Stop();
                    MessageBox.Show("Duvara çarptınız!  Bolum sifirlandi.", "Çarpışma");
                    bolumYukle(aktifSeviye);
                    return;
                }
                if(hedef == 4)// Tuzak
                {
                    tmrYurutucu.Stop();
                    MessageBox.Show("Tuzaga düştünüz! Bolum sifirlandi.", "Tuzak");
                    bolumYukle(aktifSeviye);
                    return;
                }

                robotSatir = yeniSatir;
                robotSutun = yeniSutun;

                if(hedef == 2) // Altın
                {
                    puan += 50;
                    harita[robotSatir, robotSutun] = 0;
                }
                else if (hedef == 9) // Çıkış
                {
                    tmrYurutucu.Stop();
                    puan += 100;
                    haritaGorsel();
                    bilgiGuncelle();
                    skorKaydet();
                    
                    if(aktifSeviye == 1)
                    {
                        MessageBox.Show("Tebrikler! 2. seviyeye geçiyorsunuz.", "Seviye Tamamlandı");
                        lstKomutlar.Items.Clear();
                        bolumYukle(2);
                    }
                    else
                    {
                        MessageBox.Show($"Tebrikler! Tüm oyunu bitirdiniz!\n Puanınız: {puan}" , "Oyun Tamamlandı"); 
                       // btnAnaMenu.PerformClick();
                       // bolumYukle(1); // Başlangıç seviyesine dön
                    }
                    return;
                }
            }

            haritaGorsel();
            bilgiGuncelle();
        }


        private void skorKaydet()
        {
            using (SQLiteConnection con  = new SQLiteConnection(Database.Veritabani.ConnectionString))
            {
                con.Open();
                string sql = "INSERT INTO Skor (KullaniciId, Seviye, Puan, HamleSayisi, Tarih) " +
                    "VALUES (@KullaniciId, @Seviye, @Puan, @HamleSayisi, @Tarih)";
                using (var cmd = new SQLiteCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@KullaniciId", Database.KullaniciId);
                    cmd.Parameters.AddWithValue("@Seviye", aktifSeviye);
                    cmd.Parameters.AddWithValue("@Puan", puan);
                    cmd.Parameters.AddWithValue("@HamleSayisi", adimIndex);
                    cmd.Parameters.AddWithValue("@Tarih", DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"));
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            using (StreamWriter sw = new StreamWriter("komutlar.txt", false))
            {
                foreach (var item in lstKomutlar.Items)
                    sw.WriteLine(item.ToString());
            }
            MessageBox.Show("Komutlar kaydedildi.", "Kaydedildi");
        }

        private void btnYukle_Click(object sender, EventArgs e)
        {
            if(!File.Exists("komutlar.txt"))
            {
                MessageBox.Show("Komut dosyası bulunamadı.", "Hata");
                return;
            }   
            lstKomutlar.Items.Clear();// önce temizle
            using (StreamReader sr = new StreamReader("komutlar.txt"))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    lstKomutlar.Items.Add(line);
                }
            }
            bilgiGuncelle();
            MessageBox.Show("Komutlar başarıyla yüklendi.", "Yüklendi");
        }

        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            tmrYurutucu.Stop();

            FrmAnaMenu menu = new FrmAnaMenu();
            menu.Show();
            this.Hide();
            this.Close();
        }

        

        private void btnGeriAl_Click(object sender, EventArgs e)
        {
            if (lstKomutlar.Items.Count > 0)
            {
                lstKomutlar.Items.RemoveAt(lstKomutlar.Items.Count - 1);
                bilgiGuncelle();
            }
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        // MENÜSTRIP: KODU ÇALIŞTIR
        private void mnuCalistir_Click(object sender, EventArgs e)
        {
            if (lstKomutlar.Items.Count == 0)
            {
                MessageBox.Show("Lütfen önce komut ekleyin.");
                return;
            }
            adimIndex = 0;
            tmrYurutucu.Start();
        }

        // MENÜSTRIP: YENİ LABİRENT (seviyeyi sıfırlayarak yeniden yükle)
        private void mnuYeniLabirent_Click(object sender, EventArgs e)
        {
            bolumYukle(aktifSeviye);
        }

        // MENÜSTRIP: TEMİZLE
        private void mnuTemizle_Click(object sender, EventArgs e)
        {
            lstKomutlar.Items.Clear();
            bilgiGuncelle();
        }

        // MENÜSTRIP: ANA MENÜYE DÖN
        private void mnuAnaMenu_Click(object sender, EventArgs e)
        {
            tmrYurutucu.Stop();
            FrmAnaMenu menu = new FrmAnaMenu();
            menu.Show();
            this.Hide();
            this.Close();
        }

        // MENÜSTRIP: DOSYAYA KAYDET
        private void mnuKaydet_Click(object sender, EventArgs e)
        {
            using (StreamWriter sw = new StreamWriter("komutlar.txt", false))
            {
                foreach (var item in lstKomutlar.Items)
                    sw.WriteLine(item.ToString());
            }
            MessageBox.Show("Komutlar kaydedildi.", "Kaydedildi");
        }

        // MENÜSTRIP: DOSYADAN YÜKLE
        private void mnuYukle_Click(object sender, EventArgs e)
        {
            if (!File.Exists("komutlar.txt"))
            {
                MessageBox.Show("Komut dosyası bulunamadı.", "Hata");
                return;
            }
            lstKomutlar.Items.Clear();
            using (StreamReader sr = new StreamReader("komutlar.txt"))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                    lstKomutlar.Items.Add(line);
            }
            bilgiGuncelle();
            MessageBox.Show("Komutlar başarıyla yüklendi.", "Yüklendi");
        }

        // MENÜSTRIP: NASIL OYNANIR?
        private void mnuNasilOynanir_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "1. Robotu İleri, Sola Dön ve Sağa Dön komutlarıyla çıkış kapısına yönlendirin.\n" +
                "2. Yanlış komut eklediyseniz TEMİZLE ile baştan başlayın.\n" +
                "3. Komut dizisini tamamlayınca 'KODU ÇALIŞTIR' butonuna basın.\n" +
                "4. Altınlar +50 Puan, çıkış kapısı +100 Puan kazandırır.\n" +
                "5. Duvarlara veya tuzaklara çarpmamaya dikkat edin!",
                "Nasıl Oynanır?", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
