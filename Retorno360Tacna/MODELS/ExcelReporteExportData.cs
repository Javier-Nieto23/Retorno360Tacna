using System.Data;

namespace Retorno360Tacna.MODELS
{
    public sealed class ExcelReporteExportData
    {
        public DataTable? TablaIGI { get; }
        public DataTable? TablaIVA { get; }
        public IReadOnlyList<ReporteIGIPagado> Detalles { get; }
        public string NombreHojaIGI { get; }
        public string NombreHojaIVA { get; }
        public string NombreHojaDetalle { get; }
        public (int R, int G, int B) ColorHeaderIGI { get; }
        public (int R, int G, int B) ColorHeaderIVA { get; }
        public (int R, int G, int B) ColorHeaderDetalle { get; }
        public IReadOnlyList<string> EncabezadosDetalle { get; }
        public IReadOnlyList<object?[]> FilasDetalle { get; }

        public ExcelReporteExportData(
            DataTable? tablaIGI,
            DataTable? tablaIVA,
            IEnumerable<ReporteIGIPagado>? detalles)
        {
            TablaIGI = tablaIGI;
            TablaIVA = tablaIVA;
            Detalles = detalles?.ToList() ?? new List<ReporteIGIPagado>();

            NombreHojaIGI = "Reporte IGI";
            NombreHojaIVA = "Reporte IVA";
            NombreHojaDetalle = "Detalle Completo";

            ColorHeaderIGI = (41, 128, 185);
            ColorHeaderIVA = (39, 174, 96);
            ColorHeaderDetalle = (41, 128, 185);

            EncabezadosDetalle = new[]
            {
                "Base Datos", "Clave", "Pedimento", "Fecha Pago", "IGI Pagado", "IGI Calculado", "Diferencia IGI",
                "IVA Pagado", "Forma Pago IGI", "Forma Pago IVA", "Estatus Glosa", "Estatus Origen"
            };

            FilasDetalle = Detalles
                .Select(r => new object?[]
                {
                    r.BaseDatos ?? string.Empty,
                    r.Clave ?? string.Empty,
                    r.Pedimento ?? string.Empty,
                    r.FechaPago.HasValue ? r.FechaPago.Value.ToString("dd/MM/yyyy") : string.Empty,
                    r.IGI_Pagado,
                    r.IGI_Calculado,
                    r.DiferenciaIGI,
                    r.IVA_Pagado,
                    r.FormaPago_IGI ?? string.Empty,
                    r.FormaPago_IVA ?? string.Empty,
                    r.EstatusGlosa ?? string.Empty,
                    r.EstatusOrigen ?? string.Empty
                })
                .ToList();
        }
    }
}
