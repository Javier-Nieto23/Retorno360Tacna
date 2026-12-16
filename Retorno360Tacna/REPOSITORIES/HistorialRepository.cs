using Microsoft.Data.SqlClient;
using Retorno360Tacna.CNX;
using System;
using System.Data;

namespace Retorno360Tacna.REPOSITORIES
{
    public class HistorialRepository
    {
        private readonly string _connString;

        public HistorialRepository()
        {
            _connString = new Conexion().GetConnectionString();
        }

        public DataTable GetRazones()
        {
            var dt = new DataTable();
            dt.Columns.Add("IdRazon", typeof(int));
            dt.Columns.Add("Nombre", typeof(string));

            using var conn = new SqlConnection(_connString);
            conn.Open();
            var sql = "SELECT DISTINCT hc.IdRazonSocial, ISNULL(rs.NOMBRE_RAZON, 'Id ' + CONVERT(varchar(50), hc.IdRazonSocial)) FROM Historial_CalculoCostos hc LEFT JOIN RAZONXTABLA rs ON hc.IdRazonSocial = rs.IdRazon ORDER BY rs.NOMBRE_RAZON";
            using var cmd = new SqlCommand(sql, conn);
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                var id = rdr.IsDBNull(0) ? 0 : rdr.GetInt32(0);
                var nombre = rdr.IsDBNull(1) ? $"Id {id}" : rdr.GetString(1);
                dt.Rows.Add(id, nombre);
            }

            return dt;
        }

        public DataTable GetEmpresasForRazon(int idRazon)
        {
            var dt = new DataTable();
            dt.Columns.Add("IdEmpresa", typeof(int));
            dt.Columns.Add("NombreEmpresa", typeof(string));

            using var conn = new SqlConnection(_connString);
            conn.Open();
            var sql = "SELECT DISTINCT hc.IdEmpresa, ISNULL(n.NOMBRE_TABLA, 'Id ' + CONVERT(varchar(50), hc.IdEmpresa)) AS NombreEmpresa FROM Historial_CalculoCostos hc LEFT JOIN NOM_TABLARAZON n ON n.IdTabla = hc.IdEmpresa WHERE (@IdRazon=0 OR hc.IdRazonSocial=@IdRazon) ORDER BY NombreEmpresa";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@IdRazon", idRazon);
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                var id = rdr.IsDBNull(0) ? 0 : rdr.GetInt32(0);
                var nombre = rdr.IsDBNull(1) ? $"Id {id}" : rdr.GetString(1);
                dt.Rows.Add(id, nombre);
            }

