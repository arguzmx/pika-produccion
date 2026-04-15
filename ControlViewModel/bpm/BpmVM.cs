using ControlDefiniciones.enums;
using ControlUtil.log;
using ControlViewModel.bpm.model;
using DBModelSQL.DataModel;
using DBModelSQL.DataModel.WF.Plugin;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;


namespace ControlViewModel.bpm
{
    public class BpmVM : IDisposable
    {

        private ARGUZCTLEntities db = new ARGUZCTLEntities();

        public BpmVM() {

        }

        public List<Plugin> GetPlugins() {
            return db.WFPlugins.OrderBy(x => x.Name).ToList();
        }


        public void UpdateDiagram(string IdTipoLote, string Diagrama) {

        }


        public List<string> GetEtapasActivas(string IdTipoLote) {
            List<string> l = new List<string>();
            string sqls;
            foreach (var item in db.EtapaProceso.Where(x => x.Elminada == false && x.IdTipoLote == IdTipoLote).ToList()) {
                sqls = $"select top 1 IdHistorialProceso  from HistorialProceso where IdEtapaProceso='{item.IdEtapaProceso}' and FechaFinalizacion is null";
                List<int> c = db.Database.SqlQuery<int>(sqls, new SqlParameter("", "")).ToList();
                if (c.Count > 0) l.Add(item.IdEtapaProceso);
            }

            return l;
        }


        public void UpdateEtapaProceso(string Id, string Descripcion, string PluginId, short TipoObjeto) {
            EtapaProceso ep = db.EtapaProceso.Find(Id);
            List<string> activas = GetEtapasActivas(ep.IdTipoLote);
            if (activas.IndexOf(Id) > 0 && ep.PluginId != PluginId) {
                throw new Exception("La etapa tiene actividades en ejecución y no puede actualizarse");
            }

            ep.Descripcion = Descripcion;
            ep.PluginId = PluginId;
            ep.TipoObjetoAplicable = TipoObjeto;
            db.SaveChanges();
        }

        public EtapaProceso GetEtapaProcesoById(string Id) {
            EtapaProceso ep = db.EtapaProceso.Find(Id);
            EtapaProceso result = null;
            if (ep != null) {
                result = new EtapaProceso()
                {
                    Etapa = ep.Etapa,
                    IdEtapaProceso = ep.IdEtapaProceso,
                    Descripcion = ep.Descripcion,
                    PluginId = ep.PluginId,
                    TipoObjetoSistemaId = ep.TipoObjetoSistemaId
                };
            }
            return result;

        }

        public TipoLote GetTipoLote(string id) {
            return db.TipoLote.Find(id);
        }


        private string DiagramTemplate = $@"<?xml version='1.0' encoding='UTF-8'?>
<definitions xmlns='http://www.omg.org/spec/BPMN/20100524/MODEL' xmlns:bpmndi='http://www.omg.org/spec/BPMN/20100524/DI' xmlns:omgdc='http://www.omg.org/spec/DD/20100524/DC' xmlns:omgdi='http://www.omg.org/spec/DD/20100524/DI' xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance' targetNamespace='' xsi:schemaLocation='http://www.omg.org/spec/BPMN/20100524/MODEL http://www.omg.org/spec/BPMN/2.0/20100501/BPMN20.xsd'>
              <process id='%PID%'>
                    %PROCESS-ITEMS%
              </process>
              <bpmndi:BPMNDiagram id='sid-%IDDIAG%'>
                <bpmndi:BPMNPlane id='sid-cdcae759-2af7-4a6d-bd02-53f3352a731d' bpmnElement='%PID%'>
                    %PROCESS-SHAPES%
                </bpmndi:BPMNPlane>
                <bpmndi:BPMNLabelStyle id='sid-e0502d32-f8d1-41cf-9c4a-cbb49fecf581'>
                <omgdc:Font name='Arial' size='11' isBold='false' isItalic='false' isUnderline='false' isStrikeThrough='false' />
                </bpmndi:BPMNLabelStyle>
                <bpmndi:BPMNLabelStyle id='sid-84cb49fd-2f7c-44fb-8950-83c3fa153d3b'>
                <omgdc:Font name='Arial' size='12' isBold='false' isItalic='false' isUnderline='false' isStrikeThrough='false' />
                </bpmndi:BPMNLabelStyle>
              </bpmndi:BPMNDiagram>
            </definitions>";

