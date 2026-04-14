using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Mvc;
using Logica;
using System.Security.Cryptography;
using System.Text;
using System.Configuration;
using System.Data.SqlClient;
using SistemaCatalogo.Models;

namespace SistemaCatalogo.Controllers
{
    public class UsuarioController : Controller
    {
        private Usuario_Logica logicaUsuario = new Usuario_Logica();
        [Authorize(Roles = "Super Administrator")]
        public ActionResult UsuarioControl(bool mostrarInactivos = false)
        {
            DataTable dtUsuarios;

            if (mostrarInactivos)
            {
                dtUsuarios = logicaUsuario.FiltrarPorEstadoInactivo();  // Método que devuelve inactivos
            }
            else
            {
                dtUsuarios = logicaUsuario.FiltrarPorEstadoActivo();  // Método que devuelve inactivos
            }
            List<Usuarios> usuarios = new List<Usuarios>();

            foreach (DataRow row in dtUsuarios.Rows)
            {
                int id = Convert.ToInt32(row["IdUsuario"]);
                Usuarios usuario = new Usuarios
                {
                    IdUsuario = Convert.ToInt32(row["IdUsuario"]),
                    Nombre = row["Nombre"].ToString(),
                    CorreoElectronico = row["CorreoElectronico"].ToString(),
                    Contrasenia = row["Contrasenia"].ToString(),
                    Estado = row.IsNull("Estado") ? false : Convert.ToBoolean(row["Estado"]),
                    FechaCreacion = row.IsNull("FechaCreacion") ? DateTime.MinValue : Convert.ToDateTime(row["FechaCreacion"]),
                    IdRol = Convert.ToInt32(row["IdRol"]),
                    EncryptedId = AESHelper.Encrypt(id.ToString()) // acá lo encriptás
                };
                usuarios.Add(usuario);
            }

            return View(usuarios);
        }
        public ActionResult Create()
        {
            var rolesDataTable = logicaUsuario.ObtenerRoles();

            List<Rol> roles = (from DataRow row in rolesDataTable.Rows
                               select new Rol
                               {
                                   IdRol = Convert.ToInt32(row["IdRol"]),
                                   RolNombre = row["RolNombre"].ToString()
                               }).ToList();

            ViewBag.Roles = new SelectList(roles, "IdRol", "RolNombre");

            return View();
        }





        [HttpPost]
        public ActionResult Create(Usuarios usuario)
        {
            try
            {
                // Siempre volver a cargar los roles
                var rolesDataTable = logicaUsuario.ObtenerRoles();
                List<Rol> roles = (from DataRow row in rolesDataTable.Rows
                                   select new Rol
                                   {
                                       IdRol = Convert.ToInt32(row["IdRol"]),
                                       RolNombre = row["RolNombre"].ToString()
                                   }).ToList();

                ViewBag.Roles = new SelectList(roles, "IdRol", "RolNombre");

                // Validación
                if (!ValidarCampos(usuario, true))
                {
                    return View(usuario);
                }

                usuario.Contrasenia = ContraSHA512(usuario.Contrasenia);

                // Estado siempre 1
                usuario.Estado = true;

                logicaUsuario.AgregarUsuario(usuario.Nombre,
                                             usuario.CorreoElectronico,
                                             usuario.Contrasenia,
                                             usuario.IdRol);

                return RedirectToAction("UsuarioControl");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(usuario);
            }
        }


        public ActionResult Edit(string data)
        {
            int id = Convert.ToInt32(AESHelper.Decrypt(data));

            // Obtener roles desde la capa de lógica
            var rolesDataTable = logicaUsuario.ObtenerRoles();
            List<Rol> roles = (from DataRow r in rolesDataTable.Rows  // cambié 'row' a 'r'
                               select new Rol
                               {
                                   IdRol = Convert.ToInt32(r["IdRol"]),
                                   RolNombre = r["RolNombre"].ToString()
                               }).ToList();

            ViewBag.Roles = new SelectList(roles, "IdRol", "RolNombre");

            var dataTable = logicaUsuario.ObtenerUsuarioPorId(id);
            if (dataTable.Rows.Count == 0)
            {
                return HttpNotFound();
            }

            var usuarioRow = dataTable.Rows[0]; // cambié 'row' a 'usuarioRow'
            Usuarios usuario = new Usuarios
            {
                IdUsuario = Convert.ToInt32(usuarioRow["IdUsuario"]),
                Nombre = usuarioRow["Nombre"].ToString(),
                CorreoElectronico = usuarioRow["CorreoElectronico"].ToString(),
                Contrasenia = usuarioRow["Contrasenia"].ToString(),
                IdRol = Convert.ToInt32(usuarioRow["IdRol"])
            };

            return View(usuario);
        }


