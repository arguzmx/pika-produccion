using AgenteProcesamiento.RemotoAgente;
using ProcesadorPika.Modelo;
using ProcesadorPika.pika.api;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProcesadorPika.Servicios
{
    public static class AppCache
    {
        public static List<Dupla> Proyectos;

        public static List<Dupla> Etapas;
        public static string CurrentToken;

        public static UIConfig UIConfig;
 
        // .-------------------

        public static string  UltimoProyecto { get; set; }
        public static string  UltimaEtapa { get; set; }

        public static string UltimoTipoLote { get; set; }
        public static int UltimoLote { get; set; }


        public static List<ListaDuplas> Lotes;

        public static string UserName;

        public static string UserPass;

        public static EmpleadoProyecto EmpleadoSesion;

        public static List<DuplaKiosko> EmpleadoProyectos;

        public static List<ListaDuplas> LotesQA;

    }
}
