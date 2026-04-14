using SistemaCatalogo;
using System;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.Security;

namespace SistemaCatalogo
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {
            var authCookie = Context.Request.Cookies[FormsAuthentication.FormsCookieName];

            if (authCookie == null)
                return;

            try
            {
                var ticket = FormsAuthentication.Decrypt(authCookie.Value);

                if (ticket == null || ticket.Expired)
                    return;

                // Si no hay roles, evitar error
                string[] roles = string.IsNullOrEmpty(ticket.UserData)
                                 ? new string[] { }
                                 : ticket.UserData.Split(',');

                // Crear la identidad con roles
                Context.User = new System.Security.Principal.GenericPrincipal(
                    new System.Security.Principal.GenericIdentity(ticket.Name),
                    roles
                );
            }
            catch
            {
                // Si el cookie está corrupto ? eliminarlo
                FormsAuthentication.SignOut();
            }
        }
    }
}
