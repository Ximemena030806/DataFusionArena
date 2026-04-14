namespace DataFusion.WinFormss
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvData = new DataGridView();
            txtSearchId = new TextBox();
            btnSearch = new Button();
            txtMinValue = new TextBox();
            btnFilter = new Button();
            btnSort = new Button();
            btnLoadFile = new Button();
            groupBox1 = new GroupBox();
            tnGuardarPostgre = new Button();
            btnGuardarMariaD = new Button();
            btnGuardarSQLite = new Button();
            btnGuardarSQL = new Button();
            btnGrafica = new Button();
            panelGrafica = new Panel();
            btnCategorias = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvData
            // 
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.Location = new Point(7, 12);
            dgvData.Name = "dgvData";
            dgvData.RowHeadersWidth = 51;
            dgvData.Size = new Size(685, 264);
            dgvData.TabIndex = 0;
            // 
            // txtSearchId
            // 
            txtSearchId.Location = new Point(698, 12);
            txtSearchId.Name = "txtSearchId";
            txtSearchId.Size = new Size(180, 27);
            txtSearchId.TabIndex = 1;
            txtSearchId.Tag = "Buscar...";
            // 
            // btnSearch
            // 
            btnSearch.BackgroundImage = Properties.Resources._2531409;
            btnSearch.BackgroundImageLayout = ImageLayout.Zoom;
            btnSearch.Location = new Point(884, 12);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(38, 29);
            btnSearch.TabIndex = 2;
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtMinValue
            // 
            txtMinValue.Location = new Point(692, 45);
            txtMinValue.Name = "txtMinValue";
            txtMinValue.Size = new Size(186, 27);
            txtMinValue.TabIndex = 3;
            txtMinValue.Tag = "Filtrar...";
            // 
            // btnFilter
            // 
            btnFilter.BackgroundImage = Properties.Resources._6526846__1_;
            btnFilter.BackgroundImageLayout = ImageLayout.Zoom;
            btnFilter.Location = new Point(884, 45);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(38, 29);
            btnFilter.TabIndex = 4;
            btnFilter.UseVisualStyleBackColor = true;
            btnFilter.Click += btnFilter_Click;
            // 
            // btnSort
            // 
            btnSort.Location = new Point(692, 90);
            btnSort.Name = "btnSort";
            btnSort.Size = new Size(94, 29);
            btnSort.TabIndex = 5;
            btnSort.Text = "Ordenar";
            btnSort.UseVisualStyleBackColor = true;
            btnSort.Click += btnSort_Click;
            // 
            // btnLoadFile
            // 
            btnLoadFile.Location = new Point(792, 92);
            btnLoadFile.Name = "btnLoadFile";
            btnLoadFile.Size = new Size(117, 29);
            btnLoadFile.TabIndex = 6;
            btnLoadFile.Text = "Cargar Archivo";
            btnLoadFile.UseVisualStyleBackColor = true;
            btnLoadFile.Click += btnLoadFile_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(tnGuardarPostgre);
            groupBox1.Controls.Add(btnGuardarMariaD);
            groupBox1.Controls.Add(btnGuardarSQLite);
            groupBox1.Controls.Add(btnGuardarSQL);
            groupBox1.Location = new Point(692, 162);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(246, 269);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Guardar en:";
            // 
            // tnGuardarPostgre
            // 
            tnGuardarPostgre.BackgroundImage = Properties.Resources.postgresql_logo;
            tnGuardarPostgre.BackgroundImageLayout = ImageLayout.Zoom;
            tnGuardarPostgre.Location = new Point(6, 209);
            tnGuardarPostgre.Name = "tnGuardarPostgre";
            tnGuardarPostgre.Size = new Size(224, 54);
            tnGuardarPostgre.TabIndex = 3;
            tnGuardarPostgre.UseVisualStyleBackColor = true;
            tnGuardarPostgre.Click += tnGuardarPostgre_Click;
            // 
            // btnGuardarMariaD
            // 
            btnGuardarMariaD.BackgroundImage = Properties.Resources.MariaDB_colour_logo_svg;
            btnGuardarMariaD.BackgroundImageLayout = ImageLayout.Zoom;
            btnGuardarMariaD.Location = new Point(6, 80);
            btnGuardarMariaD.Name = "btnGuardarMariaD";
            btnGuardarMariaD.Size = new Size(221, 61);
            btnGuardarMariaD.TabIndex = 2;
            btnGuardarMariaD.UseVisualStyleBackColor = true;
            btnGuardarMariaD.Click += btnGuardarMariaD_Click;
            // 
            // btnGuardarSQLite
            // 
            btnGuardarSQLite.BackgroundImage = Properties.Resources.SQLite370_svg;
            btnGuardarSQLite.BackgroundImageLayout = ImageLayout.Zoom;
            btnGuardarSQLite.Location = new Point(6, 147);
            btnGuardarSQLite.Name = "btnGuardarSQLite";
            btnGuardarSQLite.Size = new Size(224, 54);
            btnGuardarSQLite.TabIndex = 1;
            btnGuardarSQLite.UseVisualStyleBackColor = true;
            btnGuardarSQLite.Click += btnGuardarSQLite_Click;
            // 
            // btnGuardarSQL
            // 
            btnGuardarSQL.BackgroundImage = Properties.Resources.MicrosoftSQLServer;
            btnGuardarSQL.BackgroundImageLayout = ImageLayout.Zoom;
            btnGuardarSQL.Location = new Point(6, 20);
            btnGuardarSQL.Name = "btnGuardarSQL";
            btnGuardarSQL.RightToLeft = RightToLeft.No;
            btnGuardarSQL.Size = new Size(221, 54);
            btnGuardarSQL.TabIndex = 0;
            btnGuardarSQL.UseVisualStyleBackColor = true;
            btnGuardarSQL.Click += btnGuardarSQL_Click;
            // 
            // btnGrafica
            // 
            btnGrafica.Location = new Point(185, 513);
            btnGrafica.Name = "btnGrafica";
            btnGrafica.Size = new Size(94, 29);
            btnGrafica.TabIndex = 4;
            btnGrafica.Text = "Graficar";
            btnGrafica.UseVisualStyleBackColor = true;
            btnGrafica.Click += btnGrafica_Click;
            // 
            // panelGrafica
            // 
            panelGrafica.Location = new Point(12, 282);
            panelGrafica.Name = "panelGrafica";
            panelGrafica.Size = new Size(674, 225);
            panelGrafica.TabIndex = 8;
            panelGrafica.Paint += panelGrafica_Paint;
            // 
            // btnCategorias
            // 
            btnCategorias.Location = new Point(730, 127);
            btnCategorias.Name = "btnCategorias";
            btnCategorias.Size = new Size(148, 29);
            btnCategorias.TabIndex = 9;
            btnCategorias.Text = "Mostrar Categorias";
            btnCategorias.UseVisualStyleBackColor = true;
            btnCategorias.Click += btnCategorias_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(943, 657);
            Controls.Add(btnCategorias);
            Controls.Add(btnGrafica);
            Controls.Add(panelGrafica);
            Controls.Add(groupBox1);
            Controls.Add(btnLoadFile);
            Controls.Add(btnSort);
            Controls.Add(btnFilter);
            Controls.Add(txtMinValue);
            Controls.Add(btnSearch);
            Controls.Add(txtSearchId);
            Controls.Add(dgvData);
            Name = "Form1";
            Text = " ";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvData;
        private TextBox txtSearchId;
        private Button btnSearch;
        private TextBox txtMinValue;
        private Button btnFilter;
        private Button btnSort;
        private Button btnLoadFile;
        private GroupBox groupBox1;
        private Button btnGuardarSQL;
        private Button btnGuardarSQLite;
        private Button btnGuardarMariaD;
        private Button tnGuardarPostgre;
        private Button btnGrafica;
        private Panel panelGrafica;
        private Button btnCategorias;
    }
}
