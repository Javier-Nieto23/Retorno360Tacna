namespace Retorno360Tacna.FORMS
{
    partial class FrmBugReportes
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelTop = new Panel();
            lblTitulo = new Label();
            tabPrincipal = new TabControl();
            tabNuevo = new TabPage();
            label2 = new Label();
            label1 = new Label();
            button1 = new Button();
            btnGuardar = new Button();
            txtDescripcion = new TextBox();
            lblDescripcion = new Label();
            txtTitulo = new TextBox();
            lblTituloReporte = new Label();
            tabListado = new TabPage();
            button2 = new Button();
            btnLimpiarFiltro = new Button();
            btnAplicarFiltro = new Button();
            dtpHasta = new DateTimePicker();
            lblHasta = new Label();
            dtpDesde = new DateTimePicker();
            lblDesde = new Label();
            txtReportaFiltro = new TextBox();
            lblReporta = new Label();
            cmbEstadoFiltro = new ComboBox();
            lblEstado = new Label();
            btnCompletar = new Button();
            btnEnProgreso = new Button();
            btnRecargar = new Button();
            dgvReportes = new DataGridView();
            bntReporteGeneral = new Button();
            panelTop.SuspendLayout();
            tabPrincipal.SuspendLayout();
            tabNuevo.SuspendLayout();
            tabListado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReportes).BeginInit();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.FromArgb(44, 62, 80);
            panelTop.Controls.Add(lblTitulo);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1100, 64);
            panelTop.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(12, 19);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(232, 25);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Reporte de errores/bugs";
            // 
            // tabPrincipal
            // 
            tabPrincipal.Controls.Add(tabNuevo);
            tabPrincipal.Controls.Add(tabListado);
            tabPrincipal.Dock = DockStyle.Fill;
            tabPrincipal.Location = new Point(0, 64);
            tabPrincipal.Name = "tabPrincipal";
            tabPrincipal.SelectedIndex = 0;
            tabPrincipal.Size = new Size(1100, 586);
            tabPrincipal.TabIndex = 1;
            // 
            // tabNuevo
            // 
            tabNuevo.Controls.Add(label2);
            tabNuevo.Controls.Add(label1);
            tabNuevo.Controls.Add(button1);
            tabNuevo.Controls.Add(btnGuardar);
            tabNuevo.Controls.Add(txtDescripcion);
            tabNuevo.Controls.Add(lblDescripcion);
            tabNuevo.Controls.Add(txtTitulo);
            tabNuevo.Controls.Add(lblTituloReporte);
            tabNuevo.Location = new Point(4, 24);
            tabNuevo.Name = "tabNuevo";
            tabNuevo.Padding = new Padding(16);
            tabNuevo.Size = new Size(1092, 558);
            tabNuevo.TabIndex = 0;
            tabNuevo.Text = "Nuevo reporte";
            tabNuevo.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(19, 16);
            label2.Name = "label2";
            label2.Size = new Size(38, 15);
            label2.TabIndex = 7;
            label2.Text = "label2";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(19, 456);
            label1.Name = "label1";
            label1.Size = new Size(315, 15);
            label1.TabIndex = 6;
            label1.Text = "si tienes mas dudas puedes contactar con un desarrollador";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(39, 200, 245);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(19, 486);
            button1.Name = "button1";
            button1.Size = new Size(137, 53);
            button1.TabIndex = 5;
            button1.Text = "Chat rapido";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(39, 174, 96);
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(924, 486);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(137, 53);
            btnGuardar.TabIndex = 4;
            btnGuardar.Text = "Guardar reporte";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(19, 135);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.ScrollBars = ScrollBars.Vertical;
            txtDescripcion.Size = new Size(1015, 240);
            txtDescripcion.TabIndex = 3;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(19, 110);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(72, 15);
            lblDescripcion.TabIndex = 2;
            lblDescripcion.Text = "Descripción:";
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(19, 72);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(500, 23);
            txtTitulo.TabIndex = 1;
            // 
            // lblTituloReporte
            // 
            lblTituloReporte.AutoSize = true;
            lblTituloReporte.Location = new Point(19, 54);
            lblTituloReporte.Name = "lblTituloReporte";
            lblTituloReporte.Size = new Size(41, 15);
            lblTituloReporte.TabIndex = 0;
            lblTituloReporte.Text = "Título:";
            // 
            // tabListado
            // 
            tabListado.Controls.Add(bntReporteGeneral);
            tabListado.Controls.Add(button2);
            tabListado.Controls.Add(btnLimpiarFiltro);
            tabListado.Controls.Add(btnAplicarFiltro);
            tabListado.Controls.Add(dtpHasta);
            tabListado.Controls.Add(lblHasta);
            tabListado.Controls.Add(dtpDesde);
            tabListado.Controls.Add(lblDesde);
            tabListado.Controls.Add(txtReportaFiltro);
            tabListado.Controls.Add(lblReporta);
            tabListado.Controls.Add(cmbEstadoFiltro);
            tabListado.Controls.Add(lblEstado);
            tabListado.Controls.Add(btnCompletar);
            tabListado.Controls.Add(btnEnProgreso);
            tabListado.Controls.Add(btnRecargar);
            tabListado.Controls.Add(dgvReportes);
            tabListado.Location = new Point(4, 24);
            tabListado.Name = "tabListado";
            tabListado.Padding = new Padding(16);
            tabListado.Size = new Size(1092, 558);
            tabListado.TabIndex = 1;
            tabListado.Text = "Listado";
            tabListado.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(250, 3, 0);
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.ForeColor = Color.White;
            button2.Location = new Point(455, 57);
            button2.Name = "button2";
            button2.Size = new Size(150, 33);
            button2.TabIndex = 14;
            button2.Text = "Eliminar ";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // btnLimpiarFiltro
            // 
            btnLimpiarFiltro.Location = new Point(953, 18);
            btnLimpiarFiltro.Name = "btnLimpiarFiltro";
            btnLimpiarFiltro.Size = new Size(121, 31);
            btnLimpiarFiltro.TabIndex = 13;
            btnLimpiarFiltro.Text = "Limpiar";
            btnLimpiarFiltro.UseVisualStyleBackColor = true;
            btnLimpiarFiltro.Click += btnLimpiarFiltro_Click;
            // 
            // btnAplicarFiltro
            // 
            btnAplicarFiltro.Location = new Point(826, 18);
            btnAplicarFiltro.Name = "btnAplicarFiltro";
            btnAplicarFiltro.Size = new Size(121, 31);
            btnAplicarFiltro.TabIndex = 12;
            btnAplicarFiltro.Text = "Aplicar filtro";
            btnAplicarFiltro.UseVisualStyleBackColor = true;
            btnAplicarFiltro.Click += btnAplicarFiltro_Click;
            // 
            // dtpHasta
            // 
            dtpHasta.Format = DateTimePickerFormat.Short;
            dtpHasta.Location = new Point(663, 23);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.ShowCheckBox = true;
            dtpHasta.Size = new Size(157, 23);
            dtpHasta.TabIndex = 11;
            // 
            // lblHasta
            // 
            lblHasta.AutoSize = true;
            lblHasta.Location = new Point(618, 27);
            lblHasta.Name = "lblHasta";
            lblHasta.Size = new Size(37, 15);
            lblHasta.TabIndex = 10;
            lblHasta.Text = "Hasta";
            // 
            // dtpDesde
            // 
            dtpDesde.Format = DateTimePickerFormat.Short;
            dtpDesde.Location = new Point(455, 23);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.ShowCheckBox = true;
            dtpDesde.Size = new Size(157, 23);
            dtpDesde.TabIndex = 9;
            // 
            // lblDesde
            // 
            lblDesde.AutoSize = true;
            lblDesde.Location = new Point(412, 27);
            lblDesde.Name = "lblDesde";
            lblDesde.Size = new Size(39, 15);
            lblDesde.TabIndex = 8;
            lblDesde.Text = "Desde";
            // 
            // txtReportaFiltro
            // 
            txtReportaFiltro.Location = new Point(245, 23);
            txtReportaFiltro.Name = "txtReportaFiltro";
            txtReportaFiltro.Size = new Size(161, 23);
            txtReportaFiltro.TabIndex = 7;
            // 
            // lblReporta
            // 
            lblReporta.AutoSize = true;
            lblReporta.Location = new Point(195, 27);
            lblReporta.Name = "lblReporta";
            lblReporta.Size = new Size(48, 15);
            lblReporta.TabIndex = 6;
            lblReporta.Text = "Reporta";
            // 
            // cmbEstadoFiltro
            // 
            cmbEstadoFiltro.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstadoFiltro.FormattingEnabled = true;
            cmbEstadoFiltro.Location = new Point(68, 23);
            cmbEstadoFiltro.Name = "cmbEstadoFiltro";
            cmbEstadoFiltro.Size = new Size(121, 23);
            cmbEstadoFiltro.TabIndex = 5;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(19, 27);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(42, 15);
            lblEstado.TabIndex = 4;
            lblEstado.Text = "Estado";
            // 
            // btnCompletar
            // 
            btnCompletar.BackColor = Color.FromArgb(39, 174, 96);
            btnCompletar.FlatStyle = FlatStyle.Flat;
            btnCompletar.ForeColor = Color.White;
            btnCompletar.Location = new Point(303, 57);
            btnCompletar.Name = "btnCompletar";
            btnCompletar.Size = new Size(150, 33);
            btnCompletar.TabIndex = 3;
            btnCompletar.Text = "Terminar análisis";
            btnCompletar.UseVisualStyleBackColor = false;
            btnCompletar.Click += btnCompletar_Click;
            // 
            // btnEnProgreso
            // 
            btnEnProgreso.BackColor = Color.FromArgb(52, 152, 219);
            btnEnProgreso.FlatStyle = FlatStyle.Flat;
            btnEnProgreso.ForeColor = Color.White;
            btnEnProgreso.Location = new Point(147, 57);
            btnEnProgreso.Name = "btnEnProgreso";
            btnEnProgreso.Size = new Size(150, 33);
            btnEnProgreso.TabIndex = 2;
            btnEnProgreso.Text = "Marcar en progreso";
            btnEnProgreso.UseVisualStyleBackColor = false;
            btnEnProgreso.Click += btnEnProgreso_Click;
            // 
            // btnRecargar
            // 
            btnRecargar.Location = new Point(19, 57);
            btnRecargar.Name = "btnRecargar";
            btnRecargar.Size = new Size(121, 33);
            btnRecargar.TabIndex = 1;
            btnRecargar.Text = "Recargar";
            btnRecargar.UseVisualStyleBackColor = true;
            btnRecargar.Click += btnRecargar_Click;
            // 
            // dgvReportes
            // 
            dgvReportes.AllowUserToAddRows = false;
            dgvReportes.AllowUserToDeleteRows = false;
            dgvReportes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReportes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReportes.Location = new Point(19, 96);
            dgvReportes.MultiSelect = false;
            dgvReportes.Name = "dgvReportes";
            dgvReportes.ReadOnly = true;
            dgvReportes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReportes.Size = new Size(1055, 444);
            dgvReportes.TabIndex = 0;
            // 
            // bntReporteGeneral
            // 
            bntReporteGeneral.Location = new Point(916, 57);
            bntReporteGeneral.Name = "bntReporteGeneral";
            bntReporteGeneral.Size = new Size(157, 33);
            bntReporteGeneral.TabIndex = 15;
            bntReporteGeneral.Text = "Generar Reporte";
            bntReporteGeneral.UseVisualStyleBackColor = true;
            bntReporteGeneral.Click += bntReporteGeneral_Click;
            // 
            // FrmBugReportes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 650);
            Controls.Add(tabPrincipal);
            Controls.Add(panelTop);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmBugReportes";
            Text = "FrmBugReportes";
            Load += FrmBugReportes_Load;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            tabPrincipal.ResumeLayout(false);
            tabNuevo.ResumeLayout(false);
            tabNuevo.PerformLayout();
            tabListado.ResumeLayout(false);
            tabListado.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReportes).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop;
        private Label lblTitulo;
        private TabControl tabPrincipal;
        private TabPage tabNuevo;
        private TabPage tabListado;
        private TextBox txtTitulo;
        private Label lblTituloReporte;
        private TextBox txtDescripcion;
        private Label lblDescripcion;
        private Button btnGuardar;
        private DataGridView dgvReportes;
        private Button btnRecargar;
        private Button btnEnProgreso;
        private Button btnCompletar;
        private Button button1;
        private Label label1;
        private ComboBox cmbEstadoFiltro;
        private Label lblEstado;
        private TextBox txtReportaFiltro;
        private Label lblReporta;
        private DateTimePicker dtpDesde;
        private Label lblDesde;
        private DateTimePicker dtpHasta;
        private Label lblHasta;
        private Button btnAplicarFiltro;
        private Button btnLimpiarFiltro;
        private Label label2;
        private Button button2;
        private Button bntReporteGeneral;
    }
}
