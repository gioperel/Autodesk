using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
   public class prueba
    {
        public int IdEquipo { get; set; }

        public string NombreDispositivo { get; set; }

        public string NumeroParte { get; set; }

        public int StockDisponible { get; set; }

        public string PO { get; set; }

        public int CantidadPO { get; set; }

        public DateTime FechaPO { get; set; }

        public string Modelo { get; set; }

        public string NumeroSerie { get; set; }

        public decimal Costo { get; set; }

        public DateTime FechaRegistro { get; set; }

        public string Estado { get; set; }

        public string Marca { get; set; }

        public string Condicion { get; set; } //Agregado GPEREZ 08_04_2026 (Almacenar Condición: NUEVO, USADO)



    }
}
