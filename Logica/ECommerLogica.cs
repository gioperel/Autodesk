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

    }

}
