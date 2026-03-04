using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Actividad4Admn
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private System.Windows.Forms.Button btnLoadCsv;
        private System.Windows.Forms.ComboBox cboChartType;
        private System.Windows.Forms.Button btnShowChart;
        private System.Windows.Forms.DataGridView dgvData;

        private void btnLoadCsv_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "CSV files|*.csv|All files|*.*";
                ofd.Multiselect = false;
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var dt = LoadCsvToDataTable(ofd.FileName);
                        dgvData.DataSource = dt;
                        btnShowChart.Enabled = dt.Rows.Count > 0 && dt.Columns.Count > 1;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error cargando CSV: " + ex.Message);
                    }
                }
            }
        }

        private DataTable LoadCsvToDataTable(string path)
        {
            var dt = new DataTable();
            using (var sr = new System.IO.StreamReader(path))
            {
                bool first = true;
                while (!sr.EndOfStream)
                {
                    var line = sr.ReadLine();
                    if (line == null) break;
                    var parts = ParseCsvLine(line);
                    if (first)
                    {
                        foreach (var p in parts)
                        {
                            var colName = string.IsNullOrWhiteSpace(p) ? "Column" + dt.Columns.Count : p;
                            dt.Columns.Add(colName);
                        }
                        first = false;
                    }
                    else
                    {
                        // Ensure same column count
                        while (parts.Length < dt.Columns.Count)
                            parts = parts.Concat(new string[] { "" }).ToArray();
                        dt.Rows.Add(parts.Take(dt.Columns.Count).ToArray());
                    }
                }
            }
            return dt;
        }

        private string[] ParseCsvLine(string line)
        {
            // Simple CSV parsing supporting quoted commas
            var fields = new List<string>();
            var sb = new StringBuilder();
            bool inQuotes = false;
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        sb.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == ',' && !inQuotes)
                {
                    fields.Add(sb.ToString());
                    sb.Clear();
                }
                else
                {
                    sb.Append(c);
                }
            }
            fields.Add(sb.ToString());
            return fields.ToArray();
        }

        private void dgvData_SelectionChanged(object sender, EventArgs e)
        {
            btnShowChart.Enabled = dgvData.SelectedRows.Count > 0 && dgvData.Columns.Count > 1;
        }

        private void btnShowChart_Click(object sender, EventArgs e)
        {
            if (dgvData.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una fila en la tabla para graficar.");
                return;
            }

            var row = dgvData.SelectedRows[0];
            var chartType = cboChartType.SelectedItem?.ToString() ?? "Barras";
            var headers = new List<string>();
            var values = new List<double>();
            for (int i = 0; i < dgvData.Columns.Count; i++)
            {
                var colName = dgvData.Columns[i].HeaderText;
                var cell = row.Cells[i].Value?.ToString() ?? string.Empty;
                double v = 0;
                double.TryParse(cell, out v);
                headers.Add(colName);
                values.Add(v);
            }

            var cf = new ChartForm(headers.ToArray(), values.ToArray(), chartType);
            cf.Show();
        }
    }
}
