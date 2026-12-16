namespace Retorno360Tacna.FORMS
{
    partial class FrmPedimentosFacturasInventario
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
            panelFiltros = new Panel();
            chkBMS = new CheckBox();
            btnExportarPdf = new Button();
            btnConsultarTodas = new Button();
            chkTodasLasRazones = new CheckBox();
            btnConsultar = new Button();
            dtpFechaFin = new DateTimePicker();
            lblFechaFin = new Label();
            dtpFechaInicio = new DateTimePicker();
            lblFechaInicio = new Label();
            cmbBaseDatos = new ComboBox();
            lblBaseDatos = new Label();
            cmbRazonSocial = new ComboBox();
            lblRazonSocial = new Label();
            panelResumen = new Panel();
            lblColumnaFactura = new Label();
            lblValorExportaciones = new Label();
            lblExportaciones = new Label();
            lblValorImportaciones = new Label();
            lblImportaciones = new Label();
            dgvDetallePedimentos = new DataGridView();
            panelFiltros.SuspendLayout();
            panelResumen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetallePedimentos).BeginInit();
            SuspendLayout();
            // 
            // panelFiltros
            // 
            panelFiltros.Controls.Add(chkBMS);
            panelFiltros.Controls.Add(btnExportarPdf);
            panelFiltros.Controls.Add(btnConsultarTodas);
            panelFiltros.Controls.Add(chkTodasLasRazones);
            panelFiltros.Controls.Add(btnConsultar);
            panelFiltros.Controls.Add(dtpFechaFin);
            panelFiltros.Controls.Add(lblFechaFin);
            panelFiltros.Controls.Add(dtpFechaInicio);
            panelFiltros.Controls.Add(lblFechaInicio);
            panelFiltros.Controls.Add(cmbBaseDatos);
            panelFiltros.Controls.Add(lblBaseDatos);
            panelFiltros.Controls.Add(cmbRazonSocial);
            panelFiltros.Controls.Add(lblRazonSocial);
            panelFiltros.Dock = DockStyle.Top;
            panelFiltros.Location = new Point(0, 0);
            panelFiltros.Name = "panelFiltros";
            panelFiltros.Padding = new Padding(12);
            panelFiltros.Size = new Size(1024, 148);
            panelFiltros.TabIndex = 0;
            // 
            // chkBMS
            // 
            chkBMS.AutoSize = true;
            chkBMS.Location = new Point(15, 108);
            chkBMS.Name = "chkBMS";
            chkBMS.Size = new Size(149, 19);
            chkBMS.TabIndex = 12;
            chkBMS.Text = "Consultar modo BMS";
            chkBMS.UseVisualStyleBackColor = true;
            chkBMS.CheckedChanged += chkBMS_CheckedChanged;
            // 
            // btnExportarPdf
            // 
            btnExportarPdf.Enabled = false;
            btnExportarPdf.Location = new Point(830, 7);
            btnExportarPdf.Name = "btnExportarPdf";
            btnExportarPdf.Size = new Size(160, 30);
            btnExportarPdf.TabIndex = 11;
            btnExportarPdf.Text = "Exportar PDF";
            btnExportarPdf.UseVisualStyleBackColor = true;
            btnExportarPdf.Click += btnExportarPdf_Click;
            // 
            // btnConsultarTodas
            // 
            btnConsultarTodas.Enabled = false;
            btnConsultarTodas.Location = new Point(830, 88);
            btnConsultarTodas.Name = "btnConsultarTodas";
            btnConsultarTodas.Size = new Size(160, 35);
            btnConsultarTodas.TabIndex = 10;
            btnConsultarTodas.Text = "Consultar todas";
            btnConsultarTodas.UseVisualStyleBackColor = true;
            btnConsultarTodas.Click += btnConsultarTodas_Click;
            // 
            // chkTodasLasRazones
            // 
            chkTodasLasRazones.AutoSize = true;
            chkTodasLasRazones.Location = new Point(514, 108);
            chkTodasLasRazones.Name = "chkTodasLasRazones";
            chkTodasLasRazones.Size = new Size(235, 19);
            chkTodasLasRazones.TabIndex = 9;
            chkTodasLasRazones.Text = "Consultar todas las razones y clientes";
            chkTodasLasRazones.UseVisualStyleBackColor = true;
            chkTodasLasRazones.CheckedChanged += chkTodasLasRazones_CheckedChanged;
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(830, 42);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(160, 35);
            btnConsultar.TabIndex = 8;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = true;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // dtpFechaFin
            // 
            dtpFechaFin.Format = DateTimePickerFormat.Short;
            dtpFechaFin.Location = new Point(668, 49);
            dtpFechaFin.Name = "dtpFechaFin";
            dtpFechaFin.Size = new Size(140, 23);
            dtpFechaFin.TabIndex = 7;
            // 
            // lblFechaFin
            // 
            lblFechaFin.AutoSize = true;
            lblFechaFin.Location = new Point(668, 30);
            lblFechaFin.Name = "lblFechaFin";
            lblFechaFin.Size = new Size(59, 15);
            lblFechaFin.TabIndex = 6;
            lblFechaFin.Text = "Fecha fin";
            // 
            // dtpFechaInicio
            // 
            dtpFechaInicio.Format = DateTimePickerFormat.Short;
            dtpFechaInicio.Location = new Point(514, 49);
            dtpFechaInicio.Name = "dtpFechaInicio";
            dtpFechaInicio.Size = new Size(140, 23);
            dtpFechaInicio.TabIndex = 5;
            // 
            // lblFechaInicio
            // 
            lblFechaInicio.AutoSize = true;
            lblFechaInicio.Location = new Point(514, 30);
            lblFechaInicio.Name = "lblFechaInicio";
            lblFechaInicio.Size = new Size(74, 15);
            lblFechaInicio.TabIndex = 4;
            lblFechaInicio.Text = "Fecha inicio";
            // 
            // cmbBaseDatos
            // 
            cmbBaseDatos.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBaseDatos.FormattingEnabled = true;
            cmbBaseDatos.Location = new Point(15, 80);
            cmbBaseDatos.Name = "cmbBaseDatos";
            cmbBaseDatos.Size = new Size(483, 23);
            cmbBaseDatos.TabIndex = 3;
            // 
            // lblBaseDatos
            // 
            lblBaseDatos.AutoSize = true;
            lblBaseDatos.Location = new Point(15, 62);
            lblBaseDatos.Name = "lblBaseDatos";
            lblBaseDatos.Size = new Size(114, 15);
            lblBaseDatos.TabIndex = 2;
            lblBaseDatos.Text = "Base de datos cliente";
            // 
            // cmbRazonSocial
            // 
            cmbRazonSocial.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRazonSocial.FormattingEnabled = true;
            cmbRazonSocial.Location = new Point(15, 35);
            cmbRazonSocial.Name = "cmbRazonSocial";
            cmbRazonSocial.Size = new Size(483, 23);
            cmbRazonSocial.TabIndex = 1;
            cmbRazonSocial.SelectedIndexChanged += cmbRazonSocial_SelectedIndexChanged;
            // 
            // lblRazonSocial
            // 
            lblRazonSocial.AutoSize = true;
            lblRazonSocial.Location = new Point(15, 16);
            lblRazonSocial.Name = "lblRazonSocial";
            lblRazonSocial.Size = new Size(74, 15);
            lblRazonSocial.TabIndex = 0;
            lblRazonSocial.Text = "Razón social";
            // 
            // panelResumen
            // 
            panelResumen.Controls.Add(lblColumnaFactura);
            panelResumen.Controls.Add(lblValorExportaciones);
            panelResumen.Controls.Add(lblExportaciones);
            panelResumen.Controls.Add(lblValorImportaciones);
            panelResumen.Controls.Add(lblImportaciones);
            panelResumen.Dock = DockStyle.Top;
            panelResumen.Location = new Point(0, 148);
            panelResumen.Name = "panelResumen";
            panelResumen.Padding = new Padding(12, 8, 12, 8);
            panelResumen.Size = new Size(1024, 58);
            panelResumen.TabIndex = 1;
            // 
            // lblColumnaFactura
            // 
            lblColumnaFactura.AutoSize = true;
            lblColumnaFactura.Location = new Point(516, 21);
            lblColumnaFactura.Name = "lblColumnaFactura";
            lblColumnaFactura.Size = new Size(191, 15);
            lblColumnaFactura.TabIndex = 4;
            lblColumnaFactura.Text = "Columna factura detectada: Ninguna";
            // 
            // lblValorExportaciones
            // 
            lblValorExportaciones.AutoSize = true;
            lblValorExportaciones.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblValorExportaciones.Location = new Point(439, 21);
            lblValorExportaciones.Name = "lblValorExportaciones";
            lblValorExportaciones.Size = new Size(14, 15);
            lblValorExportaciones.TabIndex = 3;
            lblValorExportaciones.Text = "0";
            // 
            // lblExportaciones
            // 
            lblExportaciones.AutoSize = true;
            lblExportaciones.Location = new Point(260, 21);
            lblExportaciones.Name = "lblExportaciones";
            lblExportaciones.Size = new Size(173, 15);
            lblExportaciones.TabIndex = 2;
            lblExportaciones.Text = "Pedimentos de exportación:";
            // 
            // lblValorImportaciones
            // 
            lblValorImportaciones.AutoSize = true;
            lblValorImportaciones.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblValorImportaciones.Location = new Point(182, 21);
            lblValorImportaciones.Name = "lblValorImportaciones";
            lblValorImportaciones.Size = new Size(14, 15);
            lblValorImportaciones.TabIndex = 1;
            lblValorImportaciones.Text = "0";
            // 
            // lblImportaciones
            // 
            lblImportaciones.AutoSize = true;
            lblImportaciones.Location = new Point(15, 21);
            lblImportaciones.Name = "lblImportaciones";
            lblImportaciones.Size = new Size(161, 15);
            lblImportaciones.TabIndex = 0;
            lblImportaciones.Text = "Pedimentos de importación:";
            // 
            // dgvDetallePedimentos
            // 
            dgvDetallePedimentos.AllowUserToAddRows = false;
            dgvDetallePedimentos.AllowUserToDeleteRows = false;
            dgvDetallePedimentos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetallePedimentos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetallePedimentos.Dock = DockStyle.Fill;
            dgvDetallePedimentos.Location = new Point(0, 206);
            dgvDetallePedimentos.Name = "dgvDetallePedimentos";
            dgvDetallePedimentos.ReadOnly = true;
            dgvDetallePedimentos.Size = new Size(1024, 362);
            dgvDetallePedimentos.TabIndex = 2;
            // 
            // FrmPedimentosFacturasInventario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1024, 568);
            Controls.Add(dgvDetallePedimentos);
            Controls.Add(panelResumen);
            Controls.Add(panelFiltros);
            Name = "FrmPedimentosFacturasInventario";
            Text = "Pedimentos y Facturas de Inventario";
            Load += FrmPedimentosFacturasInventario_Load;
            panelFiltros.ResumeLayout(false);
            panelFiltros.PerformLayout();
            panelResumen.ResumeLayout(false);
            panelResumen.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetallePedimentos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelFiltros;
        private CheckBox chkBMS;
        private Button btnExportarPdf;
        private CheckBox chkTodasLasRazones;
        private ComboBox cmbRazonSocial;
        private Label lblRazonSocial;
        private ComboBox cmbBaseDatos;
        private Label lblBaseDatos;
        private DateTimePicker dtpFechaInicio;
        private Label lblFechaInicio;
        private DateTimePicker dtpFechaFin;
        private Label lblFechaFin;
        private Button btnConsultar;
        private Panel panelResumen;
        private Label lblImportaciones;
        private Label lblValorImportaciones;
        private Label lblExportaciones;
        private Label lblValorExportaciones;
        private Label lblColumnaFactura;
        private DataGridView dgvDetallePedimentos;
        private Button btnConsultarTodas;
    }
}
