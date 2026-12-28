using System;
using System.IO;
using System.Windows.Forms;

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
            lblHosGeldin.Text = "Welcome,  " + Database.KullaniciAdi + "!";
            EnsureRulesFile();
            LoadScores(); // Fill the grid
        }


        public void EnsureRulesFile()
        {
            string filePath = "Kurallar.txt";
            if (!File.Exists(filePath))
            {
                using(StreamWriter sw = new StreamWriter(filePath, false))
                {
                    sw.WriteLine("=== CODE EXPLORER: ALGORITHM LABYRINTH RULES ===");
                    sw.WriteLine("1. Guide the robot to the exit using direction commands.");
                    sw.WriteLine("2. If you hit a wall or fall into a trap, the game ends.");
                    sw.WriteLine("3. Gold on the path grants +50 bonus points.");
                    sw.WriteLine("4. Traps are active in Level 2.");
                }
            }
        }

        public void LoadScores()
        {
            dgvSonSkorlar.DataSource = VeriErisim.GetScores(Database.KullaniciId);
            if (dgvSonSkorlar.Columns["Game No"] != null)
                dgvSonSkorlar.Columns["Game No"].Visible = false;
        }

        private void btnStartGame_Click(object sender, EventArgs e)
        {
            int seviye = rbLevel3.Checked ? 3 : rbSeviye2.Checked ? 2 : 1;// Determine the selected level based on the radio button
            
            FrmOyun frmOyun = new FrmOyun(seviye); // Pass the selected level to the FrmOyun constructor
            frmOyun.Show();
            this.Hide();
        }

        private void btnNewGame_Click(object sender, EventArgs e)
        {
            btnOyunaBasla.Enabled = true;// Enable the "Start Game" button when "New Game" is clicked
            btnOyunaBasla.PerformClick();// 
        }

        private void btnStatistics_Click(object sender, EventArgs e)
        {

            FrmIstatistik istatistikForm = new FrmIstatistik();
            istatistikForm.ShowDialog();
            
        }

        private void btnRules_Click(object sender, EventArgs e)
        {
            using (StreamReader sr = new StreamReader("Kurallar.txt"))
            {
                string kurallar = sr.ReadToEnd();
                MessageBox.Show(kurallar, "Game Rules", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Database.KullaniciId = 0;
            Database.KullaniciAdi = null;

            // Dispose of the main menu form properly
            this.Dispose();
            // Show the login form - a new instance will be created
            // The old instance is disposed so it won't appear during gameplay
        }
    }   
}
