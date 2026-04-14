using Logica;
using Models;
using SistemaCatalogo.Models;
using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Web.Mvc;
using iTextSharp.text;
using iTextSharp.text.pdf;
using ClosedXML.Excel;
using ClosedXML.Excel.Drawings;

namespace SistemaCatalogo.Controllers
{

    public class ProformaController : Controller
    {
        private EquipoNegocio logicaEquipo = new EquipoNegocio();

        [Authorize(Roles = "Super Administrator")]
        public ActionResult Index(int? id)
        {
            if (!id.HasValue)
                return HttpNotFound();

            DataTable dt = logicaEquipo.ObtenerPorId(id.Value);
            if (dt.Rows.Count == 0)
                return HttpNotFound();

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
                Marca = row["Marca"]?.ToString()
            };

            return View(equipo);
        }

        [HttpPost]
        public ActionResult GenerarArchivo(int id, string formato)
        {
            // ============================
            // 1. Obtener datos
            // ============================
            DataTable dt = logicaEquipo.ObtenerPorId(id);
            if (dt.Rows.Count == 0)
                return HttpNotFound();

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
                Marca = row["Marca"]?.ToString()
            };

            // ============================
            // 2. GENERAR PDF
            // ============================
            if (formato == "pdf")
            {
                string folderPath = Server.MapPath("~/PDFs/");
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                string fileName = $"Purchase_Order_{id}.pdf";
                string fullPath = Path.Combine(folderPath, fileName);

                using (MemoryStream ms = new MemoryStream())
                {
                    // Márgenes superiores grandes para no tapar encabezado
                    Document doc = new Document(PageSize.A4, 40, 40, 200, 120);

                    PdfWriter writer = PdfWriter.GetInstance(doc, ms);

                    // Cargar imágenes
                    string headerImgPath = Server.MapPath("~/Content/img/Parte de arriba del encabezado .jpg");
                    string footerImgPath = Server.MapPath("~/Content/img/Parte de abajo del encabezado .jpg");
                    iTextSharp.text.Image headerImg = iTextSharp.text.Image.GetInstance(headerImgPath);
                    iTextSharp.text.Image footerImg = iTextSharp.text.Image.GetInstance(footerImgPath);

                    writer.PageEvent = new PdfPageEvents(headerImg, footerImg);

                    doc.Open();

                    // ============================
                    // TITULO
                    // ============================
                    float pageHeight = doc.PageSize.Height;
                    Font titleFont;

                    try
                    {
                        BaseFont avenir = BaseFont.CreateFont(
                            Server.MapPath("~/Content/fonts/AvenirLTStd-Black.otf"),
                            BaseFont.IDENTITY_H,
                            BaseFont.EMBEDDED
                        );
                        titleFont = new Font(avenir, 36, Font.BOLD, new BaseColor(49, 64, 138));
                    }
                    catch
                    {
                        titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 36, new BaseColor(49, 64, 138));
                    }

                    Font dateFont = FontFactory.GetFont(FontFactory.HELVETICA, 14, new BaseColor(49, 64, 138));

                    Paragraph title = new Paragraph("Purchase Order", titleFont)
                    {
                        Alignment = Element.ALIGN_CENTER,
                        SpacingBefore = 120
                    };
                    doc.Add(title);

                    Paragraph date = new Paragraph(DateTime.Now.ToString("dd/MM/yyyy"), dateFont)
                    {
                        Alignment = Element.ALIGN_CENTER,
                        SpacingBefore = 25
                    };
                    doc.Add(date);

                    // ============================
                    // INFORMACIÓN DEL EQUIPO
                    // ============================
                    doc.Add(new Paragraph("\n\n"));

                    PdfPTable table = new PdfPTable(2);
                    table.WidthPercentage = 85;
                    table.SetWidths(new float[] { 35, 65 });

                    Font labelFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
                    Font valueFont = FontFactory.GetFont(FontFactory.HELVETICA, 12);

                    void AddRow(string label, string value)
                    {
                        table.AddCell(new PdfPCell(new Phrase(label, labelFont)) { Border = 0 });
                        table.AddCell(new PdfPCell(new Phrase(value, valueFont)) { Border = 0 });
                    }

                    AddRow("Device Name:", equipo.NombreDispositivo);
                    AddRow("Part Number:", equipo.NumeroParte);
                    AddRow("Stock:", equipo.StockDisponible.ToString());
                    AddRow("PO:", equipo.PO);
                    AddRow("PO Qty:", equipo.CantidadPO.ToString());
                    AddRow("PO Date:", equipo.FechaPO.ToString("dd/MM/yyyy"));
                    AddRow("Model:", equipo.Modelo);
                    AddRow("Serial:", equipo.NumeroSerie);
                    AddRow("Cost:", "$" + equipo.Costo.ToString("N2"));
                    AddRow("Brand:", equipo.Marca);

                    doc.Add(table);

                    doc.Close();

                    // Guardar físicamente
                    System.IO.File.WriteAllBytes(fullPath, ms.ToArray());

                    // Guardar en BD
                    logicaEquipo.GuardarPDF(id, fileName, "SuperAdmin");

                    // Descargar al super admin
                    return File(ms.ToArray(), "application/pdf", fileName);
                }
            }

            // ============================
            // 3. GENERAR EXCEL (XLSX)
            // ============================
            else if (formato == "XLSX")
            {
                using (var workbook = new XLWorkbook())
                {
                    var ws = workbook.Worksheets.Add("Proforma");

                    ws.Cell("A3").Value = "Purchase Order";
                    ws.Cell("A3").Style.Font.Bold = true;
                    ws.Cell("A3").Style.Font.FontColor = XLColor.FromArgb(49, 64, 138);
                    ws.Cell("A3").Style.Font.FontSize = 20;
                    ws.Range("A3:J3").Merge();
                    ws.Cell("A3").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    string[] headersExcel =
                    {
         "ID", "Device Name", "Part Number", "Stock",
         "PO", "PO Qty", "PO Date", "Model", "Serial", "Cost"
     };

                    for (int i = 0; i < headersExcel.Length; i++)
                    {
                        ws.Cell(5, i + 1).Value = headersExcel[i];
                        ws.Cell(5, i + 1).Style.Font.Bold = true;
                        ws.Cell(5, i + 1).Style.Fill.BackgroundColor = XLColor.FromArgb(32, 64, 154);
                        ws.Cell(5, i + 1).Style.Font.FontColor = XLColor.White;
                        ws.Cell(5, i + 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        ws.Cell(5, i + 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    }

                    ws.Cell(6, 1).Value = equipo.IdEquipo;
                    ws.Cell(6, 2).Value = equipo.NombreDispositivo;
                    ws.Cell(6, 3).Value = equipo.NumeroParte;
                    ws.Cell(6, 4).Value = equipo.StockDisponible;
                    ws.Cell(6, 5).Value = equipo.PO;
                    ws.Cell(6, 6).Value = equipo.CantidadPO;
                    ws.Cell(6, 7).Value = equipo.FechaPO.ToString("dd/MM/yyyy");
                    ws.Cell(6, 8).Value = equipo.Modelo;
                    ws.Cell(6, 9).Value = equipo.NumeroSerie;
                    ws.Cell(6, 10).Value = equipo.Costo;

                    var dataRange = ws.Range("A5:J6");
                    dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    ws.Columns("A:J").AdjustToContents();

                    using (var ms = new MemoryStream())
                    {
                        workbook.SaveAs(ms);
                        return File(ms.ToArray(),
                                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                    "PROFORMA.xlsx");
                    }
                }
            }

            return RedirectToAction("Index", new { id });
        }


        private class PdfPageEvents : PdfPageEventHelper
        {
            private readonly iTextSharp.text.Image _headerImg;
            private readonly iTextSharp.text.Image _footerImg;

            public PdfPageEvents(iTextSharp.text.Image headerImg, iTextSharp.text.Image footerImg)
            {
                _headerImg = headerImg;
                _footerImg = footerImg;
            }

            public override void OnEndPage(PdfWriter writer, Document document)
            {
                PdfContentByte cb = writer.DirectContent;
                float pageWidth = document.PageSize.Width;

                if (_headerImg != null)
                {
                    float headerHeight = _headerImg.ScaledHeight * (pageWidth / _headerImg.ScaledWidth);
                    _headerImg.ScaleAbsolute(pageWidth, headerHeight);
                    _headerImg.SetAbsolutePosition(0, document.PageSize.Height - headerHeight);
                    cb.AddImage(_headerImg);
                }

                if (_footerImg != null)
                {
                    float footerHeight = _footerImg.ScaledHeight * (pageWidth / _footerImg.ScaledWidth);
                    _footerImg.ScaleAbsolute(pageWidth, footerHeight);
                    _footerImg.SetAbsolutePosition(0, 0);
                    cb.AddImage(_footerImg);
                }
            }

            //private readonly iTextSharp.text.Image _headerImg;
            //private readonly iTextSharp.text.Image _footerImg;
            //private float _headerHeight = 60f;  // tamaño fijo
            //private float _footerHeight = 50f;  // tamaño fijo

            //public PdfPageEvents(iTextSharp.text.Image headerImg, iTextSharp.text.Image footerImg)
            //{
            //    _headerImg = headerImg;
            //    _footerImg = footerImg;
            //}

            //public override void OnEndPage(PdfWriter writer, Document document)
            //{
            //    PdfContentByte cb = writer.DirectContent;
            //    float pageWidth = document.PageSize.Width;

            //    // ===== HEADER =====
            //    if (_headerImg != null)
            //    {
            //        _headerImg.ScaleAbsolute(pageWidth, _headerHeight);
            //        _headerImg.SetAbsolutePosition(0, document.PageSize.Height - _headerHeight);
            //        cb.AddImage(_headerImg);
            //    }

            //    // ===== FOOTER =====
            //    if (_footerImg != null)
            //    {
            //        _footerImg.ScaleAbsolute(pageWidth, _footerHeight);
            //        _footerImg.SetAbsolutePosition(0, 0);
            //        cb.AddImage(_footerImg);
            //    }
            //}
        }

        //private class PdfPageEvents : PdfPageEventHelper
        //{
        //    private readonly iTextSharp.text.Image _headerImg;
        //    private readonly iTextSharp.text.Image _footerImg;

        //    public PdfPageEvents(iTextSharp.text.Image headerImg, iTextSharp.text.Image footerImg)
        //    {
        //        _headerImg = headerImg;
        //        _footerImg = footerImg;
        //    }

        //    public override void OnEndPage(PdfWriter writer, Document document)
        //    {
        //        PdfContentByte cb = writer.DirectContent;

        //        float pageWidth = document.PageSize.Width;

        //        // ============================
        //        // ENCABEZADO
        //        // ============================
        //        if (_headerImg != null)
        //        {
        //            float newHeight = (_headerImg.Height * pageWidth) / _headerImg.Width;
        //            _headerImg.ScaleAbsolute(pageWidth, newHeight);

        //            _headerImg.SetAbsolutePosition(0, document.PageSize.Height - newHeight);
        //            cb.AddImage(_headerImg, false);
        //        }

        //        // ============================
        //        // PIE DE PAGINA
        //        // ============================
        //        if (_footerImg != null)
        //        {
        //            float newHeight = (_footerImg.Height * pageWidth) / _footerImg.Width;
        //            _footerImg.ScaleAbsolute(pageWidth, newHeight);

        //            _footerImg.SetAbsolutePosition(0, 0);
        //            cb.AddImage(_footerImg, false);
        //        }
        //    }
        //}

        //public ActionResult DescargarPDF(int idEquipo)
        //{
        //    string folderPath = Server.MapPath("~/PDFs/");
        //    string fileName = "Purchase_Order_" + idEquipo + ".pdf";
        //    string fullPath = Path.Combine(folderPath, fileName);

        //    if (!System.IO.File.Exists(fullPath))
        //        return HttpNotFound("El archivo no existe.");

        //    return File(fullPath, "application/pdf", fileName);
        //}

        public ActionResult DescargarPDF(int idEquipo)
        {
            // ============================
            // 1. Obtener información del equipo
            // ============================
            DataTable dt = logicaEquipo.ObtenerPorId(idEquipo);
            if (dt.Rows.Count == 0)
                return HttpNotFound("Equipo no encontrado.");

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
                Marca = row["Marca"]?.ToString()
            };

            // ============================
            // 2. Generar PDF dinámicamente
            // ============================
            using (MemoryStream ms = new MemoryStream())
            {
                Document doc = new Document(PageSize.A4, 40, 40, 200, 120);
                PdfWriter writer = PdfWriter.GetInstance(doc, ms);

                // Opcional: encabezado y pie de página con imágenes
                string headerImgPath = Server.MapPath("~/Content/img/Parte de arriba del encabezado .jpg");
                string footerImgPath = Server.MapPath("~/Content/img/Parte de abajo del encabezado .jpg");
                iTextSharp.text.Image headerImg = iTextSharp.text.Image.GetInstance(headerImgPath);
                iTextSharp.text.Image footerImg = iTextSharp.text.Image.GetInstance(footerImgPath);
                writer.PageEvent = new PdfPageEvents(headerImg, footerImg);

                doc.Open();

                // Título
                Font titleFont;
                try
                {
                    BaseFont avenir = BaseFont.CreateFont(
                        Server.MapPath("~/Content/fonts/AvenirLTStd-Black.otf"),
                        BaseFont.IDENTITY_H,
                        BaseFont.EMBEDDED
                    );
                    titleFont = new Font(avenir, 36, Font.BOLD, new BaseColor(49, 64, 138));
                }
                catch
                {
                    titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 36, new BaseColor(49, 64, 138));
                }

                Font dateFont = FontFactory.GetFont(FontFactory.HELVETICA, 14, new BaseColor(49, 64, 138));

                doc.Add(new Paragraph("Purchase Order", titleFont) { Alignment = Element.ALIGN_CENTER, SpacingBefore = 120 });
                doc.Add(new Paragraph(DateTime.Now.ToString("dd/MM/yyyy"), dateFont) { Alignment = Element.ALIGN_CENTER, SpacingBefore = 25 });

                // Tabla con información
                PdfPTable table = new PdfPTable(2);
                table.WidthPercentage = 85;
                table.SetWidths(new float[] { 35, 65 });

                Font labelFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
                Font valueFont = FontFactory.GetFont(FontFactory.HELVETICA, 12);

                void AddRow(string label, string value)
                {
                    table.AddCell(new PdfPCell(new Phrase(label, labelFont)) { Border = 0 });
                    table.AddCell(new PdfPCell(new Phrase(value, valueFont)) { Border = 0 });
                }

                AddRow("Device Name:", equipo.NombreDispositivo);
                AddRow("Part Number:", equipo.NumeroParte);
                AddRow("Stock:", equipo.StockDisponible.ToString());
                AddRow("PO:", equipo.PO);
                AddRow("PO Qty:", equipo.CantidadPO.ToString());
                AddRow("PO Date:", equipo.FechaPO.ToString("dd/MM/yyyy"));
                AddRow("Model:", equipo.Modelo);
                AddRow("Serial:", equipo.NumeroSerie);
                AddRow("Cost:", "$" + equipo.Costo.ToString("N2"));
                AddRow("Brand:", equipo.Marca);

                doc.Add(table);
                doc.Close();

                // ============================
                // 3. Descargar PDF
                // ============================
                string fileName = $"Purchase_Order_{idEquipo}.pdf";
                return File(ms.ToArray(), "application/pdf", fileName);
            }
        }


    }
}
