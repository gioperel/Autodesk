using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.Data;

namespace Data
{
    public class Usuario_Data
    {
      
            //Metodo para agregar usuario
            public int AgregarUsuario(string nombre, string correoElectronico, string contrasenia, int IdRol)
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
                {
                    using (SqlCommand cmd = new SqlCommand("InsertarUsuario", oconexion))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Nombre", nombre);
                        cmd.Parameters.AddWithValue("@CorreoElectronico", correoElectronico);
                        cmd.Parameters.AddWithValue("@Contrasenia", contrasenia);
                        cmd.Parameters.AddWithValue("@IdRol", IdRol);
                        oconexion.Open();
                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            // Método para obtener todos los usuarios
            public DataTable ObtenerTodosLosUsuarios()
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
                {
                    using (SqlCommand cmd = new SqlCommand("ObtenerUsuarios", oconexion))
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
            // Método para obtener  Verificar Correo Electronico]
            public DataTable ObtenerCorreoElectronico(string correoElectronico)
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
                {
                    using (SqlCommand cmd = new SqlCommand("VerificarCorreoElectronico", oconexion))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@CorreoElectronico", correoElectronico);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            return dataTable;
                        }
                    }
                }
            }
            // Método para obtener un usuario por ID
            public DataTable ObtenerUsuarioPorId(int id)
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
                {
                    using (SqlCommand cmd = new SqlCommand("ObtenerUsuarioPorID", oconexion))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IdUsuario", id);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            return dataTable;
                        }
                    }
                }
            }

            //Filtro por nombre 
            public DataTable FiltroporNombre(string nombre)
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
                {
                    using (SqlCommand cmd = new SqlCommand("FiltrarUsuariosPorNombre", oconexion))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Nombre", nombre);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            return dataTable;
                        }
                    }
                }
            }


            // Método para actualizar una usuario
            public int ActualizarUsuario(int idUsuario, string nombre, string correoElectronico, string contrasenia, int IdRol)
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
                {
                    using (SqlCommand cmd = new SqlCommand("ActualizarUsuario", oconexion))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                        cmd.Parameters.AddWithValue("@Nombre", nombre);
                        cmd.Parameters.AddWithValue("@CorreoElectronico", correoElectronico);
                        cmd.Parameters.AddWithValue("@Contrasenia", contrasenia);
                        cmd.Parameters.AddWithValue("@IdRol", IdRol);

                        oconexion.Open();
                        return cmd.ExecuteNonQuery();
                    }
                }
            }


            // Método para cambiar el estado de un usuario (Activo/Inactivo)
            public int CambiarEstadoUsuario(int id, bool nuevoEstado)
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
                {
                    using (SqlCommand cmd = new SqlCommand("CambiarEstadoUsuario", oconexion))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IdUsuario", id);
                        cmd.Parameters.AddWithValue("@Estado", nuevoEstado);

                        oconexion.Open();
                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            public DataTable FiltrarPorEstadoActivo()
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
                {
                    using (SqlCommand cmd = new SqlCommand("FiltrarUsuariosActivos", oconexion))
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

            // Método para filtrar parámetros por estado inactivo (estado = 0)
            public DataTable FiltrarPorEstadoInactivo()
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
                {
                    using (SqlCommand cmd = new SqlCommand("FiltrarUsuariosInactivos", oconexion))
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
        // Método para obtener todos los roles
        public DataTable ObtenerRoles()
        {
            using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
            {
                using (SqlCommand cmd = new SqlCommand("Roles", oconexion)) // Llama al SP Roles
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

    }

}
