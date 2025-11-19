using Data.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Models;

namespace Data
{
    public class Equipo_Data
    {
        public int CrearEquipo(
    string nombreDispositivo,
    string numeroParte,
    int stockDisponible,
    string po,
    int cantidadPO,
    DateTime fechaPO,
    string modelo,
    string numeroSerie,
    decimal costo,
    string estado,
    string marca = null,
    byte[] imagenPrincipal = null,
    byte[] imagen2 = null,
    byte[] imagen3 = null,
    byte[] imagen4 = null)
        {
            using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Equipos_Crear", oconexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@NombreDispositivo", nombreDispositivo);
                    cmd.Parameters.AddWithValue("@NumeroParte", numeroParte);
                    cmd.Parameters.AddWithValue("@StockDisponible", stockDisponible);
                    cmd.Parameters.AddWithValue("@PO", po);
                    cmd.Parameters.AddWithValue("@CantidadPO", cantidadPO);
                    cmd.Parameters.AddWithValue("@FechaPO", fechaPO);
                    cmd.Parameters.AddWithValue("@Modelo", modelo);
                    cmd.Parameters.AddWithValue("@NumeroSerie", numeroSerie);
                    cmd.Parameters.AddWithValue("@Costo", costo);
                    cmd.Parameters.AddWithValue("@Estado", estado);
                    cmd.Parameters.AddWithValue("@Marca", (object)marca ?? DBNull.Value);


                    cmd.Parameters.Add("@ImagenPrincipal", SqlDbType.VarBinary).Value =
                        (object)imagenPrincipal ?? DBNull.Value;

                    cmd.Parameters.Add("@Imagen2", SqlDbType.VarBinary).Value =
                        (object)imagen2 ?? DBNull.Value;

                    cmd.Parameters.Add("@Imagen3", SqlDbType.VarBinary).Value =
                        (object)imagen3 ?? DBNull.Value;

                    cmd.Parameters.Add("@Imagen4", SqlDbType.VarBinary).Value =
                        (object)imagen4 ?? DBNull.Value;

                    oconexion.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }


        public int EditarEquipo(int idEquipo, string nombreDispositivo, string numeroParte, int stockDisponible, string po,
            int cantidadPO, DateTime fechaPO, string modelo, string numeroSerie, decimal costo, string estado, string marca = null)
        {
            using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Equipos_Editar", oconexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdEquipo", idEquipo);
                    cmd.Parameters.AddWithValue("@NombreDispositivo", nombreDispositivo);
                    cmd.Parameters.AddWithValue("@NumeroParte", numeroParte);
                    cmd.Parameters.AddWithValue("@StockDisponible", stockDisponible);
                    cmd.Parameters.AddWithValue("@PO", po);
                    cmd.Parameters.AddWithValue("@CantidadPO", cantidadPO);
                    cmd.Parameters.AddWithValue("@FechaPO", fechaPO);
                    cmd.Parameters.AddWithValue("@Modelo", modelo);
                    cmd.Parameters.AddWithValue("@NumeroSerie", numeroSerie);
                    cmd.Parameters.AddWithValue("@Costo", costo);
                    cmd.Parameters.AddWithValue("@Estado", estado);
                    cmd.Parameters.AddWithValue("@Marca", (object)marca ?? DBNull.Value);

                    oconexion.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // Obtener todos los equipos
        public DataTable ObtenerTodos()
        {
            using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Equipos_ObtenerTodos", oconexion))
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

        // Obtener equipo por Id
        public DataTable ObtenerPorId(int idEquipo)
        {
            using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Equipos_ObtenerPorId", oconexion))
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

        // Cambiar estado de un equipo
        public int CambiarEstado(int idEquipo, string nuevoEstado)
        {
            using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Equipos_CambiarEstado", oconexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdEquipo", idEquipo);
                    cmd.Parameters.AddWithValue("@NuevoEstado", nuevoEstado);

                    oconexion.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // Obtener equipos por estado
        public DataTable ObtenerPorEstado(string estado)
        {
            using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Equipos_ObtenerPorEstado", oconexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Estado", estado);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        // Contar equipos por estado
        public DataTable ContarPorEstado()
        {
            using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Equipos_ContarPorEstado", oconexion))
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
    }
}
