using Retorno360Tacna.HELPERS;
using Retorno360Tacna.MODELS;
using Retorno360Tacna.SERVICES;
using System.Data;
using System.Diagnostics;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using DocumentFormat.OpenXml.Office2013.Drawing.Chart;
using System.Drawing.Text;
using System.Reflection.Metadata;
using Document = QuestPDF.Fluent.Document;


namespace Retorno360Tacna.FORMS
{
    public partial class FrmBugReportes : Form
    {
        private readonly Usuario? _usuarioActual;
        private readonly BugReporteService _service;
        private readonly bool _esDesarrollador;
        private System.Data.DataTable? _tablaReportes;

        public FrmBugReportes(ConexionInfo? conexionActual, Usuario? usuarioActual)
        {
            InitializeComponent();
            _usuarioActual = usuarioActual;
            _service = new BugReporteService(conexionActual);
            _esDesarrollador = string.Equals(_usuarioActual?.NombreRol, "Dev", StringComparison.OrdinalIgnoreCase)
                || string.Equals(_usuarioActual?.NombreRol, "Desarrollador", StringComparison.OrdinalIgnoreCase)
                || string.Equals(_usuarioActual?.NombreRol, "Developer", StringComparison.OrdinalIgnoreCase);
        }



        private void FrmBugReportes_Load(object sender, EventArgs e)
        {
            label2.Text = "En esta seccion usuario puede reportar los errores que encuentre en el sistema al equipo de desarrollo. ";

            try
            {
                _service.EnsureTable();

                if (_esDesarrollador)
                {
                    tabPrincipal.SelectedTab = tabListado;
                    tabNuevo.Parent = tabPrincipal;
                }
                else
                {
                    tabPrincipal.SelectedTab = tabNuevo;
                    tabPrincipal.TabPages.Remove(tabListado);
                }

                CargarListado();
                InicializarFiltros();
            }
            catch (Exception ex)
            {
                ErrorMessageHelper.ShowError($"Error inicializando módulo de bugs: {ex.Message}", "Error", ex, "FrmBugReportes_Load");
            }
        }



        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitulo.Text) || string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                MessageBox.Show("Ingrese título y descripción.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var reporte = new BugReporte
                {
                    Titulo = txtTitulo.Text.Trim(),
                    Descripcion = txtDescripcion.Text.Trim(),
                    ReportIdUser = _usuarioActual?.IdUsuario ?? 0,
                    Reporta = _usuarioActual?.NombreCompleto ?? "Usuario",
                    Estado = "Atencion",
                    FechaReporte = DateTime.Now
                };

                _service.CrearReporte(reporte);
                MessageBox.Show("Reporte guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTitulo.Clear();
                txtDescripcion.Clear();
                CargarListado();
            }
            catch (Exception ex)
            {
                ErrorMessageHelper.ShowError($"Error guardando reporte: {ex.Message}", "Error", ex, "btnGuardar_Click");
            }
        }

        private void btnRecargar_Click(object sender, EventArgs e)
        {
            CargarListado();
            AplicarFiltro();
        }

        private void btnEnProgreso_Click(object sender, EventArgs e)
        {
            CambiarEstadoSeleccionado("En progreso");
        }

        private void btnCompletar_Click(object sender, EventArgs e)
        {
            CambiarEstadoSeleccionado("Completado");
        }

        private void CargarListado()
        {
            try
            {
                _tablaReportes = _service.ListarReportes();
                dgvReportes.DataSource = _tablaReportes;
            }
            catch (Exception ex)
            {
                ErrorMessageHelper.ShowError($"Error cargando reportes: {ex.Message}", "Error", ex, "CargarListado");
            }
        }

        private void InicializarFiltros()
        {
            cmbEstadoFiltro.Items.Clear();
            cmbEstadoFiltro.Items.Add("Todos");
            cmbEstadoFiltro.Items.Add("Atencion");
            cmbEstadoFiltro.Items.Add("En progreso");
            cmbEstadoFiltro.Items.Add("Completado");
            cmbEstadoFiltro.SelectedIndex = 0;

            dtpDesde.Checked = false;
            dtpHasta.Checked = false;
        }

        private void btnAplicarFiltro_Click(object sender, EventArgs e)
        {
            AplicarFiltro();
        }

        private void btnLimpiarFiltro_Click(object sender, EventArgs e)
        {
            cmbEstadoFiltro.SelectedIndex = 0;
            txtReportaFiltro.Clear();
            dtpDesde.Checked = false;
            dtpHasta.Checked = false;
            AplicarFiltro();
        }

