using ControlDefiniciones.enums;
using ControlUtil.log;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.qa
{

    public class ConteoEstapaLote {

        public ConteoEstapaLote() {
            Cajas = 0;
            Expedientes = 0;
            ExpedientesQA = 0;
            ExpedientesNoQA = 0;
            Paginas = 0;
            Aceptados = 0;
            Rechazados = 0;
            EnProceso = 0;
        }
        public int Cajas { get; set; }
        public int Expedientes { get; set; }
        public int ExpedientesQA { get; set; }
        public int ExpedientesNoQA { get; set; }
        public int Paginas { get; set; }


        public int Aceptados { get; set; }
        public int Rechazados { get; set; }
        public int EnProceso { get; set; }
    }



    public class QAViewModel
    {
        private ARGUZCTLEntities db;
        private readonly string IdProyecto;
        public QAViewModel(string IdProyecto) {
            db = new ARGUZCTLEntities();
            this.IdProyecto = IdProyecto;
        }


        #region CRUD Seleccion


        public bool ActualizaSeleccion(POSTSeleccionQA[] items, int IdEvaluacion, bool Finalizar,bool Rechazar, string IdEmpleado) {
            string sqls = "";

            foreach (POSTSeleccionQA p in items) {
                int defecto = 0;
                int finalizado = 0;

                if (p.Defectos != null) {
                    defecto = 1;
                }
                
                if (p.Finalizado)
                {
                    finalizado = 1;
                }

                string comentario = string.IsNullOrEmpty(p.Otro) ? "" : p.Otro;
                
                sqls += $"update ElementoSeleccionQA set Defecto={defecto}, Finalizado={finalizado}, Actualizacion=getdate(), Comentario='{comentario}' where Id={p.Id};" + "\r\n";
                sqls += $"delete from DefectosSeleccionQA where ElementoSeleccionQAId={p.Id};" + "\r\n";
                if (p.Defectos != null) {
                    foreach (int did in p.Defectos) {
                        sqls += $@"insert into DefectosSeleccionQA (SeleccionQAId, ElementoSeleccionQAId, DefectoEtapaLoteId,OtroDefecto,Fecha,IdEmpleado) 
                            values ({IdEvaluacion},{p.Id},{did},'', getdate(), '{IdEmpleado}');" + "\r\n";
                    }
                }
            }

            ControlUtil.log.FileLog.Log(sqls);

            if (sqls != "") {
                db.Database.ExecuteSqlCommand(sqls);
                SeleccionQA s = db.SeleccionesQA.Find(IdEvaluacion);
                if (s != null) {
                    if (Finalizar) {
                        s.FechaCierre = DateTime.Now;
                        
                        if (Rechazar)
                        {
                            s.Estado = ControlDefiniciones.enums.EstadoProcesamiento.error;
                        }
                        else {
                            s.Estado = ControlDefiniciones.enums.EstadoProcesamiento.cerrado;
                        }

                        db.SaveChanges();
                    }
                }

            }


            return true;
        }

        public SeleccionQA ObtieneSeleccion(int Id) {
            return db.SeleccionesQA.Where(x => x.IdProyecto == IdProyecto && x.Id == Id).Take(1).SingleOrDefault(); 
        }


        public List<SeleccionQA> ObtieneSelecciones(int pagesize, int page, string IdProyecto, int IdLote) {

            return db.SeleccionesQA.Where(x=>x.IdProyecto  == IdProyecto && x.IdLote == IdLote).OrderByDescending(x=>x.FechaCreacion).Take(pagesize).Skip(page * pagesize).ToList(); 
        }

        public List<DefectoEtapaLote> ObtieneDefetcosEtapa(String IdEtapa, TipoObjetoEtapa Tipo) {

            return db.DefectosEtapaLote.Where(x => x.IdEtapaProceso == IdEtapa && x.TipoElemento==Tipo).OrderBy(x => x.Nombre).ToList();  
        }


        public List<SeleccionEvaluacion> ObtieneEvaluacion(int SeleccionQAId, TipoObjetoEtapa Tipo ) {

            string sqls = "";
            switch (Tipo) {
                case TipoObjetoEtapa.caja:
                    sqls = $@"
             select q.Id, q.IdCaja, 0 as IdExpediente, c.CodigoInterno as Caja, '' as Expediente,
             q.Defecto, q.Finalizado, q.Comentario
             from ElementoSeleccionQA q
             inner join caja c on q.IdCaja = c.IdCaja 
             where q.SeleccionQAId ={SeleccionQAId}
             order by c.CodigoInterno 
            ";
                    break;

                case TipoObjetoEtapa.expediente:
                    sqls = $@"
             select q.Id, q.IdCaja, q.IdExpediente, c.CodigoInterno as Caja, e.CodigoInterno as Expediente,
             q.Defecto, q.Finalizado, q.Comentario
             from ElementoSeleccionQA q
             inner join caja c on q.IdCaja = c.IdCaja 
             inner join Expediente e on q.IdExpediente = e.IdExpediente 
             where q.SeleccionQAId ={SeleccionQAId}
             order by c.CodigoInterno , e.CodigoInterno 
            ";
                    break;


            }
            

            List< SeleccionEvaluacion > l= db.Database.SqlQuery<SeleccionEvaluacion>(sqls, new SqlParameter("", "")).ToList();
            for (int i = 0; i < l.Count; i++) {
                int id = l[i].Id;
                l[i].Defectos = db.DefectosSeleccionQA.Where(x => x.ElementoSeleccionQAId == id).ToList();
            }

            return l;
        }

        public void EliminaSeleccion(int id) {
            List<ElementoSeleccionQA> items = db.ElementosSeleccionQA.Where(x => x.SeleccionQAId == id).ToList();
            db.ElementosSeleccionQA.RemoveRange(items);

            SeleccionQA s = db.SeleccionesQA.Find(id);
            db.SeleccionesQA.Remove(s);

            db.SaveChanges();
        }

        public SeleccionQA CreaSeleccion(SeleccionQA model, bool AutoSelect, bool ExcludeSelected)
        {
            try
            {
                bool RequiereQA = false;
                List<SeleccionRandom> seleccion = new List<SeleccionRandom>();
        
                string sqls;
                if (AutoSelect)
                {
      
                    sqls = $@"
                        select distinct cast( newid() as varchar(50)) as Random, c.IdCaja, e.IdExpediente from Caja c
                        inner join Expediente e on c.IdCaja = e.IdCaja 
                        inner join HistorialProceso h on c.IdCaja = h.IdObjetoAsociado 
                        where c.IdLote ={model.IdLote} and h.FechaFinalizacion is not null
                        and h.IdEtapaProceso ='{model.IdEtapaProceso}'
                        %RQQA%
                        %EXLUDE%
                        order by  cast( newid() as varchar(50))
                        ";

                    if (RequiereQA)
                    {
                        sqls = sqls.Replace("%RQQA%", "  and  e.RevisadoQA =1");
                    }
                    else
                    {
                        sqls = sqls.Replace("%RQQA%", "  and 1=1");
                    }

                    if (ExcludeSelected)
                    {
                        sqls = sqls.Replace("%EXLUDE%", $@"
                         and e.IdExpediente not in (
                         select es.IdExpediente  from SeleccionQA q
                         inner join ElementoSeleccionQA es on q.Id = es.SeleccionQAId
                         and q.IdLote = {model.IdLote} and q.IdEtapaProceso='{model.IdEtapaProceso}'
                        )
                   ");
                    }
                    else
                    {
                        sqls = sqls.Replace("%EXLUDE%", "  and 1=1");
                    }

                    seleccion = db.Database.SqlQuery<SeleccionRandom>(sqls, new SqlParameter("", "")).ToList();
                    if (seleccion.Count < model.Muestra)
                    {
                        throw new Exception("La muestra el más grande que el lote");
                    }
                }

              
                db.SeleccionesQA.Add(model);
                db.SaveChanges();

                if (seleccion.Count > 0)
                {
                    int total = 0;
                    foreach (SeleccionRandom s in seleccion)
                    {
                        db.ElementosSeleccionQA.Add(new ElementoSeleccionQA()
                        {
                            IdCaja = s.IdCaja,
                            IdExpediente = s.IdExpediente,
                            SeleccionQAId = model.Id
                        });

                        total++;
                        if (total >= model.Muestra) {
                            break;
                        }

                    }
                }
                db.SaveChanges();


                SeleccionQA m = new SeleccionQA()
                {
                    IdEtapaProceso = model.IdEtapaProceso,
                    IdEmpleado = model.IdEmpleado,
                    Id = model.Id,
                    FechaCreacion = model.FechaCreacion,
                    FechaCierre = model.FechaCierre,
                    ErrorEsperado = model.ErrorEsperado,
                    ExitoEsperado = model.ExitoEsperado,
                    Estado = model.Estado,
                    IdLote = model.IdLote,
                    Muestra = model.Muestra,
                    NivelConfianza = model.NivelConfianza,
                    Nombre = model.Nombre,
                    Precision = model.Precision,
                    Total = model.Total,
                    TipoElemento = model.TipoElemento, IdProyecto = model.IdProyecto , LimiteError = model.LimiteError ,
                    ProgramadaAutomatica = model.ProgramadaAutomatica
                };
                return m;
            }
            catch (Exception ex)
            {
    
                return null;

            }

        }


        public SeleccionQA CreaSeleccionCaja(SeleccionQA model, bool AutoSelect)
        {
            try
            {
                List<SeleccionRandom> seleccion = new List<SeleccionRandom>();

                string sqls;
                if (AutoSelect)
                {

                    sqls = $@"
                        select distinct cast( newid() as varchar(50)) as Random, c.IdCaja, 0 as IdExpediente from Caja c
                        inner join HistorialProceso h on c.IdCaja = h.IdObjetoAsociado 
                        where c.IdLote ={model.IdLote} and h.FechaFinalizacion is not null
                        and h.IdEtapaProceso ='{model.IdEtapaProceso}'
                        order by  cast( newid() as varchar(50))
                        ";

                    FileLog.Log($"{sqls}");

                    seleccion = db.Database.SqlQuery<SeleccionRandom>(sqls, new SqlParameter("", "")).ToList();
                    //if (seleccion.Count < model.Muestra)
                    //{
                    //    throw new Exception("La muestra el más grande que el lote");
                    //}
                }


                db.SeleccionesQA.Add(model);
                db.SaveChanges();

                FileLog.Log($"ID Proceso seleccion {model.Id}");

                FileLog.Log($"conteo seleccion {seleccion.Count}");
                if (seleccion.Count > 0)
                {
                    int total = 0;
                    foreach (SeleccionRandom s in seleccion)
                    {
                        db.ElementosSeleccionQA.Add(new ElementoSeleccionQA()
                        {
                            IdCaja = s.IdCaja,
                            IdExpediente = s.IdExpediente,
                            SeleccionQAId = model.Id
                        });

                        total++;
                        if (total >= model.Muestra)
                        {
                            break;
                        }

                    }
                }
                db.SaveChanges();


                SeleccionQA m = new SeleccionQA()
                {
                    IdEtapaProceso = model.IdEtapaProceso,
                    IdEmpleado = model.IdEmpleado,
                    Id = model.Id,
                    FechaCreacion = model.FechaCreacion,
                    FechaCierre = model.FechaCierre,
                    ErrorEsperado = model.ErrorEsperado,
                    ExitoEsperado = model.ExitoEsperado,
                    Estado = model.Estado,
                    IdLote = model.IdLote,
                    Muestra = model.Muestra,
                    NivelConfianza = model.NivelConfianza,
                    Nombre = model.Nombre,
                    Precision = model.Precision,
                    Total = model.Total,
                    TipoElemento = model.TipoElemento,
                    IdProyecto = model.IdProyecto,
                    LimiteError = model.LimiteError,
                    ProgramadaAutomatica = model.ProgramadaAutomatica 
                };
                return m;
            }
            catch (Exception ex)
            {
                FileLog.Log($"{ex.ToString()}");
                return null;

            }

        }


        public int ActualizaSeleccionCaja(int Id, int TamanoMuestra, int Total, bool AutoSelect)
        {
            try
            {

                FileLog.Log($"Actualizacion seleccion");
                List<SeleccionRandom> seleccion = new List<SeleccionRandom>();
                SeleccionQA sqlqa = db.SeleccionesQA.Where(x => x.Id == Id).First();

                if ((sqlqa.Muestra != TamanoMuestra) || (sqlqa.Total!=Total)) {
                    sqlqa.Muestra = TamanoMuestra;
                    sqlqa.Total = Total;
                    db.SaveChanges();
                }

                List<ElementoSeleccionQA> elementos = db.ElementosSeleccionQA.Where(x => x.SeleccionQAId == sqlqa.Id).ToList();
                int ToAdd = TamanoMuestra - elementos.Count();

                FileLog.Log($" {TamanoMuestra} - {elementos.Count } = {ToAdd}");

                string sqls;
                if (AutoSelect && (ToAdd>0))
                {

                    sqls = $@"
                        select distinct cast( newid() as varchar(50)) as Random, c.IdCaja, 0 as IdExpediente from Caja c
                        inner join HistorialProceso h on c.IdCaja = h.IdObjetoAsociado 
                        where c.IdLote ={sqlqa.IdLote} and h.FechaFinalizacion is not null
                        and h.IdEtapaProceso ='{sqlqa.IdEtapaProceso}'
                        order by  cast( newid() as varchar(50))
                        ";

                    FileLog.Log($"{sqls}");

                    seleccion = db.Database.SqlQuery<SeleccionRandom>(sqls, new SqlParameter("", "")).ToList();

                    FileLog.Log($"Conto selaccion actual {seleccion.Count}");
                    //Elimina los que ya han sido previamente seleccionados
                    List<SeleccionRandom> tmp = new List<SeleccionRandom>();
                    foreach (SeleccionRandom sr in seleccion) {
                        FileLog.Log($"? {sr.IdCaja}");
                        if (elementos.Where(x => x.IdCaja == sr.IdCaja).SingleOrDefault() == null)
                        {
                            FileLog.Log($"= añadir");
                            tmp.Add(sr);
                        }
                        else {
                            FileLog.Log($"= en seleccion");
                        }
                    }
                    seleccion = tmp;

                    //if (seleccion.Count-elementos.Count < ToAdd)
                    //{
                    //    throw new Exception("La muestra el más grande que el lote");
                    //}
                }



                FileLog.Log($"conteo seleccion {seleccion.Count}");
                int total = 0;
                if (seleccion.Count > 0)
                {
                    
                    foreach (SeleccionRandom s in seleccion)
                    {
                        db.ElementosSeleccionQA.Add(new ElementoSeleccionQA()
                        {
                            IdCaja = s.IdCaja,
                            IdExpediente = s.IdExpediente,
                            SeleccionQAId = sqlqa.Id
                        });

                        total++;
                        if (total >= ToAdd)
                        {
                            break;
                        }

                    }
                }
                db.SaveChanges();

                return total;

            }
            catch (Exception ex)
            {

                FileLog.Log($"{ex.ToString()}");
                return -1;

            }

        }



        #endregion


        public List<EtapaProceso> ObtieneEtapasLote(int LoteId) {


            Lote l = db.Lote.Find(LoteId);
            if (l != null) {
                List<EtapaProceso> ll = new List<EtapaProceso>();
                List<EtapaProceso> lista =db.EtapaProceso.Where(x => x.IdTipoLote == l.IdTipoLote && x.Elminada ==false).OrderBy(x => x.Indice).ToList();
                foreach (EtapaProceso ep in lista) {
                    EtapaProceso p = new EtapaProceso()
                    {
                        IdEtapaProceso = ep.IdEtapaProceso, Etapa = ep.Etapa 
                    };

                    ll.Add(p);
                }
                return ll;
            }


            return null;


        }

        public ConteoEstapaLote ObtieneConteo(int LoteId, string EtapaId) {
            ConteoEstapaLote c = new ConteoEstapaLote();

            string sqls;


            sqls = $@"
                select count(distinct c.idcaja)  from lote l 
                inner join caja c on l.idlote=c.idlote
                inner join expediente e on c.idcaja=e.idcaja
                inner join historialproceso hp on c.idcaja=hp.IdObjetoAsociado 
                where l.idlote={LoteId} and hp.IdEtapaProceso ='{EtapaId}' and hp.FechaFinalizacion is not null
            ";
            try
            {
                c.Cajas = db.Database.SqlQuery<int>(sqls, new SqlParameter("", "")).ToList()[0];

            }
            catch (Exception ex)
            {

                
            }
        

            sqls = $@"
            select count(distinct e.IdExpediente)  from lote l 
            inner join caja c on l.idlote=c.idlote
            inner join expediente e on c.idcaja=e.idcaja
            inner join historialproceso hp on c.idcaja=hp.IdObjetoAsociado 
            where l.idlote={LoteId} and hp.IdEtapaProceso ='{EtapaId}'
             and hp.FechaFinalizacion is not null
            ";
            try
            {
                c.Expedientes = db.Database.SqlQuery<int>(sqls, new SqlParameter("", "")).ToList()[0];

            }
            catch (Exception ex)
            {

  
            }
          

            sqls = $@"
            select count(distinct e.IdExpediente)  from lote l 
            inner join caja c on l.idlote=c.idlote
            inner join expediente e on c.idcaja=e.idcaja
            inner join historialproceso hp on c.idcaja=hp.IdObjetoAsociado 
            where l.idlote={LoteId} and hp.IdEtapaProceso ='{EtapaId}'
            and RevisadoQA =1
            and hp.FechaFinalizacion is not null
            ";
            try
            {
                c.ExpedientesQA = db.Database.SqlQuery<int>(sqls, new SqlParameter("", "")).ToList()[0];

            }
            catch (Exception ex)
            {

            
            }
         

            sqls = $@"
            select count(distinct e.IdExpediente)  from lote l 
            inner join caja c on l.idlote=c.idlote
            inner join expediente e on c.idcaja=e.idcaja
            inner join historialproceso hp on c.idcaja=hp.IdObjetoAsociado 
            where l.idlote={LoteId} and hp.IdEtapaProceso ='{EtapaId}'
            and RevisadoQA =0
            and hp.FechaFinalizacion is not null
            ";
            try
            {
                c.ExpedientesNoQA = db.Database.SqlQuery<int>(sqls, new SqlParameter("", "")).ToList()[0];
 
            }
            catch (Exception ex)
            {

            
            }
           

            sqls = $@"
            select sum(e.ConteoArchivos)  from lote l 
            inner join caja c on l.idlote=c.idlote
            inner join expediente e on c.idcaja=e.idcaja
            inner join historialproceso hp on c.idcaja=hp.IdObjetoAsociado 
            where l.idlote={LoteId} and hp.IdEtapaProceso ='{EtapaId}' 
            and hp.FechaFinalizacion is not null
            ";
   
            try
            {
                c.Paginas = db.Database.SqlQuery<int>(sqls, new SqlParameter("", "")).ToList()[0];
            }
            catch (Exception ex)
            {

           
            }

        sqls = $@"
           select count(id) from SeleccionQA
           where IdEtapaProceso='{EtapaId}'  and idlote={LoteId} and  Estado=0
            ";
   
            try
            {
                c.EnProceso = db.Database.SqlQuery<int>(sqls, new SqlParameter("", "")).ToList()[0];
            }
            catch (Exception ex)
            {

           
            }


            sqls = $@"
           select count(id) from SeleccionQA
           where IdEtapaProceso='{EtapaId}'  and idlote={LoteId} and  Estado=10
            ";

            try
            {
                c.Aceptados = db.Database.SqlQuery<int>(sqls, new SqlParameter("", "")).ToList()[0];
            }
            catch (Exception ex)
            {


            }


            sqls = $@"
           select count(id) from SeleccionQA
           where IdEtapaProceso='{EtapaId}'  and idlote={LoteId} and  Estado=50
            ";

            try
            {
                c.Rechazados = db.Database.SqlQuery<int>(sqls, new SqlParameter("", "")).ToList()[0];
            }
            catch (Exception ex)
            {


            }

            return c;
        }

        public  List<Lote> ObtieneLotes() {
            return db.Lote.Where(x => x.IdProyecto == this.IdProyecto).OrderBy(x => x.Nombre).ToList(); 
        }

        public List<EtapaProceso> ObtieneEtapas() {
            string sqls = $@"
            select distinct ep.*  
            from EtapaProceso ep
            inner join TipoLote tl on ep.IdTipoLote = tl.IdTipoLote 
            inner join Lote l on tl.IdTipoLote = l.IdTipoLote 
            where l.IdProyecto ='{this.IdProyecto}' and ep.Eliminada=0
            order by Indice ";
            return db.Database.SqlQuery<EtapaProceso>(sqls, new SqlParameter("", "")).ToList();

        }


        public List<Caja> GetCajas(int IdLote, string IdEtapaProceso) {
            string sqls = $@"
            select distinct c.*   
            from caja c  
            inner join HistorialProceso hp on c.IdCaja = hp.IdObjetoAsociado 
            where c.IdLote ={IdLote} and hp.IdEtapaProceso='{IdEtapaProceso}'
            and hp.FechaFinalizacion is not null
            ";
            return db.Database.SqlQuery<Caja>(sqls, new SqlParameter("", "")).ToList();
        }

        public List<Expediente> GetExpedientesAleatorios(int IdLote, string IdEtapaProceso, 
            double StDev, double Confidence, double AccError,
             bool RequiereQA)
        {
            List<Caja> Cajas = GetCajas(IdLote, IdEtapaProceso); 

            string ids = "";
            foreach (Caja c in Cajas)
            {
                ids += c.IdCaja.ToString() + ",";
            }

            string sqls = $@"
           select *  from 
             Expediente e 
             where IdCaja in ({ids})
            ";

            if (RequiereQA)
            {
                sqls += " and (RevisadoQA=1)";
            }


            int cantidad = 1; // ObtieneTamanoMuestra();

            List<Expediente> tmp = db.Database.SqlQuery<Expediente>(sqls, new SqlParameter("", "")).ToList();


            List<int> randompos = new List<int>();

            if ((cantidad <= 0) || (tmp.Count < cantidad))
            {
                throw new Exception("Cantidad o muestra no cálida");

            }
            else
            {
                Random rnd = new Random(DateTime.Now.Millisecond);
                int total = randompos.Count;
                while (total <= cantidad)
                {
                    int r = rnd.Next(randompos.Count);
                    if (randompos.IndexOf(r) < 0)
                    {
                        randompos.Add(r);
                    }
                    total = randompos.Count;
                }
            }

            List<Expediente> Lista = new List<Expediente>();
            foreach (int i in randompos)
            {
                Lista.Add(tmp[i]);
            }

            return Lista;

        }


        public int ObtieneTamanoMuestra(int Poblacion, double StDev, double Confidence, double AccError ) {
            int n = 0;

           // n = 

            return n;
        }

        public List<Expediente> GetExpedientesAleatorios(List<int> IdsCaja, int cantidad, bool RequiereQA) {
            string ids = "";
            foreach (int i in IdsCaja) {
                ids += i.ToString() + ","; 
            }

            string sqls = $@"
           select *  from 
             Expediente e 
             where IdCaja in ({ids})
            ";

            if (RequiereQA) {
                sqls += " and (RevisadoQA=1)";
            }

            List<Expediente> tmp = db.Database.SqlQuery<Expediente>(sqls, new SqlParameter("", "")).ToList();

        
            List<int> randompos = new List<int>();

            if ((cantidad <= 0) || (tmp.Count < cantidad)) {
                throw new Exception("Cantidad o muestra no cálida");
                
            } else {
                Random rnd = new Random(DateTime.Now.Millisecond);
                int total = randompos.Count;
                while (total <= cantidad)
                {
                    int r = rnd.Next(randompos.Count);
                    if (randompos.IndexOf(r) < 0)
                    {
                        randompos.Add(r);
                    }
                    total = randompos.Count;
                }
            }

            List<Expediente> Lista = new List<Expediente>();
            foreach (int i in randompos) {
                Lista.Add(tmp[i]);
            }

            return Lista;

        }



    }
}
