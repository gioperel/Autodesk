using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net.Mime;
using System.Web;
using System.Web.Mvc;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Logica;
using SistemaCatalogo.Models;
using System.Globalization;
using Microsoft.Ajax.Utilities;

namespace SistemaCatalogo.Controllers
{


    public class FormController : Controller
    {


        private FormNegocio negocio = new FormNegocio();


        [Authorize(Roles = "General User,Administrator,Super Administrator")]
        public ActionResult Form(int idEquipo)
        {
            var dt = negocio.ObtenerDatosEquipo(idEquipo);

            if (dt.Rows.Count == 0)
                return HttpNotFound();

            // Mapear DataTable a Model local
            var equipoModel = new Equipos
            {
                IdVisual = Convert.ToInt32(dt.Rows[0]["IdVisual"]), // 👈 nuevo
                IdEquipo = Convert.ToInt32(dt.Rows[0]["IdEquipo"]),
                PO = dt.Rows[0]["PO"].ToString(),
                Marca = dt.Rows[0]["Marca"].ToString()
            };

            return View(equipoModel);
        }


        [Authorize(Roles = "General User,Administrator,Super Administrator")]

        public ActionResult Index()
        {
            DataTable dt = negocio.ObtenerTodos();
            List<DeliveryRequestModel> lista = new List<DeliveryRequestModel>();

            foreach (DataRow row in dt.Rows)
            {
                lista.Add(new DeliveryRequestModel
                {
                    IdDeliveryRequests = Convert.ToInt32(row["idDeliveryRequests"]),
                    EndUserMailID = row["EndUserMailID"].ToString(),
                    ContactDetails = row["ContactDetails"].ToString(),
                    DeliveryAddress = row["DeliveryAddress"].ToString(),
                    RequestedDeliveryDate = row["RequestedDeliveryDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["RequestedDeliveryDate"]),
                    RequestedModel = row["RequestedModel"].ToString(),
                    PreferredKeyboard = row["PreferredKeyboard"].ToString(),
                    Quantity = row["Quantity"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["Quantity"]),
                    ReplacementPO = row["ReplacementPO"].ToString(),
                    DeliveryNote = row["DeliveryNote"].ToString()
                });
            }
            return View(lista);
        }

        public ActionResult Details(int id)
        {
            DataTable dt = negocio.ObtenerPorId(id);
            if (dt.Rows.Count == 0)
                return HttpNotFound();

            DataRow row = dt.Rows[0];
            DeliveryRequestModel model = new DeliveryRequestModel
            {
                IdDeliveryRequests = Convert.ToInt32(row["idDeliveryRequests"]),
                EndUserMailID = row["EndUserMailID"].ToString(),
                ContactDetails = row["ContactDetails"].ToString(),
                DeliveryAddress = row["DeliveryAddress"].ToString(),
                RequestedDeliveryDate = row["RequestedDeliveryDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["RequestedDeliveryDate"]),
                RequestedModel = row["RequestedModel"].ToString(),
                PreferredKeyboard = row["PreferredKeyboard"].ToString(),
                Quantity = row["Quantity"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["Quantity"]),
                ReplacementPO = row["ReplacementPO"].ToString(),
                DeliveryNote = row["DeliveryNote"].ToString()
            };

            return View(model);
        }

        [Authorize(Roles = "General User,Administrator,Super Administrator")]
        public ActionResult Create(int idEquipo)  // <- no nullable
        {
            // Traer datos del equipo
            var dt = negocio.ObtenerDatosEquipo(idEquipo);

            if (dt.Rows.Count == 0)
            {
                ViewBag.MensajeError = "Equipo no encontrado.";
                return RedirectToAction("Equipo", "Equipo");
            }

            DataRow row = dt.Rows[0];

            var model = new DeliveryRequestModel
            {
                IdEquipo = Convert.ToInt32(row["IdEquipo"]),
                Equipo = new Equipos
                {
                    IdEquipo = Convert.ToInt32(row["IdEquipo"]),
                    NombreDispositivo = row["NombreDispositivo"].ToString(),
                    PO = row["PO"].ToString(),
                    Marca = row["Marca"].ToString()
                },
                ReplacementPO = row["PO"].ToString(),
                RequestedModel = row["Marca"].ToString(),
                        // Asignar fecha de hoy automáticamente
        RequestedDeliveryDate = DateTime.Now.Date
            };

            return View(model);
        }





        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "General User,Administrator,Super Administrator")]