        private string TaskTemplate = $"<task id='%ID%' name='%NAME%'>\r\n%INCOMING%%OUTGOING%</task>\r\n";
        private string SequenceFlowTemplate = $"<sequenceFlow id='%ID%' sourceRef='%SOURCE%' targetRef='%TARGET%' name='%NAME%' />\r\n";
        private string StartEventtemplate = $@"<startEvent id='%ID%' name='%NAME%'>%OUTGOING%</startEvent>";
        private string EndEventtemplate = $@"<endEvent id='%ID%' name='%NAME%'>%INCOMING%</endEvent>";

        public string GetDiagramForId(string Id) {

            TipoLote tl = db.TipoLote.Find(Id);
            if (tl == null) {
                throw new Exception("Lote no válido");
            }

            if (!string.IsNullOrEmpty(tl.Diagram)) {
                return tl.Diagram;
            }


            return CreaBPMXAML(Id);

        }

        private List<EtapaProceso> Etapas;
        private Diagram Diagrama;
        private TipoLote tl;
        private List<DetalleEtapa> Detalles; 
        public List<string> UpdateDiagrama(string Id, string Diagram, DetalleEtapa[] Detail) {

            

            BPMIOXML parser = new BPMIOXML(Diagram);

            if (Detail != null)
            {
                Detalles = Detail.ToList();
            }
            else {
                Detalles = new List<DetalleEtapa>();
            }

            if (parser.Diagrama.Errores.Count == 0) {
                this.Etapas = db.EtapaProceso.Where(x => x.IdTipoLote == Id).ToList();
                tl = db.TipoLote.Find(Id);

                if (tl != null) {
                    tl.Diagram = Diagram;
                    db.SaveChanges();

                    Diagrama = parser.Diagrama;

                    ProcesaEliminadas(Id);
                    RecorreDiagrama(parser.Diagrama.StartEvents[0].id, 1,"");

                    return new List<string>();
                }
                parser.Diagrama.Errores.Add("Tipo de lote inexistente");
            }

            return parser.Diagrama.Errores;
            
        }

        private void RecorreDiagrama(string Id, int Level, string ParentId) {
            try
            {
             
               EtapaProceso ep = this.Etapas.Where(x => x.IdEtapaProceso == Id.TrimStart('T')).SingleOrDefault();
                if (ep != null)
                {
                    ep.Etapa = this.Diagrama.GetNameById(Id);
                    ep.Elminada = false;

                }
                else
                {
           
                    ep = new EtapaProceso()
                    {
                        IdEtapaProceso = Id.TrimStart('T'),
                        Etapa = this.Diagrama.GetNameById(Id),
                        Descripcion = "",
                        Estado = this.Diagrama.GetTipoEstadoById(Id),
                        TipoObjetoAplicable = (int)TipoObjetoEtapa.caja,
                        RequiereRuta = false,
                        RequiereValidacionSupervidor = false,
                        TipoSeleccion = (int)TipoSeleccion.cualquiera,
                        TipoEjecucion = (int)TipoEjecucion.manual,
                        EtiquetaReporteo = this.Diagrama.GetNameById(Id),
                        Paralela = this.Diagrama.EsParalela(Id),
                        VotoComplecion = false,
                        RamaComplecion = false,
                        TipoEtapa = (int)TipoEtapaProceso.ejecucion_manual,
                        IdTipoLote = this.tl.IdTipoLote,
                        TipoEtapaProceso = 0,
                        TipoActorEtapaProceso = 0,
                        Elminada = false,
                        PluginId = "pikaaignacionmanual"
                    };


                    db.EtapaProceso.Add(ep);
                }
                ep.Indice = Level;
                if (string.IsNullOrEmpty(ep.PluginId))
                {
                    ep.PluginId = "pikaaignacionmanual";
                }

                if (ParentId == "")
                {
                    ep.IdEtapaProcesoPadre = null;
                }
                else
                {
                    ep.IdEtapaProcesoPadre = ParentId.TrimStart('T');
                }

                DetalleEtapa detail = this.Detalles.Where(x => x.Id == Id).Take(1).SingleOrDefault();
                if (detail != null)
                {
                    ep.Descripcion = detail.Descripcion;
                    ep.PluginId = detail.PluginId;
                    ep.TipoObjetoAplicable = detail.TipoObjeto;
                }

                if (string.IsNullOrEmpty(ep.Etapa)) {
                    ep.Etapa = "-";
                }

                if (string.IsNullOrEmpty(ep.Descripcion))
                {
                    ep.Descripcion = "-";
                }

                db.SaveChanges();

                foreach (string s in this.Diagrama.PasosSiguientes(Id))
                {
                    RecorreDiagrama(s, Level + 1, Id);
                }
            }
            catch (DbEntityValidationException e)
            {
                foreach (var eve in e.EntityValidationErrors)
                {
                    FileLog.Log($"->{eve.Entry.Entity.GetType().Name}");

                    
                    foreach (var ve in eve.ValidationErrors)
                    {

                        FileLog.Log($"-::{ve.PropertyName} {ve.ErrorMessage}");
                    }
                }
                throw;
            }

           

        }

