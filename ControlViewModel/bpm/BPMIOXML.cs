using ControlUtil.log;
using ControlViewModel.bpm.model;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace ControlViewModel.bpm
{
    public class BPMIOXML
    {

        public Diagram Diagrama { get; set; }

        private XmlDocument doc;
        public BPMIOXML(string Diagram)
        {
            doc = new XmlDocument();
            doc.LoadXml(Diagram);
            Parse();
        }


        private void Parse()
        {

            this.Diagrama = new Diagram();
            List<SequenceFlow> fs;
            int FlujosSinDestino = 0;
            XmlNodeList roots = doc.GetElementsByTagName("process");

            //Sólo se procesan en el primer ecorrido los flujos
            foreach (XmlNode item in roots)
            {
                for (int i = 0; i < item.ChildNodes.Count; i++)
                {
                    XmlNode element = item.ChildNodes[i];
                    switch (element.Name)
                    {


                        case "sequenceFlow":
                            SequenceFlow s = new SequenceFlow();
                            s.id = element.Attributes.GetNamedItem("id").Value;

                            if (element.Attributes.GetNamedItem("sourceRef") != null)
                            {
                                s.sourceRef = element.Attributes.GetNamedItem("sourceRef").Value;
                            }
                            else
                            {
                                FlujosSinDestino++;
                            }

                            if (element.Attributes.GetNamedItem("targetRef") != null)
                            {
                                s.targetRef = element.Attributes.GetNamedItem("targetRef").Value;
                            }
                            else
                            {
                                FlujosSinDestino++;

                            }
                            this.Diagrama.SequenceFlows.Add(s);
                            break;
                    }
                }
            }

            if (FlujosSinDestino > 0)
            {
                this.Diagrama.Errores.Add($"Existen flujos sin conexión a elementos de proceso");
            }

            // en el segundo recorrido se añaden los flujos a los elementos
            foreach (XmlNode item in roots)
            {
                for (int i = 0; i < item.ChildNodes.Count; i++)
                {
                    XmlNode element = item.ChildNodes[i];
                    switch (element.Name)
                    {
                        case "task":
                            model.Task t = new model.Task();
                            t.id = element.Attributes.GetNamedItem("id").Value;
                            if (element.Attributes.GetNamedItem("name") != null)
                            {
                                t.name = element.Attributes.GetNamedItem("name").Value;
                            }

                            fs = this.Diagrama.SequenceFlows.Where(x => x.sourceRef == t.id).ToList();
                            if (fs.Count > 0)
                            {
                                foreach (SequenceFlow s in fs)
                                {
                                    t.outgoing.Add(s);
                                }
                            }

                            fs = this.Diagrama.SequenceFlows.Where(x => x.targetRef == t.id).ToList();
                            if (fs.Count > 0)
                            {
                                foreach (SequenceFlow s in fs)
                                {
                                    t.incoming.Add(s);
                                }
                            }

                            if (t.incoming.Count == 0)
                            {
                                this.Diagrama.Errores.Add($"La tarea '{t.name}' no tiene flujos entrantes");
                            }

                            if (t.outgoing.Count == 0)
                            {
                                this.Diagrama.Errores.Add($"La tarea '{t.name}' no tiene flujos salientes");
                            }

                            this.Diagrama.Task.Add(t);
                            break;


                        case "endEvent":
                            EndEvent eev = new EndEvent();

                            eev.id = element.Attributes.GetNamedItem("id").Value;

                            if (element.Attributes.GetNamedItem("name") != null)
                            {
                                eev.name = element.Attributes.GetNamedItem("name").Value;
                            }

                            fs = this.Diagrama.SequenceFlows.Where(x => x.sourceRef == eev.id).ToList();
                            if (fs.Count > 0)
                            {

                                this.Diagrama.Errores.Add($"El evento de finalización '{eev.name}' no debe tener flujos salientes");
                            }

                            fs = this.Diagrama.SequenceFlows.Where(x => x.targetRef == eev.id).ToList();
                            if (fs.Count > 0)
                            {
                                foreach (SequenceFlow s in fs)
                                {
                                    eev.incoming.Add(s);
                                }
                            }

                            this.Diagrama.EndEvents.Add(eev);
                            break;

                        case "startEvent":
                            StartEvent sev = new StartEvent();

                            sev.id = element.Attributes.GetNamedItem("id").Value;

                            if (element.Attributes.GetNamedItem("name") != null)
                            {
                                sev.name = element.Attributes.GetNamedItem("name").Value;
                            }

                            fs = this.Diagrama.SequenceFlows.Where(x => x.sourceRef == sev.id).ToList();
                            if (fs.Count > 0)
                            {
                                foreach (SequenceFlow s in fs)
                                {
                                    sev.outgoing.Add(s);
                                }

                            }

                            fs = this.Diagrama.SequenceFlows.Where(x => x.targetRef == sev.id).ToList();
                            if (fs.Count > 0)
                            {
                                this.Diagrama.Errores.Add($"El evento de inicio '{sev.name}' no debe tener flujos entrantes");
                            }

                            this.Diagrama.StartEvents.Add(sev);

                            break;



                    }
                }
            }

            if (this.Diagrama.StartEvents.Count == 0) {
                this.Diagrama.Errores.Add($"No existe un evento de inicio");
            }

            if (this.Diagrama.StartEvents.Count >1)
            {
                this.Diagrama.Errores.Add($"Sólo debe existir un evento de inicio");
            }


            if (this.Diagrama.EndEvents.Count == 0)
            {
                this.Diagrama.Errores.Add($"No existe un evento de finalización");
            }

            if (this.Diagrama.EndEvents.Count > 1)
            {
                this.Diagrama.Errores.Add($"Sólo debe existir un evento de finalización");
            }

            
        }
    }
}