        [HttpPost]
        public ActionResult Edit(Usuarios usuario)
        {
            try
            {
                if (!ValidarCampos(usuario, false))
                {
                    return View(usuario);
                }

                usuario.Contrasenia = ContraSHA512(usuario.Contrasenia);
                logicaUsuario.ActualizarUsuario(usuario.IdUsuario, usuario.Nombre, usuario.CorreoElectronico, usuario.Contrasenia, usuario.IdRol);

                return RedirectToAction("UsuarioControl");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(usuario);
            }
        }

        public ActionResult CambiarEstado(int id, bool estado)
        {
            try
            {
                logicaUsuario.CambiarEstadoUsuario(id, estado);
                return RedirectToAction("UsuarioControl");
            }
            catch
            {
                return View();
            }
        }

        private bool ValidarCampos(Usuarios usuario, bool esNuevo)
        {
            if (!Regex.IsMatch(usuario.Nombre, @"^[a-zA-Z\s]+$"))
            {
                ModelState.AddModelError("Nombre", "El nombre solo puede contener letras y espacios.");
            }

            //if (!Regex.IsMatch(usuario.CorreoElectronico, @"^[a-zA-Z0-9._%+-]+@continex\.net$"))
            if (!Regex.IsMatch(usuario.CorreoElectronico, @"^[a-zA-Z0-9._%+-]+@(continex\.net|autodesk\.com)$"))
            {
                ModelState.AddModelError("CorreoElectronico", "Formato de correo no válido.");
            }

            //if (esNuevo)
            //{
            //    DataTable dtCorreo = logicaUsuario.ObtenerCorreoElectronico(usuario.CorreoElectronico);
            //    if (dtCorreo.Rows.Count > 0 && Convert.ToInt32(dtCorreo.Rows[0]["Existe"]) == 1)
            //    {
            //        ModelState.AddModelError("CorreoElectronico", "El correo electrónico ya está registrado.");
            //    }
            //}

            if (!ValidarContrasenia(usuario.Contrasenia))
            {
                ModelState.AddModelError("Contrasenia", "La contraseña debe tener al menos 8 caracteres, incluir mayúscula, minúscula, número y solo los caracteres especiales !@$.");
            }

            return ModelState.IsValid;
        }

        private bool ValidarContrasenia(string contrasenia)
        {
            string patron = @"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[!@$])[A-Za-z\d!@$]{8,}$";
            return Regex.IsMatch(contrasenia, patron);
        }

        public string ContraSHA512(string contrasenia)
        {
            using (SHA256 shaM = new SHA256Managed())
            {
                byte[] passwordBytes = Encoding.UTF8.GetBytes(contrasenia);
                byte[] hashBytes = shaM.ComputeHash(passwordBytes);
                return BitConverter.ToString(hashBytes).Replace("-", string.Empty).ToLower();
            }
        }
        public ActionResult FiltrarPorNombre(string nombre)
        {
            // Llama a la lógica de negocio para filtrar los usuarios
            DataTable dtUsuarios = logicaUsuario.FiltroporNombre(nombre);
            List<Usuarios> usuarios = new List<Usuarios>();

            foreach (DataRow row in dtUsuarios.Rows)
            {
                Usuarios usuario = new Usuarios
                {
                    IdUsuario = Convert.ToInt32(row["IdUsuario"]),
                    Nombre = row["Nombre"].ToString(),
                    CorreoElectronico = row["CorreoElectronico"].ToString(),
                    Contrasenia = row["Contrasenia"].ToString(),
                    Estado = row.IsNull("Estado") ? false : Convert.ToBoolean(row["Estado"]),
                    FechaCreacion = row.IsNull("FechaCreacion") ? DateTime.MinValue : Convert.ToDateTime(row["FechaCreacion"]),
                    IdRol = Convert.ToInt32(row["IdRol"]),
                };
                usuarios.Add(usuario);
            }


            return View("UsuarioControl", usuarios);
        }
    }
}


