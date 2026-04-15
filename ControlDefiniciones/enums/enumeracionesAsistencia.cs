using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlDefiniciones.enums
{
    public enum TipoAsistencia {
        Ingreso=1, intermedio=5 , salida=10
    }

    public enum ResultadoAsistencia
    {
        exito = 1,
        entrada = 5,
        retardo = 10,
        diaNoLaboral = 11,
        intermedioSalida = 15,
        intermedioVuelta = 16,
        salida = 20,
        noSalida = 25,
        invalido = 30,
        sinHorario = 31,
        masDeUnSitio = 35,
        error = 40,
        registroPrevio = 45,
        sin_sitio = 50,
        sin_rol = 51,
        multiples_roles = 52,
        sin_turno = 53,
        registro_existente = 100
    }

    public enum ResultadoReportes {
        exito = 1, datosVacios = 5,  fechasInvalidas = 10, error = 15

    }


    public enum ResultadoOperacionBase {
       ninguno=0, exito=1, duplicado=10, inexistente=20, datos_incorrectos=30, error_aplicacion=500
    }

}
