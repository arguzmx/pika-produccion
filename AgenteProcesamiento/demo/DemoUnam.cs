using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgenteProcesamiento.demo
{
    public static class DemoUnam
    {
        public static List<wsagente.ExpedienteProceso> obtieneExpedientesProceso() {
            List<wsagente.ExpedienteProceso> lista = new List<wsagente.ExpedienteProceso>();

            lista.Add(new wsagente.ExpedienteProceso()
            {
                idcaja = 1906, estado =0, indice =14, lote = "Lote 001 - Tesis UNAM 2017",
                idmetaproduccion =11, idexpediente = 57626, ciexpediente = "0020189", cicaja = "C031"

            });

            lista.Add(new wsagente.ExpedienteProceso()
            {
                idcaja = 1906,
                estado = 0,
                indice = 15,
                lote = "Lote 001 - Tesis UNAM 2017",
                idmetaproduccion = 11,
                idexpediente = 57627,
                ciexpediente = "0020190",
                cicaja = "C031"

            });


         
            return lista;
        }

    }
}
