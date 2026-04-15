using ProcesadorPika.pika.api;
using ProcesadorPika.Servicios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProcesadorPika.Modelo
{




    public class RevisionCaja
    {
        private string _StartupPath;

        public string StartupPath
        {
            get { return _StartupPath; }
            set { _StartupPath = value; }
        }


        public RevisionCaja()
        {
           
        }

        public int IdInstanciaPlugin { get; set; }
        public int IdHistorialProceso { get; set; }
        public int IdEstadoActual { get; set; }

        public string IdPlugin { get; set; }

        public string NombreLote { get; set; }

        public RevisionCaja(CajaAgente c, string StartupPath) {
            _Rutas = new List<RevisionRuta>();
            _Expedientes = c.Expedientes.ToList();
            _IdCaja = c.IdCaja;
            _Indice = c.Indice;
            _CodigoInterno = c.CodigoInterno.Replace(" *","");
            _Ruta = "";
            _IdProyecto = c.IdProyecto;
            _ExpedientesPreasignados = false;
            _Estado = c.Estado;
            this.FisicoConciliado = false;
            this._StartupPath = StartupPath;
            IdInstanciaPlugin = c.IdInstanciaPlugin;
            IdHistorialProceso = c.IdHistorialProceso;
            IdEstadoActual = c.IdEstadoActual;
            IdPlugin = c.IdPlugin;
            NombreLote = c.IdSitioLaboral;
        }


        private short _Estado;

        public short Estado
        {
            get { return _Estado; }
            set { _Estado = value; }
        }


        public bool RevisadoCompleto()
        {
            int cuenta = 0;
            foreach (RevisionRuta r in this.Rutas) {
                switch (r.EstadoProceso) {
                    case RevisionRuta.EstadoRuta.sin_expediente:
                    case RevisionRuta.EstadoRuta.validado:
                        cuenta++;
                        break;
                }
            }

           

            if (cuenta == this.Rutas.Count)
            {
                return true;
            }
            else
            {
                return false;
            }

        }


        public bool ShiftExpedientes(int delta, bool todos, int index) {
            bool resp = true;
            List<DuplaKiosko> Expedientes = new List<DuplaKiosko>();

            if (delta > 0) {
                if (todos)
                {
                    Expedientes.Add(new DuplaKiosko() { Id = this.Rutas[this.Rutas.Count - 1].IdExpediente.ToString(), Name = this.Rutas[this.Rutas.Count - 1].CodigoExpediente });

                    for (int j = 0; j < this.Rutas.Count - 1; j++)
                    {
                        Expedientes.Add(new DuplaKiosko() { Id = this.Rutas[j].IdExpediente.ToString(), Name = this.Rutas[j].CodigoExpediente });
                    }


                    for (int j = 0; j < this.Rutas.Count; j++)
                    {
                        this.Rutas[j].IdExpediente = int.Parse(Expedientes[j].Id);
                        this.Rutas[j].CodigoExpediente = Expedientes[j].Name;
                        this.Rutas[j].EstadoProceso = RevisionRuta.EstadoRuta.nuevo;
                        this.Rutas[j].TextoEstadoProceso = "Expediente reordenado";
                    }

                }
                else {
                    for (int j = 0; j < this.Rutas.Count; j++)
                    {
                        if (j < index)
                        {
                            Expedientes.Add(new DuplaKiosko() { Id = this.Rutas[j].IdExpediente.ToString(), Name = this.Rutas[j].CodigoExpediente });
                        }
                        else {
                            if (j == index)
                            {
                                Expedientes.Add(new DuplaKiosko() { Id = "0", Name = "" });
                            }
                            else {
                                Expedientes.Add(new DuplaKiosko() { Id = this.Rutas[j-1].IdExpediente.ToString(), Name = this.Rutas[j-1].CodigoExpediente });
                            }
                        }
                    }

                    for (int j = index; j < this.Rutas.Count; j++)
                    {
                        this.Rutas[j].IdExpediente = int.Parse(Expedientes[j].Id);
                        this.Rutas[j].CodigoExpediente = Expedientes[j].Name;
                        this.Rutas[j].EstadoProceso = RevisionRuta.EstadoRuta.nuevo;
                        this.Rutas[j].TextoEstadoProceso = "Expediente reordenado";
                    }

                }


            }

            if (delta < 0) {

                if (todos)
                {
                    for (int j = 1; j < this.Rutas.Count; j++)
                    {
                        Expedientes.Add(new DuplaKiosko() { Id = this.Rutas[j].IdExpediente.ToString(), Name = this.Rutas[j].CodigoExpediente });
                    }

                    Expedientes.Add(new DuplaKiosko() { Id = this.Rutas[0].IdExpediente.ToString(), Name = this.Rutas[0].CodigoExpediente });

                    for (int j = 0; j < this.Rutas.Count; j++)
                    {
                        this.Rutas[j].IdExpediente = int.Parse(Expedientes[j].Id);
                        this.Rutas[j].CodigoExpediente = Expedientes[j].Name;
                        this.Rutas[j].EstadoProceso = RevisionRuta.EstadoRuta.nuevo;
                        this.Rutas[j].TextoEstadoProceso = "Expediente reordenado";
                    }
                }
                else {

                    for (int j = 0; j < this.Rutas.Count; j++)
                    {
                        if (j < index)
                        {
                            Expedientes.Add(new DuplaKiosko() { Id = this.Rutas[j].IdExpediente.ToString(), Name = this.Rutas[j].CodigoExpediente });
                        }
                        else
                        {
                            if (j == this.Rutas.Count-1)
                            {
                                Expedientes.Add(new DuplaKiosko() { Id = "0", Name = "" });
                            }
                            else
                            {
                                Expedientes.Add(new DuplaKiosko() { Id = this.Rutas[j + 1].IdExpediente.ToString(), Name = this.Rutas[j + 1].CodigoExpediente });
                            }
                        }
                    }

                    for (int j = index; j < this.Rutas.Count; j++)
                    {
                        this.Rutas[j].IdExpediente = int.Parse(Expedientes[j].Id);
                        this.Rutas[j].CodigoExpediente = Expedientes[j].Name;
                        this.Rutas[j].EstadoProceso = RevisionRuta.EstadoRuta.nuevo;
                        this.Rutas[j].TextoEstadoProceso = "Expediente reordenado";
                    }

                }
              

              
            }

           
            this.Save();

            return resp;
        }

        private bool _ExpedientesPreasignados;

        public bool ExpedientesPreasignados
        {
            get { return _ExpedientesPreasignados; }
            set { _ExpedientesPreasignados = value; }
        }


        private string _IdProyecto;

        public string IdProyecto
        {
            get { return _IdProyecto; }
            set { _IdProyecto = value; }
        }


        private string _Ruta;

        public string Ruta
        {
            get { return _Ruta; }
            set { _Ruta = value; }
        }


        private string _CodigoInterno;

        public string CodigoInterno
        {
            get { return _CodigoInterno; }
            set { _CodigoInterno = value; }
        }


        private int _Indice;

        public int Indice
        {
            get { return _Indice; }
            set { _Indice = value; }
        }


        private long _IdCaja;

        public long IdCaja
        {
            get { return _IdCaja; }
            set { _IdCaja = value; }
        }


        private List<RevisionRuta> _Rutas;
        public List<RevisionRuta> Rutas
        {
            get { return _Rutas; }
            set { _Rutas = value; }
        }


        public bool FisicoConciliado { get; set; }

        private List<ExpedienteAgente> _Expedientes;

        public List<ExpedienteAgente> Expedientes
        {
            get { return _Expedientes; }
            set { _Expedientes = value; }
        }

        public RevisionRuta ActualizaestadoRuta(string Path, RevisionRuta.EstadoRuta Estado, string TextoEstado, string Codigo="", string Localizado="" ) {

            foreach (RevisionRuta r in _Rutas) {
                
                if (r.Ruta == Path) {
                    r.Localizacion = Localizado;
                    r.EstadoProceso = Estado;
                    if (!string.IsNullOrEmpty(Codigo)) {
                        r.CodigoExpediente = Codigo;
                        r.Nombre = Codigo;
                    }
                    r.TextoEstadoProceso = TextoEstado;
                    switch (Estado) {
                        case RevisionRuta.EstadoRuta.sin_expediente:
                            r.IdExpediente = 0;
                            r.CodigoExpediente = "";
                            break;
                    }
                    return r;
                }
            }

            return null;

        }


        public void UpdatePathContent( RevisionRuta Update)
        {
            List<RevisionRuta> tmp = new List<RevisionRuta>();
            foreach (RevisionRuta r in _Rutas)
            {
                if (r.Ruta == Update.Ruta)
                {
                    r.Paginas = Update.Paginas;
                    break;
                }
            }

            
            this.Save();
        }

        public void RemovePath(string Path) {
            List<RevisionRuta> tmp = new List<RevisionRuta>();
            foreach (RevisionRuta r in _Rutas)
            {
                if (r.Ruta != Path)
                {
                    tmp.Add(r);
                }
            }

            this._Rutas = tmp;
            this.Save();
        }

        public void Save()
        {
            ServicioAlmacenamiento.SaveRevisionCaja(this, this.StartupPath, this._IdCaja, this.CodigoInterno);
        }


    }



    public class RevisionRuta {

        public enum EstadoRuta {
            nuevo=0, en_analisis=1, pendiente_revision=5, validado=10, sin_expediente=15, multiples_parches=20
        }

        public RevisionRuta() {
            _Paginas = new List<RevisionPagina>();
            _IdExpediente = 0;
            _CodigoExpediente = "";
            _EstadoProceso = EstadoRuta.nuevo;
            _TextoEstadoProceso = "";
            _Localizacion = "";
            _LocalizacionPrevia = "";
        }

        private EstadoRuta _EstadoProceso;

        public EstadoRuta EstadoProceso
        {
            get { return _EstadoProceso; }
            set { _EstadoProceso = value; }
        }



        private string _TextoEstadoProceso;
        public string TextoEstadoProceso
        {
            get { return _TextoEstadoProceso; }
            set { _TextoEstadoProceso = value; }
        }


        private string _Ruta;
        public string Ruta
        {
            get { return _Ruta; }
            set { _Ruta = value; }
        }

        private string _Nombre;

        public string Nombre
        {
            get { return _Nombre; }
            set { _Nombre = value; }
        }

        private long _IdExpediente;

        public long IdExpediente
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

        private string _Localizacion;

        public string Localizacion
        {
            get { return _Localizacion; }
            set { _Localizacion = value; }
        }



        private string _LocalizacionPrevia;

        public string LocalizacionPrevia
        {
            get { return _LocalizacionPrevia; }
            set { _LocalizacionPrevia = value; }
        }


        private List<RevisionPagina> _Paginas;

        public List<RevisionPagina> Paginas
        {
            get { return _Paginas; }
            set { _Paginas = value; }
        }

    }


    public class RevisionPagina {
        public RevisionPagina() {
            _Indice = 0;
            _NombreArchivo = "";
            _EsPatch = false;
        }

        private int _Indice;

        public int Indice
        {
            get { return _Indice; }
            set { _Indice = value; }
        }


        private string _NombreArchivo;

        public string NombreArchivo
        {
            get { return _NombreArchivo; }
            set { _NombreArchivo = value; }
        }

        private string _FullPath;

        public string FullPath
        {
            get { return _FullPath; }
            set { _FullPath = value; }
        }


        private bool _EsPatch;

        public bool EsPatch
        {
            get { return _EsPatch; }
            set { _EsPatch = value; }
        }

    }


}
