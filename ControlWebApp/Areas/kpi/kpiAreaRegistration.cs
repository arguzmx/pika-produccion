using System.Web.Mvc;

namespace Angle.Areas.kpi
{
    public class kpiAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "kpi";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "kpi_default",
                "kpi/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}