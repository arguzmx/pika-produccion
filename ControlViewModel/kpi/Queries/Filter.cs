using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.kpi.Queries
{
    public class RulesFilter
    {
        public RulesFilter() {
            rules = new List<FieldRule>();
        }

        public string groupOp { get; set; }

        public List<FieldRule> rules { get; set; }

    }
}
