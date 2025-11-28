using Data.Data;
using System;
using System.Data;

using System.Data.SqlClient;
using Models;
namespace Data
{
    public class FormData
    {
        // Crear un nuevo DeliveryRequest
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
            using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
            {
                using (SqlCommand cmd = new SqlCommand("CreateDeliveryRequest", oconexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@EndUserMailID", endUserMailID);
                    cmd.Parameters.AddWithValue("@ContactDetails", (object)contactDetails ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@DeliveryAddress", (object)deliveryAddress ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@RequestedDeliveryDate", (object)requestedDeliveryDate ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@RequestedModel", (object)requestedModel ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@PreferredKeyboard", (object)preferredKeyboard ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Quantity", (object)quantity ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ReplacementPO", (object)replacementPO ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@DeliveryNote", (object)deliveryNote ?? DBNull.Value);

                    oconexion.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // Obtener todos los DeliveryRequests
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
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        // Obtener DeliveryRequest por Id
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
        // Nuevo método: obtener datos de equipo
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
        public string ActualizarStock(int idEquipo, int cantidadSolicitada)
        {
            using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
            {
                using (SqlCommand cmd = new SqlCommand("ActualizarStockPorEquipo", oconexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdEquipo", idEquipo);
                    cmd.Parameters.AddWithValue("@CantidadSolicitada", cantidadSolicitada);

                    SqlParameter resultado = new SqlParameter("@Resultado", SqlDbType.NVarChar, 100)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(resultado);

                    oconexion.Open();
                    cmd.ExecuteNonQuery();

                    return resultado.Value.ToString();
                }
            }
        }

    }
}