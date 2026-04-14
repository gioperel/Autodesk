using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SistemaCatalogo.Models
{

    public class Equipos
    {
        public int IdVisual {  get; set; }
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

        public string Condicion { get; set; }

        // Agregar esta propiedad
        public string ReplacementPO { get; set; }

        public HttpPostedFileBase ImagenPrincipal { get; set; }
        public HttpPostedFileBase Imagen2 { get; set; }
        public HttpPostedFileBase Imagen3 { get; set; }
        public HttpPostedFileBase Imagen4 { get; set; }
        public string ImagenPrincipalBase64 { get; set; }
        public string NombrePDF { get; set; }

        public string ArchivosEntrega { get; set; }



    }
}