namespace Logic_Maze
{
    partial class FrmIstatistik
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.chartSkor = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.dgvTumSkor = new System.Windows.Forms.DataGridView();
            this.lblOzet = new System.Windows.Forms.Label();
            this.btnRaporuKaydet = new System.Windows.Forms.Button();
            this.btnKapat = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.chartSkor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTumSkor)).BeginInit();
            this.SuspendLayout();
            // 
            // chartSkor
            // 
            chartArea3.Name = "ChartArea1";
            this.chartSkor.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            this.chartSkor.Legends.Add(legend3);
            this.chartSkor.Location = new System.Drawing.Point(12, 52);
            this.chartSkor.Name = "chartSkor";
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            this.chartSkor.Series.Add(series3);
            this.chartSkor.Size = new System.Drawing.Size(344, 300);
            this.chartSkor.TabIndex = 0;
            this.chartSkor.Text = "chart1";
            // 
            // dgvTumSkor
            // 
            this.dgvTumSkor.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTumSkor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTumSkor.Location = new System.Drawing.Point(374, 52);
            this.dgvTumSkor.Name = "dgvTumSkor";
            this.dgvTumSkor.ReadOnly = true;
            this.dgvTumSkor.RowHeadersWidth = 62;
            this.dgvTumSkor.RowTemplate.Height = 28;
            this.dgvTumSkor.Size = new System.Drawing.Size(414, 300);
            this.dgvTumSkor.TabIndex = 1;
            // 
            // lblOzet
            // 
            this.lblOzet.AutoSize = true;
            this.lblOzet.Location = new System.Drawing.Point(28, 9);
            this.lblOzet.Name = "lblOzet";
            this.lblOzet.Size = new System.Drawing.Size(267, 20);
            this.lblOzet.TabIndex = 2;
            this.lblOzet.Text = "Toplam Oyun: 0 | En Yüksek Puan: 0";
            // 
            // btnRaporuKaydet
            // 
            this.btnRaporuKaydet.Location = new System.Drawing.Point(85, 381);
            this.btnRaporuKaydet.Name = "btnRaporuKaydet";
            this.btnRaporuKaydet.Size = new System.Drawing.Size(149, 45);
            this.btnRaporuKaydet.TabIndex = 3;
            this.btnRaporuKaydet.Text = "Raporu Kaydet";
            this.btnRaporuKaydet.UseVisualStyleBackColor = true;
            this.btnRaporuKaydet.Click += new System.EventHandler(this.btnRaporuKaydet_Click);
            // 
            // btnKapat
            // 
            this.btnKapat.Location = new System.Drawing.Point(417, 380);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(145, 46);
            this.btnKapat.TabIndex = 4;
            this.btnKapat.Text = "Kapat";
            this.btnKapat.UseVisualStyleBackColor = true;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
            // 
            // FrmIstatistik
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnKapat);
            this.Controls.Add(this.btnRaporuKaydet);
            this.Controls.Add(this.lblOzet);
            this.Controls.Add(this.dgvTumSkor);
            this.Controls.Add(this.chartSkor);
            this.Name = "FrmIstatistik";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kod Kaşifi - Skorlar ve Grafik Analizi";
            this.Load += new System.EventHandler(this.FrmIstatistik_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chartSkor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTumSkor)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chartSkor;
        private System.Windows.Forms.DataGridView dgvTumSkor;
        private System.Windows.Forms.Label lblOzet;
        private System.Windows.Forms.Button btnRaporuKaydet;
        private System.Windows.Forms.Button btnKapat;
    }
}