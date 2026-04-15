using System.Web.Mvc;

namespace Angle.Areas.proyectos
{
    public class proyectosAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "proyectos";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "proyectos_default",
                "proyectos/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}