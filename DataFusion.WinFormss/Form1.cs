using System;
using System.IO;
using DataFusion.Core.Database;
using DataFusion.Core.FileLoaders;
using DataFusion.Core.Interfaces;
using DataFusion.Core.Models;
using DataFusion.Core.Services;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace DataFusion.WinFormss

{
    public partial class Form1 : Form
    {
        private DataManager _manager = new DataManager();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var id = txtSearchId.Text;

            var result = _manager.GetById(id);

            if (result != null)
            {
                dgvData.DataSource = new List<DataItem> { result };
            }
            else
            {
                MessageBox.Show("No encontrado");
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {

            if (double.TryParse(txtMinValue.Text, out double minValue))
            {
                dgvData.DataSource = _manager.FilterByValue(minValue);
            }
            else
            {
                MessageBox.Show("Ingresa un número válido");
            }
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            dgvData.DataSource = _manager.SortByValueAscending();
        }
        private void RefreshGrid()
        {
            dgvData.DataSource = null;
            dgvData.DataSource = _manager.GetAll();
        }

        private void btnLoadFile_Click(object sender, EventArgs e)
        {

            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "JSON (*.json)|*.json|CSV (*.csv)|*.csv|TXT (*.txt)|*.txt|XML (*.xml)|*.xml";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                string extension = Path.GetExtension(dialog.FileName).ToLower();
                IDataFileLoader loader = null;

                switch (extension)
                {
                    case ".json":
                        loader = new JsonLoader();
                        break;

                    case ".csv":
                        loader = new CsvLoader();
                        break;

                    case ".txt":
                        loader = new TxtLoader();
                        break;

                    case ".xml":
                        loader = new XmlLoader();
                        break;
                }

                if (loader != null)
                {
                    var items = loader.Load(dialog.FileName);

                    MessageBox.Show("Items del loader: " + items.Count);

                    _manager.Clear();
                    _manager.AddRange(items);

                    MessageBox.Show("Items en manager: " + _manager.GetAll().Count);

                    dgvData.DataSource = null;
                    dgvData.DataSource = _manager.GetAll();
                }
                else
                {
                    MessageBox.Show("Formato no soportado");
                }
            }
        }

        private void btnGuardarSQL_Click(object sender, EventArgs e)
        {
            try
            {
                // 🔥 crear servicio
                SqlServerService db = new SqlServerService();

                // 🔥 obtener datos (ajusta si usas otro nombre)
                var items = _manager.GetAll(); // o gestor.GetAll()

                if (items.Count == 0)
                {
                    MessageBox.Show("No hay datos para guardar.");
                    return;
                }

                // 🔥 guardar en SQL
                db.InsertRange(items);

                MessageBox.Show("Datos guardados en SQL Server correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnGuardarSQLite_Click(object sender, EventArgs e)
        {
            try
            {
                SqliteService db = new SqliteService();

                db.InitializeDatabase(); // 🔥 crea tabla si no existe

                var items = _manager.GetAll();

                if (items.Count == 0)
                {
                    MessageBox.Show("No hay datos para guardar.");
                    return;
                }

                db.InsertRange(items);

                MessageBox.Show("Datos guardados en SQLite correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnGuardarMariaD_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlService db = new MySqlService();

                var items = _manager.GetAll();

                if (items.Count == 0)
                {
                    MessageBox.Show("No hay datos.");
                    return;
                }

                db.InsertRange(items);

                MessageBox.Show("Datos guardados en MariaDB.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void tnGuardarPostgre_Click(object sender, EventArgs e)
        {
            try
            {
                PostgreSqlService db = new PostgreSqlService();

                var items = _manager.GetAll();

                if (items.Count == 0)
                {
                    MessageBox.Show("No hay datos.");
                    return;
                }

                db.InsertRange(items);

                MessageBox.Show("Datos guardados en PostgreSQL.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnGrafica_Click(object sender, EventArgs e)
        {
            panelGrafica.Invalidate();
        }

        private void panelGrafica_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;

            var data = _manager.GetAll()
                .GroupBy(x => x.Category)
                .Select(gp => new
                {
                    Category = gp.Key,
                    Total = gp.Sum(x => x.Value)
                })
                .OrderByDescending(x => x.Total)
                .Take(10)
                .ToList();

            if (data.Count == 0) return;

            int panelWidth = panelGrafica.Width;
            int panelHeight = panelGrafica.Height;

            int margin = 40;
            int baseY = panelHeight - margin;

            int chartWidth = panelWidth - (margin * 2);
            int chartHeight = panelHeight - (margin * 2);

            int barCount = data.Count;
            int spacing = 10;

            int barWidth = (chartWidth / barCount) - spacing;

            double max = data.Max(d => d.Total);

            int x = margin;

            foreach (var item in data)
            {
                int barHeight = (int)((item.Total / max) * chartHeight);

                // Barra
                g.FillRectangle(Brushes.Blue, x, baseY - barHeight, barWidth, barHeight);

                // Valor arriba
                g.DrawString(item.Total.ToString(), this.Font, Brushes.Black, x, baseY - barHeight - 20);

                // Categoría abajo
                g.DrawString(item.Category, this.Font, Brushes.Black, x, baseY + 5);

                x += barWidth + spacing;
            }

            // Línea base
            g.DrawLine(Pens.Black, margin, baseY, panelWidth - margin, baseY);
        }

        private void btnCategorias_Click(object sender, EventArgs e)
        {
            var categorias = _manager.CountByCategory();

            string mensaje = "=== CATEGORÍAS ===\n\n";

            foreach (var cat in categorias)
            {
                mensaje += $"{cat.Key}: {cat.Value}\n";

            }
            int limite = 10;
            int count = 0;

            foreach (var cat in categorias)
            {
                if (count >= limite) break;

                mensaje += $"{cat.Key}: {cat.Value}\n";
                count++;
            }

            MessageBox.Show(mensaje, "Resultados");
        }
    }

}
