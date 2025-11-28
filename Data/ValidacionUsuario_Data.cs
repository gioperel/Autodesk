using System;
using System.Data.SqlClient;
using System.Data;
using Data.Data;

namespace Data
{
    public class ValidacionUsuario_Data
    {
        // Método para validar el login con las credenciales
        public DataTable ValidarUsuario(string correoElectronico, string contrasenia)
        {
            using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
            {
                using (SqlCommand cmd = new SqlCommand("ValidarUsuario", oconexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CorreoElectronico", correoElectronico);
                    cmd.Parameters.AddWithValue("@Contrasenia", contrasenia);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
        }

        // Método para validar el usuario con la contraseña encriptada
        public DataTable ValidarUsuarios(string correoElectronico, string contraseniaEncriptada)
        {
            // Aquí consulta la base de datos para obtener el usuario  y verificar si la contraseña encriptada coincide con la que se almacenó
            string query = "SELECT * FROM Usuario WHERE CorreoElectronico = @CorreoElectronico AND Contrasenia = @Contrasenia";

            // Se crea la conexión
            using (SqlConnection connection = new SqlConnection(Conexion.cn))
            {
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CorreoElectronico", correoElectronico);
                    command.Parameters.AddWithValue("@Contrasenia", contraseniaEncriptada);

                    using (SqlDataAdapter da = new SqlDataAdapter(command))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        return dt;
                    }
                }
            }
        }
        // Método para obtener el nombre del rol usando procedimiento almacenado
        public string ObtenerNombreRol(int idRol)
        {
            string nombreRol = string.Empty;

            using (SqlConnection conn = new SqlConnection(Conexion.cn))
            {
                using (SqlCommand cmd = new SqlCommand("ObtenerNombreRol", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdRol", idRol);

                    conn.Open();
                    object resultado = cmd.ExecuteScalar();
                    if (resultado != null)
                    {
                        nombreRol = resultado.ToString();
                    }
                }
            }

            return nombreRol;
        }
    }
}
