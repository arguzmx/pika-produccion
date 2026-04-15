using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RecargaSEG.model;
using System.Threading;
using System.Data.SqlClient;
using LaserficheIO.core;

namespace RecargaSEG.infra
{
    public enum EstadoImportacion {
        nuevo=0, enproceso=1, importado=10, nolocalizado=20,acceso_repo=21,datos_incorector=22, error=30
            , error_multiples_rutas=31, error_sin_ruta=32, error_repositorio=33
    }
    public enum TipoInfo
    {
        none = 0,exito=1, advertencia = 2,  error = 3, 
    }

    public class Poller : Monitoreable
    {


        private List<TControl> ControlT;
        private int Take;
        private int Maxthreads;
        private List<string> Paths;
        private System.Timers.Timer PollTimer;
        private bool Polling;
        private bool StopThread;
        private LFConnectionData LFconn;

        public Poller(int Take, int Maxthreads, List<string> Paths, LFConnectionData LFconn) {
            this.LFconn = LFconn;
            this.Take = Take;
            this.Maxthreads = Maxthreads;
            this.Paths = Paths;
            PollTimer = new System.Timers.Timer(60000)
            {
                Enabled = true
            };
            
            PollTimer.Elapsed += PollTimer_Elapsed;
            Polling = false;
            StopThread = false;
            ControlT = new List<TControl>();
            PollTimer.Start();
        }

        private void PollTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            Log($"Timer poll {Polling }");
            PollTimer.Stop();
            if (!Polling) {
                Poll();
            }

            Log($"Timer poll out {Polling }");
            PollTimer.Start();
        }

        private LaserEntities db = new model.LaserEntities();

        public void Start() {
            Log("iniciando proceso");
            InitStats();
            StopThread = false;
            Poll();
        }

        public void Stop() {
            this.StopThread = true;
        }

        private int MaxItems;
        private int CurrItems;
        private void InitStats() {
            MaxItems = getPendientesCount();
            CurrItems = 0;
            RaiseEventoAvance(new EventoAvance() { Minimo = 0, Maximo = MaxItems, Actual = CurrItems });
        }
        

        public void Poll() {
            Polling = true;

            ClearStalled();

            if (!StopThread)
            {

                if (ControlT.Count  < Maxthreads)
                {
                    List<export> pendientes = getPendientes(Maxthreads - ControlT.Count );
                    if (pendientes != null)
                    {
                        if (pendientes.Count > 0)
                        {
                            foreach (export e in pendientes)
                            {
                                LaunchThread(e);
                            }

                        }
                        else
                        {
                            Log($"No hay expedientes pendientes");
                        }
                    }
                    else
                    {

                        Log($"No hay expedientes pendientes");
                    }

                }
                else
                {
                    Log($"No hay hilos disponibles {ControlT.Count }>={Maxthreads} ");
                }

            }
            else {
                Log($"Deteniendo poller");
            }

            Polling = false;

        }


        private void ClearStalled() {
            List<TControl> tmp = new List<TControl>();
            lock (ThreadLock)
            {
                foreach (TControl t in this.ControlT)
                {
                    if ( Math.Abs ((DateTime.Now - t.Fecha).TotalMinutes) < 15) 
                    {
                        tmp.Add(t);
                    }
                }
                this.ControlT = tmp;
            }
        }

        private void LaunchThread(export data) {

            lock (ThreadLock) {
                int ThreadIndex = 0;

                for (int i = 1; i <= this.Maxthreads; i++)
                {
                    if (this.ControlT.Where(x => x.ThreadId == i).SingleOrDefault() == null)
                    {
                        ThreadIndex = i;
                        break;
                    }
                }


                SetEstadoExpediente(EstadoImportacion.enproceso, data.ID, "");

                TControl c = new TControl(data)
                {
                    ThreadId = ThreadIndex
                };
                ControlT.Add(c);
                Importador I = new Importador(c, this.LFconn, this.Paths);
                I.EventCambioEstado += I_EventCambioEstado;
                I.EventInfo += I_EventInfo;

                Thread tc = new Thread(I.Start);
                tc.Start();
            }

          
        }

        private void I_EventInfo(object sender, EventInfo e)
        {
            Log(e.Texto, e.ThreadId , e.Tipo);
        }

        private void I_EventCambioEstado(object sender, EventCambioEstado e)
        {
            export data = ((export)e.Data);

            Log($"Cambio estado {data.Caja} {data.Indice} = {e.Estado}");
            SetEstadoExpediente(e.Estado,data.ID ,e.Descripcion);
            ReleaseThread(data);

            

        }

        private readonly object ThreadLock = new object();
        private void ReleaseThread(export data) {


            Log($"Liberando thread {data.Indice}");

            List<TControl> tmp = new List<TControl>();
            lock (ThreadLock) {
                foreach (TControl t in this.ControlT) {
                    if (!(t.Data.ID == data.ID ))
                    {
                        tmp.Add(t);
                    }
                    else {
                        Log($"++ Liberado {data.Indice}");
                    }
                }
                this.ControlT = tmp;
            }

            
            CurrItems++;
            Log($"Actualizando contador {CurrItems}");
            RaiseEventoAvance(new EventoAvance() { Minimo = 0, Maximo = MaxItems, Actual = CurrItems });


            Poll();
        }

        private void SetEstadoExpediente(EstadoImportacion estado, int id, string mensaje) {
            Log($"Actualizando registro {id} = {estado}");
            string sqls = $"update export set estado={estado.GetHashCode()}, Mensaje='{mensaje}' where id={id} ";

            bool done = false;

            while (!done) {

                try
                {
                    db.Database.ExecuteSqlCommand(sqls, new SqlParameter("", ""));
                    done = true;
                }
                catch (Exception ex)
                {
                    System.Threading.Thread.Sleep(1500);
                    Log($"Espara SetEstadoExpediente {id} = {estado}");
                }
            }
        }

        private void Log(string info, TipoInfo tipo = TipoInfo.none) {
            RaiseEventInfo(new infra.EventInfo() { Data = null, Fecha = DateTime.Now, Texto = info, Tipo = tipo, ThreadId = "Poller" });
        }

        private void Log(string info , string ThreadId, TipoInfo tipo = TipoInfo.none)
        {
            RaiseEventInfo(new infra.EventInfo() { Data = null, Fecha = DateTime.Now, Texto = info, Tipo = tipo, ThreadId = ThreadId });
        }

        private List<export> getPendientes(int take) {
            Log($"Obteniendo {take} expedientes");
            List<export> tmp = db.export.Where(x => x.Estado == 0).Take(take).ToList();

            Log($"Found {tmp.Count} expedientes");

            return tmp;

        }


        public int getPendientesCount() {
            Log($"Obteniendo conteo expedientes");

            int tmp = 0;

            try
            {
                tmp= db.export.Where(x => x.Estado == 0).Count();
            }
            catch (Exception ex)
            {


            }
            Log($"Found {tmp} expedientes");

            return tmp;
        }



        public void TestDb() {

            foreach (export x in getPendientes(2)) {
                Log($"->{x.Caja} {x.RFC}");

            }

        }


        public void TestLF() {
            TControl c = new TControl( new export() { Caja ="1", ID =1 } );
            ControlT.Add(c);
            Importador I = new Importador(c, this.LFconn, this.Paths );
            I.EventCambioEstado += I_EventCambioEstado;
            I.EventInfo += I_EventInfo;
            I.TestLF();
            I = null;
        }
    }
}
