using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using System.Text;
using System.Threading.Tasks;
using ControlUtil.log;

namespace ControlViewModel.Lotes
{
    public class ModeloBuscarCajas
    {
        private string _CodigosCajas;

        public string CodigosCaja
        {
            get { return _CodigosCajas; }
            set { _CodigosCajas = value; }
        }

        private ResultadoBusquedaCajas _resultado;

        public ResultadoBusquedaCajas resultado
        {
            get { return _resultado; }
            set { _resultado = value; }
        }

        public ModeloBuscarCajas()
        {
            _CodigosCajas = "";
            _resultado = new ResultadoBusquedaCajas();

        }


        public async Task<ResultadoBusquedaCajas> buscarCajas(string codigosCaja) {
            ResultadoBusquedaCajas resultado = new ResultadoBusquedaCajas();
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                ResultadoBusquedaCajas caja;
                List<ResultadoBusquedaCajas> elementosCaja;
                Caja cajaBD;
                String codigoInterno = "";
                bool encontrado = false;

                var listaCodigos = codigosCaja.Split(',');
                foreach (string codigo in listaCodigos)
                {
                    caja = new ResultadoBusquedaCajas();
                    elementosCaja = new List<ResultadoBusquedaCajas>();
                    encontrado = false;

                    codigoInterno = codigo.Trim();
                    cajaBD = await (from o in db.Caja where o.CodigoInterno == codigoInterno select o).FirstOrDefaultAsync();

                    if (cajaBD != null)
                    {
                        caja.IdCaja = cajaBD.IdCaja;
                        caja.CodigoInterno = cajaBD.CodigoInterno;

                        var estadoActualObjeto = await (from o in db.EstadoActualObjeto.Include(x => x.EtapaProceso) where o.IdObjetoAsociado == cajaBD.IdCaja && o.TipoObjetoAplicable == 0 select o).FirstOrDefaultAsync();
                        if (estadoActualObjeto != null)
                        {
                            var listaHistorialProceso = await (from o in db.HistorialProceso.Include(x => x.EtapaProceso).Include(x => x.Empleado) where o.IdObjetoAsociado == cajaBD.IdCaja select o).ToListAsync();
                            if (listaHistorialProceso != null)
                            {
                                encontrado = true;
                                foreach (var hp in listaHistorialProceso)
                                {
                                    caja.elementosCaja.Add(new ResultadoBusquedaCajas(hp.IdObjetoAsociado, hp.EtapaProceso.Etapa, hp.FechaInicio.ToShortDateString(), hp.Empleado.Nombre));

                                }
                            }
                        }
                    }


                    if (encontrado)
                    {
                        resultado.Cajas.Add(caja);
                    }
                    else
                    {
                        elementosCaja = null;
                        resultado.NoEncontrados += codigoInterno + ",";
                    }

                }
            }
            catch (Exception)
            {
                _resultado = null;
            }
            return resultado;
        }
        public async Task<ResultadoBusquedaCajas> buscarCajas(string codigosCaja, string IdProyecto, string IdSitioLaboral)
        {
            ResultadoBusquedaCajas resultado = new ResultadoBusquedaCajas();
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                ResultadoBusquedaCajas caja;
                List<ResultadoBusquedaCajas> elementosCaja;
                Caja cajaBD;
                String codigoInterno = "";
                bool encontrado = false;

                var listaCodigos = codigosCaja.Split(',');
                foreach (string codigo in listaCodigos)
                {
                    caja = new ResultadoBusquedaCajas();
                    elementosCaja = new List<ResultadoBusquedaCajas>();
                    encontrado = false;

                    codigoInterno = codigo.Trim();
                    cajaBD = await (from o in db.Caja where o.CodigoInterno == codigoInterno && (o.IdProyecto == IdProyecto || IdProyecto == "") select o).FirstOrDefaultAsync();

                    if (cajaBD != null)
                    {
                        caja.IdCaja = cajaBD.IdCaja;
                        caja.CodigoInterno = cajaBD.CodigoInterno;

                        var listaHistorialProceso = await (from o in db.HistorialProceso.Include(x => x.EtapaProceso).Include(x => x.Empleado) where o.IdObjetoAsociado == cajaBD.IdCaja select o).ToListAsync();
                        if (listaHistorialProceso != null)
                        {
                            encontrado = true;
                            foreach (var hp in listaHistorialProceso)
                            {
                                string empleado = "Eliminado";
                                if (!(hp.Empleado == null)) {
                                    empleado = hp.Empleado.Nombre + " " + hp.Empleado.Apellidos;
                                }
                                caja.elementosCaja.Add(new ResultadoBusquedaCajas(hp.IdObjetoAsociado, hp.EtapaProceso.Etapa, hp.FechaInicio.ToShortDateString(), empleado) );

                            }
                        }
                    }


                    if (encontrado)
                    {
                        resultado.Cajas.Add(caja);
                    }
                    else
                    {
                        elementosCaja = null;
                        resultado.NoEncontrados += codigoInterno + ",";
                    }

                }
            }
            catch (Exception ex)
            {
                FileLog.Log(ex.ToString());
                _resultado = null;
            }
            return resultado;
        }

    }

    public class ResultadoBusquedaCajas {

        private long _IdCaja;

        public long IdCaja
        {
            get { return _IdCaja; }
            set { _IdCaja = value; }
        }

        private string _CodigoInterno;

        public string CodigoInterno
        {
            get { return _CodigoInterno; }
            set { _CodigoInterno = value; }
        }

        private string _NoEncontrados;

        public string NoEncontrados
        {
            get { return _NoEncontrados; }
            set { _NoEncontrados = value; }
        }


        private string _Etapa;

        public string Etapa
        {
            get { return _Etapa; }
            set { _Etapa = value; }
        }

        private string _FechaIngreso;

        public string FechaIngreso
        {
            get { return _FechaIngreso; }
            set { _FechaIngreso = value; }
        }

        private string _Empleado;

        public string Empleado
        {
            get { return _Empleado; }
            set { _Empleado = value; }
        }

        private List<ResultadoBusquedaCajas> _Cajas;

        public List<ResultadoBusquedaCajas> Cajas
        {
            get { return _Cajas; }
            set { _Cajas = value; }
        }

        private List<ResultadoBusquedaCajas> _elementosCaja;

        public List<ResultadoBusquedaCajas> elementosCaja
        {
            get { return _elementosCaja; }
            set { _elementosCaja = value; }
        }



        public ResultadoBusquedaCajas() {
            IdCaja = 0;
            _Etapa = "";
            _FechaIngreso = "";
            _Empleado = "";
            _NoEncontrados = "";
            Cajas = new List<ResultadoBusquedaCajas>();
            elementosCaja = new List<ResultadoBusquedaCajas>();
        }

        public ResultadoBusquedaCajas(long IdCaja, string etapa, string fechaIngreso, string empleado) {
            _IdCaja = IdCaja;
            _Etapa = etapa;
            _FechaIngreso = fechaIngreso;
            _Empleado = empleado;
        }
    }
}
