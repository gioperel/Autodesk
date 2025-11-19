using System;
using System.Data;
using System.Web.Mvc;
using Logica;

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
            DataTable dtEquipo = logica.ObtenerDatosBasicosPorId(id);
            if (dtEquipo.Rows.Count == 0)
                return HttpNotFound();

            DataRow row = dtEquipo.Rows[0];
            return View(row);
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
                    ImagenPrincipal = row["ImagenPrincipal"],
                    Imagen2 = row["Imagen2"],
                    Imagen3 = row["Imagen3"],
                    Imagen4 = row["Imagen4"],
                    Marca = row["Marca"]
                });
            }

            return Json(new { data = lista }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult ObtenerImagen(int id, int numero = 1)
        {
            // Traemos los datos del producto
            DataTable dt = logica.ObtenerDatosBasicosPorId(id);

            if (dt.Rows.Count == 0)
                return null;

            byte[] imageData = null;

            switch (numero)
            {
                case 1:
                    imageData = dt.Rows[0]["ImagenPrincipal"] as byte[];
                    break;
                case 2:
                    imageData = dt.Rows[0]["Imagen2"] as byte[];
                    break;
                case 3:
                    imageData = dt.Rows[0]["Imagen3"] as byte[];
                    break;
                case 4:
                    imageData = dt.Rows[0]["Imagen4"] as byte[];
                    break;
            }

            if (imageData != null)
                return File(imageData, "image/jpeg");
            else
                return File(Server.MapPath("~/Content/Img/continex_logo_animation.gif"), "image/gif");
        }

    }
}