        private void AplicarFiltro()
        {
            if (_tablaReportes == null)
                return;

            var view = _tablaReportes.DefaultView;
            var filtros = new List<string>();

            if (cmbEstadoFiltro.SelectedItem is string estado && !string.Equals(estado, "Todos", StringComparison.OrdinalIgnoreCase))
            {
                filtros.Add($"[Estado] = '{estado.Replace("'", "''")}'");
            }

            if (!string.IsNullOrWhiteSpace(txtReportaFiltro.Text))
            {
                var reporta = txtReportaFiltro.Text.Trim().Replace("'", "''");
                filtros.Add($"[Reporta] LIKE '%{reporta}%'");
            }

            if (dtpDesde.Checked)
            {
                filtros.Add($"[Fecha] >= #{dtpDesde.Value.Date:MM/dd/yyyy}#");
            }

            if (dtpHasta.Checked)
            {
                filtros.Add($"[Fecha] < #{dtpHasta.Value.Date.AddDays(1):MM/dd/yyyy}#");
            }

            view.RowFilter = string.Join(" AND ", filtros);
            dgvReportes.DataSource = view;
        }

        private void CambiarEstadoSeleccionado(string estado)
        {
            if (!_esDesarrollador)
            {
                MessageBox.Show("Solo el rol desarrollador puede resolver reportes.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvReportes.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un reporte.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int id = Convert.ToInt32(dgvReportes.CurrentRow.Cells["Id"].Value);
                string Resolved_By = _usuarioActual?.NombreCompleto ?? "Dev";

                _service.CambiarEstado(id, estado, Resolved_By);
                CargarListado();
                AplicarFiltro();
            }
            catch (Exception ex)
            {
                ErrorMessageHelper.ShowError($"Error actualizando estado: {ex.Message}", "Error", ex, "CambiarEstadoSeleccionado");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://us02web.zoom.us/launch/chat?src=direct_chat_link&email=jnieto@tacna.net",
                UseShellExecute = true
            });
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!_esDesarrollador)
            {
                MessageBox.Show("Solo el rol desarrollador puede eliminar reportes.",
                    "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvReportes.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un reporte.", "Informacion",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;

            }

            int id = Convert.ToInt32(dgvReportes.CurrentRow.Cells["id"].Value);
            string titulo = dgvReportes.CurrentRow.Cells["Titulo"].Value?.ToString() ?? string.Empty;

            var confirmar = MessageBox.Show(
                $"¿Eliminar el reporte #{id} «{titulo}»?\\n\\nEsta acción no se puede deshacer.",
                "Confirmar Eliminacion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2); // "no" queda seleccionado por defecto 

            if (confirmar != DialogResult.Yes)
                return;
            try
            {
                _service.EliminarReporte(id);
                CargarListado();
                AplicarFiltro();
            }
            catch (Exception ex)
            {
                ErrorMessageHelper.ShowError($"Error eliminando reporte: {ex.Message}",
                    "Error", ex, "button2_Click");
            }
        }


        public class ReporteGeneralPdfService
        {
            public record FilaReporte(string Id, string Titulo, string Reporta, string Estado, string Fecha);

            public void GeneralGenerar(
                string rutaArchivo,
                string periodo,
                string filtroEstado,
                IReadOnlyDictionary<string, int> conteo,
                IReadOnlyList<FilaReporte> filas,
                string generadorPor)
            { 
                QuestPDF.Settings.License = LicenseType.Community;

                int total = filas.Count;

                Document.Create(doc =>
                {
                    doc.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(30);
                        page.DefaultTextStyle(t => t.FontSize(10));

                        page.Header().Column(col =>
                        {
                            col.Item().Text("Reporte general de bugs").FontSize(18).Bold();
                            col.Item().Text($"Periodo: {periodo} | Estado filtrado: {filtroEstado}").FontColor(Colors.Grey.Darken1);
                            col.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                        });

                        page.Content().PaddingVertical(10).Column(col =>
                        {
                            col.Spacing(15);

                            col.Item().Table(t =>
                            {


                                t.ColumnsDefinition(col =>
                                {
                                    col.RelativeColumn(3);
                                    col.RelativeColumn(1);
                                    col.RelativeColumn(1);
                                });

                                t.Header(h =>
                                {
                                    h.Cell().Element(Encabezado).Text("Estado");
                                    h.Cell().Element(Encabezado).AlignRight().Text("Cantidad");
                                    h.Cell().Element(Encabezado).AlignRight().Text("%");
                                });

                                foreach (var kv in conteo.OrderByDescending(k => k.Value))
                                {
                                    double pct = total == 0 ? 0 : kv.Value * 100.0 / total;
                                    t.Cell().Element(Celda).Text(kv.Key);
                                    t.Cell().Element(Celda).AlignRight().Text(kv.Value.ToString());
                                    t.Cell().Element(Celda).AlignRight().Text($"{pct:N1}%");
                                }

                                t.Cell().Element(CeldaTotal).Text("Total");
                                t.Cell().Element(CeldaTotal).AlignRight().Text(total.ToString());
                                t.Cell().Element(CeldaTotal).AlignRight().Text("100%");


                            });

                            // - Detalle -
                            col.Item().Text("Detalle").FontSize(13).Bold();

                            col.Item().Table(t =>
                            {
                                t.ColumnsDefinition(c =>
                                {
                                    c.ConstantColumn(35);
                                    c.RelativeColumn(4);
                                    c.RelativeColumn(4);
                                    c.RelativeColumn(4);
                                    c.RelativeColumn(4);

                                });

                                t.Header(Half =>
                                {
                                    Half.Cell().Element(Encabezado).Text("Id");
                                    Half.Cell().Element(Encabezado).Text("Titulo");
                                    Half.Cell().Element(Encabezado).Text("Reporta");
                                    Half.Cell().Element(Encabezado).Text("Estado");
                                    Half.Cell().Element(Encabezado).Text("Fecha");
                                    Half.Cell().Element(Encabezado).Text("Id");
                                });

                                foreach (var f in filas)
                                {
                                    t.Cell().Element(Celda).Text(f.Id);
                                    t.Cell().Element(Celda).Text(f.Titulo);
                                    t.Cell().Element(Celda).Text(f.Reporta);
                                    t.Cell().Element(Celda).Text(f.Estado);
                                    t.Cell().Element(Celda).Text(f.Fecha);
                                    t.Cell().Element(Celda).Text(f.Id);
                                }
                            });
                        });

                        page.Footer().AlignCenter().Text(x =>
                        {
                            x.Span("Pagina ");
                            x.CurrentPageNumber();
                            x.Span(" de ");
                            x.TotalPages();
                        });

                    });
                }).GeneratePdf(rutaArchivo);
            }

            private static IContainer Encabezado(IContainer c) =>
            c.Background(Colors.Blue.Darken2).Padding(5)
            .DefaultTextStyle(x => x.FontColor(Colors.White).Bold());

            private static IContainer Celda(IContainer c) =>
            c.Background(Colors.Blue.Darken2).Padding(5)
            .DefaultTextStyle(x => x.FontColor(Colors.White).Bold());

            private static IContainer CeldaTotal(IContainer c) =>
            c.Background(Colors.Blue.Darken2).Padding(5)
            .DefaultTextStyle(x => x.FontColor(Colors.White).Bold());
        }
        



