using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Logic_Maze
{
    public partial class FrmOyun : Form
    {
        private const string ILERI = "FORWARD", SOL = "TURN LEFT", SAG = "TURN RIGHT";
        private const string YUKARI = "TURN UP", ASAGI = "TURN DOWN";
        private const string TEKRAR = "REPEAT ", SON = "END REPEAT";
        private const int AZAMI_ADIM = 500;
        private const int BOYUT = 10;

        private int aktifSeviye;
        private int puan, bolumBasiPuan;
        private int robotSatir, robotSutun, robotYon;
        private int adimIndex;
        private int kalanAltin;
        private bool oyunBitti;

        private List<int> adimlar;
        private readonly Stack<KeyValuePair<int, string>> redoStack = new Stack<KeyValuePair<int, string>>();

        private readonly Panel[,] hucre = new Panel[BOYUT, BOYUT];
        private readonly char[,] harita = new char[BOYUT, BOYUT];
        private Image duvarResmi, altinResmi, tuzakResmi, cikisResmi, robotResmi;

        public FrmOyun(int baslangicSeviyesi)
        {
            InitializeComponent();
            WindowState = FormWindowState.Maximized;
            aktifSeviye = baslangicSeviyesi;
            FormClosed += (s, e) => Application.Exit();
        }

        private void FrmOyun_Load(object sender, EventArgs e)
        {
            LoadImages();
            BuildGrid();
            SetSpeed();
            LoadLevel(aktifSeviye);
        }

        // ---------- UI ----------

        private void SetSpeed()
        {
            int[] sureler = { 1000, 750, 500, 300, 150 };
            tmrYurutucu.Interval = sureler[trk_hiz.Value - 1];
            lblHiz.Text = $"Speed: {trk_hiz.Value} / {trk_hiz.Maximum}";
        }

        private void trkSpeed_ValueChanged(object sender, EventArgs e) => SetSpeed();
        private void btnStep_Click(object sender, EventArgs e) => RunSingleStep();
        private void btnStop_Click(object sender, EventArgs e) => LoadLevel(aktifSeviye);

        private void UpdateControls()
        {
            bool programVar = adimlar != null;
            bool duzenle = !programVar && !oyunBitti;
            foreach (Control k in new Control[] { btnIleri, btnSolaDon, btnSagDon, btnUp, btnDown, btnGeriAl, btnRepeat, btnEndRepeat })
                k.Enabled = duzenle;
            mnuTemizle.Enabled = mnuKaydet.Enabled = mnuYukle.Enabled = duzenle;
            mnuCalistir.Enabled = btnAdim.Enabled = !tmrYurutucu.Enabled && !oyunBitti;
            btn_durdur.Enabled = programVar;
            btnRedo.Enabled = duzenle && redoStack.Count > 0;
            btnRemove.Enabled = duzenle && lstKomutlar.SelectedIndex >= 0;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F5)
            {
                if (mnuCalistir.Enabled) RunProgram();
                return true;
            }
            if (!trk_hiz.ContainsFocus)
            {
                Button b = null;
                if      (keyData == Keys.Up)                             b = btnIleri;
                else if (keyData == Keys.Left)                           b = btnSolaDon;
                else if (keyData == Keys.Right)                          b = btnSagDon;
                else if (keyData == Keys.Delete || keyData == Keys.Back) b = btnGeriAl;
                else if (keyData == Keys.F10)                            b = btnAdim;

                if (b != null) { b.PerformClick(); return true; }
                if (keyData == Keys.Escape) { lstKomutlar.ClearSelected(); return true; }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // ---------- Level and rendering ----------

        private static string GetLevelPath(int seviye) =>
            Path.Combine(Application.StartupPath, "Bolumler", "bolum" + seviye + ".txt");

        public void BuildGrid()
        {
            pnlLabirent.Controls.Clear();
            int hucreBoyutu = Math.Min(pnlLabirent.ClientSize.Width, pnlLabirent.ClientSize.Height) / BOYUT;
            for (int r = 0; r < BOYUT; r++)
                for (int c = 0; c < BOYUT; c++)
                {
                    hucre[r, c] = new Panel
                    {
                        Size = new Size(hucreBoyutu - 1, hucreBoyutu - 1),
                        Location = new Point(c * hucreBoyutu, r * hucreBoyutu),
                        BackgroundImageLayout = ImageLayout.Stretch
                    };
                    pnlLabirent.Controls.Add(hucre[r, c]);
                }
        }

        public void LoadLevel(int seviye)
        {
            tmrYurutucu.Stop();
            adimlar = null;
            oyunBitti = false;
            aktifSeviye = seviye;
            puan = bolumBasiPuan;

            string yol = GetLevelPath(seviye);
            if (!File.Exists(yol))
            {
                MessageBox.Show("Level file not found: " + yol, "Error");
                return;
            }

            string[] satirlar = File.ReadAllLines(yol);
            kalanAltin = 0;

            for (int r = 0; r < BOYUT; r++)
                for (int c = 0; c < BOYUT; c++)
                {
                    char h = satirlar[r + 1][c];
                    if (h == 'R') { robotSatir = r; robotSutun = c; h = '.'; }
                    if (h == 'A') kalanAltin++;
                    harita[r, c] = h;
                }
            robotYon = 1;

            RenderMap();
            UpdateInfo();
            UpdateControls();
        }

        private void LoadImages()
        {
            duvarResmi = ReadImage("duvar.png");
            altinResmi = ReadImage("altin.png");
            tuzakResmi = ReadImage("tuzak.png");
            cikisResmi = ReadImage("cikis.png");
            robotResmi = ReadImage("robot.png");
        }

        private Image ReadImage(string ad)
        {
            string path = Path.Combine(Application.StartupPath, "Resource", ad);
            return File.Exists(path) ? Image.FromFile(path) : null;
        }

        private void PaintCell(Panel p, Image resim, Color yedekRenk)
        {
            p.BackColor = resim == null ? yedekRenk : Color.White;
            p.BackgroundImage = resim;
        }

        public void RenderMap()
        {
            string[] yonler = { "▲", "▶", "▼", "◀" };
            for (int r = 0; r < BOYUT; r++)
                for (int c = 0; c < BOYUT; c++)
                {
                    Panel p = hucre[r, c];
                    p.Controls.Clear();
                    char h = harita[r, c];

                    if (r == robotSatir && c == robotSutun)
                    {
                        PaintCell(p, robotResmi, Color.Blue);
                        lblYon.Text = yonler[robotYon];
                        p.Controls.Add(lblYon);
                    }
                    else if (h == '#') PaintCell(p, duvarResmi, Color.Gray);
                    else if (h == 'A') PaintCell(p, altinResmi, Color.Yellow);
                    else if (h == 'T') PaintCell(p, tuzakResmi, Color.Red);
                    else if (h == 'C') PaintCell(p, cikisResmi, Color.LimeGreen);
                    else PaintCell(p, null, Color.White);
                }
        }

        public void UpdateInfo()
        {
            lblBilgi.Text = $"Player: {Database.KullaniciAdi} | Level: {aktifSeviye} | Score: {puan}";
        }

        // ---------- Command list ----------

        private void lstKomutlar_DrawItem(object sender, DrawItemEventArgs e)
        {
            e.DrawBackground();
            if (e.Index < 0) return;

            string text = $"{e.Index + 1}. {lstKomutlar.Items[e.Index]}";
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Color color = selected ? SystemColors.HighlightText : lstKomutlar.ForeColor;
            using (var brush = new SolidBrush(color))
                e.Graphics.DrawString(text, e.Font, brush, e.Bounds);
            e.DrawFocusRectangle();
        }

        private void lstKomutlar_SelectedIndexChanged(object sender, EventArgs e) => UpdateControls();

        private void btnRemove_Click(object sender, EventArgs e)
        {
            int yer = lstKomutlar.SelectedIndex;
            if (yer < 0) return;
            string komut = lstKomutlar.Items[yer].ToString();
            lstKomutlar.Items.RemoveAt(yer);
            redoStack.Push(new KeyValuePair<int, string>(yer, komut));
            if (lstKomutlar.Items.Count > 0)
                lstKomutlar.SelectedIndex = Math.Min(yer, lstKomutlar.Items.Count - 1);
            UpdateControls();
        }

        private void AddCommand(string komut)
        {
            int secili = lstKomutlar.SelectedIndex;
            int yer = secili < 0 ? lstKomutlar.Items.Count : secili + 1;
            lstKomutlar.Items.Insert(yer, komut);
            if (secili >= 0) lstKomutlar.SelectedIndex = yer;
            redoStack.Clear();
            UpdateControls();
        }

        private void btnForward_Click(object sender, EventArgs e)   => AddCommand(ILERI);
        private void btnTurnLeft_Click(object sender, EventArgs e)  => AddCommand(SOL);
        private void btnTurnRight_Click(object sender, EventArgs e)   => AddCommand(SAG);
        private void btnUp_Click(object sender, EventArgs e)        => AddCommand(YUKARI);
        private void btnDown_Click(object sender, EventArgs e)      => AddCommand(ASAGI);
        private void btnRepeat_Click(object sender, EventArgs e)
        {
            // Get the repeat count from the NumericUpDown control
            int count = (int)nudRepeat.Value;
            AddCommand(TEKRAR + count);
        }
        private void btnEndRepeat_Click(object sender, EventArgs e) => AddCommand(SON);
        private void mnuClear_Click(object sender, EventArgs e)
        {
            lstKomutlar.Items.Clear();
            redoStack.Clear();
            UpdateControls();
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            int secili = lstKomutlar.SelectedIndex;
            int yer = secili < 0 ? lstKomutlar.Items.Count - 1 : secili;
            if (yer < 0) return;
            string komut = lstKomutlar.Items[yer].ToString();
            lstKomutlar.Items.RemoveAt(yer);
            redoStack.Push(new KeyValuePair<int, string>(yer, komut));
            if (secili >= 0) lstKomutlar.SelectedIndex = Math.Min(yer, lstKomutlar.Items.Count - 1);
            UpdateControls();
        }

        private void btnRedo_Click(object sender, EventArgs e)
        {
            if (redoStack.Count == 0) return;
            KeyValuePair<int, string> entry = redoStack.Pop();
            int yer = Math.Min(entry.Key, lstKomutlar.Items.Count);
            lstKomutlar.Items.Insert(yer, entry.Value);
            lstKomutlar.SelectedIndex = yer;
            UpdateControls();
        }

        // ---------- Execution ----------

        private int ExpandBlock(int i, List<int> sonuc, int derinlik)
        {
            while (i < lstKomutlar.Items.Count)
            {
                string komut = lstKomutlar.Items[i].ToString();
                if (komut == SON)
                {
                    if (derinlik == 0) throw new FormatException("Extra END REPEAT found.");
                    return i;
                }
                if (komut.StartsWith(TEKRAR))
                {
                    if (derinlik >= 3) throw new FormatException("At most 3 nested repeats are allowed.");
                    int kez = int.Parse(komut.Substring(TEKRAR.Length));
                    int son = i;
                    for (int k = 0; k < kez; k++)
                        son = ExpandBlock(i + 1, sonuc, derinlik + 1);
                    i = son;
                }
                else
                {
                    sonuc.Add(i);
                }
                if (sonuc.Count > AZAMI_ADIM) throw new FormatException("Program is too long.");
                i++;
            }
            if (derinlik > 0) throw new FormatException("Missing END REPEAT.");
            return i;
        }

        private bool BuildProgram()
        {
            if (adimlar != null) return true;
            var liste = new List<int>();
            try { ExpandBlock(0, liste, 0); }
            catch (FormatException ex) { MessageBox.Show(ex.Message, "Error"); return false; }
            if (liste.Count == 0) { MessageBox.Show("Please add commands first."); return false; }
            adimlar = liste;
            adimIndex = 0;
            return true;
        }

        private void RunProgram()
        {
            if (oyunBitti || !BuildProgram()) return;
            tmrYurutucu.Start();
            UpdateControls();
        }

        private void RunSingleStep()
        {
            if (oyunBitti || tmrYurutucu.Enabled || !BuildProgram()) return;
            UpdateControls();
            ExecuteStep();
        }

        private void mnuRun_Click(object sender, EventArgs e) => RunProgram();
        private void tmrExecutor_Tick(object sender, EventArgs e)  => ExecuteStep();

        private void ExecuteStep()
        {
            int satir = adimlar[adimIndex++];
            lstKomutlar.SelectedIndex = satir;
            string komut = lstKomutlar.Items[satir].ToString();

            if      (komut == SAG)    robotYon = (robotYon + 1) % 4;
            else if (komut == SOL)    robotYon = (robotYon + 3) % 4;
            else if (komut == YUKARI) robotYon = 0;
            else if (komut == ASAGI)  robotYon = 2;
            else if (komut == ILERI)
            {
                int r = robotSatir + (robotYon == 0 ? -1 : robotYon == 2 ? 1 : 0);
                int c = robotSutun + (robotYon == 1 ?  1 : robotYon == 3 ? -1 : 0);

                if (r < 0 || r >= BOYUT || c < 0 || c >= BOYUT || harita[r, c] == '#')
                {
                    HandleFailure("You hit a wall!"); return;
                }
                if (harita[r, c] == 'T')
                {
                    HandleFailure("You fell into a trap!"); return;
                }

                robotSatir = r; robotSutun = c;

                if (harita[r, c] == 'A') { puan += 50; kalanAltin--; harita[r, c] = '.'; }
                else if (harita[r, c] == 'C') { CompleteLevel(); return; }
            }

            RenderMap();
            UpdateInfo();

            if (adimIndex >= adimlar.Count)
                HandleFailure("Commands ran out before reaching the exit.");
        }

        private void HandleFailure(string mesaj)
        {
            tmrYurutucu.Stop();
            int satir = lstKomutlar.SelectedIndex;
            MessageBox.Show($"{mesaj}\nError line: {satir + 1}", "Try Again");
            LoadLevel(aktifSeviye);
        }

        private void CompleteLevel()
        {
            tmrYurutucu.Stop();
            puan += 100;
            RenderMap();
            UpdateInfo();

            // Yıldız sayısı hesaplaması
            int komutSayisi = lstKomutlar.Items.Cast<object>().Count(k => k.ToString() != SON);
            int yildiz;
            if (kalanAltin == 0)
                yildiz = 3;   // Tüm altın toplamındayız
            else if (kalanAltin == 1)
                yildiz = 2;   // 1 altın kaldı
            else if (kalanAltin == 2)
                yildiz = 1;   // 2 altın kaldı
            else
                yildiz = 0;   // 3+ altın kaldı veya failed

            SaveScore(yildiz); // Yıldızı kaydet

            string sonuc = new string('★', yildiz) + new string('☆', 3 - yildiz) +
                           $"\nCommands: {komutSayisi}\nGold remaining: {kalanAltin}";

            if (File.Exists(GetLevelPath(aktifSeviye + 1)))
            {
                MessageBox.Show(sonuc, "Level Complete");
                lstKomutlar.Items.Clear();
                redoStack.Clear();
                bolumBasiPuan = puan;
                LoadLevel(aktifSeviye + 1);
            }
            else
            {
                adimlar = null;
                oyunBitti = true;
                UpdateControls();
                MessageBox.Show($"{sonuc}\nYour Score: {puan}", "Game Complete");
            }
        }

        private void SaveScore(int yildiz = 0)
        {
            VeriErisim.AddScore(Database.KullaniciId, aktifSeviye, puan, adimIndex, yildiz);
        }

        // ---------- Menu ----------

        private void mnuSave_Click(object sender, EventArgs e)
        {
            File.WriteAllLines("komutlar.txt", lstKomutlar.Items.Cast<object>().Select(k => k.ToString()));
            MessageBox.Show("Commands saved.", "Saved");
        }

        private void mnuLoad_Click(object sender, EventArgs e)
        {
            if (!File.Exists("komutlar.txt")) { MessageBox.Show("Command file not found.", "Error"); return; }
            lstKomutlar.Items.Clear();
            foreach (string s in File.ReadAllLines("komutlar.txt"))
            {
                bool tekrar = s.StartsWith(TEKRAR) && int.TryParse(s.Substring(TEKRAR.Length), out int n) && n >= 2 && n <= 9;
                if (s == ILERI || s == SOL || s == SAG || s == YUKARI || s == ASAGI || s == SON || tekrar)
                    lstKomutlar.Items.Add(s);
            }
            redoStack.Clear();
            UpdateControls();
        }

        private void mnuNewMaze_Click(object sender, EventArgs e) => LoadLevel(aktifSeviye);

        private void mnuMainMenu_Click(object sender, EventArgs e)
        {
            tmrYurutucu.Stop();
            new FrmAnaMenu().Show();
            this.Hide();
        }

        private void mnuGame_Click(object sender, EventArgs e) { }

        private void mnuHowToPlay_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Guide the robot to the exit.\n\n" +
                "Loop: Repeat, commands, End Repeat.\n" +
                "Turn Up / Turn Down: face the robot up or down.\n" +
                "Stars: exit, all gold, target command count.\n\n" +
                "Keys: ↑ forward, <- -> turn, Delete remove, Esc clear selection,\n" +
                "F5 run, F10 step by step.",
                "How to Play?", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
