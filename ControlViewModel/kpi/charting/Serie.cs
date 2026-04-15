using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.kpi.charting
{
    public class Serie<T>
    {

        public Serie()
        {
            data = new List<T>();
        }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        /// <summary>
        /// color or number
        /// </summary>
        public string color { get; set; }

        /// <summary>
        /// rawdata
        /// </summary>
        public List<T> data { get; set; }

        /// <summary>
        /// Etqieueta de la serie
        /// </summary>
        public string Label { get; set; }

    }
}
