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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea5 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend5 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series5 = new System.Windows.Forms.DataVisualization.Charting.Series();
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
            chartArea5.Name = "ChartArea1";
            this.chartSkor.ChartAreas.Add(chartArea5);
            legend5.Name = "Legend1";
            this.chartSkor.Legends.Add(legend5);
            this.chartSkor.Location = new System.Drawing.Point(12, 68);
            this.chartSkor.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.chartSkor.Name = "chartSkor";
            series5.ChartArea = "ChartArea1";
            series5.Legend = "Legend1";
            series5.Name = "Series1";
            this.chartSkor.Series.Add(series5);
            this.chartSkor.Size = new System.Drawing.Size(306, 240);
            this.chartSkor.TabIndex = 0;
            this.chartSkor.Text = "chart1";
            // 
            // dgvTumSkor
            // 
            this.dgvTumSkor.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTumSkor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTumSkor.Location = new System.Drawing.Point(331, 68);
            this.dgvTumSkor.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvTumSkor.Name = "dgvTumSkor";
            this.dgvTumSkor.ReadOnly = true;
            this.dgvTumSkor.RowHeadersWidth = 62;
            this.dgvTumSkor.RowTemplate.Height = 28;
            this.dgvTumSkor.Size = new System.Drawing.Size(368, 240);
            this.dgvTumSkor.TabIndex = 1;
            // 
            // lblOzet
            // 
            this.lblOzet.AutoSize = true;
            this.lblOzet.Location = new System.Drawing.Point(30, 9);
            this.lblOzet.Name = "lblOzet";
            this.lblOzet.Size = new System.Drawing.Size(232, 16);
            this.lblOzet.TabIndex = 2;
            this.lblOzet.Text = "Player:|Total Games: 0 | High Score: 0";
            // 
            // btnRaporuKaydet
            // 
            this.btnRaporuKaydet.Location = new System.Drawing.Point(57, 313);
            this.btnRaporuKaydet.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnRaporuKaydet.Name = "btnRaporuKaydet";
            this.btnRaporuKaydet.Size = new System.Drawing.Size(132, 36);
            this.btnRaporuKaydet.TabIndex = 3;
            this.btnRaporuKaydet.Text = "Save Report";
            this.btnRaporuKaydet.UseVisualStyleBackColor = true;
            this.btnRaporuKaydet.Click += new System.EventHandler(this.btnSaveReport_Click);
            // 
            // btnKapat
            // 
            this.btnKapat.Location = new System.Drawing.Point(396, 312);
            this.btnKapat.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(129, 37);
            this.btnKapat.TabIndex = 4;
            this.btnKapat.Text = "Close";
            this.btnKapat.UseVisualStyleBackColor = true;
            this.btnKapat.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // FrmIstatistik
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(711, 360);
            this.Controls.Add(this.btnKapat);
            this.Controls.Add(this.btnRaporuKaydet);
            this.Controls.Add(this.lblOzet);
            this.Controls.Add(this.dgvTumSkor);
            this.Controls.Add(this.chartSkor);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FrmIstatistik";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Code Explorer - Scores and Chart Analysis";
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
