using ControlViewModel.Comunes;
using ControlViewModel.kpi;
using ControlViewModel.kpi.charting;
using ControlViewModel.kpi.ConfigModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Angle.Helpers
{
    public static partial class DashboardCache
    {
        private const string GETAVANCEMETAETAPA = "GETAVANCEMETAETAPA";
        private const string GETAVANCETAPA = "GETAVANCETAPA";
        private const string GETOPUNITS = "GETOPUNITS";
        private const string GETRESUMENINV = "GETRESUMENINV";

        #region KPI Inventario


        public static async Task<Chart<List<Point>>> resumeninventariocajas(int Id, string IdProyecto, bool refresh)
        {
            string id = GETRESUMENINV + Id.ToString();

            if (refresh)
            {
                cache.Remove(id);
            }

            if (cache.Contains(id))
            {
                return (cache.Get(id) as Chart<List<Point>>);
            }
            else
            {
                KPIInventarios m = new KPIInventarios();
                var x = await m.resumeninventariocajas(Id, IdProyecto, refresh);

                Add2CacheSliding(id, x, 60 * SLidingDefault);
                return x;
            }
        }

        #endregion



        public static async Task<Chart<Point>> OperacionesUnitarias(int Id, string IdProyecto, OperacionesUnitariasConfigModel config, bool refresh)
        {
            string id = GETOPUNITS + Id.ToString();
            if (refresh)
            {
                cache.Remove(id);
            }

            if (cache.Contains(id))
            {
                return (cache.Get(id) as Chart<Point>);
            }
            else
            {
                KPIProduccionModel m = new KPIProduccionModel();
                var x = await m.OperacionesUnitarias(Id, IdProyecto, config, refresh);


                Add2CacheSliding(id, x, 60 * SLidingDefault);
                return x;
            }
        }


        public static async Task<Chart<WidgetKnob>> GetAvanceEtapa(int Id, string IdProyecto, bool refresh)
        {
            string id = GETAVANCETAPA + Id.ToString();
            if (refresh)
            {
                cache.Remove(id);
            }

            if (cache.Contains(id))
            {
                return (cache.Get(id) as Chart<WidgetKnob>);
            }
            else
            {
                KPIProduccionModel m = new KPIProduccionModel();
                var x = await m.GetAvanceEtapa(Id, IdProyecto, refresh);
                Add2CacheSliding(id, x, 60 * SLidingDefault);
                return x;
            }


        }

        public static async Task<Chart<Point>> GetAvanceMetaEtapa(int Id, TrackingStepGlobalConfigModelSelection model, bool refresh) {
            string id = KPICURRENCYRESUME + Id.ToString();
            if (refresh)
            {
                cache.Remove(id);
            }

            if (cache.Contains(id))
            {
                return (cache.Get(id) as Chart<Point>);
            }
            else
            {
                KPIProduccionModel m = new KPIProduccionModel();
                var x = await m.GetAvanceMetaEtapa(Id, model, refresh);
                Add2CacheSliding(id, x, 60 * SLidingDefault);
                return x;
            }

         
        }

    }
}