namespace Retorno360Tacna.FORMS
{
    partial class FrmCatalogoPartes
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
            LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultLegend skDefaultLegend1 = new LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultLegend();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCatalogoPartes));
            LiveChartsCore.Drawing.Padding padding1 = new LiveChartsCore.Drawing.Padding();
            LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultTooltip skDefaultTooltip1 = new LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultTooltip();
            LiveChartsCore.Drawing.Padding padding2 = new LiveChartsCore.Drawing.Padding();
            panelFiltros = new Panel();
            lblRazonSocial = new Label();
            cboRazonSocial = new ComboBox();
            lblBaseDatos = new Label();
            cboBaseDatos = new ComboBox();
            lblFechaInicio = new Label();
            dtpFechaInicio = new DateTimePicker();
            lblFechaFin = new Label();
            dtpFechaFin = new DateTimePicker();
            lblTipoParte = new Label();
            cboTipoParte = new ComboBox();
            btnConsultar = new Button();
            btnExportarExcel = new Button();
            btnExportarPdf = new Button();
            btnCargarInventario = new Button();
            chkPdfTodasEmpresas = new CheckBox();
            chkTodasRazonesSociales = new CheckBox();
            chkUsarPerfil = new CheckBox();
            lblTotalPartes = new Label();
            chkCargarTodasRazonesEmpresas = new CheckBox();
            panelContenido = new Panel();
            dgvMateriaPrima = new DataGridView();
            panelGrafico = new Panel();
            chartEstatus = new LiveChartsCore.SkiaSharpView.WinForms.PieChart();
            panelBotonesGrafica = new Panel();
            picIconGraficaTodos = new PictureBox();
            picIconGraficaIndividual = new PictureBox();
            btnGraficaTodos = new Button();
            btnGraficaIndividual = new Button();
            panelCargando = new Panel();
            lblCargando = new Label();
            progressBarCargando = new ProgressBar();
            ChkBMS = new CheckBox();
            panelFiltros.SuspendLayout();
            panelContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMateriaPrima).BeginInit();
            panelGrafico.SuspendLayout();
            panelBotonesGrafica.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picIconGraficaTodos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picIconGraficaIndividual).BeginInit();
            panelCargando.SuspendLayout();
            SuspendLayout();
            // 
            // panelFiltros
            // 
            panelFiltros.BackColor = Color.FromArgb(240, 240, 240);
            panelFiltros.Controls.Add(ChkBMS);
            panelFiltros.Controls.Add(lblRazonSocial);
            panelFiltros.Controls.Add(cboRazonSocial);
            panelFiltros.Controls.Add(lblBaseDatos);
            panelFiltros.Controls.Add(cboBaseDatos);
            panelFiltros.Controls.Add(lblFechaInicio);
            panelFiltros.Controls.Add(dtpFechaInicio);
            panelFiltros.Controls.Add(lblFechaFin);
            panelFiltros.Controls.Add(dtpFechaFin);
            panelFiltros.Controls.Add(lblTipoParte);
            panelFiltros.Controls.Add(cboTipoParte);
            panelFiltros.Controls.Add(btnConsultar);
            panelFiltros.Controls.Add(btnExportarExcel);
            panelFiltros.Controls.Add(btnExportarPdf);
            panelFiltros.Controls.Add(btnCargarInventario);
            panelFiltros.Controls.Add(chkPdfTodasEmpresas);
            panelFiltros.Controls.Add(chkTodasRazonesSociales);
            panelFiltros.Controls.Add(chkUsarPerfil);
            panelFiltros.Controls.Add(lblTotalPartes);
            panelFiltros.Controls.Add(chkCargarTodasRazonesEmpresas);
            panelFiltros.Dock = DockStyle.Top;
            panelFiltros.Location = new Point(0, 0);
            panelFiltros.Name = "panelFiltros";
            panelFiltros.Size = new Size(1495, 158);
            panelFiltros.TabIndex = 0;
            // 
            // lblRazonSocial
            // 
            lblRazonSocial.AutoSize = true;
            lblRazonSocial.Font = new Font("Segoe UI", 9F);
            lblRazonSocial.Location = new Point(531, 12);
            lblRazonSocial.Name = "lblRazonSocial";
            lblRazonSocial.Size = new Size(76, 15);
            lblRazonSocial.TabIndex = 1;
            lblRazonSocial.Text = "Razón Social:";
            // 
            // cboRazonSocial
            // 
            cboRazonSocial.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRazonSocial.FormattingEnabled = true;
            cboRazonSocial.Location = new Point(531, 32);
            cboRazonSocial.Name = "cboRazonSocial";
            cboRazonSocial.Size = new Size(250, 23);
            cboRazonSocial.TabIndex = 2;
            cboRazonSocial.SelectedIndexChanged += cboRazonSocial_SelectedIndexChanged;
            // 
            // lblBaseDatos
            // 
            lblBaseDatos.AutoSize = true;
            lblBaseDatos.Font = new Font("Segoe UI", 9F);
            lblBaseDatos.Location = new Point(787, 14);
            lblBaseDatos.Name = "lblBaseDatos";
            lblBaseDatos.Size = new Size(83, 15);
            lblBaseDatos.TabIndex = 3;
            lblBaseDatos.Text = "Base de Datos:";
            // 
            // cboBaseDatos
            // 
            cboBaseDatos.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBaseDatos.Enabled = false;
            cboBaseDatos.FormattingEnabled = true;
            cboBaseDatos.Location = new Point(787, 32);
            cboBaseDatos.Name = "cboBaseDatos";
            cboBaseDatos.Size = new Size(250, 23);
            cboBaseDatos.TabIndex = 4;
            // 
            // lblFechaInicio
            // 
            lblFechaInicio.AutoSize = true;
            lblFechaInicio.Font = new Font("Segoe UI", 9F);
            lblFechaInicio.Location = new Point(10, 12);
            lblFechaInicio.Name = "lblFechaInicio";
            lblFechaInicio.Size = new Size(73, 15);
            lblFechaInicio.TabIndex = 5;
            lblFechaInicio.Text = "Fecha Inicio:";
            // 
            // dtpFechaInicio
            // 
            dtpFechaInicio.Format = DateTimePickerFormat.Short;
            dtpFechaInicio.Location = new Point(10, 32);
            dtpFechaInicio.Name = "dtpFechaInicio";
            dtpFechaInicio.Size = new Size(120, 23);
            dtpFechaInicio.TabIndex = 6;
            // 
            // lblFechaFin
            // 
            lblFechaFin.AutoSize = true;
            lblFechaFin.Font = new Font("Segoe UI", 9F);
            lblFechaFin.Location = new Point(145, 12);
            lblFechaFin.Name = "lblFechaFin";
            lblFechaFin.Size = new Size(60, 15);
            lblFechaFin.TabIndex = 7;
            lblFechaFin.Text = "Fecha Fin:";
            // 
            // dtpFechaFin
            // 
            dtpFechaFin.Format = DateTimePickerFormat.Short;
            dtpFechaFin.Location = new Point(145, 32);
            dtpFechaFin.Name = "dtpFechaFin";
            dtpFechaFin.Size = new Size(120, 23);
            dtpFechaFin.TabIndex = 8;
            // 
            // lblTipoParte
            // 
            lblTipoParte.AutoSize = true;
            lblTipoParte.Font = new Font("Segoe UI", 9F);
            lblTipoParte.Location = new Point(11, 67);
            lblTipoParte.Name = "lblTipoParte";
            lblTipoParte.Size = new Size(120, 15);
            lblTipoParte.TabIndex = 12;
            lblTipoParte.Text = "Tipo N° de Parte (all):";
            // 
            // cboTipoParte
            // 
            cboTipoParte.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipoParte.Enabled = false;
            cboTipoParte.FormattingEnabled = true;
            cboTipoParte.Location = new Point(11, 85);
            cboTipoParte.Name = "cboTipoParte";
            cboTipoParte.Size = new Size(120, 23);
            cboTipoParte.TabIndex = 13;
            cboTipoParte.SelectedIndexChanged += cboTipoParte_SelectedIndexChanged;
            // 
            // btnConsultar
            // 
            btnConsultar.BackColor = Color.FromArgb(41, 128, 185);
            btnConsultar.Cursor = Cursors.Hand;
            btnConsultar.FlatAppearance.BorderSize = 0;
            btnConsultar.FlatStyle = FlatStyle.Flat;
            btnConsultar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnConsultar.ForeColor = Color.White;
            btnConsultar.Image = Properties.Resources.search_magnifying_glass_icon_1926311;
            btnConsultar.ImageAlign = ContentAlignment.MiddleRight;
            btnConsultar.Location = new Point(729, 102);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(151, 50);
            btnConsultar.TabIndex = 9;
            btnConsultar.Text = "Consultar MP";
            btnConsultar.TextAlign = ContentAlignment.MiddleLeft;
            btnConsultar.UseVisualStyleBackColor = false;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // btnExportarExcel
            // 
            btnExportarExcel.BackColor = Color.FromArgb(39, 174, 96);
            btnExportarExcel.Cursor = Cursors.Hand;
            btnExportarExcel.Enabled = false;
            btnExportarExcel.FlatAppearance.BorderSize = 0;
            btnExportarExcel.FlatStyle = FlatStyle.Flat;
            btnExportarExcel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnExportarExcel.ForeColor = Color.White;
            btnExportarExcel.Image = Properties.Resources.ext_xlsx_icon_176245;
            btnExportarExcel.ImageAlign = ContentAlignment.MiddleRight;
            btnExportarExcel.Location = new Point(1043, 101);
            btnExportarExcel.Name = "btnExportarExcel";
            btnExportarExcel.Size = new Size(151, 53);
            btnExportarExcel.TabIndex = 14;
            btnExportarExcel.Text = "Exportar Excel";
            btnExportarExcel.TextAlign = ContentAlignment.MiddleLeft;
            btnExportarExcel.UseVisualStyleBackColor = false;
            btnExportarExcel.Click += btnExportarExcel_Click;
            // 
            // btnExportarPdf
            // 
            btnExportarPdf.BackColor = Color.FromArgb(231, 76, 60);
            btnExportarPdf.Cursor = Cursors.Hand;
            btnExportarPdf.Enabled = false;
            btnExportarPdf.FlatAppearance.BorderSize = 0;
            btnExportarPdf.FlatStyle = FlatStyle.Flat;
            btnExportarPdf.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnExportarPdf.ForeColor = Color.White;
            btnExportarPdf.Image = Properties.Resources.applicationpdf_1036141;
            btnExportarPdf.ImageAlign = ContentAlignment.MiddleRight;
            btnExportarPdf.Location = new Point(886, 102);
            btnExportarPdf.Name = "btnExportarPdf";
            btnExportarPdf.Size = new Size(151, 50);
            btnExportarPdf.TabIndex = 11;
            btnExportarPdf.Text = "Exportar PDF";
            btnExportarPdf.TextAlign = ContentAlignment.MiddleLeft;
            btnExportarPdf.UseVisualStyleBackColor = false;
            btnExportarPdf.Click += btnExportarPdf_Click;
            // 
            // btnCargarInventario
            // 
            btnCargarInventario.BackColor = Color.FromArgb(52, 152, 219);
            btnCargarInventario.Cursor = Cursors.Hand;
            btnCargarInventario.FlatAppearance.BorderSize = 0;
            btnCargarInventario.FlatStyle = FlatStyle.Flat;
            btnCargarInventario.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCargarInventario.ForeColor = Color.White;
            btnCargarInventario.Image = Properties.Resources.Packing1_25393;
            btnCargarInventario.ImageAlign = ContentAlignment.MiddleRight;
            btnCargarInventario.Location = new Point(1200, 101);
            btnCargarInventario.Name = "btnCargarInventario";
            btnCargarInventario.Size = new Size(151, 53);
            btnCargarInventario.TabIndex = 15;
            btnCargarInventario.Text = "Cargar Inventario";
            btnCargarInventario.TextAlign = ContentAlignment.MiddleLeft;
            btnCargarInventario.UseVisualStyleBackColor = false;
            btnCargarInventario.Click += btnCargarInventario_Click;
            // 
            // chkPdfTodasEmpresas
            // 
            chkPdfTodasEmpresas.AutoSize = true;
            chkPdfTodasEmpresas.Location = new Point(286, 28);
            chkPdfTodasEmpresas.Name = "chkPdfTodasEmpresas";
            chkPdfTodasEmpresas.Size = new Size(239, 19);
            chkPdfTodasEmpresas.TabIndex = 15;
            chkPdfTodasEmpresas.Text = "Consultar todas las empresas de la razón";
            chkPdfTodasEmpresas.UseVisualStyleBackColor = true;
            chkPdfTodasEmpresas.CheckedChanged += chkPdfTodasEmpresas_CheckedChanged;
            // 
            // chkTodasRazonesSociales
            // 
            chkTodasRazonesSociales.AutoSize = true;
            chkTodasRazonesSociales.Location = new Point(286, 53);
            chkTodasRazonesSociales.Name = "chkTodasRazonesSociales";
            chkTodasRazonesSociales.Size = new Size(213, 19);
            chkTodasRazonesSociales.TabIndex = 16;
            chkTodasRazonesSociales.Text = "Consultar todas las razones sociales";
            chkTodasRazonesSociales.UseVisualStyleBackColor = true;
            chkTodasRazonesSociales.CheckedChanged += chkTodasRazonesSociales_CheckedChanged;
            // 
            // chkUsarPerfil
            // 
            chkUsarPerfil.AutoSize = true;
            chkUsarPerfil.Font = new Font("Segoe UI", 9.5F);
            chkUsarPerfil.Location = new Point(10, 126);
            chkUsarPerfil.Name = "chkUsarPerfil";
            chkUsarPerfil.Size = new Size(186, 21);
            chkUsarPerfil.TabIndex = 17;
            chkUsarPerfil.Text = "Usar empresas de mi perfil";
            chkUsarPerfil.UseVisualStyleBackColor = true;
            chkUsarPerfil.CheckedChanged += chkUsarPerfil_CheckedChanged;
            // 
            // lblTotalPartes
            // 
            lblTotalPartes.AutoSize = true;
            lblTotalPartes.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalPartes.ForeColor = Color.FromArgb(41, 128, 185);
            lblTotalPartes.Location = new Point(193, 127);
            lblTotalPartes.Name = "lblTotalPartes";
            lblTotalPartes.Size = new Size(125, 19);
            lblTotalPartes.TabIndex = 10;
            lblTotalPartes.Text = "Total de partes: 0";
            // 
            // chkCargarTodasRazonesEmpresas
            // 
            chkCargarTodasRazonesEmpresas.AutoSize = true;
            chkCargarTodasRazonesEmpresas.Font = new Font("Segoe UI", 9F);
            chkCargarTodasRazonesEmpresas.Location = new Point(286, 78);
            chkCargarTodasRazonesEmpresas.Name = "chkCargarTodasRazonesEmpresas";
            chkCargarTodasRazonesEmpresas.Size = new Size(275, 19);
            chkCargarTodasRazonesEmpresas.TabIndex = 16;
            chkCargarTodasRazonesEmpresas.Text = "Cargar inventario por todas razones y empresas";
            chkCargarTodasRazonesEmpresas.UseVisualStyleBackColor = true;
            // 
            // panelContenido
            // 
            panelContenido.Controls.Add(dgvMateriaPrima);
            panelContenido.Controls.Add(panelGrafico);
            panelContenido.Dock = DockStyle.Fill;
            panelContenido.Location = new Point(0, 158);
            panelContenido.Name = "panelContenido";
            panelContenido.Size = new Size(1495, 503);
            panelContenido.TabIndex = 2;
            // 
            // dgvMateriaPrima
            // 
            dgvMateriaPrima.AllowUserToAddRows = false;
            dgvMateriaPrima.AllowUserToDeleteRows = false;
            dgvMateriaPrima.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMateriaPrima.BackgroundColor = Color.White;
            dgvMateriaPrima.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMateriaPrima.Dock = DockStyle.Fill;
            dgvMateriaPrima.Location = new Point(729, 0);
            dgvMateriaPrima.Name = "dgvMateriaPrima";
            dgvMateriaPrima.ReadOnly = true;
            dgvMateriaPrima.RowHeadersWidth = 51;
            dgvMateriaPrima.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMateriaPrima.Size = new Size(766, 503);
            dgvMateriaPrima.TabIndex = 1;
            // 
            // panelGrafico
            // 
            panelGrafico.BackColor = Color.White;
            panelGrafico.BorderStyle = BorderStyle.FixedSingle;
            panelGrafico.Controls.Add(chartEstatus);
            panelGrafico.Controls.Add(panelBotonesGrafica);
            panelGrafico.Dock = DockStyle.Left;
            panelGrafico.Location = new Point(0, 0);
            panelGrafico.Name = "panelGrafico";
            panelGrafico.Padding = new Padding(10);
            panelGrafico.Size = new Size(729, 503);
            panelGrafico.TabIndex = 0;
            // 
            // chartEstatus
            // 
            chartEstatus.AutoUpdateEnabled = true;
            chartEstatus.ChartTheme = null;
            chartEstatus.Dock = DockStyle.Fill;
            skDefaultLegend1.AnimationsSpeed = TimeSpan.Parse("00:00:00.1500000");
            skDefaultLegend1.Content = null;
            skDefaultLegend1.IsValid = false;
            skDefaultLegend1.Opacity = 1F;
            padding1.Bottom = 0F;
            padding1.Left = 0F;
            padding1.Right = 0F;
            padding1.Top = 0F;
            skDefaultLegend1.Padding = padding1;
            skDefaultLegend1.RemoveOnCompleted = false;
            skDefaultLegend1.RotateTransform = 0F;
            skDefaultLegend1.X = 0F;
            skDefaultLegend1.Y = 0F;
            chartEstatus.Legend = skDefaultLegend1;
            chartEstatus.Location = new Point(10, 59);
            chartEstatus.Name = "chartEstatus";
            chartEstatus.Size = new Size(707, 432);
            chartEstatus.TabIndex = 0;
            skDefaultTooltip1.AnimationsSpeed = TimeSpan.Parse("00:00:00.1500000");
            skDefaultTooltip1.Content = null;
            skDefaultTooltip1.IsValid = false;
            skDefaultTooltip1.Opacity = 1F;
            padding2.Bottom = 0F;
            padding2.Left = 0F;
            padding2.Right = 0F;
            padding2.Top = 0F;
            skDefaultTooltip1.Padding = padding2;
            skDefaultTooltip1.RemoveOnCompleted = false;
            skDefaultTooltip1.RotateTransform = 0F;
            skDefaultTooltip1.Wedge = 10;
            skDefaultTooltip1.X = 0F;
            skDefaultTooltip1.Y = 0F;
            chartEstatus.Tooltip = skDefaultTooltip1;
            chartEstatus.UpdaterThrottler = TimeSpan.Parse("00:00:00.0500000");
            // 
            // panelBotonesGrafica
            // 
            panelBotonesGrafica.Controls.Add(picIconGraficaTodos);
            panelBotonesGrafica.Controls.Add(picIconGraficaIndividual);
            panelBotonesGrafica.Controls.Add(btnGraficaTodos);
            panelBotonesGrafica.Controls.Add(btnGraficaIndividual);
            panelBotonesGrafica.Dock = DockStyle.Top;
            panelBotonesGrafica.Location = new Point(10, 10);
            panelBotonesGrafica.Name = "panelBotonesGrafica";
            panelBotonesGrafica.Size = new Size(707, 49);
            panelBotonesGrafica.TabIndex = 1;
            // 
            // picIconGraficaTodos
            // 
            picIconGraficaTodos.Cursor = Cursors.Hand;
            picIconGraficaTodos.Location = new Point(517, 5);
            picIconGraficaTodos.Name = "picIconGraficaTodos";
            picIconGraficaTodos.Size = new Size(36, 36);
            picIconGraficaTodos.SizeMode = PictureBoxSizeMode.Zoom;
            picIconGraficaTodos.TabIndex = 3;
            picIconGraficaTodos.TabStop = false;
            picIconGraficaTodos.Click += btnGraficaTodos_Click;
            // 
            // picIconGraficaIndividual
            // 
            picIconGraficaIndividual.Cursor = Cursors.Hand;
            picIconGraficaIndividual.Location = new Point(59, 6);
            picIconGraficaIndividual.Name = "picIconGraficaIndividual";
            picIconGraficaIndividual.Size = new Size(36, 36);
            picIconGraficaIndividual.SizeMode = PictureBoxSizeMode.Zoom;
            picIconGraficaIndividual.TabIndex = 2;
            picIconGraficaIndividual.TabStop = false;
            picIconGraficaIndividual.Click += btnGraficaIndividual_Click;
            // 
            // btnGraficaTodos
            // 
            btnGraficaTodos.BackColor = Color.FromArgb(41, 128, 185);
            btnGraficaTodos.Cursor = Cursors.Hand;
            btnGraficaTodos.Enabled = false;
            btnGraficaTodos.FlatAppearance.BorderSize = 0;
            btnGraficaTodos.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 130, 200);
            btnGraficaTodos.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 150, 243);
            btnGraficaTodos.FlatStyle = FlatStyle.Flat;
            btnGraficaTodos.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnGraficaTodos.ForeColor = Color.White;
            btnGraficaTodos.Image = Properties.Resources.arrow_right_15731;
            btnGraficaTodos.Location = new Point(664, 4);
            btnGraficaTodos.Name = "btnGraficaTodos";
            btnGraficaTodos.Size = new Size(40, 38);
            btnGraficaTodos.TabIndex = 1;
            btnGraficaTodos.UseVisualStyleBackColor = false;
            btnGraficaTodos.Click += btnGraficaTodos_Click;
            // 
            // btnGraficaIndividual
            // 
            btnGraficaIndividual.BackColor = Color.FromArgb(52, 152, 219);
            btnGraficaIndividual.Cursor = Cursors.Hand;
            btnGraficaIndividual.Enabled = false;
            btnGraficaIndividual.FlatAppearance.BorderSize = 0;
            btnGraficaIndividual.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 140, 210);
            btnGraficaIndividual.FlatAppearance.MouseOverBackColor = Color.FromArgb(41, 171, 226);
            btnGraficaIndividual.FlatStyle = FlatStyle.Flat;
            btnGraficaIndividual.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnGraficaIndividual.ForeColor = Color.White;
            btnGraficaIndividual.Image = Properties.Resources.arrow_left_157341;
            btnGraficaIndividual.Location = new Point(4, 3);
            btnGraficaIndividual.Name = "btnGraficaIndividual";
            btnGraficaIndividual.Size = new Size(40, 38);
            btnGraficaIndividual.TabIndex = 0;
            btnGraficaIndividual.UseVisualStyleBackColor = false;
            btnGraficaIndividual.Click += btnGraficaIndividual_Click;
            // 
            // panelCargando
            // 
            panelCargando.BackColor = Color.FromArgb(250, 250, 250);
            panelCargando.BorderStyle = BorderStyle.FixedSingle;
            panelCargando.Controls.Add(lblCargando);
            panelCargando.Controls.Add(progressBarCargando);
            panelCargando.Location = new Point(450, 300);
            panelCargando.Name = "panelCargando";
            panelCargando.Size = new Size(350, 120);
            panelCargando.TabIndex = 1;
            panelCargando.Visible = false;
            // 
            // lblCargando
            // 
            lblCargando.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCargando.ForeColor = Color.FromArgb(41, 128, 185);
            lblCargando.Location = new Point(20, 20);
            lblCargando.Name = "lblCargando";
            lblCargando.Size = new Size(310, 40);
            lblCargando.TabIndex = 0;
            lblCargando.Text = "Cargando...\r\nPor favor espere";
            lblCargando.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // progressBarCargando
            // 
            progressBarCargando.Location = new Point(20, 70);
            progressBarCargando.MarqueeAnimationSpeed = 30;
            progressBarCargando.Name = "progressBarCargando";
            progressBarCargando.Size = new Size(310, 23);
            progressBarCargando.Style = ProgressBarStyle.Marquee;
            progressBarCargando.TabIndex = 1;
            // 
            // ChkBMS
            // 
            ChkBMS.AutoSize = true;
            ChkBMS.Font = new Font("Segoe UI", 9F);
            ChkBMS.Location = new Point(586, 67);
            ChkBMS.Name = "ChkBMS";
            ChkBMS.Size = new Size(156, 19);
            ChkBMS.TabIndex = 18;
            ChkBMS.Text = "Usar Bases de datos BMS";
            ChkBMS.UseVisualStyleBackColor = true;
            ChkBMS.CheckedChanged += ChkBMS_CheckedChanged;
            // 
            // FrmCatalogoPartes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1495, 661);
            Controls.Add(panelContenido);
            Controls.Add(panelCargando);
            Controls.Add(panelFiltros);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmCatalogoPartes";
            Text = "Catálogo de Partes";
            Load += FrmCatalogoPartes_Load;
            panelFiltros.ResumeLayout(false);
            panelFiltros.PerformLayout();
            panelContenido.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMateriaPrima).EndInit();
            panelGrafico.ResumeLayout(false);
            panelBotonesGrafica.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picIconGraficaTodos).EndInit();
            ((System.ComponentModel.ISupportInitialize)picIconGraficaIndividual).EndInit();
            panelCargando.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private PictureBox picIconGraficaIndividual;
        private PictureBox picIconGraficaTodos;

        private Panel panelFiltros;
        private Label lblRazonSocial;
        private ComboBox cboRazonSocial;
        private Label lblBaseDatos;
        private ComboBox cboBaseDatos;
        private Label lblFechaInicio;
        private DateTimePicker dtpFechaInicio;
        private Label lblFechaFin;
        private DateTimePicker dtpFechaFin;
        private Label lblTipoParte;
        private ComboBox cboTipoParte;
        private Button btnConsultar;
        private Button btnExportarExcel;
        private Button btnExportarPdf;
        private CheckBox chkPdfTodasEmpresas;
        private CheckBox chkTodasRazonesSociales;
        private CheckBox chkUsarPerfil;
        private Label lblTotalPartes;
        private Panel panelContenido;
        private DataGridView dgvMateriaPrima;
        private Panel panelGrafico;
        private Panel panelBotonesGrafica;
        private Button btnGraficaTodos;
        private Button btnGraficaIndividual;
        private LiveChartsCore.SkiaSharpView.WinForms.PieChart chartEstatus;
        private Panel panelCargando;
        private Label lblCargando;
        private ProgressBar progressBarCargando;
        private Button btnCargarInventario;
        private CheckBox chkCargarTodasRazonesEmpresas;
        private CheckBox ChkBMS;
    }
}
