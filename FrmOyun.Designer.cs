namespace Logic_Maze
{
    partial class FrmOyun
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
            this.pnlLabirent = new System.Windows.Forms.Panel();
            this.lstKomutlar = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnIleri = new System.Windows.Forms.Button();
            this.btnSolaDon = new System.Windows.Forms.Button();
            this.btnSagDon = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.lblBilgi = new System.Windows.Forms.Label();
            this.tmrYurutucu = new System.Windows.Forms.Timer(this.components);
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuOyun = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCalistir = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDosya = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuKaydet = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuYukle = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTemizle = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAnaMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuYardim = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNasılOynanır = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuYeniLabirent = new System.Windows.Forms.ToolStripMenuItem();
            this.btnGeriAl = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlLabirent
            // 
            this.pnlLabirent.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlLabirent.Location = new System.Drawing.Point(10, 128);
            this.pnlLabirent.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlLabirent.Name = "pnlLabirent";
            this.pnlLabirent.Size = new System.Drawing.Size(737, 388);
            this.pnlLabirent.TabIndex = 0;
            // 
            // lstKomutlar
            // 
            this.lstKomutlar.FormattingEnabled = true;
            this.lstKomutlar.ItemHeight = 16;
            this.lstKomutlar.Location = new System.Drawing.Point(878, 62);
            this.lstKomutlar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.lstKomutlar.Name = "lstKomutlar";
            this.lstKomutlar.Size = new System.Drawing.Size(196, 228);
            this.lstKomutlar.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(880, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(122, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Algoritma Komutlari";
            // 
            // btnIleri
            // 
            this.btnIleri.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnIleri.Location = new System.Drawing.Point(765, 62);
            this.btnIleri.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnIleri.Name = "btnIleri";
            this.btnIleri.Size = new System.Drawing.Size(104, 27);
            this.btnIleri.TabIndex = 3;
            this.btnIleri.Text = "⬆ İLERİ GİT";
            this.btnIleri.UseVisualStyleBackColor = false;
            this.btnIleri.Click += new System.EventHandler(this.btnIleri_Click);
            // 
            // btnSolaDon
            // 
            this.btnSolaDon.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnSolaDon.Location = new System.Drawing.Point(765, 113);
            this.btnSolaDon.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSolaDon.Name = "btnSolaDon";
            this.btnSolaDon.Size = new System.Drawing.Size(104, 30);
            this.btnSolaDon.TabIndex = 4;
            this.btnSolaDon.Text = "⟲ SOLA DÖN";
            this.btnSolaDon.UseVisualStyleBackColor = false;
            this.btnSolaDon.Click += new System.EventHandler(this.btnSolaDon_Click);
            // 
            // btnSagDon
            // 
            this.btnSagDon.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnSagDon.Location = new System.Drawing.Point(768, 170);
            this.btnSagDon.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSagDon.Name = "btnSagDon";
            this.btnSagDon.Size = new System.Drawing.Size(104, 30);
            this.btnSagDon.TabIndex = 5;
            this.btnSagDon.Text = "⟳ SAĞA DÖN";
            this.btnSagDon.UseVisualStyleBackColor = false;
            this.btnSagDon.Click += new System.EventHandler(this.btnSagDon_Click);
            // 
            // btnTemizle
            // 
            this.btnTemizle.BackColor = System.Drawing.Color.IndianRed;
            this.btnTemizle.Location = new System.Drawing.Point(768, 261);
            this.btnTemizle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(104, 29);
            this.btnTemizle.TabIndex = 6;
            this.btnTemizle.Text = "❌ TEMİZLE";
            this.btnTemizle.UseVisualStyleBackColor = false;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // lblBilgi
            // 
            this.lblBilgi.AutoSize = true;
            this.lblBilgi.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblBilgi.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBilgi.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblBilgi.Location = new System.Drawing.Point(5, 86);
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Size = new System.Drawing.Size(311, 28);
            this.lblBilgi.TabIndex = 8;
            this.lblBilgi.Text = "Oyuncu: --- | Seviye: 1 | Puan: 0";
            // 
            // tmrYurutucu
            // 
            this.tmrYurutucu.Interval = 500;
            this.tmrYurutucu.Tick += new System.EventHandler(this.tmrYurutucu_Tick);
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuOyun,
            this.mnuDosya,
            this.mnuYardim});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1086, 28);
            this.menuStrip1.TabIndex = 12;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // mnuOyun
            // 
            this.mnuOyun.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuCalistir,
            this.mnuTemizle,
            this.mnuAnaMenu,
            this.mnuYeniLabirent});
            this.mnuOyun.Name = "mnuOyun";
            this.mnuOyun.Size = new System.Drawing.Size(57, 26);
            this.mnuOyun.Text = "Oyun";
            this.mnuOyun.Click += new System.EventHandler(this.toolStripMenuItem1_Click);
            // 
            // mnuCalistir
            // 
            this.mnuCalistir.BackColor = System.Drawing.Color.ForestGreen;
            this.mnuCalistir.Name = "mnuCalistir";
            this.mnuCalistir.Size = new System.Drawing.Size(224, 26);
            this.mnuCalistir.Text = "▶ Kodu Çalıştır";
            this.mnuCalistir.Click += new System.EventHandler(this.mnuCalistir_Click);
            // 
            // mnuDosya
            // 
            this.mnuDosya.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuKaydet,
            this.mnuYukle});
            this.mnuDosya.Name = "mnuDosya";
            this.mnuDosya.Size = new System.Drawing.Size(124, 26);
            this.mnuDosya.Text = "Dosya İşlemleri";
            // 
            // mnuKaydet
            // 
            this.mnuKaydet.Name = "mnuKaydet";
            this.mnuKaydet.Size = new System.Drawing.Size(224, 26);
            this.mnuKaydet.Text = "💾 Kaydet (.txt)";
            this.mnuKaydet.Click += new System.EventHandler(this.mnuKaydet_Click);
            // 
            // mnuYukle
            // 
            this.mnuYukle.Name = "mnuYukle";
            this.mnuYukle.Size = new System.Drawing.Size(224, 26);
            this.mnuYukle.Text = "📂 Yükle (.txt)";
            this.mnuYukle.Click += new System.EventHandler(this.mnuYukle_Click);
            // 
            // mnuTemizle
            // 
            this.mnuTemizle.BackColor = System.Drawing.Color.Red;
            this.mnuTemizle.Name = "mnuTemizle";
            this.mnuTemizle.Size = new System.Drawing.Size(224, 26);
            this.mnuTemizle.Text = "❌ Temizle";
            this.mnuTemizle.Click += new System.EventHandler(this.mnuTemizle_Click);
            // 
            // mnuAnaMenu
            // 
            this.mnuAnaMenu.BackColor = System.Drawing.SystemColors.GrayText;
            this.mnuAnaMenu.Name = "mnuAnaMenu";
            this.mnuAnaMenu.Size = new System.Drawing.Size(224, 26);
            this.mnuAnaMenu.Text = "↩ Ana Menüye Dön";
            this.mnuAnaMenu.Click += new System.EventHandler(this.mnuAnaMenu_Click);
            // 
            // mnuYardim
            // 
            this.mnuYardim.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuNasılOynanır});
            this.mnuYardim.Name = "mnuYardim";
            this.mnuYardim.Size = new System.Drawing.Size(69, 26);
            this.mnuYardim.Text = "Yardim";
            // 
            // mnuNasılOynanır
            // 
            this.mnuNasılOynanır.Name = "mnuNasılOynanır";
            this.mnuNasılOynanır.Size = new System.Drawing.Size(224, 26);
            this.mnuNasılOynanır.Text = "❓ Nasıl Oynanır?";
            this.mnuNasılOynanır.Click += new System.EventHandler(this.mnuNasilOynanir_Click);
            // 
            // mnuYeniLabirent
            // 
            this.mnuYeniLabirent.Name = "mnuYeniLabirent";
            this.mnuYeniLabirent.Size = new System.Drawing.Size(224, 26);
            this.mnuYeniLabirent.Text = "🔄 Yeni Labirent";
            this.mnuYeniLabirent.Click += new System.EventHandler(this.mnuYeniLabirent_Click);
            // 
            // btnGeriAl
            // 
            this.btnGeriAl.Location = new System.Drawing.Point(768, 215);
            this.btnGeriAl.Name = "btnGeriAl";
            this.btnGeriAl.Size = new System.Drawing.Size(104, 30);
            this.btnGeriAl.TabIndex = 13;
            this.btnGeriAl.Text = "Ger Al";
            this.btnGeriAl.UseVisualStyleBackColor = true;
            this.btnGeriAl.Click += new System.EventHandler(this.btnGeriAl_Click);
            // 
            // FrmOyun
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1086, 527);
            this.Controls.Add(this.btnGeriAl);
            this.Controls.Add(this.lblBilgi);
            this.Controls.Add(this.btnTemizle);
            this.Controls.Add(this.btnSagDon);
            this.Controls.Add(this.btnSolaDon);
            this.Controls.Add(this.btnIleri);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lstKomutlar);
            this.Controls.Add(this.pnlLabirent);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FrmOyun";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Algoritma Labirenti";
            this.Load += new System.EventHandler(this.FrmOyun_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlLabirent;
        private System.Windows.Forms.ListBox lstKomutlar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnIleri;
        private System.Windows.Forms.Button btnSolaDon;
        private System.Windows.Forms.Button btnSagDon;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Label lblBilgi;
        private System.Windows.Forms.Timer tmrYurutucu;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuOyun;
        private System.Windows.Forms.ToolStripMenuItem mnuCalistir;
        private System.Windows.Forms.ToolStripMenuItem mnuDosya;
        private System.Windows.Forms.ToolStripMenuItem mnuKaydet;
        private System.Windows.Forms.ToolStripMenuItem mnuYukle;
        private System.Windows.Forms.ToolStripMenuItem mnuTemizle;
        private System.Windows.Forms.ToolStripMenuItem mnuAnaMenu;
        private System.Windows.Forms.ToolStripMenuItem mnuYeniLabirent;
        private System.Windows.Forms.ToolStripMenuItem mnuYardim;
        private System.Windows.Forms.ToolStripMenuItem mnuNasılOynanır;
        private System.Windows.Forms.Button btnGeriAl;
    }
}