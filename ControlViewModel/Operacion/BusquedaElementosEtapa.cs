using ControlDefiniciones.enums;
using ControlUtil.log;
using ControlViewModel.Lotes;
using DBModelSQL.DataModel;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Operacion
{
    public class BusquedaElementosEtapa
    {
        private string _IdProyecto;

        public string IdProyecto
        {
            get { return _IdProyecto; }
            set { _IdProyecto = value; }
        }

        private string _IdTipoLote;

        public string IdTipoLote
        {
            get { return _IdTipoLote; }
            set { _IdTipoLote = value; }
        }

        private string _IdEtapaProceso;

        public string IdEtapaProceso
        {
            get { return _IdEtapaProceso; }
            set { _IdEtapaProceso = value; }
        }

        private int _Estado;

        public int Estado
        {
            get { return _Estado; }
            set { _Estado = value; }
        }


        private int _IdLote;

        public int IdLote
        {
            get { return _IdLote; }
            set { _IdLote = value; }
        }

        public BusquedaElementosEtapa() { }

        public static ResultadoBusquedaElementoEtapa Buscar(BusquedaElementosEtapa busqueda, int page, int rows, string sidx, string sord)
        {
            ResultadoBusquedaElementoEtapa resultado = new ResultadoBusquedaElementoEtapa();
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                int skiped = page > 1 ? (page * rows - rows) : 0;
                resultado.Pagina = page;
                resultado.TamanoPagina = rows;
                string id = busqueda.IdEtapaProceso;

                EtapaProceso etapa = obtieneEtapas().Find(x => x.IdEtapaProceso == id);

                List<Caja> cajas = new List<Caja>();
                List<EstadoActualObjeto> EmpleadosProceso = new List<EstadoActualObjeto>();
                //1 Pendientes
                //2 En proceso
                //3 Errores
                //4 Finalizadas
                switch ((TipoConsulta)busqueda.Estado)
                {
                    case TipoConsulta.pendientes:
                        FileLog.Log("Pendientes");
                        cajas = EjecutorEtapas.CajasFactiblesPaging(id, skiped, rows, busqueda.IdProyecto, busqueda.IdTipoLote, busqueda.IdLote);
                        if (cajas == null && (TipoEtapa)etapa.Estado == TipoEtapa.fin)
                            cajas = EjecutorEtapas.CajasFinalizadasPaging(id, skiped, rows, busqueda.IdProyecto, busqueda.IdTipoLote, busqueda.IdLote);
                        resultado.TotalResultados = EjecutorEtapas.CajasFactiblesCount(id, busqueda.IdProyecto, busqueda.IdTipoLote, busqueda.IdLote );
                        break;
                    case TipoConsulta.enProceso:
                        FileLog.Log("En proceso");
                        cajas = EjecutorEtapas.CajasEnProcesoPaging(id, skiped, rows, busqueda.IdProyecto, busqueda.IdTipoLote, busqueda.IdLote );
                        resultado.TotalResultados = EjecutorEtapas.CajasEnProcesoCount(id, busqueda.IdProyecto, busqueda.IdTipoLote, busqueda.IdLote);
                        break;
                    case TipoConsulta.conErrores:
                        FileLog.Log("Con erroes");
                        cajas = EjecutorEtapas.CajasConErrorPaging(id, skiped, rows, busqueda.IdProyecto, busqueda.IdTipoLote, busqueda.IdLote );
                        resultado.TotalResultados = EjecutorEtapas.CajasConErrorCount(id, busqueda.IdProyecto, busqueda.IdTipoLote, busqueda.IdLote );
                        break;
                    case TipoConsulta.finalizadas:
                        FileLog.Log("Finalizadas");
                        cajas = EjecutorEtapas.CajasFinalizadasPaging(id, skiped, rows, busqueda.IdProyecto, busqueda.IdTipoLote, busqueda.IdLote );
                        resultado.TotalResultados = EjecutorEtapas.CajasFinalizadasCount(id, busqueda.IdProyecto, busqueda.IdTipoLote, busqueda.IdLote );
                        break;
                }

                 

                if (sidx == "CodigoInterno")
                {
                    cajas = cajas.OrderBy(x => x.CodigoInterno).ToList();
                    if (sord == "desc")
                    {
                        cajas = cajas.OrderByDescending(x => x.CodigoInterno).ToList();
                    }
                }

              
                cajas = obtieneTexto(cajas, etapa, busqueda.Estado);
              

                foreach (Caja caja in cajas)
                {
                    resultado.ElementosEtapa.Add(caja);
                }

              
            }
            catch (Exception ex)
            {
                FileLog.Log($"{ex.ToString()}");
                resultado.ElementosEtapa = new List<Caja>();
            }

            return resultado;
        }


        public static bool CajaFactibleEstado(string IdEtapa, string IdProyecto, string Codigo) {
            return EjecutorEtapas.CajaFactibleEstado(IdEtapa, IdProyecto, Codigo);
        }

        public  ResultadoBusquedaElementoEtapa BuscarKiosco(int rows, string itemcode)
        {
            ResultadoBusquedaElementoEtapa resultado = new ResultadoBusquedaElementoEtapa();
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                int skiped = 0;
                resultado.Pagina = 1;
                resultado.TamanoPagina = 0;
                string id = this.IdEtapaProceso;

                EtapaProceso etapa = obtieneEtapas().Find(x => x.IdEtapaProceso == id);

                List<Caja> cajas = new List<Caja>();
                List<EstadoActualObjeto> EmpleadosProceso = new List<EstadoActualObjeto>();
                //1 Pendientes
                //2 En proceso
                //3 Errores
                //4 Finalizadas
                FileLog.Log($"->E{Estado}");

                switch ((TipoConsulta)this.Estado)
                {
                    case TipoConsulta.pendientes:
                        FileLog.Log($"->Pendientes");
                        cajas = EjecutorEtapas.CajasFactiblesPaging(id, skiped, rows, this.IdProyecto, this.IdTipoLote, this.IdLote, itemcode);
                        if (cajas == null && (TipoEtapa)etapa.Estado == TipoEtapa.fin)
                            cajas = EjecutorEtapas.CajasFinalizadasPaging(id, skiped, rows, this.IdProyecto, this.IdTipoLote, this.IdLote, itemcode);
                        resultado.TotalResultados = EjecutorEtapas.CajasFactiblesCount(id, this.IdProyecto, this.IdTipoLote, this.IdLote, itemcode);
                        break;
                    case TipoConsulta.enProceso:
                        cajas = EjecutorEtapas.CajasEnProcesoPaging(id, skiped, rows, this.IdProyecto, this.IdTipoLote, this.IdLote, itemcode);
                        resultado.TotalResultados = EjecutorEtapas.CajasEnProcesoCount(id, this.IdProyecto, this.IdTipoLote, this.IdLote, itemcode);
                        break;
                    case TipoConsulta.conErrores:
                        EjecutorEtapas.CajasConErrorPaging(id, skiped, rows, this.IdProyecto, this.IdTipoLote, this.IdLote, itemcode);
                        resultado.TotalResultados = EjecutorEtapas.CajasConErrorCount(id, this.IdProyecto, this.IdTipoLote, this.IdLote, itemcode);
                        break;
                    case TipoConsulta.finalizadas:
                        cajas = EjecutorEtapas.CajasFinalizadasPaging(id, skiped, rows, this.IdProyecto, this.IdTipoLote, this.IdLote, itemcode);
                        resultado.TotalResultados = EjecutorEtapas.CajasFinalizadasCount(id, this.IdProyecto, this.IdTipoLote, this.IdLote, itemcode);
                        break;

                    default:
                        FileLog.Log($"->DEFAULT");
                        break;
                }



              
                cajas = obtieneTexto(cajas, etapa, this.Estado);
                foreach (Caja caja in cajas)
                {
                    resultado.ElementosEtapa.Add(caja);
                }

            }
            catch (Exception)
            {
                resultado.ElementosEtapa = new List<Caja>();
            }

            return resultado;
        }


        private static List<Caja> obtieneTexto(List<Caja> cajas, EtapaProceso etapa, int estado)
        {
            int index = 0;
            bool addCaja = false;
            try
            {
                if (cajas != null)
                {
                    List<EstadoActualObjeto> EmpleadosProceso = EjecutorEtapas.EmpleadosCajasEnProceso(etapa.IdEtapaProceso);
                    List<Empleado> empleados = obtieneEmpleados();
                    foreach (Caja caja in cajas)
                    {
                        string nombre = "";
                        addCaja = false;
                        switch ((TipoConsulta)estado)
                        {
                            case TipoConsulta.pendientes:
                                switch ((TipoSeleccion)etapa.TipoSeleccion)
                                {
                                    case TipoSeleccion.cualquiera:
                                        addCaja = true;
                                        break;
                                    case TipoSeleccion.primera:
                                        if (index == 0)
                                        {
                                            addCaja = true;
                                        }
                                        break;

                                    case TipoSeleccion.ultima:
                                        if (index == (cajas.Count))
                                        {
                                            addCaja = true;
                                        }
                                        break;
                                }

                                switch ((TipoEjecucion)etapa.TipoEjecucion)
                                {
                                    case TipoEjecucion.sin_ejecucion:
                                    case TipoEjecucion.automatica_agente:
                                        addCaja = false;
                                        break;
                                }
                                if (addCaja && etapa.Estado != (short)TipoEtapa.fin)
                                {
                                    caja.IdEmpleado = "Asignar|" + caja.IdCaja + "|" + etapa.IdEtapaProceso;
                                }
                                break;

                            case TipoConsulta.enProceso:
                                
                                try
                                {
                                    List<EstadoActualObjeto> eas = EmpleadosProceso.Where(x => x.IdObjetoAsociado == caja.IdCaja).ToList();
                                    nombre = "NULL";
                                    List<string> empleadosadded=new List<string> ();
                                    foreach (EstadoActualObjeto ea in eas) {
                                        if (empleadosadded.IndexOf(ea.IdEmpleado) < 0) ;
                                        {
                                            nombre = empleados.Find(x => x.IdEmpleado == ea.IdEmpleado).Nombre + " " + empleados.Find(x => x.IdEmpleado == ea.IdEmpleado).Apellidos + "|";
                                        }
                                        
                                    }

                                    nombre = nombre.TrimEnd('|');

                                }
                                catch (Exception ex)
                                {

                                    nombre = "Desconocido " + caja.IdEmpleado + "<br>" + ex.Message;
                                }

                                caja.IdEmpleado = "EnProceso|" + nombre + "|" + caja.IdCaja + "|" + etapa.IdEtapaProceso;
                                break;
                            case TipoConsulta.conErrores:
                                try
                                {
                                    List<EstadoActualObjeto> eas = EmpleadosProceso.Where(x => x.IdObjetoAsociado == caja.IdCaja).ToList();
                                    nombre = "NULL";
                                    List<string> empleadosadded = new List<string>();
                                    foreach (EstadoActualObjeto ea in eas)
                                    {
                                        if (empleadosadded.IndexOf(ea.IdEmpleado) < 0) ;
                                        {
                                            nombre = empleados.Find(x => x.IdEmpleado == ea.IdEmpleado).Nombre + " " + empleados.Find(x => x.IdEmpleado == ea.IdEmpleado).Apellidos + "|";
                                        }

                                    }

                                    nombre = nombre.TrimEnd('|');

                                }
                                catch (Exception ex)
                                {

                                    nombre = "Desconocido " + caja.IdEmpleado + "<br>" + ex.Message;
                                }

                                caja.IdEmpleado = "EnProceso|" + nombre + "|" + caja.IdCaja + "|" + etapa.IdEtapaProceso;
                                break;
                            case TipoConsulta.finalizadas:
                                break;
                            default:
                                break;
                        }
                        index++;
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }

            return cajas;
        }


        public static List<Empleado> obtieneEmpleados()
        {
            List<Empleado> empleados = new List<Empleado>();
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            empleados = (from o in db.Empleado select o).ToList();
            return empleados;
        }

        public static List<EtapaProceso> obtieneEtapas()
        {
            List<EtapaProceso> etapas = new List<EtapaProceso>();
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            etapas = (from o in db.EtapaProceso where o.Elminada ==false orderby o.Indice select o).ToList();
            return etapas;
        }

    }
    public class ResultadoBusquedaElementoEtapa
    {

        public ResultadoBusquedaElementoEtapa()
        {
            _TotalResultados = 0;
            _ElementosEtapa = new List<Caja>();
        }

        private int _TotalResultados;

        public int TotalResultados
        {
            get { return _TotalResultados; }
            set { _TotalResultados = value; }
        }


        private int _Pagina;

        public int Pagina
        {
            get { return _Pagina; }
            set { _Pagina = value; }
        }

        private int _TamanoPagina;

        public int TamanoPagina
        {
            get { return _TamanoPagina; }
            set { _TamanoPagina = value; }
        }

        private int _TotalPaginas;

        public int TotalPaginas
        {
            get { return _TotalPaginas; }
            set { _TotalPaginas = value; }
        }



        private List<Caja> _ElementosEtapa;
        public List<Caja> ElementosEtapa
        {
            get { return _ElementosEtapa; }
            set { _ElementosEtapa = value; }
        }


    }

    public class JSONObject
    {
        public string IdObjeto { get; set; }
        public string Nombre { get; set; }

        /// <summary>
        /// 1 Horario
        /// 2 Turno
        /// </summary>
        public short Tipo { get; set; }

        public JSONObject() { }

        /// <summary>
        ///  Tipo: 1 Horario, 2 Turno
        /// </summary>
        public JSONObject(string id, string nombre, short tipo)
        {
            this.IdObjeto = id;
            this.Nombre = nombre;
            this.Tipo = tipo;
        }


    }
}
