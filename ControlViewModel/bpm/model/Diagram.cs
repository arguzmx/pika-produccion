using ControlDefiniciones.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.bpm.model
{
    public class Diagram
    {
        public Diagram() {
            EndEvents = new List<EndEvent>();
            ExclusiveGateways = new List<ExclusiveGateway>();
            ParallelGateways = new List<ParallelGateway>();
            SequenceFlows = new List<SequenceFlow>();
            StartEvents = new List<StartEvent>();
            Task = new List<Task>();
            Posiciones = new List<Posiciones>();
            Errores = new List<string>();
        }


        public List<string> PasosSiguientes(string Id) {
            return this.SequenceFlows.Where(x => x.sourceRef == Id).Select(x => x.targetRef).ToList(); ;
        }


        public bool EsParalela(string Id) {
            foreach (StartEvent s in this.StartEvents)
            {
                if (s.id == Id) return false;
            }

            foreach (EndEvent s in this.EndEvents)
            {
                if (s.id == Id) return false;
            }

            foreach (Task s in this.Task)
            {
                if (s.id == Id) {

                    foreach (SequenceFlow f in s.incoming)
                    {
                        //Recorre todas las traes para veri si hay una ruat de ingreso compartida
                        foreach (Task t in this.Task)
                        {
                            foreach (SequenceFlow i in t.incoming)
                            {
                                if ((i.id == f.id) && (t.id != s.id)) {
                                    return true;
                                }
                            }
                        }
                    }

                }
            }

            return false;
        }



        public short GetTipoEstadoById(string Id) {
            foreach (StartEvent s in this.StartEvents)
            {
                if (s.id == Id) return (short)TipoEtapa.inicio;
            }

            foreach (EndEvent s in this.EndEvents)
            {
                if (s.id == Id) return (short)TipoEtapa.fin;
            }

            foreach (Task s in this.Task)
            {
                if (s.id == Id) return (short)TipoEtapa.intermedio;
            }

            return (short)TipoEtapa.intermedio;
        }
        public string GetNameById(string Id) {
            foreach (StartEvent s in this.StartEvents) {
                if (s.id == Id) return s.name;
            }

            foreach (EndEvent s in this.EndEvents)
            {
                if (s.id == Id) return s.name;
            }

            foreach (Task s in this.Task)
            {
                if (s.id == Id) return s.name;
            }

            return "";
        }

        public List<EndEvent> EndEvents { get; set; }
        public List<ExclusiveGateway> ExclusiveGateways { get; set; }
        public List<ParallelGateway> ParallelGateways { get; set; }

        public List<SequenceFlow> SequenceFlows { get; set; }

        public List<StartEvent> StartEvents { get; set; }

        public List<Task> Task { get; set; }

   public List<Posiciones> Posiciones { get; set; }

        public List<string> Errores { get; set; }

    }
}
