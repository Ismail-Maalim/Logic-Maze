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
            this.label2 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.txtKayitSifre = new System.Windows.Forms.TextBox();
            this.txtKayitKullaniciAdi = new System.Windows.Forms.TextBox();
            this.lblKayitSifre = new System.Windows.Forms.Label();
            this.lblKayitKullanici = new System.Windows.Forms.Label();
            this.btnKayitOl = new System.Windows.Forms.Button();
            this.txtKayitSifreTekrar = new System.Windows.Forms.TextBox();
            this.lblKayitSifreTekrar = new System.Windows.Forms.Label();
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
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.ForeColor = System.Drawing.Color.Coral;
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabPage1.Size = new System.Drawing.Size(682, 247);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Giriş Yap";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // btnGirisYap
            // 
            this.btnGirisYap.ForeColor = System.Drawing.Color.Firebrick;
            this.btnGirisYap.Location = new System.Drawing.Point(40, 118);
            this.btnGirisYap.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnGirisYap.Name = "btnGirisYap";
            this.btnGirisYap.Size = new System.Drawing.Size(90, 30);
            this.btnGirisYap.TabIndex = 5;
            this.btnGirisYap.Text = "Giriş Yap";
            this.btnGirisYap.UseVisualStyleBackColor = true;
            this.btnGirisYap.Click += new System.EventHandler(this.btnGirisYap_Click);
            // 
            // txtGirisSifre
            // 
            this.txtGirisSifre.Location = new System.Drawing.Point(52, 80);
            this.txtGirisSifre.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtGirisSifre.Name = "txtGirisSifre";
            this.txtGirisSifre.PasswordChar = '*';
            this.txtGirisSifre.Size = new System.Drawing.Size(112, 22);
            this.txtGirisSifre.TabIndex = 4;
            // 
            // lblGirisSifre
            // 
            this.lblGirisSifre.AutoSize = true;
            this.lblGirisSifre.ForeColor = System.Drawing.Color.Firebrick;
            this.lblGirisSifre.Location = new System.Drawing.Point(5, 80);
            this.lblGirisSifre.Name = "lblGirisSifre";
            this.lblGirisSifre.Size = new System.Drawing.Size(37, 16);
            this.lblGirisSifre.TabIndex = 3;
            this.lblGirisSifre.Text = "Şifre:";
            // 
            // txtGirisKullaniciAdi
            // 
            this.txtGirisKullaniciAdi.Location = new System.Drawing.Point(97, 48);
            this.txtGirisKullaniciAdi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtGirisKullaniciAdi.Name = "txtGirisKullaniciAdi";
            this.txtGirisKullaniciAdi.Size = new System.Drawing.Size(115, 22);
            this.txtGirisKullaniciAdi.TabIndex = 2;
            // 
            // lblGirisKullanici
            // 
            this.lblGirisKullanici.AutoSize = true;
            this.lblGirisKullanici.ForeColor = System.Drawing.Color.Firebrick;
            this.lblGirisKullanici.Location = new System.Drawing.Point(5, 48);
            this.lblGirisKullanici.Name = "lblGirisKullanici";
            this.lblGirisKullanici.Size = new System.Drawing.Size(82, 16);
            this.lblGirisKullanici.TabIndex = 1;
            this.lblGirisKullanici.Text = "Kullanıcı Adı:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Linen;
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.ForeColor = System.Drawing.Color.CadetBlue;
            this.label2.Location = new System.Drawing.Point(118, 13);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(134, 25);
            this.label2.TabIndex = 0;
            this.label2.Text = "Hoş Geldiniz";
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
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabPage2.Size = new System.Drawing.Size(682, 247);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Yeni Kayıt Ol";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // txtKayitSifre
            // 
            this.txtKayitSifre.Location = new System.Drawing.Point(52, 50);
            this.txtKayitSifre.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtKayitSifre.Name = "txtKayitSifre";
            this.txtKayitSifre.PasswordChar = '*';
            this.txtKayitSifre.Size = new System.Drawing.Size(113, 22);
            this.txtKayitSifre.TabIndex = 12;
            // 
            // txtKayitKullaniciAdi
            // 
            this.txtKayitKullaniciAdi.Location = new System.Drawing.Point(113, 15);
            this.txtKayitKullaniciAdi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtKayitKullaniciAdi.Name = "txtKayitKullaniciAdi";
            this.txtKayitKullaniciAdi.Size = new System.Drawing.Size(117, 22);
            this.txtKayitKullaniciAdi.TabIndex = 11;
            // 
            // lblKayitSifre
            // 
            this.lblKayitSifre.AutoSize = true;
            this.lblKayitSifre.ForeColor = System.Drawing.Color.Indigo;
            this.lblKayitSifre.Location = new System.Drawing.Point(5, 50);
            this.lblKayitSifre.Name = "lblKayitSifre";
            this.lblKayitSifre.Size = new System.Drawing.Size(37, 16);
            this.lblKayitSifre.TabIndex = 10;
            this.lblKayitSifre.Text = "Şifre:";
            // 
            // lblKayitKullanici
            // 
            this.lblKayitKullanici.AutoSize = true;
            this.lblKayitKullanici.ForeColor = System.Drawing.Color.Indigo;
            this.lblKayitKullanici.Location = new System.Drawing.Point(5, 15);
            this.lblKayitKullanici.Name = "lblKayitKullanici";
            this.lblKayitKullanici.Size = new System.Drawing.Size(82, 16);
            this.lblKayitKullanici.TabIndex = 9;
            this.lblKayitKullanici.Text = "Kullanıcı Adı:";
            // 
            // btnKayitOl
            // 
            this.btnKayitOl.ForeColor = System.Drawing.Color.Indigo;
            this.btnKayitOl.Location = new System.Drawing.Point(36, 134);
            this.btnKayitOl.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnKayitOl.Name = "btnKayitOl";
            this.btnKayitOl.Size = new System.Drawing.Size(129, 34);
            this.btnKayitOl.TabIndex = 8;
            this.btnKayitOl.Text = "Kayit Ol";
            this.btnKayitOl.UseVisualStyleBackColor = true;
            this.btnKayitOl.Click += new System.EventHandler(this.btnKayitOl_Click);
            // 
            // txtKayitSifreTekrar
            // 
            this.txtKayitSifreTekrar.Location = new System.Drawing.Point(101, 91);
            this.txtKayitSifreTekrar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtKayitSifreTekrar.Name = "txtKayitSifreTekrar";
            this.txtKayitSifreTekrar.PasswordChar = '*';
            this.txtKayitSifreTekrar.Size = new System.Drawing.Size(128, 22);
            this.txtKayitSifreTekrar.TabIndex = 7;
            // 
            // lblKayitSifreTekrar
            // 
            this.lblKayitSifreTekrar.AutoSize = true;
            this.lblKayitSifreTekrar.ForeColor = System.Drawing.Color.Indigo;
            this.lblKayitSifreTekrar.Location = new System.Drawing.Point(3, 91);
            this.lblKayitSifreTekrar.Name = "lblKayitSifreTekrar";
            this.lblKayitSifreTekrar.Size = new System.Drawing.Size(88, 16);
            this.lblKayitSifreTekrar.TabIndex = 6;
            this.lblKayitSifreTekrar.Text = "Şifre (Tekrar):";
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
            this.Text = "FrmGirisKayit";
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
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtGirisSifre;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Button btnKayitOl;
        private System.Windows.Forms.TextBox txtKayitSifreTekrar;
        private System.Windows.Forms.Label lblKayitSifreTekrar;
        private System.Windows.Forms.TextBox txtKayitKullaniciAdi;
        private System.Windows.Forms.Label lblKayitSifre;
        private System.Windows.Forms.Label lblKayitKullanici;
        private System.Windows.Forms.TextBox txtKayitSifre;
        private System.Windows.Forms.Button btnGirisYap;
    }
}

