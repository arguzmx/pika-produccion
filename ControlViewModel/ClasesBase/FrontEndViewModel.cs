using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.ClasesBase
{
    public class FrontEndViewModel
    {
        protected int _paginaActual;

        public int paginaActual
        {
            get { return _paginaActual; }
            set { _paginaActual = value; }
        }

        protected int _tamanoPagina;

        public int tamanoPagina
        {
            get { return _tamanoPagina; }
            set { _tamanoPagina = value; }
        }

        public enum Orden
        {
            ascendente = 0, descendente = 1
        }

        protected Orden _orden;
        public Orden orden
        {
            get { return _orden; }
            set { _orden = value; }
        }


        protected String _campoOrdenamiento;

        public String campoOrdenamiento
        {
            get { return _campoOrdenamiento; }
            set { _campoOrdenamiento = value; }
        }


        public enum Resultado
        {
            ninguno = 0, resultado_ok = 1, resultado_advertencia = 2, resultado_error = 3, advertencia_duplicado = 100, advertencia_inexistente = 101
        }

        public enum Operacion
        {
            ninguna = 0, adicion = 1, eliminacion = 2, adicionvarios = 3, edicion = 10, actualizacion = 11
        }


        protected Operacion _operacion;

        public Operacion operacion
        {
            get { return _operacion; }
            set { _operacion = value; }
        }


        protected Resultado _resultado;

        public Resultado resultado
        {
            get { return _resultado; }
            set { _resultado = value; }
        }



        protected String _UltimoError;

        public String UltimoError
        {
            get { return _UltimoError; }
            set { _UltimoError = value; }
        }
    }
}
