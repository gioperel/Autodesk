using Data;
using Data.Data;
using System;
using System.Data;
using Models;

namespace Logica
{
    public class ECommerLogica
    {
        private ECommerData datos = new ECommerData();

        public DataTable ObtenerDatosBasicosPorId(int idEquipo)
        {
            return datos.ObtenerDatosBasicosPorId(idEquipo);
        }

        public DataTable ObtenerDatosBasicos()
        {
            return datos.ObtenerDatosBasicos();
        }
        public DataTable ObtenerPorMarca(string marca) 
        {

            return datos.ObtenerPorMarca(marca);
        
        
        
        
        }
        public DataTable ObtenerDetalle(int idEquipo) 
        {
            return datos.ObtenerDetalle(idEquipo);
        }
        // Convertir varbinary a Base64 para mostrar imágenes en HTML
        public string ConvertirImagenBase64(object imagen)
        {
            if (imagen == DBNull.Value) return null;

            byte[] bytes = (byte[])imagen;
            return $"data:image/png;base64,{Convert.ToBase64String(bytes)}";
        }

    }

}
