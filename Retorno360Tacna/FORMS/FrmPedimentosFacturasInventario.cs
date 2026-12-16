using Retorno360Tacna.HELPERS;
using Retorno360Tacna.MODELS;
using Retorno360Tacna.SERVICES;

namespace Retorno360Tacna.FORMS
{
    public partial class FrmPedimentosFacturasInventario : Form
    {
        private readonly ConexionInfo? _conexionActual;
        private readonly Usuario? _usuarioActual;
        private PedimentosFacturasInventarioService? _service;
        private readonly PedimentosFacturasPdfService _pdfService = new();
        private List<PedimentoFacturaDetalle>? _ultimoDetalle;
        private List<ResumenRazonClientePedimentosFacturas>? _ultimoResumenGlobal;
        private List<InventarioBmsDetalle>? _ultimoInventarioBms;
        private List<ResumenRazonClienteInventarioBms>? _ultimoResumenGlobalBms;
        private string _ultimoTituloReporte = string.Empty;
        private string _ultimaColumnaFactura = string.Empty;

        public FrmPedimentosFacturasInventario(ConexionInfo? conexionActual, Usuario? usuarioActual)
        {
            InitializeComponent();
            _conexionActual = conexionActual;
            _usuarioActual = usuarioActual;
        }

        private void FrmPedimentosFacturasInventario_Load(object sender, EventArgs e)
        {
            try
            {
                if (_conexionActual == null)
                {
                    MessageBox.Show("No hay conexión activa.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnConsultar.Enabled = false;
                    return;
                }

                _service = new PedimentosFacturasInventarioService(_conexionActual);
                CargarRazonesSociales();
                AplicarModoConsulta();
                btnExportarPdf.Enabled = false;

                dtpFechaInicio.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                dtpFechaFin.Value = DateTime.Today;
            }
            catch (Exception ex)
            {
                ErrorMessageHelper.ShowError($"Error al inicializar consulta de pedimentos: {ex.Message}", "Error", ex, "FrmPedimentosFacturasInventario_Load");
            }
        }

        private void CargarRazonesSociales()
        {
            if (_service == null)
                return;

            var razones = chkBMS.Checked
                ? _service.ObtenerRazonesSocialesBms()
                : _service.ObtenerRazonesSociales();

            cmbRazonSocial.DataSource = razones;
            cmbRazonSocial.DisplayMember = nameof(RazonSocial.NombreRazon);
            cmbRazonSocial.ValueMember = nameof(RazonSocial.IdRazon);
            cmbRazonSocial.SelectedIndex = -1;

            cmbBaseDatos.DataSource = null;
            cmbBaseDatos.Enabled = false;
            btnExportarPdf.Enabled = false;
            _ultimoDetalle = null;
            _ultimoResumenGlobal = null;
            _ultimoInventarioBms = null;
            _ultimoResumenGlobalBms = null;
        }

        private void cmbRazonSocial_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (chkTodasLasRazones.Checked)
                return;

            cmbBaseDatos.DataSource = null;
            cmbBaseDatos.Enabled = false;

            if (cmbRazonSocial.SelectedItem is not RazonSocial razon)
                return;

            CargarBasesDatosRazon(razon.IdRazon);
        }

        private void CargarBasesDatosRazon(int idRazon)
        {
            if (_service == null)
                return;

            var bases = chkBMS.Checked
                ? _service.ObtenerBasesDatosRazonBms(idRazon)
                : _service.ObtenerBasesDatosRazon(idRazon);

            if (bases.Count == 0)
            {
                cmbBaseDatos.DataSource = null;
                cmbBaseDatos.Enabled = false;
                return;
            }

            cmbBaseDatos.DataSource = bases;
            cmbBaseDatos.Enabled = true;
            cmbBaseDatos.SelectedIndex = -1;
        }

        private void chkTodasLasRazones_CheckedChanged(object sender, EventArgs e)
        {
            AplicarModoConsulta();
        }

        private void chkBMS_CheckedChanged(object sender, EventArgs e)
        {
            CargarRazonesSociales();
            AplicarModoConsulta();
        }

