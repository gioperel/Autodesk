using Data;
using Data.Data;
using System;
using System.Data;
using Models;

namespace Logica
{
    public class EquipoNegocio
    {
        private Equipo_Data _Data = new Equipo_Data();
        private EquiposPDF_Data _pdfData = new EquiposPDF_Data();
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
        string condicion = null, //Agregado GPEREZ 08_04_2026 almacena condicion: nuevo, usado
        byte[] imagenPrincipal = null,
        byte[] imagen2 = null,
        byte[] imagen3 = null,
        byte[] imagen4 = null)
        {
            return _Data.CrearEquipo(
                nombreDispositivo,
                numeroParte,
                stockDisponible,
                po,
                cantidadPO,
                fechaPO,
                modelo,
                numeroSerie,
                costo,
                estado,
                marca,
                condicion, //Agregado GPEREZ 08_04_2026 almacena condicion: nuevo, usado
                imagenPrincipal,
                imagen2,
                imagen3,
                imagen4
            );
        }

        public int EditarEquipo(int idEquipo, string nombreDispositivo, string numeroParte, int stockDisponible, string po,
            int cantidadPO, DateTime fechaPO, string modelo, string numeroSerie, decimal costo, string estado, string marca = null, string condicion = null)
        {
            return _Data.EditarEquipo(idEquipo, nombreDispositivo, numeroParte, stockDisponible, po, cantidadPO,
                                      fechaPO, modelo, numeroSerie, costo, estado, marca, condicion);
        }


        // Obtener todos los equipos
        public DataTable ObtenerTodos()
        {
            return _Data.ObtenerTodos();
        }

        // Obtener equipo por Id
        public DataTable ObtenerPorId(int idEquipo)
        {
            return _Data.ObtenerPorId(idEquipo);
        }

        // Cambiar estado de un equipo
        public int CambiarEstado(int idEquipo, string nuevoEstado)
        {
            return _Data.CambiarEstado(idEquipo, nuevoEstado);
        }

        // Obtener equipos por estado
        public DataTable ObtenerPorEstado(string estado)
        {
            return _Data.ObtenerPorEstado(estado);
        }

        // Contar equipos por estado
        public DataTable ContarPorEstado()
        {
            return _Data.ContarPorEstado();
        }
        public int GuardarPDF(int idEquipo, string nombreArchivo, string generadoPor)
        {
            return _Data.GuardarPDF(idEquipo, nombreArchivo, generadoPor);
        }

      
        public DataTable ObtenerPDFsPorEquipo(int idEquipo)
        {
            return _Data.ObtenerPDFsPorEquipo(idEquipo);
        }

    }
}