        private void ProcesaEliminadas(string Id) {
            
            List<String> Eliminadas = new List<string>();
            string sqls = "";

            //Procesa las etapas eliminadas
            foreach (var e in this.Etapas)
            {
                bool found = false;
                if (this.Diagrama.Task.Where(x => x.id.TrimStart('T') == e.IdEtapaProceso).Count() > 0)
                {
                    found = true;
                }

                if (!found)
                {
                    if (this.Diagrama.StartEvents.Where(x => x.id.TrimStart('T') == e.IdEtapaProceso).Count() > 0)
                    {
                        found = true;
                    }
                }

                if (!found)
                {
                    if (this.Diagrama.EndEvents.Where(x => x.id.TrimStart('T') == e.IdEtapaProceso).Count() > 0)
                    {
                        found = true;
                    }
                }

                if (!found)
                {
                    sqls = $"update EtapaProceso set IdEtapaProcesoPadre=null where IdEtapaProcesoPadre='{e.IdEtapaProcesoPadre}'";
                    db.Database.ExecuteSqlCommand(sqls, new SqlParameter("", ""));

                    sqls = $"update EtapaProceso set IdEtapaProcesoPadre=null, Elminada=1, Indice=-1 where IdEtapaProceso='{e.IdEtapaProceso}'";
                    db.Database.ExecuteSqlCommand(sqls, new SqlParameter("", ""));
                }
            }
        }

        public void Dispose()
        {
            db.Dispose();
        }