        public ActionResult Create(DeliveryRequestModel model)
        {
            try

            {
                if (!ModelState.IsValid)
                    return View(model);

                // Si por algún motivo viene nulo, asignar fecha de hoy
                if (!model.RequestedDeliveryDate.HasValue)
                    model.RequestedDeliveryDate = DateTime.Now.Date;

                if (!model.IdEquipo.HasValue)
                {
                    ViewBag.MensajeError = "Debe seleccionar un equipo.";
                    return View(model);
                }

                string resultadoStock = negocio.ActualizarStock(model.IdEquipo.Value, model.Quantity ?? 0);

                if (resultadoStock != "OK")
                {
                    ViewBag.MensajeError = resultadoStock; 
                    return View(model);
                }

                if (!ModelState.IsValid)
                    return View(model);

                // Guardar en base de datos
                negocio.CrearDeliveryRequest(
                    model.EndUserMailID,
                    model.ContactDetails,
                    model.DeliveryAddress,
                    model.RequestedDeliveryDate,
                    model.RequestedModel,
                    model.PreferredKeyboard,
                    model.Quantity,
                    model.ReplacementPO,
                    model.DeliveryNote
                );


                byte[] pdfBytes;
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

                    Font titleFont;
                    try
                    {
                        BaseFont avenir = BaseFont.CreateFont(Server.MapPath("~/Content/fonts/AvenirLTStd-Black.otf"), BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                        titleFont = new Font(avenir, 28, Font.BOLD, new BaseColor(49, 64, 138));
                    }
                    catch
                    {
                        titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 28, new BaseColor(49, 64, 138));
                    }

                    Paragraph title = new Paragraph("Drop Ship Order Request to Continex (Warehousing)", titleFont)
                    {
                        Alignment = Element.ALIGN_CENTER,
                        SpacingBefore = 140,
                        SpacingAfter = 10
                    };
                    doc.Add(title);

               
                    Font dateFont = FontFactory.GetFont(FontFactory.HELVETICA, 14, new BaseColor(49, 64, 138));

                    Paragraph date = new Paragraph(DateTime.Now.ToString("dd/MM/yyyy"), dateFont)
                    {
                        Alignment = Element.ALIGN_CENTER,
                        SpacingAfter = 25
                    };
                    doc.Add(date);

                    Font labelFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11);
                    Font valueFont = FontFactory.GetFont(FontFactory.HELVETICA, 11);

                    PdfPTable table = new PdfPTable(2)
                    {
                        WidthPercentage = 100
                    };
                    table.SetWidths(new float[] { 35, 65 });

                    void Row(string label, string value)
                    {
                        table.AddCell(new PdfPCell(new Phrase(label, labelFont)) { Border = Rectangle.NO_BORDER, PaddingBottom = 4 });
                        table.AddCell(new PdfPCell(new Phrase(value, valueFont)) { Border = Rectangle.NO_BORDER, PaddingBottom = 4 });
                    }

                    Row("End User Email:", model.EndUserMailID);
                    Row("Contact Details:", model.ContactDetails);
                    Row("Delivery Address:", model.DeliveryAddress);
                    Row("Requested Delivery Date:", model.RequestedDeliveryDate?.ToString("dd/MM/yyyy") ?? "-");
                    Row("Requested Model:", model.RequestedModel);
                    Row("Preferred Keyboard:", model.PreferredKeyboard);
                    Row("Quantity:", model.Quantity?.ToString() ?? "-");
                    Row("Replacement PO:", model.ReplacementPO);
                    Row("Delivery Note:", model.DeliveryNote);

                    doc.Add(table);

                    doc.Close();
                    pdfBytes = ms.ToArray();
                }

           
                using (var mail = new MailMessage())
                {
                    mail.From = new MailAddress("soporte@continex.net");
                    //mail.From = new MailAddress("notificaciones@mycontinex.com");
                    mail.To.Add("omadriz@continex.net");
                    mail.CC.Add("rbolanos@continex.net");
                    mail.CC.Add("gperez@continex.net");
                    //mail.CC.Add("jsalas@continex.net");
                    //mail.CC.Add("jsalas@continex.net");
                    //mail.CC.Add("jsalas@continex.net");
                    mail.Subject = "Drop Ship Order Request to Continex (Warehousing)";

                    // Cuerpo HTML
                    string body = $@"
<html>
<body style='margin:0; padding:0; background-color:#f4f4f4; font-family:Arial,sans-serif;'>
    <table width='100%' cellpadding='0' cellspacing='0' border='0' bgcolor='#f4f4f4'>
        <tr>
            <td align='center' style='padding:30px 0;'>
                <table width='600' cellpadding='0' cellspacing='0' border='0' bgcolor='#ffffff' style='border:1px solid #ddd; border-radius:8px; box-shadow:0 2px 8px rgba(0,0,0,0.05);'>
                    <tr>
                        <td align='center' style='padding:30px 20px 10px 20px;'>
                            <img src='cid:LogoConti' width='160' />
                        </td>
                    </tr>
                    <tr>
                        <td align='center' style='padding:10px 20px; font-size:22px; color:#333; font-weight:bold;'>
                            New Drop Ship Order Request Received
                        </td>
                    </tr>
                    <tr>
                        <td style='padding:0 30px; font-size:16px; color:#555;'>
                            <p>Dear Continex Team,</p>
                            <p>A new drop ship order request has been received:</p>
                        </td>
                    </tr>
                    <tr>
                        <td style='padding:15px 30px; background-color:#fafafa; border-left:4px solid #9c2224; border-radius:4px;'>
                            <p><strong>End User Email:</strong> {model.EndUserMailID}</p>
                            <p><strong>Contact Details:</strong> {model.ContactDetails}</p>
                            <p><strong>Delivery Address:</strong> {model.DeliveryAddress}</p>
                            <p><strong>Requested Delivery Date:</strong> {model.RequestedDeliveryDate?.ToString("dd/MM/yyyy") ?? "-"}</p>
                            <p><strong>Requested Model:</strong> {model.RequestedModel}</p>
                            <p><strong>Preferred Keyboard:</strong> {model.PreferredKeyboard}</p>
                            <p><strong>Quantity:</strong> {model.Quantity}</p>
                            <p><strong>Replacement PO:</strong> {model.ReplacementPO}</p>
                            <p><strong>Delivery Note:</strong> {model.DeliveryNote}</p>
                        </td>
                    </tr>
                    <tr>
                        <td style='padding:20px 30px 30px 30px; font-size:16px; color:#555;'>
                            <p>Please review and respond accordingly.</p>
                            <p>Best regards,</p>
                            <p><strong>Continex Team</strong></p>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</body>
</html>";

                    AlternateView avHtml = AlternateView.CreateAlternateViewFromString(body, null, MediaTypeNames.Text.Html);

                    // Logo embebido
                    string imagePath = Server.MapPath("~/Content/img/Logo Continex 2019 CMYK-01 1.png");
                    if (System.IO.File.Exists(imagePath))
                    {
                        LinkedResource inlineLogo = new LinkedResource(imagePath, MediaTypeNames.Image.Jpeg)
                        {
                            ContentId = "LogoConti",
                            TransferEncoding = TransferEncoding.Base64
                        };
                        avHtml.LinkedResources.Add(inlineLogo);
                    }

                    mail.AlternateViews.Add(avHtml);

                    // PDF adjunto
                    mail.Attachments.Add(new Attachment(new MemoryStream(pdfBytes), "Drop Ship Order Request.pdf"));

                    using (var smtp = new SmtpClient("smtp.office365.com", 587)) //
                    {
                        smtp.Credentials = new System.Net.NetworkCredential("soporte@continex.net", "M0v1l35P@squ1_24");
                        //smtp.Credentials = new System.Net.NetworkCredential("notificaciones@mycontinex.com", "$022Cotx.Cli");
                        smtp.EnableSsl = true;
                        smtp.Send(mail);
                    }
                }

