using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms;
using System.Drawing.Imaging;

namespace Actividad4Admn
{
    public class ChartForm : Form
    {
        private PictureBox pb;
        private Button btnExport;
        private string[] labels;
        private double[] values;
        private string chartType;
        private Bitmap lastBitmap;

        public ChartForm(string[] labels, double[] values, string chartType)
        {
            this.labels = labels ?? new string[0];
            this.values = values ?? new double[0];
            this.chartType = chartType ?? "Barras";
            InitializeComponent();
            BuildChart();
        }

        private void InitializeComponent()
        {
            this.Text = "Grafica";
            this.Size = new Size(900, 700);
            this.pb = new PictureBox();
            this.pb.Dock = DockStyle.Top;
            this.pb.Height = 620;
            this.pb.SizeMode = PictureBoxSizeMode.Zoom;
            this.Controls.Add(this.pb);

            this.btnExport = new Button();
            this.btnExport.Text = "Exportar PDF";
            this.btnExport.Dock = DockStyle.Bottom;
            this.btnExport.Height = 40;
            this.btnExport.Click += BtnExport_Click;
            this.Controls.Add(this.btnExport);
        }

        private void BuildChart()
        {
            int w = 800;
            int h = 600;
            var bmp = new Bitmap(w, h);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                var font = new Font("Segoe UI", 10);
                var titleFont = new Font("Segoe UI", 12, FontStyle.Bold);
                g.DrawString(chartType, titleFont, Brushes.Black, 10, 10);

                if (values.Length == 0)
                {
                    g.DrawString("No hay datos", font, Brushes.Black, 10, 40);
                }
                else if (chartType == "Pastel")
                {
                    double total = values.Sum();
                    float x = 50, y = 60, size = Math.Min(w - 200, h - 140);
                    float start = 0f;
                    for (int i = 0; i < values.Length; i++)
                    {
                        float sweep = (float)(values[i] / (total == 0 ? 1 : total) * 360.0);
                        var brush = new SolidBrush(GetColor(i));
                        g.FillPie(brush, x, y, size, size, start, sweep);
                        g.DrawPie(Pens.Black, x, y, size, size, start, sweep);
                        g.FillRectangle(brush, x + size + 20, 60 + i * 22, 16, 16);
                        g.DrawString(labels.Length > i ? labels[i] : ("Col" + i) + " (" + values[i] + ")", font, Brushes.Black, x + size + 40, 60 + i * 22 - 2);
                        start += sweep;
                    }
                }
                else if (chartType == "Lineas")
                {
                    int margin = 60;
                    Rectangle plot = new Rectangle(margin, 60, w - margin * 2, h - 140);
                    g.DrawRectangle(Pens.Black, plot);
                    double max = values.Max();
                    double min = values.Min();
                    double range = Math.Max(1, max - min);
                    PointF[] pts = new PointF[values.Length];
                    for (int i = 0; i < values.Length; i++)
                    {
                        float xx = plot.Left + (float)i / Math.Max(1, values.Length - 1) * plot.Width;
                        float yy = plot.Bottom - (float)((values[i] - min) / range * plot.Height);
                        pts[i] = new PointF(xx, yy);
                    }
                    if (pts.Length > 1) g.DrawLines(Pens.Blue, pts);
                    for (int i = 0; i < pts.Length; i++)
                    {
                        g.FillEllipse(Brushes.Red, pts[i].X - 3, pts[i].Y - 3, 6, 6);
                        g.DrawString(labels.Length > i ? labels[i] : i.ToString(), font, Brushes.Black, pts[i].X - 10, plot.Bottom + 5);
                    }
                }
                else // barras
                {
                    int margin = 60;
                    Rectangle plot = new Rectangle(margin, 60, w - margin * 2, h - 140);
                    g.DrawRectangle(Pens.Black, plot);
                    double max = values.Max();
                    double scale = max == 0 ? 1 : max;
                    int n = values.Length;
                    float barW = plot.Width / (n * 1.0f);
                    for (int i = 0; i < n; i++)
                    {
                        float x = plot.Left + i * barW + 5;
                        float barHeight = (float)(values[i] / scale * plot.Height);
                        var rect = new RectangleF(x, plot.Bottom - barHeight, barW - 10, barHeight);
                        var brush = new SolidBrush(GetColor(i));
                        g.FillRectangle(brush, rect);
                        g.DrawRectangle(Pens.Black, rect.X, rect.Y, rect.Width, rect.Height);
                        g.DrawString(labels.Length > i ? labels[i] : i.ToString(), font, Brushes.Black, x, plot.Bottom + 5);
                    }
                }
            }
            this.lastBitmap?.Dispose();
            this.lastBitmap = bmp;
            this.pb.Image = bmp;
        }

