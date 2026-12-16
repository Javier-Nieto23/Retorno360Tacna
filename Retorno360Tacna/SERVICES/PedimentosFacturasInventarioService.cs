using Microsoft.Data.SqlClient;
using Retorno360Tacna.CNX;
using Retorno360Tacna.MODELS;

namespace Retorno360Tacna.SERVICES
{
    public sealed class PedimentoFacturaDetalle
    {
        public string Pedimento { get; set; } = string.Empty;
        public string TipoOperacion { get; set; } = string.Empty;
        public int CantidadFacturas { get; set; }
    }

    public sealed class ResumenPedimentosFacturas
    {
        public int CantidadPedimentosImportacion { get; set; }
        public int CantidadPedimentosExportacion { get; set; }
        public string ColumnaFacturaUsada { get; set; } = "No detectada";
        public List<PedimentoFacturaDetalle> Detalle { get; set; } = new();
    }

    public sealed class ResumenRazonClientePedimentosFacturas
    {
        public string RazonSocial { get; set; } = string.Empty;
        public string Cliente { get; set; } = string.Empty;
        public int PedimentosImportacion { get; set; }
        public int PedimentosExportacion { get; set; }
        public int Facturas { get; set; }
    }

    public sealed class InventarioBmsDetalle
    {
        public int Par_Consecutivo { get; set; }
        public string Par_NoParte { get; set; } = string.Empty;
        public string Par_DescripcionIng { get; set; } = string.Empty;
        public string Par_DescripcionEsp { get; set; } = string.Empty;
        public string Fra_FraccionMex { get; set; } = string.Empty;
        public string Med_Clave { get; set; } = string.Empty;
        public decimal Pac_Costo { get; set; }
        public DateTime? Pac_FechaFin { get; set; }
        public decimal Par_PesoUnit { get; set; }
        public string Tim_Clave { get; set; } = string.Empty;
        public string Pai_Origen { get; set; } = string.Empty;
        public int Par_Activo { get; set; }
    }

    public sealed class ResumenRazonClienteInventarioBms
    {
        public string RazonSocial { get; set; } = string.Empty;
        public string Cliente { get; set; } = string.Empty;
        public int TotalRegistrosInventario { get; set; }
        public int RegistrosActivos { get; set; }
    }

    public class PedimentosFacturasInventarioService : ReporteServiceBase
    {
        public PedimentosFacturasInventarioService(ConexionInfo conexion) : base(conexion)
        {
        }

        public ResumenPedimentosFacturas ObtenerResumenPorRazon(int idRazon, DateTime fechaInicio, DateTime fechaFin)
        {
            var razon = ObtenerRazonSocial(idRazon);
            if (razon == null || string.IsNullOrWhiteSpace(razon.BaseDatosOrigen))
                throw new Exception("No se encontró la razón social o no tiene base de datos configurada.");

            return ObtenerResumenPorBaseDatos(razon.BaseDatosOrigen.Trim(), fechaInicio, fechaFin);
        }

