using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Operacion
{
    public class DefectoUITable
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Nombre { get; set; }
        public string TipoElemento { get; set; }
        public string Severidad { get; set; }
        public string Etapa { get; set; }
        public string Empleado { get; set; }
        public string Codigo { get; set; }
 
    }


    public class DefectosVM<T>:ListaUI<T>
    {

        private const string SQL = @"select hd.Id, hd.Fecha, d.Nombre, 
                                case 
	                                when d.Severidad=0 then 'Baja' 
	                                when d.Severidad=5 then 'Media' 
	                                when d.Severidad=10 then 'alta' 
	                                else  ''  
                                end  as Severidad,
                                case 
	                                when d.TipoElemento=0 then 'Caja' 
	                                when d.TipoElemento=1 then 'Expediente' 
	                                when d.TipoElemento=2 then 'Documento' 
	                                else  ''  
                                end  as TipoElemento, ep.Etapa, emp.Nombre + ' ' + emp.Apellidos  as Empleado,
                                hd.CodigoExterno as Codigo 
                                from HistorialDefectos hd
                                inner join DefectoEtapaLote d on hd.DefectoEtapaLoteId = d.Id
                                inner join EtapaProceso ep on ep.IdEtapaProceso = d.IdEtapaProceso  and ep.Elminada=0
                                inner join Empleado emp on hd.IdEmpleado = emp.IdEmpleado 
                                    ";

        public DefectosVM():base("Fecha", SQL, "(Nombre + Empleado + TipoElemento )") {


        }


    }
}
