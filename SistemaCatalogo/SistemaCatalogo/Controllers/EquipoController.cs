using Logica;
using Models;
using SistemaCatalogo.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SistemaCatalogo.Controllers
{

    public class EquipoController : Controller
    {

        private EquipoNegocio logicaEquipo = new EquipoNegocio();

        // GET: Equipo
        [Authorize(Roles = "Super Administrator")]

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
                    IdVisual = Convert.ToInt32(row["IdVisual"]), // nuevo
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
                    Marca = row["Marca"]?.ToString(),
                    Condicion = row["Condicion"]?.ToString()
                });
            }

            return View(equipos);
        }



        [Authorize(Roles = "Super Administrator")]        // GET: Equipo/Create

        public ActionResult Create()
        {

            return View();
        }
        [HttpPost]
        [Authorize(Roles = "Super Administrator")]        // GET: Equipo/Create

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
                    equipo.Condicion,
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
                Marca = row["Marca"].ToString(),
                Condicion = row["Condicion"].ToString()
            };

            return View(equipo);
        }

        // POST: Equipo/Edit/5
        [HttpPost]
        [Authorize(Roles = "Super Administrator")]        // GET: Equipo/Create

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
                    equipo.Marca,
                    equipo.Condicion
                );

                return RedirectToAction("Equipo");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(equipo);
            }
        }


        // GET: Equipo/Create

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
        [Authorize(Roles = "Administrator,Super Administrator")]

        public ActionResult EquipoAdmin(string estado = null)
        {
            // 1️⃣ Obtener conteos
            var dtConteo = logicaEquipo.ContarPorEstado();

            ViewBag.NumeroEnBodegaContinex = dtConteo.Rows[0]["NumeroEnBodegaContinex"];
            ViewBag.NumeroEnCamino = dtConteo.Rows[0]["NumeroEnCamino"];
            ViewBag.NumeroEntregados = dtConteo.Rows[0]["NumeroEntregados"];

            // 2️⃣ Obtener equipos según estado
            DataTable dtEquipos;
            if (!string.IsNullOrEmpty(estado))
                dtEquipos = logicaEquipo.ObtenerPorEstado(estado);
            else
                dtEquipos = logicaEquipo.ObtenerTodos();

            List<Equipos> equipos = new List<Equipos>();

            foreach (DataRow row in dtEquipos.Rows)
            {
                int id = Convert.ToInt32(row["IdEquipo"]);

                // 3️⃣ Buscar PDF del equipo (si existe)
                DataTable pdfTable = logicaEquipo.ObtenerPDFsPorEquipo(id);

                string nombrePDF = null;

                if (pdfTable != null && pdfTable.Rows.Count > 0)
                {
                    nombrePDF = pdfTable.Rows[0]["NombreArchivo"].ToString();
                }

                // 4️⃣ Armar objeto de equipo + PDF
                equipos.Add(new Equipos
                {
                    IdVisual = Convert.ToInt32(row["IdVisual"]), // nuevo
                    IdEquipo = id,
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
                    Marca = row["Marca"]?.ToString(),
                    Condicion = row["Condicion"]?.ToString(),
                    NombrePDF = nombrePDF  // <<<<<< IMPORTANTE
                });
            }

            // 5️⃣ Enviar lista a la vista
            return View(equipos);
        }


        [Authorize(Roles = "General User,Administrator,Super Administrator")]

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
                    IdVisual = Convert.ToInt32(row["IdVisual"]), //nuevo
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
                    Marca = row["Marca"]?.ToString(),
                    Condicion = row["Condicion"]?.ToString()
                });
            }

            return View(equipos);
        }


        [HttpPost]
        [Authorize(Roles = "Super Administrator")]

        public ActionResult SubirEntrega(int idEquipo, HttpPostedFileBase archivo)
        {

            //try
            //{
            //    if (archivo != null && archivo.ContentLength > 0)
            //    {
            //        // 1️⃣ Carpeta Documentos del servidor
            //        string documentosPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            //        // 2️⃣ Carpeta propia dentro de Documentos
            //        string folder = Path.Combine(documentosPath, "ArchivosEntrega");

            //        // 3️⃣ Crear carpeta si no existe
            //        if (!Directory.Exists(folder))
            //            Directory.CreateDirectory(folder);

            //        // 4️⃣ Construir nombre del archivo
            //        string extension = Path.GetExtension(archivo.FileName);
            //        string fileName = "Proof of Delivery_" + idEquipo + extension;

            //        // 5️⃣ Ruta completa
            //        string fullPath = Path.Combine(folder, fileName);

            //        // 6️⃣ Guardar el archivo (sobreescribe si ya existe)
            //        archivo.SaveAs(fullPath);
            //    }

            //    return RedirectToAction("Equipo");
            //}
            try
            {
                if (archivo != null && archivo.ContentLength > 0)
                {
                    // 1️⃣ Ruta dentro del sitio web
                    string folder = Server.MapPath("~/ArchivosEntrega");

                    // 2️⃣ Crear carpeta si no existe
                    if (!Directory.Exists(folder))
                    {
                        Directory.CreateDirectory(folder);
                    }

                    // 3️⃣ Nombre del archivo
                    string extension = Path.GetExtension(archivo.FileName);
                    string fileName = $"Proof of Delivery_{idEquipo}_{Guid.NewGuid()}{extension}";

                    // 4️⃣ Ruta completa
                    string fullPath = Path.Combine(folder, fileName);

                    // 5️⃣ Guardar archivo
                    archivo.SaveAs(fullPath);
                }

                // 6️⃣ Volver al listado
                return RedirectToAction("Equipo");
            }
            catch (Exception ex)
            {
                return Content("Error al subir el archivo: " + ex.Message);
            }
        }

        [HttpGet]
        [Authorize(Roles = "Administrator")]
        public ActionResult DescargarEntrega(int idEquipo)
        {

            //string documentosPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            //string folder = Path.Combine(documentosPath, "ArchivosEntrega");

            //var files = Directory.GetFiles(folder, $"Proof of Delivery_{idEquipo}.*");

            //if (files.Length == 0)
            //    return HttpNotFound("No hay archivos para este equipo.");

            //// Si solo hay un archivo → descargar directo
            //if (files.Length == 1)
            //{
            //    string fullPath = files[0];
            //    string fileName = Path.GetFileName(fullPath);
            //    return File(fullPath, MimeMapping.GetMimeMapping(fullPath), fileName);
            //}

            //// Crear ZIP manualmente compatible con MVC
            //string zipName = $"Proof_of_Delivery_{idEquipo}.zip";

            //using (var memoryStream = new MemoryStream())
            //{
            //    using (var zipArchive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
            //    {
            //        foreach (var file in files)
            //        {
            //            var zipEntry = zipArchive.CreateEntry(Path.GetFileName(file), CompressionLevel.Fastest);

            //            using (var entryStream = zipEntry.Open())
            //            using (var fileStream = System.IO.File.OpenRead(file))
            //            {
            //                fileStream.CopyTo(entryStream);
            //            }
            //        }
            //    }

            //    return File(memoryStream.ToArray(), "application/zip", zipName);
            //}
          
                // 1️⃣ Ruta dentro del sitio web
                string folder = Server.MapPath("~/ArchivosEntrega");

                // 2️⃣ Verificar carpeta
                if (!Directory.Exists(folder))
                    return HttpNotFound("No existe la carpeta de entregas.");

                // 3️⃣ Buscar archivos del equipo
                var files = Directory.GetFiles(folder, $"Proof of Delivery_{idEquipo}_*.*");

                if (files.Length == 0)
                    return HttpNotFound("No hay archivos para este equipo.");

                // 4️⃣ Si hay un solo archivo → descargar directo
                if (files.Length == 1)
                {
                    string fullPath = files[0];
                    string fileName = Path.GetFileName(fullPath);
                    return File(fullPath, MimeMapping.GetMimeMapping(fullPath), fileName);
                }

                // 5️⃣ Si hay varios → crear ZIP
                string zipName = $"Proof_of_Delivery_{idEquipo}.zip";

                using (var memoryStream = new MemoryStream())
                {
                    using (var zipArchive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                    {
                        foreach (var file in files)
                        {
                            var zipEntry = zipArchive.CreateEntry(
                                Path.GetFileName(file),
                                CompressionLevel.Fastest
                            );

                            using (var entryStream = zipEntry.Open())
                            using (var fileStream = System.IO.File.OpenRead(file))
                            {
                                fileStream.CopyTo(entryStream);
                            }
                        }
                    }

                    return File(memoryStream.ToArray(), "application/zip", zipName);
                }
        



        }




    }
}