        private Color GetColor(int i)
        {
            Color[] palette = new Color[] { Color.SteelBlue, Color.Orange, Color.Green, Color.MediumPurple, Color.Crimson, Color.Goldenrod };
            return palette[i % palette.Length];
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PDF file|*.pdf";
                sfd.FileName = "grafica.pdf";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ExportChartToPdf(sfd.FileName);
                        MessageBox.Show("Exportado correctamente.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al exportar: " + ex.Message);
                    }
                }
            }
        }

        private void ExportChartToPdf(string path)
        {
            if (this.lastBitmap == null) throw new InvalidOperationException("No hay imagen para exportar.");
            int w = this.lastBitmap.Width;
            int h = this.lastBitmap.Height;

            using (var msJpeg = new MemoryStream())
            {
                this.lastBitmap.Save(msJpeg, ImageFormat.Jpeg);
                var img = msJpeg.ToArray();

                using (var fs = new FileStream(path, FileMode.Create, FileAccess.Write))
                using (var bw = new BinaryWriter(fs))
                {
                    bw.Write(System.Text.Encoding.ASCII.GetBytes("%PDF-1.3\n"));

                    long pos1 = fs.Position;
                    bw.Write(System.Text.Encoding.ASCII.GetBytes("1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n"));

                    long pos2 = fs.Position;
                    bw.Write(System.Text.Encoding.ASCII.GetBytes("2 0 obj\n<< /Type /Pages /Kids [3 0 R] /Count 1 >>\nendobj\n"));

                    long pos3 = fs.Position;
                    bw.Write(System.Text.Encoding.ASCII.GetBytes($"3 0 obj\n<< /Type /Page /Parent 2 0 R /Resources << /XObject << /Im0 5 0 R >> /ProcSet [/PDF /ImageC] >> /MediaBox [0 0 {w} {h}] /Contents 4 0 R >>\nendobj\n"));

                    // contents
                    string content = $"q\n{w} 0 0 {h} 0 0 cm\n/Im0 Do\nQ\n";
                    var contentBytes = System.Text.Encoding.ASCII.GetBytes(content);
                    long pos4 = fs.Position;
                    bw.Write(System.Text.Encoding.ASCII.GetBytes($"4 0 obj\n<< /Length {contentBytes.Length} >>\nstream\n"));
                    bw.Write(contentBytes);
                    bw.Write(System.Text.Encoding.ASCII.GetBytes("\nendstream\nendobj\n"));

                    // image object
                    long pos5 = fs.Position;
                    bw.Write(System.Text.Encoding.ASCII.GetBytes($"5 0 obj\n<< /Type /XObject /Subtype /Image /Width {w} /Height {h} /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode /Length {img.Length} >>\nstream\n"));
                    bw.Write(img);
                    bw.Write(System.Text.Encoding.ASCII.GetBytes("\nendstream\nendobj\n"));

                    long xrefPos = fs.Position;
                    bw.Write(System.Text.Encoding.ASCII.GetBytes("xref\n0 6\n"));
                    bw.Write(System.Text.Encoding.ASCII.GetBytes("0000000000 65535 f \n"));
                    bw.Write(System.Text.Encoding.ASCII.GetBytes(string.Format("{0:0000000000} 00000 n \n", pos1)));
                    bw.Write(System.Text.Encoding.ASCII.GetBytes(string.Format("{0:0000000000} 00000 n \n", pos2)));
                    bw.Write(System.Text.Encoding.ASCII.GetBytes(string.Format("{0:0000000000} 00000 n \n", pos3)));
                    bw.Write(System.Text.Encoding.ASCII.GetBytes(string.Format("{0:0000000000} 00000 n \n", pos4)));
                    bw.Write(System.Text.Encoding.ASCII.GetBytes(string.Format("{0:0000000000} 00000 n \n", pos5)));

                    bw.Write(System.Text.Encoding.ASCII.GetBytes("trailer\n<< /Size 6 /Root 1 0 R>>\nstartxref\n" + xrefPos + "\n%%EOF"));
                }
            }
        }
    }
}