        private void AplicarModoConsulta()
        {
            bool todas = chkTodasLasRazones.Checked;
            cmbRazonSocial.Enabled = !todas;
            if (todas)
            {
                cmbBaseDatos.Enabled = false;
            }
            else if (cmbRazonSocial.SelectedItem is RazonSocial razon)
            {
                CargarBasesDatosRazon(razon.IdRazon);
            }
            else
            {
                cmbBaseDatos.Enabled = false;
            }
            btnConsultar.Enabled = !todas;
            btnConsultarTodas.Enabled = todas;

            if (chkBMS.Checked)
            {
                lblImportaciones.Text = "Registros de inventario:";
                lblExportaciones.Text = "Registros activos:";
            }
            else
            {
                lblImportaciones.Text = "Pedimentos de importación:";
                lblExportaciones.Text = "Pedimentos de exportación:";
            }
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            if (_service == null)
                return;

            if (cmbRazonSocial.SelectedItem is not RazonSocial razon)
            {
                MessageBox.Show("Seleccione una razón social.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbBaseDatos.SelectedItem is not string baseDatosSeleccionada || string.IsNullOrWhiteSpace(baseDatosSeleccionada))
            {
                MessageBox.Show("Seleccione la base de datos del cliente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpFechaFin.Value.Date < dtpFechaInicio.Value.Date)
            {
                MessageBox.Show("La fecha final no puede ser menor a la fecha inicial.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnConsultar.Enabled = false;
                btnConsultar.Text = "Consultando...";

                if (chkBMS.Checked)
                {
                    var inventario = _service.ObtenerInventarioBmsPorBaseDatos(baseDatosSeleccionada);

                    lblValorImportaciones.Text = inventario.Count.ToString();
                    lblValorExportaciones.Text = inventario.Count(x => x.Par_Activo == 1).ToString();
                    lblColumnaFactura.Text = "Modo BMS: inventario (sin glosa ni pedimentos).";
                    _ultimoTituloReporte = $"{razon.NombreRazon} - {baseDatosSeleccionada}";
                    _ultimaColumnaFactura = "N/A";
                    _ultimoInventarioBms = inventario;
                    _ultimoResumenGlobalBms = null;
                    _ultimoDetalle = null;
                    _ultimoResumenGlobal = null;

                    dgvDetallePedimentos.DataSource = null;
                    dgvDetallePedimentos.DataSource = inventario;
                    btnExportarPdf.Enabled = inventario.Count > 0;
                }
                else
                {
                    var resumen = _service.ObtenerResumenPorBaseDatos(baseDatosSeleccionada, dtpFechaInicio.Value.Date, dtpFechaFin.Value.Date);

                    lblValorImportaciones.Text = resumen.CantidadPedimentosImportacion.ToString();
                    lblValorExportaciones.Text = resumen.CantidadPedimentosExportacion.ToString();
                    lblColumnaFactura.Text = $"Columna factura detectada: {resumen.ColumnaFacturaUsada}";
                    _ultimoTituloReporte = $"{razon.NombreRazon} - {baseDatosSeleccionada}";
                    _ultimaColumnaFactura = resumen.ColumnaFacturaUsada;
                    _ultimoDetalle = resumen.Detalle.ToList();
                    _ultimoResumenGlobal = null;
                    _ultimoInventarioBms = null;
                    _ultimoResumenGlobalBms = null;

                    dgvDetallePedimentos.DataSource = null;
                    dgvDetallePedimentos.DataSource = resumen.Detalle;
                    btnExportarPdf.Enabled = resumen.Detalle.Count > 0;
                }
            }
            catch (Exception ex)
            {
                ErrorMessageHelper.ShowError($"Error al consultar pedimentos y facturas: {ex.Message}", "Error", ex, "btnConsultar_Click_FrmPedimentosFacturasInventario");
            }
            finally
            {
                btnConsultar.Enabled = true;
                btnConsultar.Text = "Consultar";
            }
        }

        private void btnConsultarTodas_Click(object sender, EventArgs e)
        {
            if (_service == null)
                return;

            if (dtpFechaFin.Value.Date < dtpFechaInicio.Value.Date)
            {
                MessageBox.Show("La fecha final no puede ser menor a la fecha inicial.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnConsultarTodas.Enabled = false;
                btnConsultarTodas.Text = "Consultando...";

                if (chkBMS.Checked)
                {
                    var resumenGlobalBms = _service.ObtenerResumenInventarioBmsTodasLasRazones();

                    lblValorImportaciones.Text = resumenGlobalBms.Sum(x => x.TotalRegistrosInventario).ToString();
                    lblValorExportaciones.Text = resumenGlobalBms.Sum(x => x.RegistrosActivos).ToString();
                    lblColumnaFactura.Text = "Resumen global BMS por razón social y cliente";
                    _ultimoTituloReporte = "Todas las razones y clientes BMS";
                    _ultimaColumnaFactura = "N/A";
                    _ultimoResumenGlobalBms = resumenGlobalBms;
                    _ultimoInventarioBms = null;
                    _ultimoResumenGlobal = null;
                    _ultimoDetalle = null;

                    dgvDetallePedimentos.DataSource = null;
                    dgvDetallePedimentos.DataSource = resumenGlobalBms;
                    btnExportarPdf.Enabled = false;
                }
                else
                {
                    var resumenGlobal = _service.ObtenerResumenTodasLasRazones(dtpFechaInicio.Value.Date, dtpFechaFin.Value.Date);

                    lblValorImportaciones.Text = resumenGlobal.Sum(x => x.PedimentosImportacion).ToString();
                    lblValorExportaciones.Text = resumenGlobal.Sum(x => x.PedimentosExportacion).ToString();
                    lblColumnaFactura.Text = "Resumen global por razón social y cliente";
                    _ultimoTituloReporte = "Todas las razones y clientes";
                    _ultimaColumnaFactura = "N/A";
                    _ultimoResumenGlobal = resumenGlobal;
                    _ultimoDetalle = null;
                    _ultimoInventarioBms = null;
                    _ultimoResumenGlobalBms = null;

                    dgvDetallePedimentos.DataSource = null;
                    dgvDetallePedimentos.DataSource = resumenGlobal;
                    btnExportarPdf.Enabled = resumenGlobal.Count > 0;
                }
            }
            catch (Exception ex)
            {
                ErrorMessageHelper.ShowError($"Error al consultar todas las razones sociales: {ex.Message}", "Error", ex, "btnConsultarTodas_Click_FrmPedimentosFacturasInventario");
            }
            finally
            {
                btnConsultarTodas.Enabled = chkTodasLasRazones.Checked;
                btnConsultarTodas.Text = "Consultar todas";
            }
        }

        private void btnExportarPdf_Click(object sender, EventArgs e)
        {
            if (chkBMS.Checked)
            {
                MessageBox.Show("La exportación PDF del modo BMS no está habilitada en esta versión.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if ((_ultimoDetalle == null || _ultimoDetalle.Count == 0) && (_ultimoResumenGlobal == null || _ultimoResumenGlobal.Count == 0))
            {
                MessageBox.Show("Primero debe consultar información para exportar.", "Sin datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dlg = new SaveFileDialog
            {
                Filter = "Archivo PDF|*.pdf",
                Title = "Guardar reporte de pedimentos y facturas",
                FileName = $"Pedimentos_Facturas_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"
            };

            if (dlg.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                var periodo = $"{dtpFechaInicio.Value:dd/MM/yyyy} - {dtpFechaFin.Value:dd/MM/yyyy}";

                if (_ultimoResumenGlobal != null && _ultimoResumenGlobal.Count > 0)
                {
                    _pdfService.GenerarResumenGlobal(
                        dlg.FileName,
                        periodo,
                        _ultimoResumenGlobal,
                        _usuarioActual?.NombreCompleto ?? "Usuario");
                }
                else if (_ultimoDetalle != null && _ultimoDetalle.Count > 0)
                {
                    int imp = int.TryParse(lblValorImportaciones.Text, out var i) ? i : 0;
                    int exp = int.TryParse(lblValorExportaciones.Text, out var e2) ? e2 : 0;
                    _pdfService.GenerarDetallePorCliente(
                        dlg.FileName,
                        periodo,
                        _ultimoTituloReporte,
                        _ultimaColumnaFactura,
                        imp,
                        exp,
                        _ultimoDetalle,
                        _usuarioActual?.NombreCompleto ?? "Usuario");
                }

                if (MessageBox.Show("PDF generado correctamente.\n\n¿Desea abrirlo?", "Éxito",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = dlg.FileName,
                        UseShellExecute = true
                    });
                }
            }
            catch (Exception ex)
            {
                ErrorMessageHelper.ShowError($"Error generando PDF: {ex.Message}", "Error", ex, "btnExportarPdf_Click_FrmPedimentosFacturasInventario");
            }
        }
    }
}
