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
   // [Authorize(Roles = "Super Administrator")]
    public class ProformaController : Controller
    {
        private EquipoNegocio logicaEquipo = new EquipoNegocio();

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


            if (formato == "pdf")
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    Document doc = new Document(PageSize.A4, 40, 40, 80, 60);
                    PdfWriter writer = PdfWriter.GetInstance(doc, ms);

                    string headerImgPath = Server.MapPath("~/Content/img/Parte de arriba del encabezado .jpg");
                    string footerImgPath = Server.MapPath("~/Content/img/Parte de abajo del encabezado .jpg");
                    iTextSharp.text.Image headerImg = iTextSharp.text.Image.GetInstance(headerImgPath);
                    iTextSharp.text.Image footerImg = iTextSharp.text.Image.GetInstance(footerImgPath);

                    writer.PageEvent = new PdfPageEvents(headerImg, footerImg);
                    doc.Open();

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
                        SpacingBefore = (pageHeight / 2) - 100
                    };
                    doc.Add(title);

                    Paragraph date = new Paragraph(DateTime.Now.ToString("dd/MM/yyyy"), dateFont)
                    {
                        Alignment = Element.ALIGN_CENTER,
                        SpacingBefore = 20
                    };
                    doc.Add(date);

                    // Nueva hoja
                    doc.NewPage();

                
                    Font infoLabelFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, BaseColor.BLACK);
                    Font infoValueFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, BaseColor.BLACK);

                
                    float headerHeight = headerImg.ScaledHeight * (doc.PageSize.Width / headerImg.ScaledWidth);
                    float bodyStart = headerHeight + 50;

                    PdfPTable infoTable = new PdfPTable(2)
                    {
                        WidthPercentage = 100,
                        SpacingBefore = bodyStart
                    };

                    infoTable.SetWidths(new float[] { 40, 80 });

                    void AddInfoRow(string label, string value)
                    {
                        infoTable.AddCell(new PdfPCell(new Phrase(label, infoLabelFont))
                        {
                            Border = Rectangle.NO_BORDER,
                            PaddingBottom = 5
                        });

                        infoTable.AddCell(new PdfPCell(new Phrase(value, infoValueFont))
                        {
                            Border = Rectangle.NO_BORDER,
                            PaddingBottom = 5
                        });
                    }

                    AddInfoRow("Device Name:", equipo.NombreDispositivo);
                    AddInfoRow("Part Number:", equipo.NumeroParte);
                    AddInfoRow("Stock:", equipo.StockDisponible.ToString());
                    AddInfoRow("PO:", equipo.PO);
                    AddInfoRow("PO Quantity:", equipo.CantidadPO.ToString());
                    AddInfoRow("PO Date:", equipo.FechaPO.ToString("dd/MM/yyyy"));
                    AddInfoRow("Model:", equipo.Modelo);
                    AddInfoRow("Serial:", equipo.NumeroSerie);
                    AddInfoRow("Cost:", equipo.Costo.ToString("C", new CultureInfo("en-US")));
                    AddInfoRow("Brand:", equipo.Marca ?? "-");
                    AddInfoRow("State:", equipo.Estado);

                    doc.Add(infoTable);

                    PdfPTable table = new PdfPTable(10)
                    {
                        WidthPercentage = 100,
                        SpacingBefore = 30
                    };

                    table.SetWidths(new float[] { 8, 15, 12, 10, 10, 10, 12, 12, 12, 10 });

                    string[] headers = {
            "ID", "Device Name", "Part Number", "Stock",
            "PO", "PO Qty", "PO Date", "Model", "Serial", "Cost"
        };

                    foreach (var h in headers)
                    {
                        PdfPCell cell = new PdfPCell(new Phrase(
                            h,
                            FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, BaseColor.WHITE)
                        ))
                        {
                            BackgroundColor = new BaseColor(32, 64, 154),
                            HorizontalAlignment = Element.ALIGN_CENTER,
                            Padding = 5
                        };
                        table.AddCell(cell);
                    }

                    table.AddCell(equipo.IdEquipo.ToString());
                    table.AddCell(equipo.NombreDispositivo);
                    table.AddCell(equipo.NumeroParte);
                    table.AddCell(equipo.StockDisponible.ToString());
                    table.AddCell(equipo.PO);
                    table.AddCell(equipo.CantidadPO.ToString());
                    table.AddCell(equipo.FechaPO.ToString("dd/MM/yyyy"));
                    table.AddCell(equipo.Modelo);
                    table.AddCell(equipo.NumeroSerie);
                    table.AddCell(equipo.Costo.ToString("C", new CultureInfo("en-US")));

                    doc.Add(table);

                    doc.Close();
                    return File(ms.ToArray(), "application/pdf", "Purchase Order.pdf");
                }
            }



            else if (formato == "XLSX")
            {
                using (var workbook = new XLWorkbook())
                {
                    var ws = workbook.Worksheets.Add("Proforma");


                    // Título
                    ws.Cell("A3").Value = "Equipment Proforma";
                    ws.Cell("A3").Style.Font.Bold = true;
                    ws.Cell("A3").Style.Font.FontColor = XLColor.FromArgb(49, 64, 138);
                    ws.Cell("A3").Style.Font.FontSize = 20;
                    ws.Range("A3:J3").Merge();
                    ws.Cell("A3").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    // Encabezados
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

                    // Datos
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

                    // Bordes
                    var dataRange = ws.Range("A5:J6");
                    dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    // Ajuste columnas
                    ws.Columns("A:J").AdjustToContents();

                    // Guardar y retornar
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
        }
    }
}
