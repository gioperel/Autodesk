using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data;

namespace Logica
{
    public class Usuario_Logica
    {
        public Usuario_Data usuario = new Usuario_Data();

        //Llamada al metodo de Agregar
        public int AgregarUsuario(string nombre, string correoElectronico, string contrasenia, int IdRol)
        {
            return usuario.AgregarUsuario(nombre, correoElectronico, contrasenia, IdRol);
        }

        //Llamada al metodo de Obtener Todos Los Usuarios
        public DataTable ObtenerTodosLosUsuarios()
        {
            return usuario.ObtenerTodosLosUsuarios();
        }
        //Llamada al metodo de Obtener Usuario Por Id 
        public DataTable ObtenerUsuarioPorId(int id)
        {
            return usuario.ObtenerUsuarioPorId(id);
        }

        //Llamada del metodo Actualizar Usuario
        public int ActualizarUsuario(int idUsuario, string nombre, string correoElectronico, string contrasenia, int IdRol)
        {
            return usuario.ActualizarUsuario(idUsuario, nombre, correoElectronico, contrasenia, IdRol);
        }

        //Llamada de metodo de Obtener Correo Electronico
        public DataTable ObtenerCorreoElectronico(string correoElectronico)
        {

            return usuario.ObtenerCorreoElectronico(correoElectronico);

        }
        //Metodo de Filtro por nombre
        public DataTable FiltroporNombre(string nombre)
        {

            return usuario.FiltroporNombre(nombre);
        }
        //Llamada de metodo de Cambiar Estado Usuario
        public int CambiarEstadoUsuario(int id, bool nuevoEstado)
        {
            return usuario.CambiarEstadoUsuario(id, nuevoEstado);
        }

        public DataTable FiltrarPorEstadoActivo() 
        {
            return usuario.FiltrarPorEstadoActivo();
        }
        public DataTable FiltrarPorEstadoInactivo() 
        {

            return usuario.FiltrarPorEstadoInactivo();
        }
        public DataTable ObtenerRoles() 
        {

            return usuario.ObtenerRoles();
        
        }
    }
}
