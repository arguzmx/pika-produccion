using ControlUtil.log;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;

namespace Angle.Models
{
    public static class ProcesoDigitalizacion
    {
        private static List<Lote> lotes;

        private static List<EtapaProceso> etapas;

        private static List<Empleado> empleados;

        public static string version;

        static ProcesoDigitalizacion()
        {
            ProcesoDigitalizacion.version = "2.1.4";
        }

        public static List<Empleado> obtieneEmpleados()
        {
            if (ProcesoDigitalizacion.empleados == null)
            {
            }
            ProcesoDigitalizacion.empleados = (
                from o in (new ARGUZCTLEntities()).Empleado
                select o).ToList<Empleado>();
            return ProcesoDigitalizacion.empleados;
        }

        public static List<Empleado> obtieneEmpleados(string IdProyecto)
        {
            if (ProcesoDigitalizacion.empleados == null)
            {
            }
            string str = string.Concat("select * from Empleado where IdEmpleado in (select distinct IdEmpleado from RolEmpleado where IdProyecto = '", IdProyecto, "' )");
            FileLog.Log("ObtieneEmpleadosProyecto: ");
            return (new ARGUZCTLEntities()).Database.SqlQuery<Empleado>(str, new object[] { new SqlParameter("", "") }).ToList<Empleado>();
        }

        public static EtapaProceso obtieneEtapaInicialCaja(string IdTipoLote)
        {
            if (ProcesoDigitalizacion.etapas == null)
            {
            }
            ProcesoDigitalizacion.etapas = (
                from o in (new ARGUZCTLEntities()).EtapaProceso
                where o.IdTipoLote == IdTipoLote && !o.Elminada
                select o).ToList<EtapaProceso>();
            EtapaProceso etapaProceso = ProcesoDigitalizacion.etapas.Find((EtapaProceso x) => (x.TipoObjetoAplicable != 0 ? false : x.Estado == 0));
            return etapaProceso;
        }

        public static List<EtapaProceso> obtieneEtapas()
        {
            if (ProcesoDigitalizacion.etapas == null)
            {
            }
            ProcesoDigitalizacion.etapas = (
                from o in (new ARGUZCTLEntities()).EtapaProceso
                where !o.Elminada
                orderby o.Indice
                select o).ToList<EtapaProceso>();
            return ProcesoDigitalizacion.etapas;
        }

        public static List<EtapaProceso> obtieneEtapasPorTipoLote(string IdTipoLote)
        {
            if (ProcesoDigitalizacion.etapas == null)
            {
            }
            ProcesoDigitalizacion.etapas = (
                from o in (new ARGUZCTLEntities()).EtapaProceso
                where o.IdTipoLote == IdTipoLote && !o.Elminada
                orderby o.Indice
                select o).ToList<EtapaProceso>();
            return ProcesoDigitalizacion.etapas;
        }

        public static List<Lote> obtieneLotes(string IdTipoLote)
        {
            List<Lote> list = (
                from o in (new ARGUZCTLEntities()).Lote
                where o.IdTipoLote == IdTipoLote
                orderby o.FechaCreacion descending
                select o).ToList<Lote>();
            return list;
        }
    }
}