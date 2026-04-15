using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.bpm.model
{
    public class SequenceFlow : Punto
    {
        public SequenceFlow() {
            id = "";
            sourceRef = "";
            targetRef = "";
            name = "";
        }

        public string id { get; set; }
        public string sourceRef { get; set; }
        public string targetRef { get; set; }
        public string name { get; set; }

    }
}
