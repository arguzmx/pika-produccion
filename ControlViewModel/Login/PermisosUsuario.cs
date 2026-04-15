using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Login
{

    public class PermisosAcceso
    {
        public const char Read = 'R';
        public const char Write = 'W';
        public const char Delete = 'D';
        public const char Admin = 'A';

        public string IdModuloSistema { get; set; }
        public bool Administrar { get; set; }
        public bool Eliminacion { get; set; }
        public bool Escritura { get; set; }
        public bool Lectura { get; set; }
        public string IdProyecto { get; set; }

        public string ToStringVal() {
            string resp = "";

            resp = resp + ((this.Administrar) ? "A" : "");
            resp = resp + ((this.Escritura) ? "W" : "");
            resp = resp + ((this.Eliminacion) ? "D" : "");
            resp = resp + ((this.Lectura) ? "R" : "");

            return resp;
        }

    }
}
