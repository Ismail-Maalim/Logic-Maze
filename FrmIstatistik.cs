using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;
using System.IO;
using Logic_Maze;
using System.Windows.Forms.DataVisualization.Charting;

namespace Logic_Maze
{
    public partial class FrmIstatistik : Form
    {
        public FrmIstatistik()
        {
            InitializeComponent();
        }

        private void FrmIstatistik_Load(object sender, EventArgs e)
        {
            grafikYukle();
        }


        public void grafikYukle()
        {
            using (SQLiteConnection con = new SQLiteConnection(Database.Veritabani.ConnectionString))
            {
                con.Open();
                // datagridview for the logged-in user's scores
                string sql = "SELECT Id AS 'Oyun No', Seviye, Puan, HamleSayisi AS 'Action Count' FROM Skor " +
                    "WHERE KullaniciId = @KullaniciId " +
                    "ORDER BY Id ASC";
                SQLiteDataAdapter da = new SQLiteDataAdapter(sql, con);
                da.SelectCommand.Parameters.AddWithValue("@KullaniciId", Database.KullaniciId);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvTumSkor.DataSource = dt;

                //chart ayarlari ve verileri yükleme
                chartSkor.Series.Clear();
                chartSkor.Titles.Clear();
                chartSkor.Titles.Add(Database.KullaniciAdi + "Puan Grafiği");

                Series series = new Series("Puanlar");
                series.ChartType = SeriesChartType.Column;// Set the chart type to Column Line ile yapilabilir
                series.IsValueShownAsLabel = true; // Show values on the chart
                                                   //  chartSkor.Series.Add(series);
                int yuksekPuan = 0;
                int oyunSayaci = 1;

                foreach (DataRow row in dt.Rows)
                {
                    int puan = Convert.ToInt32(row["Puan"]);
                    int seviye = Convert.ToInt32(row["Seviye"]);
                    if (puan > yuksekPuan)
                    {
                        yuksekPuan = puan;
                    }
                    series.Points.AddXY("Oyun " + oyunSayaci + " (Seviye " + seviye + ")", puan);
                    oyunSayaci++;
                }
                chartSkor.Series.Add(series);

                lblOzet.Text = $"Oyuncu: {Database.KullaniciAdi}\n" +
                    $"Toplam Oyun Sayısı: {dt.Rows.Count}\n" +
                    $"En Yüksek Puan: {yuksekPuan}";
            }
        }

        private void btnRaporuKaydet_Click(object sender, EventArgs e)
        {
            if(dgvTumSkor.Rows.Count == 0)
            {
                MessageBox.Show("Kaydedilecek veri yok.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
               
            string filePath = "SkorRaporu.txt";
            using(StreamWriter sw = new StreamWriter(filePath))
            {
                sw.WriteLine("Oyuncu: " + Database.KullaniciAdi);
                sw.WriteLine("Toplam Oyun Sayısı: " + dgvTumSkor.Rows.Count);
                sw.WriteLine("Rapor Tarihi: " + DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"));
                //    sw.WriteLine("En Yüksek Puan: " + dgvTumSkor.Rows.Cast<DataGridViewRow>().Max(r => Convert.ToInt32(r.Cells["Puan"].Value)));
                sw.WriteLine("--------------------");
                //    sw.WriteLine("Oyun No\tSeviye\tPuan\tAction Count");

                foreach (DataGridViewRow row in dgvTumSkor.Rows)
                {
                    if (row.IsNewRow) continue;
                    {
                        sw.WriteLine($"Oyun No: {row.Cells["Oyun No"].Value} | Seviye: {row.Cells["Seviye"].Value} " +
                            $"| Puan: {row.Cells["Puan"].Value} | Hamle: {row.Cells["Action Count"].Value}");
                    }
                }
                MessageBox.Show("Rapor başarıyla kaydedildi: " + filePath, "Rapor Oluşturuldu", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
