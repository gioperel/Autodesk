using Data.Data;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Data
{
    public class ECommerData
    {
        // Obtener datos de un equipo por IdEquipo
        public DataTable ObtenerDatosBasicosPorId(int idEquipo)
        {
            using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
            {
                using (SqlCommand cmd = new SqlCommand("sp_ObtenerTodosEquipos", oconexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Si quieres filtrar por IdEquipo, podemos agregar un parámetro opcional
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

        // Obtener todos los equipos
        public DataTable ObtenerDatosBasicos()
        {
            using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
            {
                using (SqlCommand cmd = new SqlCommand("ObtenerTodosEquipos", oconexion))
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

        // Obtener equipos filtrando por marca
        public DataTable ObtenerPorMarca(string marca)
        {
            using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
            {
                using (SqlCommand cmd = new SqlCommand("ObtenerEquiposPorMarca", oconexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Marca", marca);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }



                }

            }
        }
              public DataTable ObtenerDetalle(int idEquipo)
        {
            using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
            {
                using (SqlCommand cmd = new SqlCommand("Equipos_ObtenerDetalle", oconexion))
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

    }
}