        public string CreaBPMXAML(string Id) {
            TipoLote tl = db.TipoLote.Find(Id);
            List<EtapaProceso> etapas = db.EtapaProceso.Where(x => x.IdTipoLote == Id && x.Elminada==false).OrderBy(x=>x.Indice).ToList();
    
            string IdDiagram = "D" + System.Guid.NewGuid().ToString();
            string IdProc = "P" + Id;
            Diagram d = new Diagram();

            //Las relaciones debe de ir primero
            foreach (var e in etapas)
            {
                if (!string.IsNullOrEmpty(e.IdEtapaProcesoPadre))
                {
                    d.SequenceFlows.Add(new SequenceFlow() { id = "T" + e.IdEtapaProceso + "_" +  e.IdEtapaProcesoPadre, sourceRef = "T" +  e.IdEtapaProcesoPadre, targetRef = "T" +  e.IdEtapaProceso, name = "" });
                }
            }

            foreach (var e in etapas) {
                switch ((ControlDefiniciones.enums.TipoEtapa)e.Estado) {
                    case ControlDefiniciones.enums.TipoEtapa.inicio:
                        StartEvent se = new StartEvent() { id = "T" + e.IdEtapaProceso, name = e.Etapa };
                        se.outgoing = d.SequenceFlows.Where(x => x.sourceRef == "T" + e.IdEtapaProceso).ToList();
                        d.StartEvents.Add(se);
                        break;

                    case ControlDefiniciones.enums.TipoEtapa.fin:
                        EndEvent ev = new EndEvent() { id = "T" + e.IdEtapaProceso, name = e.Etapa };
                        ev.incoming = d.SequenceFlows.Where(x => x.targetRef == "T" + e.IdEtapaProceso).ToList();
                        d.EndEvents.Add(ev);
                        break;

                    default:
                        model.Task t = new model.Task() { id = "T" + e.IdEtapaProceso, name = e.Etapa };
                        t.incoming = d.SequenceFlows.Where(x => x.targetRef == "T" + e.IdEtapaProceso).ToList();
                        t.outgoing = d.SequenceFlows.Where(x => x.sourceRef == "T" + e.IdEtapaProceso).ToList();
                        d.Task.Add(t);
                        break;
                }
            }

            string XMLDiagram = DiagramTemplate.Replace("%PID%", IdProc).Replace("%IDDIAG%", IdDiagram).Replace("'", "\"");
            XMLDiagram = XMLDiagram.Replace("%PROCESS-ITEMS%", CreateXmlItems(d));
            XMLDiagram = XMLDiagram.Replace("%PROCESS-SHAPES%", CreateXmlShapes(d));
            XMLDiagram = XMLDiagram.Replace("'", "\"");
            XMLDiagram = XMLDiagram.Replace("\r\n\r\n", "\r\n");


            return XMLDiagram;

        }

        private string ShapeStartEventTenplate = $@"
     <bpmndi:BPMNShape id='%ID%_di' bpmnElement='%ID%'>
        <omgdc:Bounds x='%X%' y='%Y%' width='36' height='36' />
        <bpmndi:BPMNLabel>
          <omgdc:Bounds x='%X+15%' y='%Y+43%' width='7' height='14' />
        </bpmndi:BPMNLabel>
      </bpmndi:BPMNShape>";

        private string ShapeEndtEventTenplate = $@"
     <bpmndi:BPMNShape id='%ID%_di' bpmnElement='%ID%'>
        <omgdc:Bounds x='%X%' y='%Y%' width='36' height='36' />
        <bpmndi:BPMNLabel>
          <omgdc:Bounds x='%X+15%' y='%Y+43%' width='7' height='14' />
        </bpmndi:BPMNLabel>
      </bpmndi:BPMNShape>";

        private string ShapeTaskTemplate = $@"
 <bpmndi:BPMNShape id='%ID%_di' bpmnElement='%ID%'>
        <omgdc:Bounds x='%X%' y='%Y%' width='100' height='80' />
      </bpmndi:BPMNShape>";

       private string ShapeSeqFlowTemplate = $@"
   <bpmndi:BPMNEdge id='%ID%_di' bpmnElement='%ID%'>
        <omgdi:waypoint x='%X1%' y='%Y1%' />
        <omgdi:waypoint x='%X2%' y='%Y2%' />
      </bpmndi:BPMNEdge>
";