                if (User.IsInRole("Administrator"))
                    return RedirectToAction("EquipoAdmin", "Equipo");

                return RedirectToAction("EquipouUser", "Equipo");


            }
            catch (Exception ex)
            {
                ViewBag.MensajeError = "Error sending request: " + ex.Message;
                return View(model);
            }
        }
        
    


        // =================== EVENTOS PDF ======================
        private class PdfPageEvents : PdfPageEventHelper
        {
            private readonly Image _headerImg;
            private readonly Image _footerImg;

            public PdfPageEvents(Image headerImg, Image footerImg)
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
                    float hh = _headerImg.ScaledHeight * (pageWidth / _headerImg.ScaledWidth);
                    _headerImg.ScaleAbsolute(pageWidth, hh);
                    _headerImg.SetAbsolutePosition(0, document.PageSize.Height - hh);
                    cb.AddImage(_headerImg);
                }

                if (_footerImg != null)
                {
                    float fh = _footerImg.ScaledHeight * (pageWidth / _footerImg.ScaledWidth);
                    _footerImg.ScaleAbsolute(pageWidth, fh);
                    _footerImg.SetAbsolutePosition(0, 0);
                    cb.AddImage(_footerImg);
                }
            }
        }

        // ================= CRUD EDIT/DELETE (VACÍO) ====================
        public ActionResult Edit(int id) => View();

        [HttpPost]
        public ActionResult Edit(int id, DeliveryRequestModel model)
        {
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id) => View();

        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            return RedirectToAction("Index");
        }
    }
}
