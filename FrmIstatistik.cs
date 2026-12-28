using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Logic_Maze
{
    public partial class FrmIstatistik : Form
    {
        public FrmIstatistik()
        {
            InitializeComponent();
            FormClosed += (s, e) => Application.Exit();
        }

        private void FrmIstatistik_Load(object sender, EventArgs e)
        {
            LoadChart();
        }


        public void LoadChart()
        {
            // datagridview for the logged-in user's scores
            DataTable dt = VeriErisim.GetScores(Database.KullaniciId, kronolojik: true);
            dgvTumSkor.DataSource = dt;

            // chart settings and loading data
            chartSkor.Series.Clear();
            chartSkor.Titles.Clear();
            chartSkor.Titles.Add(Database.KullaniciAdi + " Score Chart");

            Series series = new Series("Scores");
            series.ChartType = SeriesChartType.Column;// Set the chart type to Column (can also be Line)
            series.IsValueShownAsLabel = true; // Show values on the chart

            int yuksekPuan = 0;
            int oyunSayaci = 1;

            foreach (DataRow row in dt.Rows)
            {
                int puan = int.Parse(row["Score"].ToString());
                int seviye = int.Parse(row["Level"].ToString());
                if (puan > yuksekPuan) yuksekPuan = puan;
                series.Points.AddXY("Game " + oyunSayaci + " (Level " + seviye + ")", puan);
                oyunSayaci++;
            }
            chartSkor.Series.Add(series);

            lblOzet.Text = $"Player: {Database.KullaniciAdi}\n" +
                $"Total Games: {dt.Rows.Count}\n" +
                $"High Score: {yuksekPuan}";
        }

        private void btnSaveReport_Click(object sender, EventArgs e)
        {
            if(dgvTumSkor.Rows.Count == 0)
            {
                MessageBox.Show("There is no data to save.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
               
            string filePath = "SkorRaporu.txt";
            using(StreamWriter sw = new StreamWriter(filePath))
            {
                sw.WriteLine("Player: " + Database.KullaniciAdi);
                sw.WriteLine("Total Games: " + dgvTumSkor.Rows.Count);
                sw.WriteLine("Report Date: " + DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"));
                //    sw.WriteLine("High Score: " + dgvTumSkor.Rows.Cast<DataGridViewRow>().Max(r => Convert.ToInt32(r.Cells["Puan"].Value)));
                sw.WriteLine("--------------------");
                //    sw.WriteLine("Game No\tLevel\tScore\tMoves");

                foreach (DataGridViewRow row in dgvTumSkor.Rows)
                {
                    if (row.IsNewRow) continue;
                    {
                        sw.WriteLine($"Game No: {row.Cells["Game No"].Value} | Level: {row.Cells["Level"].Value} " +
                            $"| Score: {row.Cells["Score"].Value} | Moves: {row.Cells["Moves"].Value}");
                    }
                }
                MessageBox.Show("Report saved successfully: " + filePath, "Report Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