        public ResumenPedimentosFacturas ObtenerResumenPorBaseDatos(string baseDatos, DateTime fechaInicio, DateTime fechaFin)
        {
            if (fechaFin.Date < fechaInicio.Date)
                throw new ArgumentException("La fecha final no puede ser menor a la fecha inicial.");

            if (string.IsNullOrWhiteSpace(baseDatos))
                throw new ArgumentException("Debe indicar una base de datos válida.");

            baseDatos = baseDatos.Trim();
            string baseDatosQuoted = SqlHelper.Quotename(baseDatos);

            var resultado = new ResumenPedimentosFacturas();

            var conexion = ObtenerConexionParaBaseDatos(baseDatos);
            using var cn = conexion.ObtenerConexion();
            cn.Open();

            var columnasFactura = DetectarColumnasFactura(cn, baseDatosQuoted);
            string facturaExpr = ConstruirExpresionFactura(columnasFactura);
            resultado.ColumnaFacturaUsada = columnasFactura.Count > 0
                ? string.Join(", ", columnasFactura)
                : "Fallback (Gl_Sec + Gl_ValorComercial + FechaPago)";

            string sql = $@"
SELECT
    par.Gl_Aduana + '-' + par.Gl_Patente + '-' + par.Gl_Pedimento AS Pedimento,
    CASE
        WHEN par.Gl_TOper = 1 THEN 'IMPORTACION'
        WHEN par.Gl_TOper = 2 THEN 'EXPORTACION'
        ELSE 'OTRO'
    END AS TipoOperacion,
    COUNT(DISTINCT {facturaExpr}) AS CantidadFacturas
FROM {baseDatosQuoted}.dbo.TR_Glosa par
LEFT JOIN (
    SELECT DISTINCT Pedimento, Identificador
    FROM {baseDatosQuoted}.dbo.TR_GlosaIdentifica
    WHERE Identificador IN ('AF')
) ideAF ON par.Gl_Aduana + '-' + par.Gl_Patente + '-' + par.Gl_Pedimento = ideAF.Pedimento
LEFT JOIN (
    SELECT DISTINCT Pedimento, Identificador
    FROM {baseDatosQuoted}.dbo.TR_GlosaIdentifica
    WHERE Identificador IN ('DE')
) ideDE ON par.Gl_Aduana + '-' + par.Gl_Patente + '-' + par.Gl_Pedimento = ideDE.Pedimento
LEFT JOIN {baseDatosQuoted}.dbo.TR_GlosaR1 r1
    ON par.Gl_Aduana + '-' + par.Gl_Patente + '-' + par.Gl_Pedimento =
       r1.Aduana_Ant + '-' + r1.Patente_Ant + '-' + r1.Pedimento_Ant
WHERE r1.Pedimento_Ant IS NULL
  AND par.Gl_OrigenZipGlosa = 'S'
  AND CONVERT(DATE, par.Gl_FecPagoReal, 101) BETWEEN @FechaInicio AND @FechaFin
  AND (
        (par.Gl_TOper = 1 AND par.Gl_CveDocto IN ('IN', 'V1') AND ideAF.Identificador IS NULL)
        OR
        (par.Gl_TOper = 2 AND par.Gl_CveDocto IN ('RT', 'V1') AND ideAF.Identificador IS NULL AND ideDE.Identificador IS NULL)
      )
GROUP BY
    par.Gl_Aduana + '-' + par.Gl_Patente + '-' + par.Gl_Pedimento,
    CASE
        WHEN par.Gl_TOper = 1 THEN 'IMPORTACION'
        WHEN par.Gl_TOper = 2 THEN 'EXPORTACION'
        ELSE 'OTRO'
    END
ORDER BY TipoOperacion, Pedimento;";

            using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio.Date);
            cmd.Parameters.AddWithValue("@FechaFin", fechaFin.Date);
            cmd.CommandTimeout = 180;

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                resultado.Detalle.Add(new PedimentoFacturaDetalle
                {
                    Pedimento = reader["Pedimento"]?.ToString() ?? string.Empty,
                    TipoOperacion = reader["TipoOperacion"]?.ToString() ?? string.Empty,
                    CantidadFacturas = reader["CantidadFacturas"] == DBNull.Value ? 0 : Convert.ToInt32(reader["CantidadFacturas"])
                });
            }

            resultado.CantidadPedimentosImportacion = resultado.Detalle.Count(x => x.TipoOperacion == "IMPORTACION");
            resultado.CantidadPedimentosExportacion = resultado.Detalle.Count(x => x.TipoOperacion == "EXPORTACION");

