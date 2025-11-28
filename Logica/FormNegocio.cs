using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data;
using System.Data;
using Models;
namespace Logica
{
    public class FormNegocio
    {
        private FormData form = new FormData();

        public int CrearDeliveryRequest(
           string endUserMailID,
           string contactDetails = null,
           string deliveryAddress = null,
           DateTime? requestedDeliveryDate = null,
           string requestedModel = null,
           string preferredKeyboard = null,
           int? quantity = null,
           string replacementPO = null,
           string deliveryNote = null)
        {

            return form.CrearDeliveryRequest(endUserMailID, contactDetails, deliveryAddress, requestedDeliveryDate, requestedModel, preferredKeyboard, quantity, replacementPO, deliveryNote);
        }
        
        public DataTable ObtenerTodos() 
        {

            return form.ObtenerTodos();
        
        
        }

        public DataTable ObtenerPorId(int idDeliveryRequests)
        {

            return form.ObtenerPorId(idDeliveryRequests);
        
        }
        public DataTable ObtenerDatosEquipo(int idEquipo) 
        {

            return form.ObtenerDatosEquipo(idEquipo);
        }
        public string ActualizarStock(int idEquipo, int cantidadSolicitada) 
        {
            return form.ActualizarStock(idEquipo, cantidadSolicitada);
        
        }
    }
}
