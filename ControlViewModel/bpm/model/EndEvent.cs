using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.bpm.model
{
    public class EndEvent:Punto
    {
        public EndEvent()
        {
            incoming = new List<SequenceFlow>();
        }

        public string id { get; set; }

        public string name { get; set; }

        public List<SequenceFlow> incoming { get; set; }
 
    }
}
