using System;
using System.Data.SQLite;
using System.Linq;
using System.Windows.Forms;

namespace Logic_Maze
{
    public partial class frmGirisKayit : Form
    {
        public frmGirisKayit()
        {
            InitializeComponent();
            FormClosed += (s, e) => Application.Exit();
        }

        private void frmGirisKayit_Load(object sender, EventArgs e)
        {
            //when the form loads, check if the database file exists, if not create it and prepare the tables
            Database.Veritabani.Initialize();
            UpdatePasswordRules();
            UpdateLoginPasswordStatus();
        }

        private void txtLoginUsername_TextChanged(object sender, EventArgs e)
        {
            UpdateLoginPasswordStatus();
        }

        private void txtLoginPassword_TextChanged(object sender, EventArgs e)
        {
            UpdateLoginPasswordStatus();
        }

        private void UpdateLoginPasswordStatus()
        {
            string kullaniciAdi = txtGirisKullaniciAdi.Text.Trim();
            string sifre = txtGirisSifre.Text.Trim();
            bool dogru = kullaniciAdi.Length > 0 && sifre.Length > 0 &&
                         VeriErisim.IsUserPasswordCorrect(kullaniciAdi, sifre);

            lblGirisSifreDurum.Text = dogru ? "✓ Correct password" : "✗ Incorrect password";
            lblGirisSifreDurum.ForeColor = dogru ? System.Drawing.Color.Green : System.Drawing.Color.Red;
        }

        private void txtRegisterPassword_TextChanged(object sender, EventArgs e)
        {
            UpdatePasswordRules();
        }

        private void txtRegisterPasswordRepeat_TextChanged(object sender, EventArgs e)
        {
            UpdatePasswordRules();
        }

        private void UpdatePasswordRules()
        {
            string sifre = txtKayitSifre.Text;
            bool buyukHarf = sifre.Any(char.IsUpper);
            bool rakam = sifre.Any(char.IsDigit);
            bool ozelKarakter = sifre.Any(c => !char.IsLetterOrDigit(c));

            ShowRule(lblSifreBuyuk, buyukHarf, "Uppercase letter");
            ShowRule(lblSifreRakam, rakam, "Number");
            ShowRule(lblSifreOzel, ozelKarakter, "Special character");
        }

        private static void ShowRule(Label etiket, bool saglandi, string kuralAdi)
        {
            etiket.Text = (saglandi ? "✓ " : "✗ ") + kuralAdi;
            etiket.ForeColor = saglandi ? System.Drawing.Color.Green : System.Drawing.Color.Red;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            string kullaniciAdi = txtGirisKullaniciAdi.Text.Trim();
            string sifre = txtGirisSifre.Text.Trim();

            if (string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Please enter your username and password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (VeriErisim.Login(kullaniciAdi, sifre))
            {
                new FrmAnaMenu().Show();
                this.Hide();
                // this.Close(); - Commented out to prevent form from being closed unexpectedly
                // The form will be disposed when the application exits
                MessageBox.Show("Welcome, " + Database.KullaniciAdi + "!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            string kullaniciAdi = txtKayitKullaniciAdi.Text.Trim();
            string sifre = txtKayitSifre.Text.Trim();
            string sifreTekrar = txtKayitSifreTekrar.Text.Trim();

            if (string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(sifre) || string.IsNullOrEmpty(sifreTekrar))
            {
                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (sifre != sifreTekrar)
            {
                MessageBox.Show("Passwords do not match.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!sifre.Any(char.IsUpper) || !sifre.Any(char.IsDigit) || !sifre.Any(c => !char.IsLetterOrDigit(c)))
            {
                MessageBox.Show("Password must contain at least one uppercase letter, one number, and one special character.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (VeriErisim.UserExists(kullaniciAdi))
                {
                    MessageBox.Show("This username is already taken.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                VeriErisim.AddUser(kullaniciAdi, sifre);
                MessageBox.Show("Registration successful! You can now log in.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtKayitKullaniciAdi.Clear();
                txtKayitSifre.Clear();
                txtKayitSifreTekrar.Clear();
                tabGirisKayit.SelectedTab = tabPage1; // Switch to the login tab after successful registration
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("Registration failed: " + ex.Message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
