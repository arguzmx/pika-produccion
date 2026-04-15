using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.qa
{
    public class VMConfiguracionQA
    {

        private ARGUZCTLEntities db;
        private readonly string IdProyecto;
        public VMConfiguracionQA(string IdProyecto, bool LoadInfo)
        {
            db = new ARGUZCTLEntities();
            _QAEtapas = new List<ProyectoQAEstapa>();

            this.IdProyecto = IdProyecto;
            if (LoadInfo) {
                this.LoadInfo();
            }
        }

        public VMConfiguracionQA()
        {
            db = new ARGUZCTLEntities();
            _QAEtapas = new List<ProyectoQAEstapa>();
        }

        public void LoadInfo() {
             
            this._ProyectoQAInfo = db.ProyectosQAInfo.Where(x => x.IdProyecto == IdProyecto).Take(1).SingleOrDefault();
            this._QAEtapas = db.ProyectosQAEstapas.Where(x => x.IdProyecto == IdProyecto).ToList();
            this._TiposLote = db.TipoLote.OrderBy(x => x.Nombre).ToList();


            if (this._ProyectoQAInfo == null) {
                this._ProyectoQAInfo = new ProyectoQAInfo() { HabilitarQA = 0, IdProyecto = this.IdProyecto, PorcentajeMuestreo = 10 };
            }

        }





        private ProyectoQAInfo _ProyectoQAInfo;
        public ProyectoQAInfo ProyectoQAInfo
        {
            get { return _ProyectoQAInfo; }
            set { _ProyectoQAInfo = value; }
        }


        private List<ProyectoQAEstapa> _QAEtapas;

        public List<ProyectoQAEstapa> QAEtapas
        {
            get { return _QAEtapas; }
            set { _QAEtapas = value; }
        }


        private List<TipoLote> _TiposLote;

        public List<TipoLote> TiposLote
        {
            get { return _TiposLote; }
            set { _TiposLote = value; }
        }


        public List<ProyectoQAEstapa> ObtieneQAEstapasProceso(string IdTipoLote, string Idproyecto)
        {
            return db.ProyectosQAEstapas.Where(x => x.IdTipoLote == IdTipoLote && x.IdProyecto==IdProyecto).ToList();
        }


        public List<EtapaProceso> ObtieneEstapasProceso(string IdTipoLote) {
            return db.EtapaProceso.Where(x => x.IdTipoLote == IdTipoLote && x.Elminada==false).OrderBy(x => x.Indice).ToList(); 
        }

        public string ActualizaEtapasQA(string IdProyecto, string IdTipolote, List<string> EtapasActivas) {
            try
            {
                string sqls = $"delete  from ProyectoQAEstapa  where IdProyecto='{IdProyecto}' and IdTipoLote='{IdTipolote}'";
                db.Database.ExecuteSqlCommand(sqls, new SqlParameter("", ""));

                foreach (string s in EtapasActivas) {
                   
                    ProyectoQAEstapa pe = new ProyectoQAEstapa()
                    {
                        IdEtapaProceso = s,
                        IdProyecto = IdProyecto,
                        IdTipoLote = IdTipolote
                    };
                    db.ProyectosQAEstapas.Add(pe);
                }

                db.SaveChanges();

                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public string ActualizarQaInfo(ProyectoQAInfo info) {

            

            try
            {

                ProyectoQAInfo q = db.ProyectosQAInfo.Where(x => x.IdProyecto == info.IdProyecto).Take(1).SingleOrDefault();
                if (q == null)
                {
                    q = new ProyectoQAInfo()
                    {
                        HabilitarQA = info.HabilitarQA,
                        IdProyecto = info.IdProyecto,
                        PorcentajeMuestreo = info.PorcentajeMuestreo
                    };
                    db.ProyectosQAInfo.Add(q);
                }
                else {
                    q.HabilitarQA = info.HabilitarQA;
                    q.IdProyecto = info.IdProyecto;
                    q.PorcentajeMuestreo = info.PorcentajeMuestreo;
                     
                }

                db.SaveChanges();
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }

        }



    }
}