            return dt;
        }

        public DataTable GetSummary(int idRazon, int idEmpresa, int year)
        {
            var dt = new DataTable();
            dt.Columns.Add("Mes", typeof(int));
            dt.Columns.Add("Total", typeof(decimal));

            var desde = new DateTime(year, 1, 1);
            var hasta = desde.AddYears(1);

            using var conn = new SqlConnection(_connString);
            conn.Open();
            var sql = @"SELECT MONTH(hc.FechaCalculo) AS Mes, ISNULL(SUM(hci.TotalCosto),0) AS TotalMes
                        FROM Historial_CalculoCostos hc
                        JOIN Historial_CalculoInventario hci ON hc.IdCalculo = hci.IdCalculo
                        WHERE hc.FechaCalculo >= @Desde AND hc.FechaCalculo < @Hasta";
            if (idEmpresa > 0) sql += " AND hc.IdEmpresa = @IdEmpresa";
            if (idRazon > 0) sql += " AND hc.IdRazonSocial = @IdRazon";
            sql += " GROUP BY MONTH(hc.FechaCalculo)";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Desde", desde);
            cmd.Parameters.AddWithValue("@Hasta", hasta);
            if (idEmpresa > 0) cmd.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
            if (idRazon > 0) cmd.Parameters.AddWithValue("@IdRazon", idRazon);

            using var rdr = cmd.ExecuteReader();
            var totals = new decimal[13];
            for (int i = 1; i <= 12; i++) totals[i] = 0m;
            while (rdr.Read())
            {
                int m = rdr.IsDBNull(0) ? 0 : rdr.GetInt32(0);
                decimal t = rdr.IsDBNull(1) ? 0m : rdr.GetDecimal(1);
                if (m >= 1 && m <= 12) totals[m] = t;
            }

            for (int m = 1; m <= 12; m++) dt.Rows.Add(m, totals[m]);
            return dt;
        }

        public DataTable GetDetails(int idRazon, int idEmpresa, int year, int month)
        {
            var dt = new DataTable();
            dt.Columns.Add("IdCalculo", typeof(int));
            dt.Columns.Add("Fecha", typeof(DateTime));
            dt.Columns.Add("NoParte", typeof(string));
            dt.Columns.Add("Cantidad", typeof(decimal));
            dt.Columns.Add("UM", typeof(string));
            dt.Columns.Add("CostoUnit", typeof(decimal));
            dt.Columns.Add("TotalCosto", typeof(decimal));

            var desde = new DateTime(year, 1, 1);
            var hasta = desde.AddYears(1);

            using var conn = new SqlConnection(_connString);
            conn.Open();
            var sql = @"SELECT hc.IdCalculo, hc.FechaCalculo, hci.NoParte, hci.Cantidad, hci.UM, hci.CostoUnit, hci.TotalCosto
                        FROM Historial_CalculoCostos hc
                        JOIN Historial_CalculoInventario hci ON hc.IdCalculo = hci.IdCalculo
                        WHERE hc.FechaCalculo >= @Desde AND hc.FechaCalculo < @Hasta";
            if (month >= 1 && month <= 12)
            {
                var desdeMes = new DateTime(year, month, 1);
                var hastaMes = desdeMes.AddMonths(1);
                sql = @"SELECT hc.IdCalculo, hc.FechaCalculo, hci.NoParte, hci.Cantidad, hci.UM, hci.CostoUnit, hci.TotalCosto
                        FROM Historial_CalculoCostos hc
                        JOIN Historial_CalculoInventario hci ON hc.IdCalculo = hci.IdCalculo
                        WHERE hc.FechaCalculo >= @DesdeMes AND hc.FechaCalculo < @HastaMes";
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@DesdeMes", desdeMes);
                cmd.Parameters.AddWithValue("@HastaMes", hastaMes);
                if (idEmpresa > 0) cmd.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
                if (idRazon > 0) cmd.Parameters.AddWithValue("@IdRazon", idRazon);
                using var rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    var idc = rdr.IsDBNull(0) ? 0 : Convert.ToInt32(rdr.GetValue(0));
                    var fecha = rdr.IsDBNull(1) ? DateTime.MinValue : rdr.GetDateTime(1);
                    var noParte = rdr.IsDBNull(2) ? string.Empty : rdr.GetString(2);
                    var cantidad = rdr.IsDBNull(3) ? 0m : Convert.ToDecimal(rdr.GetValue(3));
                    var um = rdr.IsDBNull(4) ? string.Empty : rdr.GetString(4);
                    var cUnit = rdr.IsDBNull(5) ? 0m : Convert.ToDecimal(rdr.GetValue(5));
                    var tot = rdr.IsDBNull(6) ? 0m : Convert.ToDecimal(rdr.GetValue(6));
                    dt.Rows.Add(idc, fecha, noParte, cantidad, um, cUnit, tot);
                }
                return dt;
            }

            using var cmd2 = new SqlCommand(sql, conn);
            cmd2.Parameters.AddWithValue("@Desde", desde);
            cmd2.Parameters.AddWithValue("@Hasta", hasta);
            if (idEmpresa > 0) cmd2.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
            if (idRazon > 0) cmd2.Parameters.AddWithValue("@IdRazon", idRazon);
            using var rdr2 = cmd2.ExecuteReader();
            while (rdr2.Read())
            {
                var idc = rdr2.IsDBNull(0) ? 0 : Convert.ToInt32(rdr2.GetValue(0));
                var fecha = rdr2.IsDBNull(1) ? DateTime.MinValue : rdr2.GetDateTime(1);
                var noParte = rdr2.IsDBNull(2) ? string.Empty : rdr2.GetString(2);
                var cantidad = rdr2.IsDBNull(3) ? 0m : Convert.ToDecimal(rdr2.GetValue(3));
                var um = rdr2.IsDBNull(4) ? string.Empty : rdr2.GetString(4);
                var cUnit = rdr2.IsDBNull(5) ? 0m : Convert.ToDecimal(rdr2.GetValue(5));
                var tot = rdr2.IsDBNull(6) ? 0m : Convert.ToDecimal(rdr2.GetValue(6));
                dt.Rows.Add(idc, fecha, noParte, cantidad, um, cUnit, tot);
            }

            return dt;
        }
    }
}
