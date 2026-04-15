using ControlUtil.log;
using ControlViewModel.kpi;
using DBModelSQL.DataModel;
using DBModelSQL.DataModel.kpi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.dashboard
{
    public class DashboardViewModel
    {
        ARGUZCTLEntities db = new ARGUZCTLEntities();

        public List<IndicatorType> GetKPITYpes() {
            List<IndicatorType> l = new List<IndicatorType>();

            l = db.KPITypes.Include("Indicators").OrderBy(x=>x.Name).ToList();

            return l;
        }

        public List<Indicator> GetIndicators()
        {
            return db.KPIs.Include("TableColuns").Include("QueryParameters").ToList();
        }

        public Indicator GetIndicatorById(string id) {
            return db.KPIs.Find(id);
        }

        public UserDashboardKPI GetIndicatorInstanceById(int id)
        {
            return db.UserDashboardKPIs.Find(id);
        }

        public async Task<UserDashboardKPI> CreateUserDashboardKPI(string IdEmpleado, string IdProyecto, string IndicatorId, string Title)
        {
            UserDashboardKPI ukpi = new UserDashboardKPI()
            {
                IdEmpleado = IdEmpleado,
                IdProyecto = IdProyecto,
                IndicatorId = IndicatorId,
                Height = 2,
                Width = 2,
                X = 0,
                Y = 0,
                Title = Title


            };

            db.UserDashboardKPIs.Add(ukpi);
            await db.SaveChangesAsync();

            Indicator indi = db.KPIs.Where(x => x.Id == IndicatorId).ToList()[0];
            ukpi.Indicator = new Indicator()
            {
                Id = indi.Id,
                Area = indi.Area,
                Controller = indi.Controller,
                Method = indi.Method,
                ChartType = indi.ChartType,
                Description = indi.Description,
                RequireUIConfig = indi.RequireUIConfig,
                ChartTypeId = indi.ChartTypeId,
                SQLQuery = indi.SQLQuery,
            };

            return ukpi;
        }

        public List<UserDashboardKPI> GetUserKPIs(string IdEmpleado, string IdProyecto)
        {
       
            try
            {
                List<UserDashboardKPI> l = new List<UserDashboardKPI>();

                l = db.UserDashboardKPIs.Where(x => x.IdEmpleado == IdEmpleado && x.IdProyecto == IdProyecto).ToList();

                for (int i = 0; i < l.Count; i++)
                {
                    string iid = l[i].IndicatorId;
                    Indicator indi = db.KPIs.Where(x => x.Id == iid).ToList()[0];
                    var tc = db.IndicatorColumnDefs.Where(x => x.IndicatorId == indi.Id).ToList();
                    var ps = db.IndicatorParams.Where(x => x.IndicatorId == indi.Id).ToList();

                    foreach (var item in tc) {
                        item.Indicator = null;
                    }

                  

                    l[i].Indicator = new Indicator()
                    {
                        Id = indi.Id,
                        Area = indi.Area,
                        Controller = indi.Controller,
                        Method = indi.Method,
                        ChartType = indi.ChartType,
                        Description = indi.Description,
                        RequireUIConfig = indi.RequireUIConfig,
                        ChartTypeId = indi.ChartTypeId,
                        SQLQuery = indi.SQLQuery,
                        TableColuns = tc,
                        QueryParameters = ps
                    };

                }
           
                return l;
            }
            catch (Exception ex)
            {

                FileLog.Log(ex.ToString());
                throw;
            }
        
        }

        public UserDashboardKPI GetUserKPIById(int Id)
        {
            UserDashboardKPI l = new UserDashboardKPI();

            l = db.UserDashboardKPIs.Where(x => x.Id == Id).SingleOrDefault();

            l.Indicator = db.KPIs.Where(x => x.Id == l.IndicatorId).ToList().Select(x => new Indicator() { Id = x.Id, Area = x.Area, Controller = x.Controller, Method = x.Method, ChartType = x.ChartType, Description = x.Description, RequireUIConfig = x.RequireUIConfig }).ToList()[0];
            return l;
        }

        public bool RemoveUserKPI(int Id)
        {
            UserDashboardKPI ukpi = db.UserDashboardKPIs.Find(Id);
            if(ukpi != null){
                db.UserDashboardKPIs.Remove(ukpi);
                db.SaveChanges();
            }
            return true;
        }

        public void UpdatePanelLocation(PanelLocation[] locations, string IdEmpleado, string IdProyecto) {
            try
            {

                List<UserDashboardKPI> lista = db.UserDashboardKPIs.Where(x => x.IdEmpleado == IdEmpleado && x.IdProyecto == IdProyecto).ToList();
                List<PanelLocation> plocations = locations.ToList();

                foreach (var l in plocations)
                {

                    int id = int.Parse(l.id.Split('-')[1]);
 
                   UserDashboardKPI k = lista.Where(x => x.Id == id).SingleOrDefault();
                    if (k != null)
                    {
                        k.Width = l.width;
                        k.Height = l.height;
                        k.X = l.x;
                        k.Y = l.y;
                    }
                   
                }
              

                db.SaveChanges();
            }
            catch (Exception ex)
            {

                FileLog.Log(ex.ToString());
            }


        }

        
    }
}
