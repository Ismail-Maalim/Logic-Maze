namespace Logic_Maze
{
    partial class frmGirisKayit
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tabGirisKayit = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btnGirisYap = new System.Windows.Forms.Button();
            this.txtGirisSifre = new System.Windows.Forms.TextBox();
            this.lblGirisSifre = new System.Windows.Forms.Label();
            this.txtGirisKullaniciAdi = new System.Windows.Forms.TextBox();
            this.lblGirisKullanici = new System.Windows.Forms.Label();
            this.lblGirisSifreDurum = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.txtKayitSifre = new System.Windows.Forms.TextBox();
            this.txtKayitKullaniciAdi = new System.Windows.Forms.TextBox();
            this.lblKayitSifre = new System.Windows.Forms.Label();
            this.lblKayitKullanici = new System.Windows.Forms.Label();
            this.btnKayitOl = new System.Windows.Forms.Button();
            this.txtKayitSifreTekrar = new System.Windows.Forms.TextBox();
            this.lblKayitSifreTekrar = new System.Windows.Forms.Label();
            this.lblSifreBuyuk = new System.Windows.Forms.Label();
            this.lblSifreRakam = new System.Windows.Forms.Label();
            this.lblSifreOzel = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.tabGirisKayit.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // tabGirisKayit
            // 
            this.tabGirisKayit.Controls.Add(this.tabPage1);
            this.tabGirisKayit.Controls.Add(this.tabPage2);
            this.tabGirisKayit.Location = new System.Drawing.Point(11, 74);
            this.tabGirisKayit.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabGirisKayit.Name = "tabGirisKayit";
            this.tabGirisKayit.SelectedIndex = 0;
            this.tabGirisKayit.Size = new System.Drawing.Size(690, 276);
            this.tabGirisKayit.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.btnGirisYap);
            this.tabPage1.Controls.Add(this.txtGirisSifre);
            this.tabPage1.Controls.Add(this.lblGirisSifre);
            this.tabPage1.Controls.Add(this.txtGirisKullaniciAdi);
            this.tabPage1.Controls.Add(this.lblGirisKullanici);
            this.tabPage1.Controls.Add(this.lblGirisSifreDurum);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.ForeColor = System.Drawing.Color.Coral;
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabPage1.Size = new System.Drawing.Size(682, 247);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Login";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // btnGirisYap
            // 
            this.btnGirisYap.ForeColor = System.Drawing.Color.Firebrick;
            this.btnGirisYap.Location = new System.Drawing.Point(52, 147);
            this.btnGirisYap.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnGirisYap.Name = "btnGirisYap";
            this.btnGirisYap.Size = new System.Drawing.Size(105, 47);
            this.btnGirisYap.TabIndex = 5;
            this.btnGirisYap.Text = "Login";
            this.btnGirisYap.UseVisualStyleBackColor = true;
            this.btnGirisYap.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // txtGirisSifre
            // 
            this.txtGirisSifre.Location = new System.Drawing.Point(81, 80);
            this.txtGirisSifre.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtGirisSifre.Name = "txtGirisSifre";
            this.txtGirisSifre.PasswordChar = '*';
            this.txtGirisSifre.Size = new System.Drawing.Size(112, 22);
            this.txtGirisSifre.TabIndex = 4;
            this.txtGirisSifre.TextChanged += new System.EventHandler(this.txtLoginPassword_TextChanged);
            // 
            // lblGirisSifre
            // 
            this.lblGirisSifre.AutoSize = true;
            this.lblGirisSifre.ForeColor = System.Drawing.Color.Firebrick;
            this.lblGirisSifre.Location = new System.Drawing.Point(5, 80);
            this.lblGirisSifre.Name = "lblGirisSifre";
            this.lblGirisSifre.Size = new System.Drawing.Size(70, 16);
            this.lblGirisSifre.TabIndex = 3;
            this.lblGirisSifre.Text = "Password:";
            // 
            // txtGirisKullaniciAdi
            // 
            this.txtGirisKullaniciAdi.Location = new System.Drawing.Point(97, 48);
            this.txtGirisKullaniciAdi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtGirisKullaniciAdi.Name = "txtGirisKullaniciAdi";
            this.txtGirisKullaniciAdi.Size = new System.Drawing.Size(115, 22);
            this.txtGirisKullaniciAdi.TabIndex = 2;
            this.txtGirisKullaniciAdi.TextChanged += new System.EventHandler(this.txtLoginUsername_TextChanged);
            // 
            // lblGirisKullanici
            // 
            this.lblGirisKullanici.AutoSize = true;
            this.lblGirisKullanici.ForeColor = System.Drawing.Color.Firebrick;
            this.lblGirisKullanici.Location = new System.Drawing.Point(5, 48);
            this.lblGirisKullanici.Name = "lblGirisKullanici";
            this.lblGirisKullanici.Size = new System.Drawing.Size(73, 16);
            this.lblGirisKullanici.TabIndex = 1;
            this.lblGirisKullanici.Text = "Username:";
            // 
            // lblGirisSifreDurum
            // 
            this.lblGirisSifreDurum.AutoSize = true;
            this.lblGirisSifreDurum.ForeColor = System.Drawing.Color.Red;
            this.lblGirisSifreDurum.Location = new System.Drawing.Point(27, 114);
            this.lblGirisSifreDurum.Name = "lblGirisSifreDurum";
            this.lblGirisSifreDurum.Size = new System.Drawing.Size(130, 16);
            this.lblGirisSifreDurum.TabIndex = 6;
            this.lblGirisSifreDurum.Text = "✗ Incorrect password";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Linen;
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.ForeColor = System.Drawing.Color.CadetBlue;
            this.label2.Location = new System.Drawing.Point(173, 11);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(237, 25);
            this.label2.TabIndex = 0;
            this.label2.Text = "Welcome To The Maze";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.txtKayitSifre);
            this.tabPage2.Controls.Add(this.txtKayitKullaniciAdi);
            this.tabPage2.Controls.Add(this.lblKayitSifre);
            this.tabPage2.Controls.Add(this.lblKayitKullanici);
            this.tabPage2.Controls.Add(this.btnKayitOl);
            this.tabPage2.Controls.Add(this.txtKayitSifreTekrar);
            this.tabPage2.Controls.Add(this.lblKayitSifreTekrar);
            this.tabPage2.Controls.Add(this.lblSifreBuyuk);
            this.tabPage2.Controls.Add(this.lblSifreRakam);
            this.tabPage2.Controls.Add(this.lblSifreOzel);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabPage2.Size = new System.Drawing.Size(682, 247);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Register";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // txtKayitSifre
            // 
            this.txtKayitSifre.Location = new System.Drawing.Point(81, 47);
            this.txtKayitSifre.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtKayitSifre.Name = "txtKayitSifre";
            this.txtKayitSifre.PasswordChar = '*';
            this.txtKayitSifre.Size = new System.Drawing.Size(113, 22);
            this.txtKayitSifre.TabIndex = 12;
            this.txtKayitSifre.TextChanged += new System.EventHandler(this.txtRegisterPassword_TextChanged);
            // 
            // txtKayitKullaniciAdi
            // 
            this.txtKayitKullaniciAdi.Location = new System.Drawing.Point(84, 12);
            this.txtKayitKullaniciAdi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtKayitKullaniciAdi.Name = "txtKayitKullaniciAdi";
            this.txtKayitKullaniciAdi.Size = new System.Drawing.Size(130, 22);
            this.txtKayitKullaniciAdi.TabIndex = 11;
            // 
            // lblKayitSifre
            // 
            this.lblKayitSifre.AutoSize = true;
            this.lblKayitSifre.ForeColor = System.Drawing.Color.Indigo;
            this.lblKayitSifre.Location = new System.Drawing.Point(5, 50);
            this.lblKayitSifre.Name = "lblKayitSifre";
            this.lblKayitSifre.Size = new System.Drawing.Size(70, 16);
            this.lblKayitSifre.TabIndex = 10;
            this.lblKayitSifre.Text = "Password:";
            // 
            // lblKayitKullanici
            // 
            this.lblKayitKullanici.AutoSize = true;
            this.lblKayitKullanici.ForeColor = System.Drawing.Color.Indigo;
            this.lblKayitKullanici.Location = new System.Drawing.Point(5, 15);
            this.lblKayitKullanici.Name = "lblKayitKullanici";
            this.lblKayitKullanici.Size = new System.Drawing.Size(73, 16);
            this.lblKayitKullanici.TabIndex = 9;
            this.lblKayitKullanici.Text = "Username:";
            // 
            // btnKayitOl
            // 
            this.btnKayitOl.ForeColor = System.Drawing.Color.Indigo;
            this.btnKayitOl.Location = new System.Drawing.Point(16, 192);
            this.btnKayitOl.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnKayitOl.Name = "btnKayitOl";
            this.btnKayitOl.Size = new System.Drawing.Size(134, 37);
            this.btnKayitOl.TabIndex = 8;
            this.btnKayitOl.Text = "Sign Up";
            this.btnKayitOl.UseVisualStyleBackColor = true;
            this.btnKayitOl.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // txtKayitSifreTekrar
            // 
            this.txtKayitSifreTekrar.Location = new System.Drawing.Point(135, 88);
            this.txtKayitSifreTekrar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtKayitSifreTekrar.Name = "txtKayitSifreTekrar";
            this.txtKayitSifreTekrar.PasswordChar = '*';
            this.txtKayitSifreTekrar.Size = new System.Drawing.Size(137, 22);
            this.txtKayitSifreTekrar.TabIndex = 7;
            this.txtKayitSifreTekrar.TextChanged += new System.EventHandler(this.txtRegisterPasswordRepeat_TextChanged);
            // 
            // lblKayitSifreTekrar
            // 
            this.lblKayitSifreTekrar.AutoSize = true;
            this.lblKayitSifreTekrar.ForeColor = System.Drawing.Color.Indigo;
            this.lblKayitSifreTekrar.Location = new System.Drawing.Point(3, 91);
            this.lblKayitSifreTekrar.Name = "lblKayitSifreTekrar";
            this.lblKayitSifreTekrar.Size = new System.Drawing.Size(126, 16);
            this.lblKayitSifreTekrar.TabIndex = 6;
            this.lblKayitSifreTekrar.Text = "Password (Repeat):";
            // 
            // lblSifreBuyuk
            // 
            this.lblSifreBuyuk.AutoSize = true;
            this.lblSifreBuyuk.ForeColor = System.Drawing.Color.Red;
            this.lblSifreBuyuk.Location = new System.Drawing.Point(12, 112);
            this.lblSifreBuyuk.Name = "lblSifreBuyuk";
            this.lblSifreBuyuk.Size = new System.Drawing.Size(117, 16);
            this.lblSifreBuyuk.TabIndex = 13;
            this.lblSifreBuyuk.Text = "✗ Uppercase letter";
            // 
            // lblSifreRakam
            // 
            this.lblSifreRakam.AutoSize = true;
            this.lblSifreRakam.ForeColor = System.Drawing.Color.Red;
            this.lblSifreRakam.Location = new System.Drawing.Point(13, 137);
            this.lblSifreRakam.Name = "lblSifreRakam";
            this.lblSifreRakam.Size = new System.Drawing.Size(65, 16);
            this.lblSifreRakam.TabIndex = 14;
            this.lblSifreRakam.Text = "✗ Number";
            // 
            // lblSifreOzel
            // 
            this.lblSifreOzel.AutoSize = true;
            this.lblSifreOzel.ForeColor = System.Drawing.Color.Red;
            this.lblSifreOzel.Location = new System.Drawing.Point(12, 161);
            this.lblSifreOzel.Name = "lblSifreOzel";
            this.lblSifreOzel.Size = new System.Drawing.Size(122, 16);
            this.lblSifreOzel.TabIndex = 15;
            this.lblSifreOzel.Text = "✗ Special character";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Rockwell", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.OliveDrab;
            this.label1.Location = new System.Drawing.Point(221, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(152, 29);
            this.label1.TabIndex = 1;
            this.label1.Text = "Logic Maze";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // frmGirisKayit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(711, 360);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tabGirisKayit);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "frmGirisKayit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Logic Maze - Login";
            this.Load += new System.EventHandler(this.frmGirisKayit_Load);
            this.tabGirisKayit.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabGirisKayit;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblGirisSifre;
        private System.Windows.Forms.TextBox txtGirisKullaniciAdi;
        private System.Windows.Forms.Label lblGirisKullanici;
        private System.Windows.Forms.Label lblGirisSifreDurum;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtGirisSifre;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Button btnKayitOl;
        private System.Windows.Forms.TextBox txtKayitSifreTekrar;
        private System.Windows.Forms.Label lblKayitSifreTekrar;
        private System.Windows.Forms.Label lblSifreBuyuk;
        private System.Windows.Forms.Label lblSifreRakam;
        private System.Windows.Forms.Label lblSifreOzel;
        private System.Windows.Forms.TextBox txtKayitKullaniciAdi;
        private System.Windows.Forms.Label lblKayitSifre;
        private System.Windows.Forms.Label lblKayitKullanici;
        private System.Windows.Forms.TextBox txtKayitSifre;
        private System.Windows.Forms.Button btnGirisYap;
    }
}
