using ControlDefiniciones.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Login
{
    public class RespuestaLogin
    {
        public RespuestaLogin() {
            IsAdmin = false;
            Resultado = ResultadoLogin.ninguno;
            Nombre = "";
            UsuarioId = "";
            IdUnico = "";
        }

        public string UsuarioId { get; set; }
        public string IdUnico { get; set; }

        public string Nombre { get; set; }

        public bool IsAdmin { get; set; }

        public ResultadoLogin Resultado { get; set; }

        public List<PermisosAcceso> Permisos { get; set; }

    }
}
