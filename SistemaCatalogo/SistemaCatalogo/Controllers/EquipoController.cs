using Logica;
using Models;
using SistemaCatalogo.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SistemaCatalogo.Controllers
{
    public class EquipoController : Controller
    {
        private EquipoNegocio logicaEquipo = new EquipoNegocio();

        // GET: Equipo
       //[Authorize(Roles = "Super Administrator")]
        public ActionResult Equipo(string estado = null)
        {
            // Obtener conteos
            var dtConteo = logicaEquipo.ContarPorEstado();

            ViewBag.NumeroEnBodegaContinex = dtConteo.Rows[0]["NumeroEnBodegaContinex"];
            ViewBag.NumeroEnCamino = dtConteo.Rows[0]["NumeroEnCamino"];
            ViewBag.NumeroEntregados = dtConteo.Rows[0]["NumeroEntregados"];

            // Obtener equipos según estado
            DataTable dtEquipos;
            if (!string.IsNullOrEmpty(estado))
                dtEquipos = logicaEquipo.ObtenerPorEstado(estado);
            else
                dtEquipos = logicaEquipo.ObtenerTodos();

            List<Equipos> equipos = new List<Equipos>();
            foreach (DataRow row in dtEquipos.Rows)
            {
                equipos.Add(new Equipos
                {
                    IdEquipo = Convert.ToInt32(row["IdEquipo"]),
                    NumeroParte = row["NumeroParte"].ToString(),
                    NombreDispositivo = row["NombreDispositivo"].ToString(),
                    StockDisponible = Convert.ToInt32(row["StockDisponible"]),
                    PO = row["PO"].ToString(),
                    CantidadPO = Convert.ToInt32(row["CantidadPO"]),
                    FechaPO = Convert.ToDateTime(row["FechaPO"]),
                    Modelo = row["Modelo"].ToString(),
                    NumeroSerie = row["NumeroSerie"].ToString(),
                    Costo = Convert.ToDecimal(row["Costo"]),
                    Estado = row["Estado"].ToString(),
                    Marca = row["Marca"]?.ToString()
                });
            }

            return View(equipos);
        }

       


        // GET: Equipo/Create

        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Equipos equipo)
        {
            try
            {
                if (equipo.FechaPO == default(DateTime))
                    equipo.FechaPO = DateTime.Now;

                byte[] imgPrincipal = ConvertToBytes(equipo.ImagenPrincipal);
                byte[] img2 = ConvertToBytes(equipo.Imagen2);
                byte[] img3 = ConvertToBytes(equipo.Imagen3);
                byte[] img4 = ConvertToBytes(equipo.Imagen4);

                
                logicaEquipo.CrearEquipo(
                    equipo.NombreDispositivo,
                    equipo.NumeroParte,
                    equipo.StockDisponible,
                    equipo.PO,
                    equipo.CantidadPO,
                    equipo.FechaPO,
                    equipo.Modelo,
                    equipo.NumeroSerie,
                    equipo.Costo,
                    equipo.Estado,
                    equipo.Marca,
                    imgPrincipal, 
                    img2,
                    img3,
                    img4
                );

                return RedirectToAction("Equipo");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(equipo);
            }
        }


        private byte[] ConvertToBytes(HttpPostedFileBase archivo)
        {
            if (archivo == null || archivo.ContentLength == 0)
                return null;

            using (var ms = new MemoryStream())
            {
                archivo.InputStream.CopyTo(ms);
                return ms.ToArray();
            }
        }

        // GET: Equipo/Edit/5
        public ActionResult Edit(int id)
        {
            DataTable dt = logicaEquipo.ObtenerPorId(id);
            if (dt.Rows.Count == 0)
            {
                return HttpNotFound();
            }

            DataRow row = dt.Rows[0];
            Equipos equipo = new Equipos
            {
                IdEquipo = Convert.ToInt32(row["IdEquipo"]),
                NombreDispositivo = row["NombreDispositivo"].ToString(),
                NumeroParte = row["NumeroParte"].ToString(),
                StockDisponible = Convert.ToInt32(row["StockDisponible"]),
                PO = row["PO"].ToString(),
                CantidadPO = Convert.ToInt32(row["CantidadPO"]),
                FechaPO = Convert.ToDateTime(row["FechaPO"]), 
                Modelo = row["Modelo"].ToString(),
                NumeroSerie = row["NumeroSerie"].ToString(),
                Costo = Convert.ToDecimal(row["Costo"]),
                Estado = row["Estado"].ToString(), 
                Marca = row["Marca"].ToString()
            };

            return View(equipo);
        }

        // POST: Equipo/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Equipos equipo)
        {
            if (!ModelState.IsValid)
            {
                return View(equipo);
            }

            try
            {
             
                DataTable dtOriginal = logicaEquipo.ObtenerPorId(equipo.IdEquipo);
                if (dtOriginal.Rows.Count == 0)
                    return HttpNotFound();

                DataRow rowOriginal = dtOriginal.Rows[0];

                DateTime fechaPO = equipo.FechaPO < new DateTime(1753, 1, 1)
                    ? DateTime.Now
                    : equipo.FechaPO;

                string estado = string.IsNullOrEmpty(equipo.Estado)
                    ? rowOriginal["Estado"].ToString()
                    : equipo.Estado;

                logicaEquipo.EditarEquipo(
                    equipo.IdEquipo,
                    equipo.NombreDispositivo,
                    equipo.NumeroParte,
                    equipo.StockDisponible,
                    equipo.PO,
                    equipo.CantidadPO,
                    fechaPO,
                    equipo.Modelo,
                    equipo.NumeroSerie,
                    equipo.Costo,
                    estado,
                    equipo.Marca
                );

                return RedirectToAction("Equipo");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(equipo);
            }
        }
        


     
        public ActionResult CambiarEstadoEquipo(int idEquipo, string nuevoEstado)
        {
            try
            {
                logicaEquipo.CambiarEstado(idEquipo, nuevoEstado);
                return RedirectToAction("Equipo");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View();
            }
        }

       
        public ActionResult ConteoPorEstado()
        {
            var dt = logicaEquipo.ContarPorEstado();
            return Json(dt, JsonRequestBehavior.AllowGet);
        }

        // GET: Equipo
    // [Authorize(Roles = "Administrator")]
        public ActionResult EquipoAdmin(string estado = null)
        {
            // Obtener conteos
            var dtConteo = logicaEquipo.ContarPorEstado();

            ViewBag.NumeroEnBodegaContinex = dtConteo.Rows[0]["NumeroEnBodegaContinex"];
            ViewBag.NumeroEnCamino = dtConteo.Rows[0]["NumeroEnCamino"];
            ViewBag.NumeroEntregados = dtConteo.Rows[0]["NumeroEntregados"];

            // Obtener equipos según estado
            DataTable dtEquipos;
            if (!string.IsNullOrEmpty(estado))
                dtEquipos = logicaEquipo.ObtenerPorEstado(estado);
            else
                dtEquipos = logicaEquipo.ObtenerTodos();

            List<Equipos> equipos = new List<Equipos>();
            foreach (DataRow row in dtEquipos.Rows)
            {
                equipos.Add(new Equipos
                {
                    IdEquipo = Convert.ToInt32(row["IdEquipo"]),
                    NumeroParte = row["NumeroParte"].ToString(),
                    NombreDispositivo = row["NombreDispositivo"].ToString(),
                    StockDisponible = Convert.ToInt32(row["StockDisponible"]),
                    PO = row["PO"].ToString(),
                    CantidadPO = Convert.ToInt32(row["CantidadPO"]),
                    FechaPO = Convert.ToDateTime(row["FechaPO"]),
                    Modelo = row["Modelo"].ToString(),
                    NumeroSerie = row["NumeroSerie"].ToString(),
                    Costo = Convert.ToDecimal(row["Costo"]),
                    Estado = row["Estado"].ToString(),
                    Marca = row["Marca"]?.ToString()
                });
            }

            return View(equipos);
        }

      
        public ActionResult EquipouUser(string estado = null)
        {
            // Obtener conteos
            var dtConteo = logicaEquipo.ContarPorEstado();

            ViewBag.NumeroEnBodegaContinex = dtConteo.Rows[0]["NumeroEnBodegaContinex"];
            ViewBag.NumeroEnCamino = dtConteo.Rows[0]["NumeroEnCamino"];
            ViewBag.NumeroEntregados = dtConteo.Rows[0]["NumeroEntregados"];

            // Obtener equipos según estado
            DataTable dtEquipos;
            if (!string.IsNullOrEmpty(estado))
                dtEquipos = logicaEquipo.ObtenerPorEstado(estado);
            else
                dtEquipos = logicaEquipo.ObtenerTodos();

            List<Equipos> equipos = new List<Equipos>();
            foreach (DataRow row in dtEquipos.Rows)
            {
                equipos.Add(new Equipos
                {
                    IdEquipo = Convert.ToInt32(row["IdEquipo"]),
                    NumeroParte = row["NumeroParte"].ToString(),
                    NombreDispositivo = row["NombreDispositivo"].ToString(),
                    StockDisponible = Convert.ToInt32(row["StockDisponible"]),
                    PO = row["PO"].ToString(),
                    CantidadPO = Convert.ToInt32(row["CantidadPO"]),
                    FechaPO = Convert.ToDateTime(row["FechaPO"]),
                    Modelo = row["Modelo"].ToString(),
                    NumeroSerie = row["NumeroSerie"].ToString(),
                    Costo = Convert.ToDecimal(row["Costo"]),
                    Estado = row["Estado"].ToString(),
                    Marca = row["Marca"]?.ToString()
                });
            }

            return View(equipos);
        }


    }
}
