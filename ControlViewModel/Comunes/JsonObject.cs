using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Comunes
{
    public class JsonObject
    {
        public string IdObjeto { get; set; }
        public string Nombre { get; set; }

        /// <summary>
        /// 1 Horario
        /// 2 Turno
        /// </summary>
        public short Tipo { get; set; }

        public JsonObject() { }

        /// <summary>
        ///  Tipo: 1 Horario, 2 Turno
        /// </summary>
        public JsonObject(string id, string nombre, short tipo)
        {
            this.IdObjeto = id;
            this.Nombre = nombre;
            this.Tipo = tipo;
        }


    }
}
