using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.API.dtos
{
    public class DTOExpediente
    {
        public int IdExpediente { get; set; }
        public string CodigoInterno { get; set; }

        public int Estado { get; set; }

        public bool RevisadoQA { get; set; }

        public int ConteoArchivos { get; set; }
    }
}
