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
            this.rbLevel3 = new System.Windows.Forms.RadioButton();
            this.rbSeviye2 = new System.Windows.Forms.RadioButton();
            this.rbSeviye1 = new System.Windows.Forms.RadioButton();
            this.btnIstatistikler = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnCikisYap = new System.Windows.Forms.Button();
            this.btnKural = new System.Windows.Forms.Button();
            this.btnYeniOyun = new System.Windows.Forms.Button();
            this.dgvSonSkorlar = new System.Windows.Forms.DataGridView();
            this.lbl_dgvDatas = new System.Windows.Forms.Label();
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
            this.label1.Location = new System.Drawing.Point(202, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(164, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "Main Menu";
            // 
            // lblHosGeldin
            // 
            this.lblHosGeldin.AutoSize = true;
            this.lblHosGeldin.ForeColor = System.Drawing.Color.Crimson;
            this.lblHosGeldin.Location = new System.Drawing.Point(20, 74);
            this.lblHosGeldin.Name = "lblHosGeldin";
            this.lblHosGeldin.Size = new System.Drawing.Size(113, 16);
            this.lblHosGeldin.TabIndex = 1;
            this.lblHosGeldin.Text = "Welcome, Player!";
            // 
            // grpSeviyeSec
            // 
            this.grpSeviyeSec.Controls.Add(this.btnOyunaBasla);
            this.grpSeviyeSec.Controls.Add(this.rbLevel3);
            this.grpSeviyeSec.Controls.Add(this.rbSeviye2);
            this.grpSeviyeSec.Controls.Add(this.rbSeviye1);
            this.grpSeviyeSec.ForeColor = System.Drawing.Color.DarkGoldenrod;
            this.grpSeviyeSec.Location = new System.Drawing.Point(23, 110);
            this.grpSeviyeSec.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grpSeviyeSec.Name = "grpSeviyeSec";
            this.grpSeviyeSec.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grpSeviyeSec.Size = new System.Drawing.Size(204, 204);
            this.grpSeviyeSec.TabIndex = 2;
            this.grpSeviyeSec.TabStop = false;
            this.grpSeviyeSec.Text = "Level Selection";
            // 
            // btnOyunaBasla
            // 
            this.btnOyunaBasla.ForeColor = System.Drawing.Color.OliveDrab;
            this.btnOyunaBasla.Location = new System.Drawing.Point(14, 148);
            this.btnOyunaBasla.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnOyunaBasla.Name = "btnOyunaBasla";
            this.btnOyunaBasla.Size = new System.Drawing.Size(127, 44);
            this.btnOyunaBasla.TabIndex = 3;
            this.btnOyunaBasla.Text = "Start Game";
            this.btnOyunaBasla.UseVisualStyleBackColor = true;
            this.btnOyunaBasla.Click += new System.EventHandler(this.btnStartGame_Click);
            // 
            // rbLevel3
            // 
            this.rbLevel3.AutoSize = true;
            this.rbLevel3.ForeColor = System.Drawing.Color.DarkMagenta;
            this.rbLevel3.Location = new System.Drawing.Point(5, 107);
            this.rbLevel3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rbLevel3.Name = "rbLevel3";
            this.rbLevel3.Size = new System.Drawing.Size(130, 20);
            this.rbLevel3.TabIndex = 3;
            this.rbLevel3.Text = "Level 3: Complex";
            this.rbLevel3.UseVisualStyleBackColor = true;
            // 
            // rbSeviye2
            // 
            this.rbSeviye2.AutoSize = true;
            this.rbSeviye2.Location = new System.Drawing.Point(5, 69);
            this.rbSeviye2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rbSeviye2.Name = "rbSeviye2";
            this.rbSeviye2.Size = new System.Drawing.Size(174, 20);
            this.rbSeviye2.TabIndex = 3;
            this.rbSeviye2.Text = "Level 2: Maze with Traps";
            this.rbSeviye2.UseVisualStyleBackColor = true;
            // 
            // rbSeviye1
            // 
            this.rbSeviye1.AutoSize = true;
            this.rbSeviye1.Checked = true;
            this.rbSeviye1.ForeColor = System.Drawing.Color.DarkCyan;
            this.rbSeviye1.Location = new System.Drawing.Point(5, 36);
            this.rbSeviye1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rbSeviye1.Name = "rbSeviye1";
            this.rbSeviye1.Size = new System.Drawing.Size(170, 20);
            this.rbSeviye1.TabIndex = 3;
            this.rbSeviye1.TabStop = true;
            this.rbSeviye1.Text = "Level 1: Basic Algorithm";
            this.rbSeviye1.UseVisualStyleBackColor = true;
            // 
            // btnIstatistikler
            // 
            this.btnIstatistikler.ForeColor = System.Drawing.Color.ForestGreen;
            this.btnIstatistikler.Location = new System.Drawing.Point(4, 49);
            this.btnIstatistikler.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnIstatistikler.Name = "btnIstatistikler";
            this.btnIstatistikler.Size = new System.Drawing.Size(160, 32);
            this.btnIstatistikler.TabIndex = 3;
            this.btnIstatistikler.Text = "Scores and Charts";
            this.btnIstatistikler.UseVisualStyleBackColor = true;
            this.btnIstatistikler.Click += new System.EventHandler(this.btnStatistics_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.AliceBlue;
            this.panel1.Controls.Add(this.btnCikisYap);
            this.panel1.Controls.Add(this.btnKural);
            this.panel1.Controls.Add(this.btnIstatistikler);
            this.panel1.Controls.Add(this.btnYeniOyun);
            this.panel1.Location = new System.Drawing.Point(536, 10);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(172, 175);
            this.panel1.TabIndex = 4;
            // 
            // btnCikisYap
            // 
            this.btnCikisYap.ForeColor = System.Drawing.Color.DarkOliveGreen;
            this.btnCikisYap.Location = new System.Drawing.Point(4, 145);
            this.btnCikisYap.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnCikisYap.Name = "btnCikisYap";
            this.btnCikisYap.Size = new System.Drawing.Size(125, 28);
            this.btnCikisYap.TabIndex = 4;
            this.btnCikisYap.Text = "Log Out";
            this.btnCikisYap.UseVisualStyleBackColor = true;
            this.btnCikisYap.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnKural
            // 
            this.btnKural.ForeColor = System.Drawing.Color.SaddleBrown;
            this.btnKural.Location = new System.Drawing.Point(3, 101);
            this.btnKural.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnKural.Name = "btnKural";
            this.btnKural.Size = new System.Drawing.Size(146, 25);
            this.btnKural.TabIndex = 2;
            this.btnKural.Text = "Game Rules";
            this.btnKural.UseVisualStyleBackColor = true;
            this.btnKural.Click += new System.EventHandler(this.btnRules_Click);
            // 
            // btnYeniOyun
            // 
            this.btnYeniOyun.ForeColor = System.Drawing.Color.IndianRed;
            this.btnYeniOyun.Location = new System.Drawing.Point(3, 2);
            this.btnYeniOyun.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnYeniOyun.Name = "btnYeniOyun";
            this.btnYeniOyun.Size = new System.Drawing.Size(100, 26);
            this.btnYeniOyun.TabIndex = 0;
            this.btnYeniOyun.Text = "New Game";
            this.btnYeniOyun.UseVisualStyleBackColor = true;
            this.btnYeniOyun.Click += new System.EventHandler(this.btnNewGame_Click);
            // 
            // dgvSonSkorlar
            // 
            this.dgvSonSkorlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSonSkorlar.Location = new System.Drawing.Point(248, 204);
            this.dgvSonSkorlar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvSonSkorlar.Name = "dgvSonSkorlar";
            this.dgvSonSkorlar.RowHeadersWidth = 62;
            this.dgvSonSkorlar.RowTemplate.Height = 28;
            this.dgvSonSkorlar.Size = new System.Drawing.Size(470, 156);
            this.dgvSonSkorlar.TabIndex = 5;
            // 
            // lbl_dgvDatas
            // 
            this.lbl_dgvDatas.AutoSize = true;
            this.lbl_dgvDatas.Font = new System.Drawing.Font("Microsoft Uighur", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_dgvDatas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lbl_dgvDatas.Location = new System.Drawing.Point(270, 183);
            this.lbl_dgvDatas.Name = "lbl_dgvDatas";
            this.lbl_dgvDatas.Size = new System.Drawing.Size(171, 19);
            this.lbl_dgvDatas.TabIndex = 6;
            this.lbl_dgvDatas.Text = "Shows Highest Level And Score In ASC";
            // 
            // FrmAnaMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(722, 371);
            this.Controls.Add(this.lbl_dgvDatas);
            this.Controls.Add(this.dgvSonSkorlar);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.grpSeviyeSec);
            this.Controls.Add(this.lblHosGeldin);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FrmAnaMenu";
            this.Text = "Main Menu";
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
        private System.Windows.Forms.RadioButton rbLevel3;
        private System.Windows.Forms.RadioButton rbSeviye2;
        private System.Windows.Forms.RadioButton rbSeviye1;
        private System.Windows.Forms.Button btnIstatistikler;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnYeniOyun;
        private System.Windows.Forms.Button btnKural;
        private System.Windows.Forms.Button btnCikisYap;
        private System.Windows.Forms.DataGridView dgvSonSkorlar;
        private System.Windows.Forms.Label lbl_dgvDatas;
    }
}
