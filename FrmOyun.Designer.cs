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
            this.lblYon = new System.Windows.Forms.Label();
            this.lstKomutlar = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnIleri = new System.Windows.Forms.Button();
            this.btnSolaDon = new System.Windows.Forms.Button();
            this.btnSagDon = new System.Windows.Forms.Button();
            this.lblBilgi = new System.Windows.Forms.Label();
            this.tmrYurutucu = new System.Windows.Forms.Timer(this.components);
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuOyun = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCalistir = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTemizle = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAnaMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuYeniLabirent = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDosya = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuKaydet = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuYukle = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuYardim = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNasılOynanır = new System.Windows.Forms.ToolStripMenuItem();
            this.btnGeriAl = new System.Windows.Forms.Button();
            this.btn_durdur = new System.Windows.Forms.Button();
            this.trk_hiz = new System.Windows.Forms.TrackBar();
            this.lbl_hiz = new System.Windows.Forms.Label();
            this.btnAdim = new System.Windows.Forms.Button();
            this.lblHiz = new System.Windows.Forms.Label();
            this.btnRedo = new System.Windows.Forms.Button();
            this.btnUp = new System.Windows.Forms.Button();
            this.btnDown = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.nudRepeat = new System.Windows.Forms.NumericUpDown();
            this.btnRepeat = new System.Windows.Forms.Button();
            this.btnEndRepeat = new System.Windows.Forms.Button();
            this.pnlLabirent.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trk_hiz)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRepeat)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlLabirent
            // 
            this.pnlLabirent.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlLabirent.Controls.Add(this.lblYon);
            this.pnlLabirent.Location = new System.Drawing.Point(11, 160);
            this.pnlLabirent.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlLabirent.Name = "pnlLabirent";
            this.pnlLabirent.Size = new System.Drawing.Size(560, 560);
            this.pnlLabirent.TabIndex = 0;
            // 
            // lblYon
            // 
            this.lblYon.BackColor = System.Drawing.Color.Transparent;
            this.lblYon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblYon.Font = new System.Drawing.Font("Arial", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblYon.Location = new System.Drawing.Point(0, 0);
            this.lblYon.Name = "lblYon";
            this.lblYon.Size = new System.Drawing.Size(716, 795);
            this.lblYon.TabIndex = 18;
            this.lblYon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lstKomutlar
            // 
            this.lstKomutlar.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lstKomutlar.FormattingEnabled = true;
            this.lstKomutlar.ItemHeight = 20;
            this.lstKomutlar.Location = new System.Drawing.Point(988, 78);
            this.lstKomutlar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.lstKomutlar.Name = "lstKomutlar";
            this.lstKomutlar.Size = new System.Drawing.Size(234, 404);
            this.lstKomutlar.TabIndex = 1;
            this.lstKomutlar.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.lstKomutlar_DrawItem);
            this.lstKomutlar.SelectedIndexChanged += new System.EventHandler(this.lstKomutlar_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(990, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(161, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "Algorithm Commands";
            // 
            // btnIleri
            // 
            this.btnIleri.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnIleri.Location = new System.Drawing.Point(871, 78);
            this.btnIleri.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnIleri.Name = "btnIleri";
            this.btnIleri.Size = new System.Drawing.Size(107, 34);
            this.btnIleri.TabIndex = 3;
            this.btnIleri.Text = "⬆ Forward";
            this.btnIleri.UseVisualStyleBackColor = false;
            this.btnIleri.Click += new System.EventHandler(this.btnForward_Click);
            // 
            // btnSolaDon
            // 
            this.btnSolaDon.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnSolaDon.Location = new System.Drawing.Point(871, 116);
            this.btnSolaDon.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSolaDon.Name = "btnSolaDon";
            this.btnSolaDon.Size = new System.Drawing.Size(107, 42);
            this.btnSolaDon.TabIndex = 4;
            this.btnSolaDon.Text = "⟲ Turn Left";
            this.btnSolaDon.UseVisualStyleBackColor = false;
            this.btnSolaDon.Click += new System.EventHandler(this.btnTurnLeft_Click);
            // 
            // btnSagDon
            // 
            this.btnSagDon.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnSagDon.Location = new System.Drawing.Point(853, 164);
            this.btnSagDon.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSagDon.Name = "btnSagDon";
            this.btnSagDon.Size = new System.Drawing.Size(128, 49);
            this.btnSagDon.TabIndex = 5;
            this.btnSagDon.Text = "⟳ Turn Right";
            this.btnSagDon.UseVisualStyleBackColor = false;
            this.btnSagDon.Click += new System.EventHandler(this.btnTurnRight_Click);
            // 
            // lblBilgi
            // 
            this.lblBilgi.AutoSize = true;
            this.lblBilgi.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblBilgi.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBilgi.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblBilgi.Location = new System.Drawing.Point(6, 108);
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Size = new System.Drawing.Size(351, 32);
            this.lblBilgi.TabIndex = 8;
            this.lblBilgi.Text = "Player: --- | Level: 1 | Score: 0";
            // 
            // tmrYurutucu
            // 
            this.tmrYurutucu.Interval = 500;
            this.tmrYurutucu.Tick += new System.EventHandler(this.tmrExecutor_Tick);
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuOyun,
            this.mnuDosya,
            this.mnuYardim});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(7, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(1222, 33);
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
            this.mnuOyun.Size = new System.Drawing.Size(74, 29);
            this.mnuOyun.Text = "Game";
            this.mnuOyun.Click += new System.EventHandler(this.mnuGame_Click);
            // 
            // mnuCalistir
            // 
            this.mnuCalistir.BackColor = System.Drawing.Color.ForestGreen;
            this.mnuCalistir.Name = "mnuCalistir";
            this.mnuCalistir.Size = new System.Drawing.Size(287, 34);
            this.mnuCalistir.Text = "▶ Run Code";
            this.mnuCalistir.Click += new System.EventHandler(this.mnuRun_Click);
            // 
            // mnuTemizle
            // 
            this.mnuTemizle.BackColor = System.Drawing.Color.Red;
            this.mnuTemizle.Name = "mnuTemizle";
            this.mnuTemizle.Size = new System.Drawing.Size(287, 34);
            this.mnuTemizle.Text = "❌ Clear";
            this.mnuTemizle.Click += new System.EventHandler(this.mnuClear_Click);
            // 
            // mnuAnaMenu
            // 
            this.mnuAnaMenu.BackColor = System.Drawing.SystemColors.GrayText;
            this.mnuAnaMenu.Name = "mnuAnaMenu";
            this.mnuAnaMenu.Size = new System.Drawing.Size(287, 34);
            this.mnuAnaMenu.Text = "↩ Back to Main Menu";
            this.mnuAnaMenu.Click += new System.EventHandler(this.mnuMainMenu_Click);
            // 
            // mnuYeniLabirent
            // 
            this.mnuYeniLabirent.Name = "mnuYeniLabirent";
            this.mnuYeniLabirent.Size = new System.Drawing.Size(287, 34);
            this.mnuYeniLabirent.Text = "🔄 Restart Game";
            this.mnuYeniLabirent.Click += new System.EventHandler(this.mnuNewMaze_Click);
            // 
            // mnuDosya
            // 
            this.mnuDosya.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuKaydet,
            this.mnuYukle});
            this.mnuDosya.Name = "mnuDosya";
            this.mnuDosya.Size = new System.Drawing.Size(147, 29);
            this.mnuDosya.Text = "File Operations";
            // 
            // mnuKaydet
            // 
            this.mnuKaydet.Name = "mnuKaydet";
            this.mnuKaydet.Size = new System.Drawing.Size(222, 34);
            this.mnuKaydet.Text = "💾 Save (.txt)";
            this.mnuKaydet.Click += new System.EventHandler(this.mnuSave_Click);
            // 
            // mnuYukle
            // 
            this.mnuYukle.Name = "mnuYukle";
            this.mnuYukle.Size = new System.Drawing.Size(222, 34);
            this.mnuYukle.Text = "📂 Load (.txt)";
            this.mnuYukle.Click += new System.EventHandler(this.mnuLoad_Click);
            // 
            // mnuYardim
            // 
            this.mnuYardim.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuNasılOynanır});
            this.mnuYardim.Name = "mnuYardim";
            this.mnuYardim.Size = new System.Drawing.Size(65, 29);
            this.mnuYardim.Text = "Help";
            // 
            // mnuNasılOynanır
            // 
            this.mnuNasılOynanır.Name = "mnuNasılOynanır";
            this.mnuNasılOynanır.Size = new System.Drawing.Size(248, 34);
            this.mnuNasılOynanır.Text = "❓ How to Play?";
            this.mnuNasılOynanır.Click += new System.EventHandler(this.mnuHowToPlay_Click);
            // 
            // btnGeriAl
            // 
            this.btnGeriAl.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnGeriAl.Location = new System.Drawing.Point(874, 309);
            this.btnGeriAl.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnGeriAl.Name = "btnGeriAl";
            this.btnGeriAl.Size = new System.Drawing.Size(107, 38);
            this.btnGeriAl.TabIndex = 13;
            this.btnGeriAl.Text = "Undo";
            this.btnGeriAl.UseVisualStyleBackColor = false;
            this.btnGeriAl.Click += new System.EventHandler(this.btnUndo_Click);
            // 
            // btn_durdur
            // 
            this.btn_durdur.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_durdur.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_durdur.Location = new System.Drawing.Point(874, 445);
            this.btn_durdur.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_durdur.Name = "btn_durdur";
            this.btn_durdur.Size = new System.Drawing.Size(107, 38);
            this.btn_durdur.TabIndex = 14;
            this.btn_durdur.Text = "Stop";
            this.btn_durdur.UseVisualStyleBackColor = false;
            this.btn_durdur.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // trk_hiz
            // 
            this.trk_hiz.Location = new System.Drawing.Point(819, 600);
            this.trk_hiz.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.trk_hiz.Maximum = 5;
            this.trk_hiz.Minimum = 1;
            this.trk_hiz.Name = "trk_hiz";
            this.trk_hiz.Size = new System.Drawing.Size(248, 69);
            this.trk_hiz.TabIndex = 15;
            this.trk_hiz.Value = 3;
            this.trk_hiz.ValueChanged += new System.EventHandler(this.trkSpeed_ValueChanged);
            // 
            // lbl_hiz
            // 
            this.lbl_hiz.AutoSize = true;
            this.lbl_hiz.ForeColor = System.Drawing.Color.Maroon;
            this.lbl_hiz.Location = new System.Drawing.Point(831, 561);
            this.lbl_hiz.Name = "lbl_hiz";
            this.lbl_hiz.Size = new System.Drawing.Size(60, 20);
            this.lbl_hiz.TabIndex = 16;
            this.lbl_hiz.Text = "Speed:";
            // 
            // btnAdim
            // 
            this.btnAdim.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnAdim.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAdim.Location = new System.Drawing.Point(874, 400);
            this.btnAdim.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnAdim.Name = "btnAdim";
            this.btnAdim.Size = new System.Drawing.Size(107, 38);
            this.btnAdim.TabIndex = 17;
            this.btnAdim.Text = "Step";
            this.btnAdim.UseVisualStyleBackColor = false;
            this.btnAdim.Click += new System.EventHandler(this.btnStep_Click);
            // 
            // lblHiz
            // 
            this.lblHiz.AutoSize = true;
            this.lblHiz.Location = new System.Drawing.Point(849, 669);
            this.lblHiz.Name = "lblHiz";
            this.lblHiz.Size = new System.Drawing.Size(60, 20);
            this.lblHiz.TabIndex = 18;
            this.lblHiz.Text = "Speed:";
            // 
            // btnRedo
            // 
            this.btnRedo.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnRedo.Location = new System.Drawing.Point(874, 354);
            this.btnRedo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnRedo.Name = "btnRedo";
            this.btnRedo.Size = new System.Drawing.Size(107, 39);
            this.btnRedo.TabIndex = 19;
            this.btnRedo.Text = "Redo";
            this.btnRedo.UseVisualStyleBackColor = false;
            this.btnRedo.Click += new System.EventHandler(this.btnRedo_Click);
            // 
            // btnUp
            // 
            this.btnUp.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnUp.Location = new System.Drawing.Point(871, 219);
            this.btnUp.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnUp.Name = "btnUp";
            this.btnUp.Size = new System.Drawing.Size(107, 38);
            this.btnUp.TabIndex = 20;
            this.btnUp.Text = "Turn Up";
            this.btnUp.UseVisualStyleBackColor = false;
            this.btnUp.Click += new System.EventHandler(this.btnUp_Click);
            // 
            // btnDown
            // 
            this.btnDown.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnDown.Location = new System.Drawing.Point(871, 264);
            this.btnDown.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnDown.Name = "btnDown";
            this.btnDown.Size = new System.Drawing.Size(107, 38);
            this.btnDown.TabIndex = 21;
            this.btnDown.Text = "Turn Down";
            this.btnDown.UseVisualStyleBackColor = false;
            this.btnDown.Click += new System.EventHandler(this.btnDown_Click);
            // 
            // btnRemove
            // 
            this.btnRemove.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnRemove.Enabled = false;
            this.btnRemove.Location = new System.Drawing.Point(874, 491);
            this.btnRemove.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(107, 38);
            this.btnRemove.TabIndex = 22;
            this.btnRemove.Text = "Remove";
            this.btnRemove.UseVisualStyleBackColor = false;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // nudRepeat
            // 
            this.nudRepeat.BackColor = System.Drawing.SystemColors.Info;
            this.nudRepeat.Location = new System.Drawing.Point(988, 500);
            this.nudRepeat.Maximum = new decimal(new int[] {
            9,
            0,
            0,
            0});
            this.nudRepeat.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.nudRepeat.Name = "nudRepeat";
            this.nudRepeat.Size = new System.Drawing.Size(120, 26);
            this.nudRepeat.TabIndex = 23;
            this.nudRepeat.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // btnRepeat
            // 
            this.btnRepeat.BackColor = System.Drawing.Color.LightCoral;
            this.btnRepeat.Location = new System.Drawing.Point(988, 535);
            this.btnRepeat.Name = "btnRepeat";
            this.btnRepeat.Size = new System.Drawing.Size(111, 56);
            this.btnRepeat.TabIndex = 24;
            this.btnRepeat.Text = "Repeat Commands";
            this.btnRepeat.UseVisualStyleBackColor = false;
            this.btnRepeat.Click += new System.EventHandler(this.btnRepeat_Click);
            // 
            // btnEndRepeat
            // 
            this.btnEndRepeat.BackColor = System.Drawing.Color.Maroon;
            this.btnEndRepeat.Location = new System.Drawing.Point(1105, 535);
            this.btnEndRepeat.Name = "btnEndRepeat";
            this.btnEndRepeat.Size = new System.Drawing.Size(115, 56);
            this.btnEndRepeat.TabIndex = 25;
            this.btnEndRepeat.Text = "End of Repeat";
            this.btnEndRepeat.UseVisualStyleBackColor = false;
            this.btnEndRepeat.Click += new System.EventHandler(this.btnEndRepeat_Click);
            // 
            // FrmOyun
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1222, 975);
            this.Controls.Add(this.btnEndRepeat);
            this.Controls.Add(this.btnRepeat);
            this.Controls.Add(this.nudRepeat);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnDown);
            this.Controls.Add(this.btnUp);
            this.Controls.Add(this.btnRedo);
            this.Controls.Add(this.lblHiz);
            this.Controls.Add(this.btnAdim);
            this.Controls.Add(this.lbl_hiz);
            this.Controls.Add(this.trk_hiz);
            this.Controls.Add(this.btn_durdur);
            this.Controls.Add(this.btnGeriAl);
            this.Controls.Add(this.lblBilgi);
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
            this.Text = "Algorithm Labyrinth";
            this.Load += new System.EventHandler(this.FrmOyun_Load);
            this.pnlLabirent.ResumeLayout(false);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trk_hiz)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRepeat)).EndInit();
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
        private System.Windows.Forms.Button btn_durdur;
        private System.Windows.Forms.TrackBar trk_hiz;
        private System.Windows.Forms.Label lbl_hiz;
        private System.Windows.Forms.Button btnAdim;
        private System.Windows.Forms.Label lblYon;
        private System.Windows.Forms.Label lblHiz;
        private System.Windows.Forms.Button btnRedo;
        private System.Windows.Forms.Button btnUp;
        private System.Windows.Forms.Button btnDown;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.NumericUpDown nudRepeat;
        private System.Windows.Forms.Button btnRepeat;
        private System.Windows.Forms.Button btnEndRepeat;
    }
}
