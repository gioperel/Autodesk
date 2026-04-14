using Data.Data;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    // Clase de acceso a datos (Data Access Layer)
    // Responsable de interactuar con la base de datos
    // para operaciones relacionadas con los PDF de equipos.
    public class EquiposPDF_Data
    {
        // Método que ejecuta el procedimiento almacenado:
        // "EquiposPDF_Guardar"
        // Guarda la información de un PDF generado para un equipo.
        // Retorna el número de filas afectadas (int).
        public int GuardarPDF(int idEquipo, string nombreArchivo, string generadoPor)
        {
            // Se crea la conexión usando la cadena definida en Conexion.cn
            // El "using" garantiza liberación automática de recursos.
            using (SqlConnection con = new SqlConnection(Conexion.cn))
            {
                // Se crea el comando asociado al Stored Procedure
                using (SqlCommand cmd = new SqlCommand("EquiposPDF_Guardar", con))
                {
                    // Se especifica que el comando es un procedimiento almacenado
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Se agregan los parámetros requeridos por el SP
                    // AddWithValue asigna automáticamente el tipo según el valor recibido
                    cmd.Parameters.AddWithValue("@IdEquipo", idEquipo);
                    cmd.Parameters.AddWithValue("@NombreArchivo", nombreArchivo);
                    cmd.Parameters.AddWithValue("@GeneradoPor", generadoPor);

                    // Se abre la conexión a la base de datos
                    con.Open();

                    // ExecuteNonQuery ejecuta el SP y retorna
                    // el número de filas afectadas (INSERT/UPDATE/DELETE)
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // Método que obtiene los PDFs disponibles para un usuario administrador.
        // Ejecuta el SP "EquiposPDF_ObtenerParaAdministrador"
        // Retorna un DataTable con los registros obtenidos.
        public DataTable ObtenerPDFsParaAdministrador()
        {
            // Se crea la conexión a la BD
            using (SqlConnection con = new SqlConnection(Conexion.cn))
            {
                // Se crea el comando para el Stored Procedure
                using (SqlCommand cmd = new SqlCommand("EquiposPDF_ObtenerParaAdministrador", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // SqlDataAdapter permite llenar un DataTable
                    // sin necesidad de abrir la conexión manualmente.
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        // DataTable contendrá los resultados del SP
                        DataTable dt = new DataTable();

                        // Ejecuta el SP y llena el DataTable
                        da.Fill(dt);

                        // Retorna la tabla con los datos obtenidos
                        return dt;
                    }
                }
            }
        }
    }
}
