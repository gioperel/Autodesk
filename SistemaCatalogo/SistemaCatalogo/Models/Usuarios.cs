using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SistemaCatalogo.Models
{
    public class Usuarios
    {
        public int IdUsuario { get; set; }

        public string Nombre { get; set; }

        public  string CorreoElectronico {get; set;}

        public string Contrasenia { get; set;}

        public bool Estado { get; set; }   

        public DateTime FechaCreacion { get; set; }

        public int IdRol { get; set; }

        public string EncryptedId { get; set; } 
    }
}