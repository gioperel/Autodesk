using Data.Data;
using System;
using System.Data;

using System.Data.SqlClient;
using Models;
namespace Data
{
    public class FormData
    {
        // Método que ejecuta el Stored Procedure "CreateDeliveryRequest"
        // Inserta un nuevo registro de solicitud de entrega en la base de datos.
        // Retorna el número de filas afectadas.
        public int CrearDeliveryRequest(
            string endUserMailID,
            string contactDetails = null,
            string deliveryAddress = null,
            DateTime? requestedDeliveryDate = null,
            string requestedModel = null,
            string preferredKeyboard = null,
            int? quantity = null,
            string replacementPO = null,
            string deliveryNote = null)
        {
            // Se crea la conexión usando la cadena definida en Conexion.cn
            // El bloque using asegura liberación automática de recursos.
            using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
            {
                // Se prepara el comando para ejecutar el SP
                using (SqlCommand cmd = new SqlCommand("CreateDeliveryRequest", oconexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Parámetro obligatorio
                    cmd.Parameters.AddWithValue("@EndUserMailID", endUserMailID);

                    // Parámetros opcionales
                    // Si vienen null desde C#, se envía DBNull.Value a SQL Server
                    cmd.Parameters.AddWithValue("@ContactDetails", (object)contactDetails ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@DeliveryAddress", (object)deliveryAddress ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@RequestedDeliveryDate", (object)requestedDeliveryDate ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@RequestedModel", (object)requestedModel ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@PreferredKeyboard", (object)preferredKeyboard ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Quantity", (object)quantity ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ReplacementPO", (object)replacementPO ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@DeliveryNote", (object)deliveryNote ?? DBNull.Value);

                    oconexion.Open();

                    // ExecuteNonQuery se usa para INSERT
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // Obtiene todos los DeliveryRequests.
        // Ejecuta el SP "GetAllDeliveryRequests".
        // Devuelve un DataTable con los registros.
        public DataTable ObtenerTodos()
        {
            using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
            {
                using (SqlCommand cmd = new SqlCommand("GetAllDeliveryRequests", oconexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();

                        // El DataAdapter abre y cierra la conexión automáticamente.
                        da.Fill(dt);

                        return dt;
                    }
                }
            }
        }

        // Obtiene un DeliveryRequest específico por su Id.
        // Ejecuta el SP "GetDeliveryRequestById".
        public DataTable ObtenerPorId(int idDeliveryRequests)
        {
            using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
            {
                using (SqlCommand cmd = new SqlCommand("GetDeliveryRequestById", oconexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@idDeliveryRequests", idDeliveryRequests);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        // Obtiene información de un equipo específico
        // usando el SP "sp_Equipos_ObtenerPorIdFORMS".
        public DataTable ObtenerDatosEquipo(int idEquipo)
        {
            using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Equipos_ObtenerPorIdFORMS", oconexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdEquipo", idEquipo);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        // Actualiza el stock de un equipo según la cantidad solicitada.
        // Ejecuta el SP "ActualizarStockPorEquipo".
        // Retorna un mensaje desde un parámetro OUTPUT.
        public string ActualizarStock(int idEquipo, int cantidadSolicitada)
        {
            using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
            {
                using (SqlCommand cmd = new SqlCommand("ActualizarStockPorEquipo", oconexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdEquipo", idEquipo);
                    cmd.Parameters.AddWithValue("@CantidadSolicitada", cantidadSolicitada);

                    // Parámetro de salida (OUTPUT) definido en el SP
                    SqlParameter resultado = new SqlParameter("@Resultado", SqlDbType.NVarChar, 100)
                    {
                        Direction = ParameterDirection.Output
                    };

                    cmd.Parameters.Add(resultado);

                    oconexion.Open();
                    cmd.ExecuteNonQuery();

                    // Se obtiene el valor devuelto por el SP
                    return resultado.Value.ToString();
                }
            }
        }
    }
}
