namespace Retorno360Tacna.MODELS
{
    public sealed class BugReporte
    {
        public int IdReporte { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public int ReportIdUser { get; set; }
        public string Reporta { get; set; } = string.Empty;
        public string Estado { get; set; } = "Atencion";
        public DateTime FechaReporte { get; set; }
        public int? ResolvedById { get; set; }
        public DateTime? FechaActualizacion { get; set; }
    }
}
