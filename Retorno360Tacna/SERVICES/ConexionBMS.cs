using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace Retorno360Tacna.SERVICES
{
    internal class ConexionBMS
    {

        private string _connectionString;


        // lee la configuracion desde variables de entorno. 
        // BMS_SERVER, BMS_USER, BMS_PASSWORD, BMS_DATABASE 


        // se declara la cadena de conexion para el servidor de BMS, que es el mismo que para el servidor de RetornoMaster 
        public ConexionBMS()
        {
            string servidor = Environment.GetEnvironmentVariable("BMS_SERVER")
                ?? "bms.cjkk8qusia7f.us-east-2.rds.amazonaws.com,1435";
            string baseDatos = Environment.GetEnvironmentVariable("BMS_DATABASE")
                ?? "BMS_KASA";
            string usuario = Environment.GetEnvironmentVariable("BMS_USER")
                ?? "jnieto";
            string password = Environment.GetEnvironmentVariable("BMS_PASSWORD")
                ?? "T@cna.2026";

            _connectionString = Construir (servidor, baseDatos, usuario, password);
        }

        // se declara la cadena de conexion para el servidor de BMS, que es el mismo que para el servidor de RetornoMaster
        public ConexionBMS(string servidor, string usuarioSQL, string passwordSQL, string baseDatos = "master")
        {
            _connectionString = Construir(servidor, baseDatos,usuarioSQL,passwordSQL);
        }

        // construye la cadena de conexion a partir de los parametros
        private string Construir(string servidor, string baseDatos,string usuarioSQL, string passwordSQL)
        {
            var builder = new SqlConnectionStringBuilder
            {
                DataSource = servidor,
                InitialCatalog = baseDatos,
                UserID = usuarioSQL,
                Password = passwordSQL,
                Encrypt = true,
                TrustServerCertificate = true,
                ConnectTimeout = 30,
                ApplicationName = "Retorno360Tacna",
                ConnectRetryCount = 3,
                ConnectRetryInterval = 5,


            };
            return builder.ConnectionString;
        }

        // se obtiene una instancia de sqlconnection a partir de la cadena de conexion
        public SqlConnection ObtenerConexion() => new SqlConnection(_connectionString);

        //prueba la conexion a la base de datos de BMS,retorna true si la conexion es exitosa, false en caso contrario 
        public async Task <(bool Exito,string Mensaje)> ProbarConexionAsync(CancellationToken ct = default)
        {

            try
            {
                await using var conexion = ObtenerConexion();
                await conexion.OpenAsync(ct);

                await using var cmd = new SqlCommand(
                    "SELECT SUSER_NAME(), USER_NAME(),DB_NAME(), @@VERSION", conexion);
                await using var reader = await cmd.ExecuteReaderAsync(ct);
                if (await reader.ReadAsync(ct))
                {
                    return(true,
                        $"Login:{reader.GetString(0)} | UsuarioDB: {reader.GetString(1)} | BaseDatos:{reader.GetString(2)} | Version:{reader.GetString(3)}");
                }
                return (true, "Conectado");

            }
            catch(SqlException ex)
            {
                return (false, $"SQL Error {ex.Number} : {ex.Message}");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);

            }
        }

        //evitar exponer la contraseña si alguien imprime /logua la cadena
        public string GetConnectionString() =>
            new SqlConnectionStringBuilder(_connectionString) { Password = "***" }.ConnectionString;

        //prueba la conexion a la base de datos de BMS, retorna true si la conexion de BMS es exitosa, false en caso contrario 
        public bool ProbarConexion()
        {
            using var conexion = ObtenerConexion();
            conexion.Open();
            return true;
        }
    }
}
