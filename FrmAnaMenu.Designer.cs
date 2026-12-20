namespace Logic_Maze
{
    partial class FrmAnaMenu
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
            this.label1 = new System.Windows.Forms.Label();
            this.lblHosGeldin = new System.Windows.Forms.Label();
            this.grpSeviyeSec = new System.Windows.Forms.GroupBox();
            this.btnOyunaBasla = new System.Windows.Forms.Button();
            this.radioButton3 = new System.Windows.Forms.RadioButton();
            this.rbSeviye2 = new System.Windows.Forms.RadioButton();
            this.rbSeviye1 = new System.Windows.Forms.RadioButton();
            this.btnIstatistikler = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnYeniOyun = new System.Windows.Forms.Button();
            this.btnKural = new System.Windows.Forms.Button();
            this.btnCikisYap = new System.Windows.Forms.Button();
            this.dgvSonSkorlar = new System.Windows.Forms.DataGridView();
            this.grpSeviyeSec.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSonSkorlar)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Elephant", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.IndianRed;
            this.label1.Location = new System.Drawing.Point(227, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(168, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ana Menü";
            // 
            // lblHosGeldin
            // 
            this.lblHosGeldin.AutoSize = true;
            this.lblHosGeldin.ForeColor = System.Drawing.Color.Crimson;
            this.lblHosGeldin.Location = new System.Drawing.Point(22, 93);
            this.lblHosGeldin.Name = "lblHosGeldin";
            this.lblHosGeldin.Size = new System.Drawing.Size(150, 20);
            this.lblHosGeldin.TabIndex = 1;
            this.lblHosGeldin.Text = "Hoş geldin, Oyuncu!";
            // 
            // grpSeviyeSec
            // 
            this.grpSeviyeSec.Controls.Add(this.btnOyunaBasla);
            this.grpSeviyeSec.Controls.Add(this.radioButton3);
            this.grpSeviyeSec.Controls.Add(this.rbSeviye2);
            this.grpSeviyeSec.Controls.Add(this.rbSeviye1);
            this.grpSeviyeSec.ForeColor = System.Drawing.Color.DarkGoldenrod;
            this.grpSeviyeSec.Location = new System.Drawing.Point(26, 138);
            this.grpSeviyeSec.Name = "grpSeviyeSec";
            this.grpSeviyeSec.Size = new System.Drawing.Size(229, 255);
            this.grpSeviyeSec.TabIndex = 2;
            this.grpSeviyeSec.TabStop = false;
            this.grpSeviyeSec.Text = "Seviye Seçimi";
            // 
            // btnOyunaBasla
            // 
            this.btnOyunaBasla.ForeColor = System.Drawing.Color.OliveDrab;
            this.btnOyunaBasla.Location = new System.Drawing.Point(16, 185);
            this.btnOyunaBasla.Name = "btnOyunaBasla";
            this.btnOyunaBasla.Size = new System.Drawing.Size(143, 55);
            this.btnOyunaBasla.TabIndex = 3;
            this.btnOyunaBasla.Text = "Oyunu Başlat";
            this.btnOyunaBasla.UseVisualStyleBackColor = true;
            this.btnOyunaBasla.Click += new System.EventHandler(this.btnOyunaBasla_Click);
            // 
            // radioButton3
            // 
            this.radioButton3.AutoSize = true;
            this.radioButton3.Location = new System.Drawing.Point(6, 134);
            this.radioButton3.Name = "radioButton3";
            this.radioButton3.Size = new System.Drawing.Size(126, 24);
            this.radioButton3.TabIndex = 3;
            this.radioButton3.Text = "radioButton3";
            this.radioButton3.UseVisualStyleBackColor = true;
            // 
            // rbSeviye2
            // 
            this.rbSeviye2.AutoSize = true;
            this.rbSeviye2.Location = new System.Drawing.Point(6, 86);
            this.rbSeviye2.Name = "rbSeviye2";
            this.rbSeviye2.Size = new System.Drawing.Size(212, 24);
            this.rbSeviye2.TabIndex = 3;
            this.rbSeviye2.Text = "Seviye 2: Tuzaklı Labirent";
            this.rbSeviye2.UseVisualStyleBackColor = true;
            // 
            // rbSeviye1
            // 
            this.rbSeviye1.AutoSize = true;
            this.rbSeviye1.Checked = true;
            this.rbSeviye1.ForeColor = System.Drawing.Color.DarkCyan;
            this.rbSeviye1.Location = new System.Drawing.Point(6, 45);
            this.rbSeviye1.Name = "rbSeviye1";
            this.rbSeviye1.Size = new System.Drawing.Size(215, 24);
            this.rbSeviye1.TabIndex = 3;
            this.rbSeviye1.TabStop = true;
            this.rbSeviye1.Text = "Seviye 1: Temel Algoritma";
            this.rbSeviye1.UseVisualStyleBackColor = true;
            // 
            // btnIstatistikler
            // 
            this.btnIstatistikler.ForeColor = System.Drawing.Color.ForestGreen;
            this.btnIstatistikler.Location = new System.Drawing.Point(5, 61);
            this.btnIstatistikler.Name = "btnIstatistikler";
            this.btnIstatistikler.Size = new System.Drawing.Size(180, 40);
            this.btnIstatistikler.TabIndex = 3;
            this.btnIstatistikler.Text = "Skorlar ve Grafikler";
            this.btnIstatistikler.UseVisualStyleBackColor = true;
            this.btnIstatistikler.Click += new System.EventHandler(this.btnIstatistikler_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.AliceBlue;
            this.panel1.Controls.Add(this.btnCikisYap);
            this.panel1.Controls.Add(this.btnKural);
            this.panel1.Controls.Add(this.btnIstatistikler);
            this.panel1.Controls.Add(this.btnYeniOyun);
            this.panel1.Location = new System.Drawing.Point(603, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(194, 219);
            this.panel1.TabIndex = 4;
            // 
            // btnYeniOyun
            // 
            this.btnYeniOyun.ForeColor = System.Drawing.Color.IndianRed;
            this.btnYeniOyun.Location = new System.Drawing.Point(3, 3);
            this.btnYeniOyun.Name = "btnYeniOyun";
            this.btnYeniOyun.Size = new System.Drawing.Size(112, 32);
            this.btnYeniOyun.TabIndex = 0;
            this.btnYeniOyun.Text = "Yeni Oyun";
            this.btnYeniOyun.UseVisualStyleBackColor = true;
            this.btnYeniOyun.Click += new System.EventHandler(this.btnYeniOyun_Click);
            // 
            // btnKural
            // 
            this.btnKural.ForeColor = System.Drawing.Color.SaddleBrown;
            this.btnKural.Location = new System.Drawing.Point(3, 126);
            this.btnKural.Name = "btnKural";
            this.btnKural.Size = new System.Drawing.Size(164, 31);
            this.btnKural.TabIndex = 2;
            this.btnKural.Text = "Oyun Kuralları";
            this.btnKural.UseVisualStyleBackColor = true;
            this.btnKural.Click += new System.EventHandler(this.btnKural_Click);
            // 
            // btnCikisYap
            // 
            this.btnCikisYap.ForeColor = System.Drawing.Color.DarkOliveGreen;
            this.btnCikisYap.Location = new System.Drawing.Point(5, 181);
            this.btnCikisYap.Name = "btnCikisYap";
            this.btnCikisYap.Size = new System.Drawing.Size(141, 35);
            this.btnCikisYap.TabIndex = 4;
            this.btnCikisYap.Text = "Çıkış Yap";
            this.btnCikisYap.UseVisualStyleBackColor = true;
            this.btnCikisYap.Click += new System.EventHandler(this.btnCikisYap_Click);
            // 
            // dgvSonSkorlar
            // 
            this.dgvSonSkorlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSonSkorlar.Location = new System.Drawing.Point(261, 243);
            this.dgvSonSkorlar.Name = "dgvSonSkorlar";
            this.dgvSonSkorlar.RowHeadersWidth = 62;
            this.dgvSonSkorlar.RowTemplate.Height = 28;
            this.dgvSonSkorlar.Size = new System.Drawing.Size(509, 195);
            this.dgvSonSkorlar.TabIndex = 5;
            // 
            // FrmAnaMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvSonSkorlar);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.grpSeviyeSec);
            this.Controls.Add(this.lblHosGeldin);
            this.Controls.Add(this.label1);
            this.Name = "FrmAnaMenu";
            this.Text = "Ana Menu";
            this.Load += new System.EventHandler(this.FrmAnaMenu_Load);
            this.grpSeviyeSec.ResumeLayout(false);
            this.grpSeviyeSec.PerformLayout();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSonSkorlar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblHosGeldin;
        private System.Windows.Forms.GroupBox grpSeviyeSec;
        private System.Windows.Forms.Button btnOyunaBasla;
        private System.Windows.Forms.RadioButton radioButton3;
        private System.Windows.Forms.RadioButton rbSeviye2;
        private System.Windows.Forms.RadioButton rbSeviye1;
        private System.Windows.Forms.Button btnIstatistikler;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnYeniOyun;
        private System.Windows.Forms.Button btnKural;
        private System.Windows.Forms.Button btnCikisYap;
        private System.Windows.Forms.DataGridView dgvSonSkorlar;
    }
}