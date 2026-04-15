using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Comunes
{
    public class Select2Model
    {

        public Select2Model() {
            results = new List<Select2Item>();
        }
        public List<Select2Item> results { get; set; }

    }


    public class Select2Item {
        public string id { get; set; }

        public string text { get; set; }

        public bool disabled { get; set; }
        public bool selected { get; set; }

    }
}
