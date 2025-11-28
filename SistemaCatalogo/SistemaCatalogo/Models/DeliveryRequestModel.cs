using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SistemaCatalogo.Models
{
    public class DeliveryRequestModel
    {
        public int IdDeliveryRequests { get; set; }
        public string EndUserMailID { get; set; }
        public string ContactDetails { get; set; }
        public string DeliveryAddress { get; set; }
        public DateTime? RequestedDeliveryDate { get; set; }
        public string RequestedModel { get; set; }
        public string PreferredKeyboard { get; set; }
        public int? Quantity { get; set; }
        public string ReplacementPO { get; set; }
        public string DeliveryNote { get; set; }
        public DeliveryRequestModel Request { get; set; }
        public Equipos Equipo { get; set; }
        
        public int? IdEquipo { get; set; }
    }



}