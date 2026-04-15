using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Lotes
{
    public class AltaLoteExpediente
    {
        private string _IdCaja;

        public string IdCaja
        {
            get { return _IdCaja; }
            set { _IdCaja = value; }
        }

        private int _ConsecutivoExpediente;

        public int ConsecutivoExpediente
        {
            get { return _ConsecutivoExpediente; }
            set { _ConsecutivoExpediente = value; }
        }


        private string _IdExpediente;

        public string IdExpediente
        {
            get { return _IdExpediente; }
            set { _IdExpediente = value; }
        }



    }
}
