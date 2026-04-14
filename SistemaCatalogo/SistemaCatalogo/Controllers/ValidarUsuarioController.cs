using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using Logica;
using SistemaCatalogo.Models;

namespace SistemaCatalogo.Controllers
{
    public class ValidarUsuarioController : Controller
    {
        private ValidarUsuario_logica logicaUsuario = new ValidarUsuario_logica();

        // GET: Login

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        // [ValidateAntiForgeryToken]
        public ActionResult Login(Usuarios usuario)
        {
            if (string.IsNullOrEmpty(usuario.CorreoElectronico) || string.IsNullOrEmpty(usuario.Contrasenia))
            {
                ViewBag.Error = "Debe ingresar el correo y la contraseña.";
                return View();
            }

            string correo = usuario.CorreoElectronico;
            string patronCorreo = @"^[a-zA-Z0-9@.]+$";
            //if (!Regex.IsMatch(correo, patronCorreo) || !correo.Contains("@") || !correo.EndsWith("continex.net") || !correo.EndsWith("@autodesk.com"))
            //{
            if (!Regex.IsMatch(correo, patronCorreo) ||
    !correo.Contains("@") ||
    (!correo.EndsWith("@continex.net", StringComparison.OrdinalIgnoreCase) &&
     !correo.EndsWith("@autodesk.com", StringComparison.OrdinalIgnoreCase)))
            {
                ViewBag.Error = "Correo inválido. Debe ser del dominio 'continex.net' o '@autodesk.com'.";
                return View();
            }

            string patronContrasenia = @"^[a-zA-Z0-9@$!]+$";
            if (!Regex.IsMatch(usuario.Contrasenia, patronContrasenia))
            {
                ViewBag.Error = "La contraseña contiene caracteres no permitidos.";
                return View();
            }

            // Encriptar contraseña
            string contraseniaEncriptada = ValidarUsuario_logica.EncriptarContrasenia(usuario.Contrasenia);

            // Validar usuario
            DataTable dtUsuarios = logicaUsuario.ValidarUsuarios(usuario.CorreoElectronico, contraseniaEncriptada);

            if (dtUsuarios.Rows.Count > 0)
            {
                DataRow row = dtUsuarios.Rows[0];

                int estado = Convert.ToInt32(row["Estado"]);
                if (estado != 1)
                {
                    ViewBag.Error = "El usuario no está activo.";
                    return View();
                }

                int idRol = Convert.ToInt32(row["IdRol"]);
                Session["IdUsuario"] = row["IdUsuario"];
                Session["CorreoElectronico"] = row["CorreoElectronico"];
                Session["IdRol"] = idRol;
                Session["NombreUsuario"] = row["Nombre"].ToString();

                // Usar la capa de lógica para obtener el nombre del rol
                string rolNombre = logicaUsuario.ObtenerNombreRol(idRol);
                Session["RolNombre"] = rolNombre;

                FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(
                    1,
                    usuario.CorreoElectronico,
                    DateTime.Now,
                    DateTime.Now.AddMinutes(10),
                    false,
                    rolNombre,
                    FormsAuthentication.FormsCookiePath
                );
                string encryptedTicket = FormsAuthentication.Encrypt(ticket);
                HttpCookie authCookie = new HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket);
                System.Diagnostics.Debug.WriteLine("COOKIE CREADA: " + encryptedTicket);

                Response.Cookies.Add(authCookie);

                switch (idRol)
                {
                    case 1: // Super Usuario
                        return RedirectToAction("Equipo", "Equipo");
                    case 2: // ADMIN
                        return RedirectToAction("EquipoAdmin", "Equipo");
                    case 3: // Usuario General
                        return RedirectToAction("EquipouUser", "Equipo");
                    default:
                        ViewBag.Error = "Rol no reconocido.";
                        return View();
                }
            }
            else
            {
                ViewBag.Error = "Correo o contraseña incorrectos.";
                return View();
            }
        }

        // Cerrar sesión
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
