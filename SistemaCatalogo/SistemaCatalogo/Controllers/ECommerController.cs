using System;
using System.Data;
using System.Web.Mvc;
using Logica;
using SistemaCatalogo.Models;

namespace SistemaCatalogo.Controllers
{
    public class ECommerController : Controller
    {
        private ECommerLogica logica = new ECommerLogica();

        // Trae todos los productos
        public ActionResult ECommer()
        {
            DataTable dtEquipos = logica.ObtenerDatosBasicos();
            return View(dtEquipos);
        }

        // Detalle de un producto
        public ActionResult Details(int id)
        {
            DataTable dtEquipo = logica.ObtenerDetalle(id);
            if (dtEquipo.Rows.Count == 0)
                return HttpNotFound();

            DataRow row = dtEquipo.Rows[0];

            var equipo = new Equipos
            {
                IdEquipo = Convert.ToInt32(row["IdEquipo"]),
                NombreDispositivo = row["NombreDispositivo"].ToString(),
                Modelo = row["Modelo"].ToString(),
                Costo = Convert.ToDecimal(row["Costo"]),
                Marca = row["Marca"].ToString(),
                ImagenPrincipalBase64 = row["ImagenPrincipal"] != DBNull.Value ?
                    "data:image/jpeg;base64," + Convert.ToBase64String((byte[])row["ImagenPrincipal"]) :
                    null
            };

            return View(equipo);
        }

        // POST: Filtrar por marca
        [HttpPost]
        public JsonResult FiltrarPorMarca(string marca)
        {
            DataTable dtEquipos = logica.ObtenerPorMarca(marca);
            var lista = new System.Collections.Generic.List<object>();

            foreach (DataRow row in dtEquipos.Rows)
            {
                lista.Add(new
                {
                    IdEquipo = row["IdEquipo"],
                    NombreDisyecto = row["NombreDispositivo"],
                    Modelo = row["Modelo"],
                    Costo = row["Costo"],
                    ImagenPrincipal = row["ImagenPrincipal"] != DBNull.Value
                        ? "data:image/png;base64," + Convert.ToBase64String((byte[])row["ImagenPrincipal"])
                        : Url.Content("~/Content/Img/continex_logo_animation.gif"),
                    Marca = row["Marca"]
                });
            }

            return Json(new { data = lista }, JsonRequestBehavior.AllowGet);
        }
    }
}
