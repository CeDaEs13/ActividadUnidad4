namespace Actividad4Admn
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Text = "CSV to Chart";

            // Button to load CSV
            this.btnLoadCsv = new System.Windows.Forms.Button();
            this.btnLoadCsv.Location = new System.Drawing.Point(12, 12);
            this.btnLoadCsv.Size = new System.Drawing.Size(120, 30);
            this.btnLoadCsv.Text = "Cargar CSV";
            this.btnLoadCsv.Click += new System.EventHandler(this.btnLoadCsv_Click);
            this.Controls.Add(this.btnLoadCsv);

            // ComboBox to select chart type
            this.cboChartType = new System.Windows.Forms.ComboBox();
            this.cboChartType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboChartType.Items.AddRange(new object[] { "Barras", "Pastel", "Lineas" });
            this.cboChartType.Location = new System.Drawing.Point(150, 12);
            this.cboChartType.Size = new System.Drawing.Size(120, 30);
            this.cboChartType.SelectedIndex = 0;
            this.Controls.Add(this.cboChartType);

            // Button to show chart for selected row
            this.btnShowChart = new System.Windows.Forms.Button();
            this.btnShowChart.Location = new System.Drawing.Point(290, 12);
            this.btnShowChart.Size = new System.Drawing.Size(120, 30);
            this.btnShowChart.Text = "Mostrar Grafica";
            this.btnShowChart.Click += new System.EventHandler(this.btnShowChart_Click);
            this.btnShowChart.Enabled = false;
            this.Controls.Add(this.btnShowChart);

            // DataGridView to display CSV data
            this.dgvData = new System.Windows.Forms.DataGridView();
            this.dgvData.Location = new System.Drawing.Point(12, 60);
            this.dgvData.Size = new System.Drawing.Size(860, 500);
            this.dgvData.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvData.ReadOnly = true;
            this.dgvData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvData.MultiSelect = false;
            this.dgvData.AllowUserToAddRows = false;
            this.dgvData.AllowUserToDeleteRows = false;
            this.dgvData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvData.SelectionChanged += new System.EventHandler(this.dgvData_SelectionChanged);
            this.Controls.Add(this.dgvData);
        }

        #endregion
    }
}