        private string CreateXmlShapes(Diagram d)
        {
            string content = "";
            int x = 100, y = 250;
            bool add = false;
            foreach (var t in d.StartEvents)
            {

                if (add)
                {
                    y = y + 150;
                }
                else {
                    y = y - 150;
                }
                add = !add;
                    
                t.X = x;
                t.Y = y;

               

                Posiciones p = new Posiciones() { X = x, Y = y, H = 36, W = 36, Id = t.id };
                d.Posiciones.Add(p);

                string task = ShapeStartEventTenplate.Replace("%ID%", t.id)
                    .Replace("%X%", t.X.ToString()).Replace("%Y%", t.Y.ToString())
                    .Replace("%X+15%", (t.X+15).ToString()).Replace("%Y+43%", (t.Y+43).ToString())
                    .Replace("'", "\"");
                content += task;



            }


            foreach (var t in d.Task)
            {
                if (add)
                {
                    y = y + 150;
                }
                else
                {
                    y = y - 150;
                }
                add = !add;

                x += 150;
                t.X = x;
                t.Y = y;

                Posiciones p = new Posiciones() { X = x, Y = y, H = 80, W = 100, Id = t.id };
                d.Posiciones.Add(p);

                string task = ShapeTaskTemplate.Replace("%ID%", t.id)
                    .Replace("%X%", t.X.ToString()).Replace("%Y%", t.Y.ToString())
                     .Replace("'", "\"");
                content += task;

                //if (t.incoming.Count > 0) {
                //    foreach (var f in t.incoming) {
                //        if (d.SequenceFlows.Where(o=>o.sourceRef == f.sourceRef 
                //        && o.targetRef != f.targetRef).Count()>0) {
                //            y += 100;
                //            break;
                //        }
                //    }
                //}
            }

            foreach (var t in d.EndEvents)
            {
                if (add)
                {
                    y = y + 150;
                }
                else
                {
                    y = y - 150;
                }
                add = !add;

                x += 150;

                t.X = x;
                t.Y = y;

                Posiciones p = new Posiciones() { X = x, Y = y, H = 80, W = 100, Id = t.id };
                d.Posiciones.Add(p);

                string task = ShapeEndtEventTenplate.Replace("%ID%", t.id)
                    .Replace("%X%", t.X.ToString()).Replace("%Y%", t.Y.ToString())
                    .Replace("%X+15%", (t.X + 15).ToString()).Replace("%Y+43%", (t.Y + 43).ToString())
                    .Replace("'", "\"");
                content += task;
            }


            foreach (var p in d.SequenceFlows)
            {
                Posiciones s = d.Posiciones.Where(o => o.Id == p.sourceRef).First();
                Posiciones t = d.Posiciones.Where(o => o.Id == p.targetRef).First();

                string task = ShapeSeqFlowTemplate.Replace("%ID%", p.id)
                    .Replace("%X1%", (s.X + s.W).ToString())
                    .Replace("%Y1%", ((int)(s.Y + (s.H) / 2)).ToString())
                    .Replace("%X2%", (t.X - t.W).ToString())
                    .Replace("%Y2%", ((int)(t.Y + (t.H) / 2)).ToString());
                content += task;
            }


            return content;
        }

        private string CreateXmlItems(Diagram d) {
            string content = "";


            foreach (var t in d.StartEvents)
            {
                string outgoing = "";
                string task = "";

                foreach (var o in t.outgoing)
                {
                    outgoing += $"<outgoing>{o.id}</outgoing>\r\n";
                }
                task = StartEventtemplate.Replace("%ID%", t.id).Replace("%NAME%", t.name)
                    .Replace("%OUTGOING%", outgoing).Replace("'", "\"");
                content += task;
            }


            foreach (var t in d.Task)
            {
                string incoming = "";
                string outgoing = "";
                string task = "";

                foreach (var i in t.incoming)
                {
                    incoming += $"\r\n<incoming>{i.id}</incoming>";
                }
                foreach (var o in t.outgoing)
                {
                    outgoing += $"\r\n<outgoing>{o.id}</outgoing>";
                }
                task = TaskTemplate.Replace("%ID%", t.id).Replace("%NAME%", t.name)
                    .Replace("%INCOMING%", incoming).Replace("%OUTGOING%", outgoing).Replace("'", "\"");
                content += task;
            }

            foreach (var t in d.EndEvents)
            {
                string incoming = "";
                string task = "";

                foreach (var i in t.incoming)
                {
                    incoming += $"\r\n<incoming>{i.id}</incoming>";
                }
                task = EndEventtemplate.Replace("%ID%", t.id).Replace("%NAME%", t.name)
                    .Replace("%INCOMING%", incoming).Replace("'", "\"");
                content += task;
            }

            foreach (var t in d.SequenceFlows)
            {
                content += SequenceFlowTemplate.Replace("%ID%", t.id).Replace("%SOURCE%", t.sourceRef)
                    .Replace("%TARGET%", t.targetRef).Replace("%NAME%", t.name).Replace("'", "\"");
            }

            return content;
        }

    }
}
