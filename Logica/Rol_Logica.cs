using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Logica;
using System.Threading.Tasks;
using Data;
using System.Data;

namespace Logica
{
    public class Rol_Logica
    {
        private Rol_Data rol = new Rol_Data();
        public int AgregarRol(string rolNombre) 
        {
            return rol.AgregarRol(rolNombre);
        }

        public int EditarRol(int idRol, string rolNombre) 
        {

            return rol.EditarRol(idRol, rolNombre);
        }
        public DataTable ObtenerRolPorId(int idRol) 
        {
            return rol.ObtenerRolPorId(idRol);
        }
        public DataTable ObtenerTodosLosRoles(int idRol)
        {
            return rol.ObtenerTodosLosRoles();
        }

        public int EliminarRol(int idRol) 
        {

            return rol.EliminarRol(idRol);
        }

    }
}
