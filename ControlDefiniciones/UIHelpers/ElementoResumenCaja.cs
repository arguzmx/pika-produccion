using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlDefiniciones.UIHelpers
{

    public class elementoresumenCaja
    {
        private string _Estado;

        public string Estado
        {
            get { return _Estado; }
            set { _Estado = value; }
        }



        private int _Cantidad;

        public int Cantidad
        {
            get { return _Cantidad; }
            set { _Cantidad = value; }
        }

        private int _CantidadExpedientes;

        public int CantidadExpedientes
        {
            get { return _CantidadExpedientes; }
            set { _CantidadExpedientes = value; }
        }



    }

}
