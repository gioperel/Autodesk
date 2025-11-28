using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Data;

namespace Logica
{
    public  class ValidarUsuario_logica
    {
        private ValidacionUsuario_Data datos = new ValidacionUsuario_Data();
        public DataTable ValidarUsuario(string correoElectronico, string contrasenia) 
        {

            return datos.ValidarUsuario(correoElectronico, contrasenia);
            
            }
        public DataTable ValidarUsuarios(string correoElectronico, string contrasenia) 
        {
            return datos.ValidarUsuarios(correoElectronico, contrasenia);
        }
        // Método para obtener el nombre del rol usando procedimiento almacenado
        public string ObtenerNombreRol(int idRol)
        {
            return datos.ObtenerNombreRol(idRol);
        }



        public static string EncriptarContrasenia(string contrasenia)
        {
            using (SHA256 sha256Hash = SHA256.Create())  //
            {
                // Convertimos la contraseña en un array de bytes y luego calculamos el hash
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(contrasenia));

                // Convertimos el array de bytes a una cadena hexadecimal
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();  
            }
        }

    }
}
