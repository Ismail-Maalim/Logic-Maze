using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Logic_Maze
{
    public partial class FrmOyun : Form
    {
        private const string ILERI = "ILERI", SOL = "SOLA DÖN", SAG = "SAĞA DÖN";
        private const string TEKRAR = "TEKRARLA ", SON = "TEKRAR SONU";
        private const int AZAMI_ADIM = 500;

        private int aktifSeviye;
        private int puan, bolumBasiPuan;
        private int robotSatir, robotSutun, robotYon;
        private int adimIndex;
        private int hedefKomut, kalanAltin;
        private bool oyunBitti;

        private List<int> adimlar;

        private readonly Panel[,] hucre = new Panel[8, 8];
        private readonly char[,] harita = new char[8, 8];
        private Image duvarResmi, altinResmi, tuzakResmi, cikisResmi, robotResmi;
        private Label lblYon;

        private Button btnTekrarla, btnTekrarSonu, btnCalistir, btnAdim, btnDurdur;
        private NumericUpDown nudTekrar;
        private TrackBar trkHiz;

        public FrmOyun(int baslangicSeviyesi)
        {
            InitializeComponent();
            aktifSeviye = baslangicSeviyesi;
            kontrolleriOlustur();
        }

        private void FrmOyun_Load(object sender, EventArgs e)
        {
            resimleriYukle();
            haritaKur();
            bolumYukle(aktifSeviye);
        }

        // ---------- Arayüz ----------

        private void kontrolleriOlustur()
        {
            btnTekrarla  = dugme("Tekrarla",    765, 305, 104, () => komutEkle(TEKRAR + nudTekrar.Value));
            nudTekrar    = new NumericUpDown { Minimum = 2, Maximum = 9, Value = 3, Location = new Point(878, 309), Width = 60 };
            btnTekrarSonu = dugme("Tekrar Sonu", 945, 305, 129, () => komutEkle(SON));
            btnCalistir  = dugme("Çalıştır",    765, 345, 104, calistir);
            btnAdim      = dugme("Adım",        878, 345,  95, adimCalistir);
            btnDurdur    = dugme("Durdur",      980, 345,  94, () => bolumYukle(aktifSeviye));

            var lblHiz = new Label { Text = "Hız:", AutoSize = true, Location = new Point(765, 395) };
            trkHiz = new TrackBar { Minimum = 1, Maximum = 5, Value = 3, Location = new Point(810, 390), Width = 264 };
            trkHiz.ValueChanged += (s, e2) => hizAyarla();

            Controls.AddRange(new Control[] { nudTekrar, lblHiz, trkHiz });
            hizAyarla();
        }

        private Button dugme(string yazi, int x, int y, int genislik, Action tikla)
        {
            var b = new Button { Text = yazi, Location = new Point(x, y), Size = new Size(genislik, 30) };
            b.Click += (s, e) => tikla();
            Controls.Add(b);
            return b;
        }

        private void hizAyarla()
        {
            int[] sureler = { 1000, 750, 500, 300, 150 };
            tmrYurutucu.Interval = sureler[trkHiz.Value - 1];
        }

        private void kontrolleriAyarla()
        {
            bool programVar = adimlar != null;
            bool duzenle = !programVar && !oyunBitti;
            foreach (Control k in new Control[] { btnIleri, btnSolaDon, btnSagDon, btnTemizle, btnGeriAl,
                                                  btnTekrarla, btnTekrarSonu, nudTekrar })
                k.Enabled = duzenle;
            mnuTemizle.Enabled = mnuKaydet.Enabled = mnuYukle.Enabled = duzenle;
            btnCalistir.Enabled = mnuCalistir.Enabled = btnAdim.Enabled = !tmrYurutucu.Enabled && !oyunBitti;
            btnDurdur.Enabled = programVar;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (!nudTekrar.ContainsFocus && !trkHiz.ContainsFocus)
            {
                Button b = null;
                if      (keyData == Keys.Up)                    b = btnIleri;
                else if (keyData == Keys.Left)                  b = btnSolaDon;
                else if (keyData == Keys.Right)                 b = btnSagDon;
                else if (keyData == Keys.Delete || keyData == Keys.Back) b = btnGeriAl;
                else if (keyData == Keys.F5)                   b = btnCalistir;
                else if (keyData == Keys.F10)                  b = btnAdim;

                if (b != null) { b.PerformClick(); return true; }
                if (keyData == Keys.Escape) { lstKomutlar.ClearSelected(); return true; }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // ---------- Bölüm ve çizim ----------

        private static string bolumYolu(int seviye) =>
            Path.Combine(Application.StartupPath, "Bolumler", "bolum" + seviye + ".txt");

        public void haritaKur()
        {
            pnlLabirent.Controls.Clear();
            const int boyut = 48;
            for (int r = 0; r < 8; r++)
                for (int c = 0; c < 8; c++)
                {
                    hucre[r, c] = new Panel
                    {
                        Size = new Size(boyut - 1, boyut - 1),
                        Location = new Point(c * boyut, r * boyut),
                        BorderStyle = BorderStyle.FixedSingle,
                        BackgroundImageLayout = ImageLayout.Stretch
                    };
                    pnlLabirent.Controls.Add(hucre[r, c]);
                }
        }

        public void bolumYukle(int seviye)
        {
            tmrYurutucu.Stop();
            adimlar = null;
            oyunBitti = false;
            aktifSeviye = seviye;
            puan = bolumBasiPuan;

            string yol = bolumYolu(seviye);
            if (!File.Exists(yol))
            {
                MessageBox.Show("Bölüm dosyası bulunamadı: " + yol, "Hata");
                return;
            }

            string[] satirlar = File.ReadAllLines(yol);
            hedefKomut = int.Parse(satirlar[0].Split('=')[1]);
            kalanAltin = 0;

            for (int r = 0; r < 8; r++)
                for (int c = 0; c < 8; c++)
                {
                    char h = satirlar[r + 1][c];
                    if (h == 'R') { robotSatir = r; robotSutun = c; h = '.'; }
                    if (h == 'A') kalanAltin++;
                    harita[r, c] = h;
                }
            robotYon = 1;

            haritaGorsel();
            bilgiGuncelle();
            kontrolleriAyarla();
        }

        private void resimleriYukle()
        {
            duvarResmi = resimOku("duvar.png");
            altinResmi = resimOku("altin.png");
            tuzakResmi = resimOku("tuzak.png");
            cikisResmi = resimOku("cikis.png");
            robotResmi = resimOku("robot.png");

            lblYon = new Label
            {
                Font = new Font("Arial", 24, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
        }

        private Image resimOku(string ad)
        {
            string path = Path.Combine(Application.StartupPath, "Resource", ad);
            return File.Exists(path) ? Image.FromFile(path) : null;
        }

        private void hucreBoya(Panel p, Image resim, Color yedekRenk)
        {
            p.BackColor = resim == null ? yedekRenk : Color.White;
            p.BackgroundImage = resim;
        }

        public void haritaGorsel()
        {
            string[] yonler = { "▲", "▶", "▼", "◀" };
            for (int r = 0; r < 8; r++)
                for (int c = 0; c < 8; c++)
                {
                    Panel p = hucre[r, c];
                    p.Controls.Clear();
                    char h = harita[r, c];

                    if (r == robotSatir && c == robotSutun)
                    {
                        hucreBoya(p, robotResmi, Color.Blue);
                        lblYon.Text = yonler[robotYon];
                        p.Controls.Add(lblYon);
                    }
                    else if (h == '#') hucreBoya(p, duvarResmi, Color.Gray);
                    else if (h == 'A') hucreBoya(p, altinResmi, Color.Yellow);
                    else if (h == 'T') hucreBoya(p, tuzakResmi, Color.Red);
                    else if (h == 'C') hucreBoya(p, cikisResmi, Color.LimeGreen);
                    else hucreBoya(p, null, Color.White);
                }
        }

        public void bilgiGuncelle()
        {
            lblBilgi.Text = $"Oyuncu: {Database.KullaniciAdi} | Seviye: {aktifSeviye} | Puan: {puan} | Hedef: {hedefKomut} komut";
        }

        // ---------- Komut listesi ----------

        private void komutEkle(string komut)
        {
            int secili = lstKomutlar.SelectedIndex;
            int yer = secili < 0 ? lstKomutlar.Items.Count : secili + 1;
            lstKomutlar.Items.Insert(yer, komut);
            if (secili >= 0) lstKomutlar.SelectedIndex = yer;
        }

        private void btnIleri_Click(object sender, EventArgs e)   => komutEkle(ILERI);
        private void btnSolaDon_Click(object sender, EventArgs e)  => komutEkle(SOL);
        private void btnSagDon_Click(object sender, EventArgs e)   => komutEkle(SAG);
        private void btnTemizle_Click(object sender, EventArgs e)  => lstKomutlar.Items.Clear();
        private void mnuTemizle_Click(object sender, EventArgs e)  => lstKomutlar.Items.Clear();

        private void btnGeriAl_Click(object sender, EventArgs e)
        {
            int secili = lstKomutlar.SelectedIndex;
            int yer = secili < 0 ? lstKomutlar.Items.Count - 1 : secili;
            if (yer < 0) return;
            lstKomutlar.Items.RemoveAt(yer);
            if (secili >= 0) lstKomutlar.SelectedIndex = Math.Min(yer, lstKomutlar.Items.Count - 1);
        }

        // ---------- Çalıştırma ----------

        private int blokAc(int i, List<int> sonuc, int derinlik)
        {
            while (i < lstKomutlar.Items.Count)
            {
                string komut = lstKomutlar.Items[i].ToString();
                if (komut == SON)
                {
                    if (derinlik == 0) throw new FormatException("Fazladan TEKRAR SONU var.");
                    return i;
                }
                if (komut.StartsWith(TEKRAR))
                {
                    if (derinlik >= 3) throw new FormatException("En fazla 3 iç içe tekrar olabilir.");
                    int kez = int.Parse(komut.Substring(TEKRAR.Length));
                    int son = i;
                    for (int k = 0; k < kez; k++)
                        son = blokAc(i + 1, sonuc, derinlik + 1);
                    i = son;
                }
                else
                {
                    sonuc.Add(i);
                }
                if (sonuc.Count > AZAMI_ADIM) throw new FormatException("Program çok uzun.");
                i++;
            }
            if (derinlik > 0) throw new FormatException("TEKRAR SONU eksik.");
            return i;
        }

        private bool programHazirla()
        {
            if (adimlar != null) return true;
            var liste = new List<int>();
            try { blokAc(0, liste, 0); }
            catch (FormatException ex) { MessageBox.Show(ex.Message, "Hata"); return false; }
            if (liste.Count == 0) { MessageBox.Show("Lütfen önce komut ekleyin."); return false; }
            adimlar = liste;
            adimIndex = 0;
            return true;
        }

        private void calistir()
        {
            if (oyunBitti || !programHazirla()) return;
            tmrYurutucu.Start();
            kontrolleriAyarla();
        }

        private void adimCalistir()
        {
            if (oyunBitti || tmrYurutucu.Enabled || !programHazirla()) return;
            kontrolleriAyarla();
            birAdim();
        }

        private void mnuCalistir_Click(object sender, EventArgs e) => calistir();
        private void tmrYurutucu_Tick(object sender, EventArgs e)  => birAdim();

        private void birAdim()
        {
            int satir = adimlar[adimIndex++];
            lstKomutlar.SelectedIndex = satir;
            string komut = lstKomutlar.Items[satir].ToString();

            if      (komut == SAG)   robotYon = (robotYon + 1) % 4;
            else if (komut == SOL)   robotYon = (robotYon + 3) % 4;
            else if (komut == ILERI)
            {
                int r = robotSatir + (robotYon == 0 ? -1 : robotYon == 2 ? 1 : 0);
                int c = robotSutun + (robotYon == 1 ?  1 : robotYon == 3 ? -1 : 0);

                if (r < 0 || r >= 8 || c < 0 || c >= 8 || harita[r, c] == '#')
                {
                    basarisiz("Duvara çarptınız!"); return;
                }
                if (harita[r, c] == 'T')
                {
                    basarisiz("Tuzağa düştünüz!"); return;
                }

                robotSatir = r; robotSutun = c;

                if (harita[r, c] == 'A') { puan += 50; kalanAltin--; harita[r, c] = '.'; }
                else if (harita[r, c] == 'C') { bolumTamamlandi(); return; }
            }

            haritaGorsel();
            bilgiGuncelle();

            if (adimIndex >= adimlar.Count)
                basarisiz("Komutlar bitti ama çıkışa ulaşamadınız.");
        }

        private void basarisiz(string mesaj)
        {
            tmrYurutucu.Stop();
            int satir = lstKomutlar.SelectedIndex;
            MessageBox.Show($"{mesaj}\nHata satırı: {satir + 1}", "Tekrar Deneyin");
            bolumYukle(aktifSeviye);
        }

        private void bolumTamamlandi()
        {
            tmrYurutucu.Stop();
            puan += 100;
            haritaGorsel();
            bilgiGuncelle();
            skorKaydet();

            int komutSayisi = lstKomutlar.Items.Cast<object>().Count(k => k.ToString() != SON);
            int yildiz = 1 + (kalanAltin == 0 ? 1 : 0) + (komutSayisi <= hedefKomut ? 1 : 0);
            string sonuc = new string('★', yildiz) + new string('☆', 3 - yildiz) +
                           $"\nKomut: {komutSayisi} / Hedef: {hedefKomut}\nKalan altın: {kalanAltin}";

            if (File.Exists(bolumYolu(aktifSeviye + 1)))
            {
                MessageBox.Show(sonuc, "Seviye Tamamlandı");
                lstKomutlar.Items.Clear();
                bolumBasiPuan = puan;
                bolumYukle(aktifSeviye + 1);
            }
            else
            {
                adimlar = null;
                oyunBitti = true;
                kontrolleriAyarla();
                MessageBox.Show($"{sonuc}\nPuanınız: {puan}", "Oyun Tamamlandı");
            }
        }

        private void skorKaydet()
        {
            using (var con = new SQLiteConnection(Database.Veritabani.ConnectionString))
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

        // ---------- Menü ----------

        private void mnuKaydet_Click(object sender, EventArgs e)
        {
            File.WriteAllLines("komutlar.txt", lstKomutlar.Items.Cast<object>().Select(k => k.ToString()));
            MessageBox.Show("Komutlar kaydedildi.", "Kaydedildi");
        }

        private void mnuYukle_Click(object sender, EventArgs e)
        {
            if (!File.Exists("komutlar.txt")) { MessageBox.Show("Komut dosyası bulunamadı.", "Hata"); return; }
            lstKomutlar.Items.Clear();
            foreach (string s in File.ReadAllLines("komutlar.txt"))
            {
                bool tekrar = s.StartsWith(TEKRAR) && int.TryParse(s.Substring(TEKRAR.Length), out int n) && n >= 2 && n <= 9;
                if (s == ILERI || s == SOL || s == SAG || s == SON || tekrar)
                    lstKomutlar.Items.Add(s);
            }
        }

        private void mnuYeniLabirent_Click(object sender, EventArgs e) => bolumYukle(aktifSeviye);

        private void mnuAnaMenu_Click(object sender, EventArgs e)
        {
            tmrYurutucu.Stop();
            new FrmAnaMenu().Show();
            Close();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e) { }

        private void mnuNasilOynanir_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Robotu çıkışa ulaştırın.\n\n" +
                "Döngü: Tekrarla, komutlar, Tekrar Sonu.\n" +
                "Yıldızlar: çıkış, tüm altınlar, hedef komut sayısı.\n\n" +
                "Tuşlar: ↑ ileri, <- -> dön, Delete sil, Esc seçimi kaldır,\n" +
                "F5 çalıştır, F10 adım adım.",
                "Nasıl Oynanır?", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
