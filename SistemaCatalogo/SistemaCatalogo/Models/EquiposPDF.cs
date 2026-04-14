using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SistemaCatalogo.Models
{
    public class EquiposPDF
    {
        public int IdPDF { get; set; }
        public int IdEquipo { get; set; }
        public string NombreArchivo { get; set; }
        public DateTime FechaGenerado { get; set; }
        public string GeneradoPor { get; set; }
    }
}