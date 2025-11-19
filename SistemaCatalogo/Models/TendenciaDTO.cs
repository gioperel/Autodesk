using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class TendenciaDTO
    {
        public string Pais { get; set; }
        public string TendenciaCompra { get; set; }
        public string Modelo { get; set; } 
        public int TotalRegistros { get; set; }
        public int TotalCompras { get; set; }
        public decimal Ganancia { get; set; } 
        public decimal Perdida { get; set; }   // En caso de que haya pérdida
    }
}
