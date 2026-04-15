using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
namespace AgenteProcesamiento
{
    public class HistorialProceso
    {

        private string logPath ="";
        public HistorialProceso(string path) {
            logPath = path.TrimEnd('\\') + "\\log_proceso.items.txt"; 
            ElementosProcesados = new List<ElementoProcesado>();
            loadElementosProcesado();
        }

        private void loadElementosProcesado() {
            if (File.Exists(logPath)) {
                FileStream fs = new FileStream(logPath, FileMode.Open);
                StreamReader sr = new StreamReader(fs, System.Text.Encoding.Default);
                while (!sr.EndOfStream) {
                    string line = sr.ReadLine();
                    ElementoProcesado ep = new ElementoProcesado();
                    List<string> parte = line.Split('\t').ToList();

                    ep.CodigoCaja = parte[0];
                    ep.IdCaja  =int.Parse ( parte[1]);
                    ep.CodigoExpediente = parte[2];
                    ep.IdExpediente = int.Parse(parte[3]);
                    ep.Documento = parte[4];
                    ep.Paginas = int.Parse(parte[5]);

                    if (int.Parse(parte[6]) == 1)
                    {
                        ep.ProcesadoOK = true;
                    }
                    else {
                        ep.ProcesadoOK = false;
                    }
                    ElementosProcesados.Add(ep);
                }
                sr.Close();
                fs.Close();
            }
            
        }


        public void addelementoProcesado(string codigoCaja, int idCaja, string codigoExpediente, int idExpediente, string documento, int paginas, bool procesadook) {
            ElementoProcesado ep = new ElementoProcesado();

            ep.CodigoCaja = codigoCaja;
            ep.IdCaja = idCaja;
            ep.CodigoExpediente =codigoExpediente;
            ep.IdCaja = idExpediente;
            ep.ProcesadoOK = procesadook;
            ep.Documento = documento;
            ElementosProcesados.Add(ep);

          
            string line = ep.CodigoCaja + "\t" + ep.IdCaja.ToString() + "\t" + ep.CodigoExpediente + "\t" + ep.IdExpediente.ToString() + "\t" + documento + "\t" + paginas.ToString() + "\t" + (ep.ProcesadoOK? "1" : "0" ) + "\r\n";
            File.AppendAllText(this.logPath, line);

        

        }

        public List<ElementoProcesado> ElementosProcesados;

    }


    public class ElementoProcesado {
        private string  _CodigoCaja;

        public string CodigoCaja
        {
            get { return _CodigoCaja; }
            set { _CodigoCaja = value; }
        }


        private int _IdCaja;

        public int IdCaja
        {
            get { return _IdCaja; }
            set { _IdCaja = value; }
        }


        private int _IdExpediente;

        public int IdExpediente
        {
            get { return _IdExpediente; }
            set { _IdExpediente = value; }
        }


        private string _CodigoExpediente;

        public string CodigoExpediente
        {
            get { return _CodigoExpediente; }
            set { _CodigoExpediente = value; }
        }

        private bool _ProcesadoOK;

        public bool ProcesadoOK
        {
            get { return _ProcesadoOK; }
            set { _ProcesadoOK = value; }
        }

        private string  _Documento;

        public string Documento
        {
            get { return _Documento; }
            set { _Documento = value; }
        }

        private int _Paginas;

        public int Paginas
        {
            get { return _Paginas; }
            set { _Paginas = value; }
        }

    }


}
