using Microsoft.Data.SqlClient;
using Retorno360Tacna.CNX;
using Retorno360Tacna.MODELS;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace Retorno360Tacna.SERVICES
{
    public sealed class BugReporteService
    {
        private readonly string _connectionString;


        public void EliminarReporte(int id)
        {
            const string sql = "DELETE FROM dbo.Reportes WHERE id = @id;";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);

            conn.Open();
            int filas = cmd.ExecuteNonQuery();

            if (filas == 0)
                throw new InvalidOperationException("No se pudo eliminar el reporte.");


        }

        public BugReporteService(ConexionInfo? conexionActual)
        {
            if (conexionActual != null
                && !string.IsNullOrWhiteSpace(conexionActual.Servidor)
                && !string.IsNullOrWhiteSpace(conexionActual.UsuarioSQL)
                && !string.IsNullOrWhiteSpace(conexionActual.PasswordSQL))
            {
                _connectionString = new Conexion(
                    conexionActual.Servidor!,
                    conexionActual.UsuarioSQL!,
                    conexionActual.PasswordSQL!,
                    "RetornoMaster").GetConnectionString();
            }
            else
            {
                _connectionString = new Conexion().GetConnectionString();
            }
        }

        private static string GenerarSerial(int longitud = 8)
        {
            var sb = new StringBuilder(longitud);
            for (int i = 0; i < longitud; i++)
            {
                sb.Append(RandomNumberGenerator.GetInt32(0, 10));
            }
            return sb.ToString();
        }


        public void EnsureTable()
        {
            const string sql = @"
                                IF OBJECT_ID('dbo.Reportes', 'U') IS NULL
                                BEGIN
                                    CREATE TABLE dbo.Reportes
                                    (
                                        id INT IDENTITY(1,1) PRIMARY KEY,
                                        id_reporte INT NOT NULL,
                                        Titulo VARCHAR(500) NOT NULL,
                                        Descripcion VARCHAR(500) NOT NULL,
                                        Report_idUser INT NOT NULL,
                                        Status_Report VARCHAR(50) NOT NULL,
                                        Fecha_Reporte DATETIME NOT NULL DEFAULT GETDATE(),
                                        ResolvedBy VARCHAR(120) NULL,
                                        Fecha_Actualizacion DATETIME NULL
                                    );
                                END;

                                IF COL_LENGTH('dbo.Reportes', 'ResolvedBy') IS NULL
                                BEGIN
                                    ALTER TABLE dbo.Reportes ADD ResolvedBy VARCHAR(120) NULL;
                                END;

                                IF COL_LENGTH('dbo.Reportes', 'Fecha_Actualizacion') IS NULL
                                BEGIN
                                    ALTER TABLE dbo.Reportes ADD Fecha_Actualizacion DATETIME NULL;
                                END;

                                IF COL_LENGTH('dbo.Reportes', 'AtendidoPor') IS NOT NULL
                                   AND COL_LENGTH('dbo.Reportes', 'ResolvedBy') IS NOT NULL
                                BEGIN
                                    EXEC sp_executesql N'
                                        UPDATE dbo.Reportes
                                        SET ResolvedBy = AtendidoPor
                                        WHERE ResolvedBy IS NULL AND AtendidoPor IS NOT NULL;';
                                END;";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public string CrearReporte(BugReporte reporte)
        {
            const string sql = @"
                                INSERT INTO dbo.Reportes (id_reporte,Titulo, Descripcion, Report_idUser, Status_Report, Fecha_Reporte)
                                VALUES (@id_reporte, @titulo, @descripcion, @reportIdUser, @estado, @fecha);
                                ";
            const int maxIntentos = 5;
            for (int intento = 1; intento <= maxIntentos; intento++)
            {
                string serial = GenerarSerial();
                try
                {
                    using var conn = new SqlConnection(_connectionString);
                    using var cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id_reporte", serial);
                    cmd.Parameters.AddWithValue("@titulo", reporte.Titulo);
                    cmd.Parameters.AddWithValue("@descripcion", reporte.Descripcion);
                    cmd.Parameters.AddWithValue("@reportIdUser", reporte.ReportIdUser);
                    cmd.Parameters.AddWithValue("@estado", reporte.Estado);
                    cmd.Parameters.AddWithValue("@fecha", reporte.FechaReporte);


                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return serial; // devuelve el serial generado para el reporte 
                }
                catch (Exception ex)
                {
                    // 2627/ 2601 = violacion de UNIQUE/PK: el serial ya existia, reintenta 
                    if (intento == maxIntentos) throw;

                }
            }

            throw new InvalidOperationException("No se pudo generar un numero de reporte unico despues de varios intentos. ");
        }

        public DataTable ListarReportes()
        {
            const string sql = @"
                                SELECT r.id AS [Id],
                                       r.Titulo AS [Titulo],
                                       r.Descripcion AS [Descripcion],
                                       r.Report_idUser AS [ReportIdUser],
                                       ISNULL(u.NombreUsuario + ' ' + u.ApellidoUsuario, CAST(r.Report_idUser AS VARCHAR(20))) AS [Reporta],
                                       r.Status_Report AS [Estado],
                                       r.Fecha_Reporte AS [Fecha],
                                       r.ResolvedBy AS [ResolvedBy],
                                       r.Fecha_Actualizacion AS [FechaActualizacion]
                                FROM dbo.Reportes r
                                LEFT JOIN dbo.Usuarios u ON u.IdUsuario = r.Report_idUser
                                ORDER BY r.Fecha_Reporte DESC;";

            using var conn = new SqlConnection(_connectionString);
            using var da = new SqlDataAdapter(sql, conn);
            var table = new DataTable();
            da.Fill(table);
            return table;
        }

        public void CambiarEstado(int idReporte, string estado, string resolvedBy)
        {
            const string sql = @"
                                UPDATE dbo.Reportes
                                SET Status_Report = @estado,
                                    ResolvedBy = @resolvedBy,
                                    Fecha_Actualizacion = GETDATE()
                                WHERE id = @id;";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@estado", estado);
            cmd.Parameters.AddWithValue("@resolvedBy", resolvedBy);
            cmd.Parameters.AddWithValue("@id", idReporte);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