            return resultado;
        }

        public List<ResumenRazonClientePedimentosFacturas> ObtenerResumenTodasLasRazones(DateTime fechaInicio, DateTime fechaFin)
        {
            if (fechaFin.Date < fechaInicio.Date)
                throw new ArgumentException("La fecha final no puede ser menor a la fecha inicial.");

            var salida = new List<ResumenRazonClientePedimentosFacturas>();
            var razones = ObtenerRazonesSociales()
                .OrderBy(x => x.NombreRazon, StringComparer.OrdinalIgnoreCase)
                .ToList();

            foreach (var razon in razones)
            {
                var bases = ObtenerBasesDatosRazon(razon.IdRazon)
                    .OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
                    .ToList();

                foreach (var baseDatos in bases)
                {
                    var resumen = ObtenerResumenPorBaseDatos(baseDatos, fechaInicio, fechaFin);
                    salida.Add(new ResumenRazonClientePedimentosFacturas
                    {
                        RazonSocial = razon.NombreRazon,
                        Cliente = baseDatos,
                        PedimentosImportacion = resumen.CantidadPedimentosImportacion,
                        PedimentosExportacion = resumen.CantidadPedimentosExportacion,
                        Facturas = resumen.Detalle.Sum(x => x.CantidadFacturas)
                    });
                }
            }

            return salida;
        }

        public List<RazonSocial> ObtenerRazonesSocialesBms()
        {
            var razones = new List<RazonSocial>();

            var conexion = new Conexion(
                conexionPrincipal.Servidor ?? string.Empty,
                conexionPrincipal.UsuarioSQL ?? string.Empty,
                conexionPrincipal.PasswordSQL ?? string.Empty,
                "RetornoMaster");

            const string sql = @"
                SELECT IdRazon, NOMBRE_RAZON
                FROM RAZONXTABLA_BMS
                WHERE NOMBRE_RAZON IS NOT NULL
                  AND DB LIKE 'BMS[_]%'
                GROUP BY IdRazon, NOMBRE_RAZON
                ORDER BY NOMBRE_RAZON";

            using var cn = conexion.ObtenerConexion();
            using var cmd = new SqlCommand(sql, cn);
            cn.Open();

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                razones.Add(new RazonSocial
                {
                    IdRazon = reader["IdRazon"] == DBNull.Value ? 0 : Convert.ToInt32(reader["IdRazon"]),
                    NombreRazon = reader["NOMBRE_RAZON"]?.ToString() ?? string.Empty,
                    BaseDatosOrigen = string.Empty
                });
            }

            return razones;
        }

        public List<string> ObtenerBasesDatosRazonBms(int idRazon)
        {
            var bases = new List<string>();

            var conexion = new Conexion(
                conexionPrincipal.Servidor ?? string.Empty,
                conexionPrincipal.UsuarioSQL ?? string.Empty,
                conexionPrincipal.PasswordSQL ?? string.Empty,
                "RetornoMaster");

            const string sql = @"
                SELECT DISTINCT NOMBRE_TABLA
                FROM NOM_TABLARAZON
                WHERE IdRazon = @IdRazon
                  AND NOMBRE_TABLA IS NOT NULL
                  AND NOMBRE_TABLA LIKE 'BMS[_]%'
                ORDER BY NOMBRE_TABLA";

            using var cn = conexion.ObtenerConexion();
            using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@IdRazon", idRazon);
            cn.Open();

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                string? db = reader["NOMBRE_TABLA"]?.ToString();
                if (!string.IsNullOrWhiteSpace(db))
                {
                    bases.Add(db.Trim());
                }
            }

            return bases;
        }

        public List<InventarioBmsDetalle> ObtenerInventarioBmsPorBaseDatos(string baseDatos)
        {
            if (string.IsNullOrWhiteSpace(baseDatos))
                throw new ArgumentException("Debe indicar una base de datos BMS válida.");

            var detalles = new List<InventarioBmsDetalle>();
            var conexion = ObtenerConexionParaBaseDatosBms(baseDatos.Trim());

            string sql = @"
SELECT
    p.pt_id                                      AS Par_Consecutivo,
    p.pt_noparte                                 AS Par_NoParte,
    p.pt_descripcioning                          AS Par_DescripcionIng,
    p.pt_descripcionesp                          AS Par_DescripcionEsp,
    p.pt_fmcodigo_fracaranmx                     AS Fra_FraccionMex,
    UM.um_descripcion                            AS Med_Clave,
    c.ptc_costoUnit                              AS Pac_Costo,
    c.ptc_fecha                                  AS Pac_FechaFin,
    p.pt_pesoNeto                                AS Par_PesoUnit,
    p.pt_id_tm                                   AS Tim_Clave,
    pa.pa_iso3                                   AS Pai_Origen,
    CASE WHEN p.pt_inactivo = 0 THEN 1 ELSE 0 END AS Par_Activo
FROM dbo.productos_terminados AS p
INNER JOIN dbo.Productos_terminados_costos AS c
        ON c.ptc_id = p.pt_id
INNER JOIN dbo.paises AS pa
        ON p.pt_id_paisorigen = pa.pa_id
INNER JOIN dbo.umc AS UM
        ON p.pt_ume = UM.um_id;";

            using var cn = conexion.ObtenerConexion();
            using var cmd = new SqlCommand(sql, cn);
            cmd.CommandTimeout = 180;
            cn.Open();

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                detalles.Add(new InventarioBmsDetalle
                {
                    Par_Consecutivo = reader["Par_Consecutivo"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Par_Consecutivo"]),
                    Par_NoParte = reader["Par_NoParte"]?.ToString() ?? string.Empty,
                    Par_DescripcionIng = reader["Par_DescripcionIng"]?.ToString() ?? string.Empty,
                    Par_DescripcionEsp = reader["Par_DescripcionEsp"]?.ToString() ?? string.Empty,
                    Fra_FraccionMex = reader["Fra_FraccionMex"]?.ToString() ?? string.Empty,
                    Med_Clave = reader["Med_Clave"]?.ToString() ?? string.Empty,
                    Pac_Costo = reader["Pac_Costo"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Pac_Costo"]),
                    Pac_FechaFin = reader["Pac_FechaFin"] == DBNull.Value ? null : Convert.ToDateTime(reader["Pac_FechaFin"]),
                    Par_PesoUnit = reader["Par_PesoUnit"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Par_PesoUnit"]),
                    Tim_Clave = reader["Tim_Clave"]?.ToString() ?? string.Empty,
                    Pai_Origen = reader["Pai_Origen"]?.ToString() ?? string.Empty,
                    Par_Activo = reader["Par_Activo"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Par_Activo"])
                });
            }

            return detalles;
        }

        public List<ResumenRazonClienteInventarioBms> ObtenerResumenInventarioBmsTodasLasRazones()
        {
            var salida = new List<ResumenRazonClienteInventarioBms>();
            var razones = ObtenerRazonesSocialesBms()
                .OrderBy(x => x.NombreRazon, StringComparer.OrdinalIgnoreCase)
                .ToList();

            foreach (var razon in razones)
            {
                var bases = ObtenerBasesDatosRazonBms(razon.IdRazon)
                    .OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
                    .ToList();

                foreach (var baseDatos in bases)
                {
                    var detalle = ObtenerInventarioBmsPorBaseDatos(baseDatos);
                    salida.Add(new ResumenRazonClienteInventarioBms
                    {
                        RazonSocial = razon.NombreRazon,
                        Cliente = baseDatos,
                        TotalRegistrosInventario = detalle.Count,
                        RegistrosActivos = detalle.Count(x => x.Par_Activo == 1)
                    });
                }
            }

            return salida;
        }

        private Conexion ObtenerConexionParaBaseDatosBms(string baseDatos)
        {
            var conexionMaster = new Conexion(
                conexionPrincipal.Servidor ?? string.Empty,
                conexionPrincipal.UsuarioSQL ?? string.Empty,
                conexionPrincipal.PasswordSQL ?? string.Empty,
                "RetornoMaster");

            const string sql = @"
                SELECT TOP 1 NT.IdConexion, C.Servidor, C.UsuarioSQL, C.PasswordSQL
                FROM NOM_TABLARAZON NT
                LEFT JOIN Conexiones C ON NT.IdConexion = C.IdConexion
                WHERE NT.NOMBRE_TABLA = @BaseDatos
                  AND NT.NOMBRE_TABLA LIKE 'BMS[_]%'
                ORDER BY NT.IdTabla";

            using var cn = conexionMaster.ObtenerConexion();
            using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@BaseDatos", baseDatos);
            cn.Open();

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                if (reader["IdConexion"] == DBNull.Value)
                {
                    throw new Exception($"La base BMS '{baseDatos}' no tiene IdConexion en NOM_TABLARAZON.");
                }

                string servidor = reader["Servidor"]?.ToString() ?? string.Empty;
                string usuario = reader["UsuarioSQL"]?.ToString() ?? string.Empty;
                string password = reader["PasswordSQL"]?.ToString() ?? string.Empty;

                if (!string.IsNullOrWhiteSpace(servidor) && !string.IsNullOrWhiteSpace(usuario))
                {
                    return new Conexion(servidor, usuario, password, baseDatos);
                }

                throw new Exception($"La conexión BMS para '{baseDatos}' está incompleta en la tabla Conexiones.");
            }

            throw new Exception($"No se encontró configuración BMS para la base '{baseDatos}' en NOM_TABLARAZON.");
        }

        private static List<string> DetectarColumnasFactura(SqlConnection cn, string baseDatosQuoted)
        {
            string sql = $@"
SELECT c.name
FROM {baseDatosQuoted}.sys.tables t
INNER JOIN {baseDatosQuoted}.sys.columns c ON c.object_id = t.object_id
WHERE t.name = 'TR_Glosa'
  AND c.name IN (
      'Gl_Factura',
      'Gl_Referencia',
      'Gl_NumFactura',
      'Gl_UUID',
      'Gl_COVE',
      'Gl_eDocument',
      'Gl_UUIDCFDI',
      'Gl_FolioFiscal'
  )
ORDER BY CASE c.name
    WHEN 'Gl_Factura' THEN 1
    WHEN 'Gl_Referencia' THEN 2
    WHEN 'Gl_NumFactura' THEN 3
    WHEN 'Gl_UUID' THEN 4
    WHEN 'Gl_COVE' THEN 5
    WHEN 'Gl_eDocument' THEN 6
    WHEN 'Gl_UUIDCFDI' THEN 7
    WHEN 'Gl_FolioFiscal' THEN 8
    ELSE 99
END;";

            using var cmd = new SqlCommand(sql, cn);
            var columnas = new List<string>();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                string? nombre = reader[0]?.ToString();
                if (!string.IsNullOrWhiteSpace(nombre))
                {
                    columnas.Add(nombre.Trim());
                }
            }

            return columnas;
        }

        private static string ConstruirExpresionFactura(List<string> columnasFactura)
        {
            if (columnasFactura != null && columnasFactura.Count > 0)
            {
                var expresiones = columnasFactura
                    .Select(col => $"NULLIF(LTRIM(RTRIM(CAST(par.{SqlHelper.Quotename(col)} AS NVARCHAR(250)))), '')")
                    .ToList();

                return $"COALESCE({string.Join(", ", expresiones)})";
            }

            // Fallback cuando la base no tiene columnas explícitas de factura.
            // Usa una llave por fila de glosa para no devolver 0 facturas en todos los pedimentos.
            return "CONCAT(COALESCE(CONVERT(NVARCHAR(50), par.Gl_Sec), ''), '|', COALESCE(CONVERT(NVARCHAR(60), par.Gl_ValorComercial), ''), '|', CONVERT(NVARCHAR(8), CONVERT(date, par.Gl_FecPagoReal), 112))";
        }
    }
}
