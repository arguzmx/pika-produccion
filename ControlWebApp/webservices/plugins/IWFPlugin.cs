using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Angle.webservices.plugins
{


    public enum DisponibilidadEjecucion
    {
        NoDisponible=0, Disponible=1 
    }

    
    public interface IWFPlugin
    {

        string Id { get; set; }

        DisponibilidadEjecucion Disponible();

    }
}
