using Data.Data;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Data
{
    public class Rol_Data
    {
        // Agregar un nuevo rol
        public int AgregarRol(string rolNombre)
        {
            using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
            {
                using (SqlCommand cmd = new SqlCommand("Rol_Insertar", oconexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@RolNombre", rolNombre);

                    oconexion.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // Editar un rol existente
        public int EditarRol(int idRol, string rolNombre)
        {
            using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
            {
                using (SqlCommand cmd = new SqlCommand("Rol_Actualizar", oconexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdRol", idRol);
                    cmd.Parameters.AddWithValue("@RolNombre", rolNombre);

                    oconexion.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // Obtener rol por ID
        public DataTable ObtenerRolPorId(int idRol)
        {
            using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
            {
                using (SqlCommand cmd = new SqlCommand("Rol_ObtenerPorId", oconexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdRol", idRol);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
        }

        // Obtener todos los roles
        public DataTable ObtenerTodosLosRoles()
        {
            using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
            {
                using (SqlCommand cmd = new SqlCommand("Rol_ObtenerTodos", oconexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
        }

        // Eliminar un rol por ID
        public int EliminarRol(int idRol)
        {
            using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
            {
                using (SqlCommand cmd = new SqlCommand("Rol_Eliminar", oconexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdRol", idRol);

                    oconexion.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
