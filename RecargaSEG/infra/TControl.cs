using RecargaSEG.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecargaSEG.infra
{



    public class TControl
    {
        public export Data { get; set; }
        public TControl(export data) {
            this.Data = data;
            this.Fecha = DateTime.Now;
        }
        public int ThreadId { get; set; }

        public DateTime Fecha { get; set; }
    }
}
