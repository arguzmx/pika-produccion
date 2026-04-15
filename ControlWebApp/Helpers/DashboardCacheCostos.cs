using ControlViewModel.Comunes;
using ControlViewModel.kpi.charting;
using ControlViewModel.Proyectos.Costos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Angle.Helpers
{
    public static partial class DashboardCache
    {

        private const string KPICURRENCYRESUME = "KPICURRENCYRESUME";
        public static Chart<WidgetIndicador> KPICurrencyResume(string IdProyecto, bool refresh=false) {
            string id = KPICURRENCYRESUME + IdProyecto;
            if (refresh) {
                cache.Remove(id);
            }

            if (cache.Contains(id))
            {
                return (cache.Get(id) as Chart<WidgetIndicador>);
            }
            else {

                CostosVM m = new CostosVM();
                var x = m.KPICurrencyResume(IdProyecto, "");

                Add2CacheSliding(id, x, 60 * SLidingDefault);
                return x;
            }

        }
    }
}