        private void bntReporteGeneral_Click(object sender, EventArgs e)
        {
           if (dgvReportes.DataSource is not DataView vista || vista.Count == 0)
            {
                MessageBox.Show("No hay reportes en el listado para generar el PDF",
                                "Sin datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
           }

            using var dlg = new SaveFileDialog
            {
                Filter = "Archivos PDF|*.pdf",
                Title = "Guardar reporte general",
                FileName = $"Reporte_General_Bugs_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"

            };
            if (dlg.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                var filasVista = vista.Cast <DataRowView> ().ToList();

                var conteo = filasVista
                    .GroupBy(r => r ["Estado"]?.ToString()?.Trim() ?? "Sin estado")
                    .ToDictionary(global => global.Key, global => global.Count());

                var filas = filasVista.Select(r => new ReporteGeneralPdfService.FilaReporte(
                    r["Id"]?.ToString() ?? string.Empty,
                    r["Titulo"]?.ToString() ?? string.Empty,
                    r["Reporta"]?.ToString() ?? string.Empty,
                    r["Estado"]?.ToString() ?? string.Empty,
                    r["Fecha"] is DateTime f ? f.ToString("dd/MM/yy HH:mm") : r["Fecha"]?.ToString() ?? string.Empty

                    )).ToList();

                string periodo = (dtpDesde.Checked || dtpHasta.Checked)
                    ? $"{(dtpDesde.Checked ? dtpDesde.Value.ToString("dd/MM/yyyy") : "inicio")} -" + 
                      $"{(dtpHasta.Checked ? dtpHasta.Value.ToString("dd/MM/yyyy") : "hoy")}" 
                      : "Todos";

                string filtroEstado = cmbEstadoFiltro.SelectedItem?.ToString() ?? "Todos";

                new ReporteGeneralPdfService().GeneralGenerar(
                    dlg.FileName, periodo, filtroEstado, conteo, filas,
                    _usuarioActual?.NombreCompleto ?? "Usuario");
                if (MessageBox.Show("PDF generado correctamente. \n\n¿Desea abrirlo?", "Exito",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Information)==DialogResult.Yes )
                {
                    Process.Start(new ProcessStartInfo { FileName = dlg.FileName, UseShellExecute = true });

                }
                
            }
            catch (Exception ex)
            {
                ErrorMessageHelper.ShowError($"Error generando PDF: {ex.Message}", 
                    "Error", ex, "bntReporteGeneral_Click");
            }
 
        }

    }
}
