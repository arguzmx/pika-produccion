using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlDefiniciones.enums
{

    
    public enum TipoEntradaCosto
    {
        SinClasificar = 0,   CatalogoCosto=1
    }

    public enum TipoDestinatarioPermiso {
        empleado=1, rol=2
    }

    public enum TipoPermiso {
        ModuloSistema = 1, EtapaProceso = 2
    }
    public enum EstadoFinalizacion
    {
        ninguno = -1, finalizado = 0, caja_invalida = 11, empelado_inexistente = 13, caja_novalida_empleado=14,  error_sistema=20
    }

    public enum EstadoAsignacion {
        asignada=0, en_uso=2, sin_empleado=10, caja_invalida=11, empleado_actividad_actual=12, empelado_inexistente=13, ejecucion_no_disponible=20
    }

    public enum EstadoEjecucionProceso
    {
        nuevo = 0, en_ejecucion = 10, pausa=20, ejecutado_ok =100, ejecutaodo_error = 101
    }

    public enum DireccionVariableProceso {
        entrada=0, salida=1
    }

    public enum EstadoAsignacionProceso
    {
        sin_asignar = 0, asignado = 1
    }

    public enum EstadoLote {
        listo=0, captura_orden_servicio=10, llenado_orden_servicio=11
    }

    public enum TipoMuestreo {
        automatico=0, manual=1
    }


    public enum TipoEstadoEtapaProceso
    {
      ninguno=0,   inicial = 10, intermedio = 50, final = 100
    }

    public enum TipoActorEtapaProceso
    {
        ninguno = 0, usuario=1, sistema=2, api=10
    }


    public enum TipoDato {
        Ninguno=0, Entero=1, Decimal=2, Texto=3, Booleano=4, Fecha=5, Hora=6, FechaHora=7
    }

    public enum TipoEtapaProceso {
        ejecucion_manual=0, carga_laserfiche=10, decision_manual=15, muestreo_manual=20, muestreo_automatico=21
    }


    public enum EstadoUsuario {
        inactivo=0, activo=1, eliminado=10
    }


    public enum Genero {
        masculino=1, femenino=2
    }

    public enum EstadoCivil {
        solterx = 1, comprometidx = 2, casadx = 3, divorciadx = 4, viudx = 5

    }

    public enum EstadoProcesamiento {
        abierto=0, cerrado=10, error =50, en_proceso=100, proceso_paralelo=110
    }


    
    public enum TipoEtapa
    {
        inicio = 0,
        intermedio = 1,
        fin = 10,
        reproceso = 11,
        error = 12
    }


    public enum TipoConsulta {
        pendientes = 1, enProceso = 2, conErrores = 3 , finalizadas = 4

    }
    public enum TipoObjetoEtapa {
        caja =0, expediente=1, documento=2
    }

    public enum TipoSeleccion {
        primera=0, cualquiera=1, ultima=2
    }

    public enum TipoEjecucion
    {
        manual = 0, automatica_agente = 1, cliente_pika=2, sin_ejecucion=10
    }


    public enum TipoRuta
    {
        digitalizacion = 0, copia_digitalizado= 1
    }

    public enum TipoMensajeSistema
    {
        m_info = 0, m_advertencia = 1, m_error=10
    }

    public enum TipoNota
    {
        creacion=0, adicional=1
    }

    public enum StatusProyecto {
        Abierto = 0, Cerrado = 10
    }

    public enum ResultadoLogin {
        ninguno = 0, no_existe = 1, resultado_ok = 2, datos_incorrectos = 4, sin_proyecto = 10,  error_proyecto = 11
    }

    public enum Operacion
    {
        ninguna = 0, adicion = 1, eliminacion = 2, adicionvarios = 3, edicion = 10, actualizacion = 11, anteponer = 20, posponer = 21, moveralinicio = 23, moveralfinal = 24
    }
    public class enumeraciones
    {
    }
}
