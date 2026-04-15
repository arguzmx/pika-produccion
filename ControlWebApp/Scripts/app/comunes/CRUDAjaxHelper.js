var CRUD = {};
CRUD.enums = {};
CRUD.enums.Operacion = {};
CRUD.enums.Operacion.ninguna = "ninguna";
CRUD.enums.Operacion.adicion = "adicion";
CRUD.enums.Operacion.eliminacion = "eliminacion";
CRUD.enums.Operacion.edicion = "edicion";
CRUD.enums.Operacion.actualizacion = "actualizacion";
CRUD.enums.Operacion.anteponer = "anteponer";
CRUD.enums.Operacion.posponer = "posponer";
CRUD.enums.Operacion.moveralinicio = "moveralinicio";
CRUD.enums.Operacion.moveralfinal = "moveralfinal";

CRUD.enums.Resultado = {};
CRUD.enums.Resultado.ninguno = "ninguno";
CRUD.enums.Resultado.resultado_ok = "resultado_ok";
CRUD.enums.Resultado.resultado_advertencia = "resultado_advertencia";
CRUD.enums.Resultado.resultado_error = "resultado_error";
CRUD.enums.Resultado.resultado_advertencia_duplicado = "advertencia_duplicado";
CRUD.enums.Resultado.resultado_advertencia_inexistente = "advertencia_inexistente";

////Define las clases para intercambio del botón que realiza la petición
CRUD.SourceToggleClass = "btn-white";
CRUD.DestinationToggleClass = "btn-danger";


function ClienteCRUD(IDSubmitForma, ZonaHTML, EtiquetaTipoObjeto, CampoIdObjeto, CampoOperacion, BotonActualizacion) {
    this.EtiquetaTipoObjeto = EtiquetaTipoObjeto;
    this.CampoIdObjeto = CampoIdObjeto;
    this.CampoOperacion = CampoOperacion;
    this.IDSubmitForma = IDSubmitForma
    this.ZonaHTML = ZonaHTML;
    this.BotonActualizacion = BotonActualizacion;
    this.BotonActual = undefined;
    this.VisibilidadBotonUpdate(false);
}

ClienteCRUD.prototype.VisibilidadBotonUpdate = function (visible) {
    //console.log("visible: " + visible + "  btn: " + this.BotonActualizacion);
    //console.log("Zona_ " + this.ZonaHTML);

    if (visible) {
        //btnUpdate = $("#" + this.ZonaHTML + " #" + this.BotonActualizacion);
        $("#" + this.ZonaHTML + " #" + this.BotonActualizacion).show();
    } else {
        $("#" + this.ZonaHTML + " #" + this.BotonActualizacion).hide();
    }

}

//Identifica la zona del DOM que contiene el formulario en edición
ClienteCRUD.prototype.ZonaHTML = "";
//Variable privada para dar seguimiento al botón qye ejecuta la operación
ClienteCRUD.prototype.BotonActual = "";
//Boton de actualización
ClienteCRUD.prototype.BotonActualizacion = "";
//Id de la forma que hace el POST del CRUD
ClienteCRUD.prototype.IDSubmitForma = "";
//Tipo de objeto en edición para fines de despliegue de alertas
ClienteCRUD.prototype.EtiquetaTipoObjeto = "";
//Campo que guarda el identificado único del objeto para CRUD
ClienteCRUD.prototype.CampoIdObjeto = "";
//Campo privado que almacena la operación a enviar al CRUD
ClienteCRUD.prototype.CampoOperacion = "";
//Bandera que impide la ejecución concurrente de otras opciones de CRUD
ClienteCRUD.prototype.Ejecutando = false;

//Prototipo que contiene el cídgo a ejecutar despues de un POST exitoso
ClienteCRUD.prototype.RecargaContenidoEnlazado = function () {
}

//Funciones de apoyo a la notifición
{
    ClienteCRUD.prototype.getTituloNotificacion = function (resultado) {
        var msg = "";
        switch (resultado) {
            case CRUD.enums.Resultado.ninguno:
                msg = "";
                break;

            case CRUD.enums.Resultado.resultado_ok:
                msg = "Finalizado";
                break

            case CRUD.enums.Resultado.resultado_advertencia:
                msg = "Advertencia";
                break;

            case CRUD.enums.Resultado.resultado_advertencia_inexistente:
                msg = "Advertencia";

                break;

            case CRUD.enums.Resultado.resultado_advertencia_duplicado:
                msg = "Advertencia";

                break

            case CRUD.enums.Resultado.resultado_error:
                msg = "Error";
                break
        }

        return msg;
    }


    ClienteCRUD.prototype.getTipoNotificacion = function (resultado) {
        var msg = "";
        switch (resultado) {
            case CRUD.enums.Resultado.ninguno:
                msg = "info";
                break;

            case CRUD.enums.Resultado.resultado_ok:
                msg = "success";
                break

            case CRUD.enums.Resultado.resultado_advertencia:
                msg = "warning";
                break;

            case CRUD.enums.Resultado.resultado_advertencia_inexistente:
                msg = "warning";

                break;

            case CRUD.enums.Resultado.resultado_advertencia_duplicado:
                msg = "warning";

                break

            case CRUD.enums.Resultado.resultado_error:
                msg = "error";
                break
        }

        return msg;
    }


    ClienteCRUD.prototype.getNotificationMesg = function (objeto, operacion, resultado, error) {
        var msg;

        switch (resultado) {
            case CRUD.enums.Resultado.ninguno:
                msg = "";
                break;

            case CRUD.enums.Resultado.resultado_ok:
                msg = "El " + objeto;
                switch (operacion) {
                    case CRUD.enums.Operacion.ninguno:
                        msg = "";
                        break;

                    case CRUD.enums.Operacion.adicion:
                        msg = msg + " ha sido adicionado"
                        break;

                    case CRUD.enums.Operacion.eliminacion:
                        msg = msg + " ha sido eliminado"
                        break;

                    case CRUD.enums.Operacion.edicion:
                        msg = "";
                        break;


                    case CRUD.enums.Operacion.actualizacion:
                        msg = msg + " ha sido actualizado"
                        break;

                    case CRUD.enums.Operacion.anteponer:
                        msg = msg + " ha sido movido"
                        break;

                    case CRUD.enums.Operacion.posponer:
                        msg = msg + " ha sido movido"
                        break;

                    case CRUD.enums.Operacion.moveralfinal:
                        msg = msg + " ha sido movido"
                        break;

                    case CRUD.enums.Operacion.moveralinicio:
                        msg = msg + " ha sido movido"
                        break;

                    default:
                        msg = msg + " ha sido realizado"
                        break;


                }
                break;

            case CRUD.enums.Resultado.resultado_advertencia:
                msg = "El " + objeto;
                switch (operacion) {
                    case CRUD.enums.Operacion.ninguno:

                        msg = "";
                        break;

                    case CRUD.enums.Operacion.adicion:
                        msg = msg + " no pudo adicionarse debido a " + error
                        break;

                    case CRUD.enums.Operacion.eliminacion:
                        msg = msg + " no pudo eliminarse debido a " + error
                        break;

                    case CRUD.enums.Operacion.edicion:
                        msg = msg + " no pudo editarse debido a " + error
                        break;


                    case CRUD.enums.Operacion.actualizacion:
                        msg = msg + " no pudo actualizarse debido a " + error
                        break;
                }
                break;

            case CRUD.enums.Resultado.resultado_advertencia_inexistente:
                msg = "El " + objeto + " no se encuentra registrado";


                break;

            case CRUD.enums.Resultado.resultado_advertencia_duplicado:
                msg = "El " + objeto + " ya existe y no puede duplicarse";
                break;


            case CRUD.enums.Resultado.resultado_error:
                msg = "El " + objeto;
                switch (operacion) {
                    case CRUD.enums.Operacion.ninguno:
                        msg = "";
                        break;

                    case CRUD.enums.Operacion.adicion:
                        msg = msg + " no pudo adicionarse debido a " + error
                        break;

                    case CRUD.enums.Operacion.eliminacion:
                        msg = msg + " no pudo eliminarse debido a " + error
                        break;

                    case CRUD.enums.Operacion.edicion:
                        msg = msg + " no pudo editarse debido a " + error
                        break;


                    case CRUD.enums.Operacion.actualizacion:
                        msg = msg + " no pudo actualizarse debido a " + error
                        break;

                    case CRUD.enums.Operacion.anteponer:
                        msg = msg + " no pudo moverse debido a " + error
                        break;

                    case CRUD.enums.Operacion.posponer:
                        msg = msg + " no pudo moverse debido a " + error
                        break;

                    case CRUD.enums.Operacion.moveralinicio:
                        msg = msg + " no pudo moverse debido a " + error
                        break;

                    case CRUD.enums.Operacion.moveralfinal:
                        msg = msg + " no pudo moverse debido a " + error
                        break;
                }
                break;

        }


        return msg;
    }

    ClienteCRUD.prototype.showToast = function (msg, title, type) {

        //Type : success, info, warning, error

        var shortCutFunction = type;
        var showDuration = 200;
        var hideDuration = 200;
        var timeOut = 3000;
        var extendedTimeOut = 1000;
        var showEasing = 'swing';
        var hideEasing = 'linear';
        var showMethod = 'fadeIn';
        var hideMethod = 'fadeOut';
        //var toastIndex = toastCount++;
        toastr.options = {
            closeButton: true,
            debug: false,
            progressBar: false,
            positionClass: 'toast-bottom-right',
            onclick: null
        };


        toastr.options.showDuration = showDuration;
        toastr.options.hideDuration = hideDuration;
        toastr.options.timeOut = timeOut;
        toastr.options.extendedTimeOut = extendedTimeOut;
        toastr.options.showEasing = showEasing;
        toastr.options.hideEasing = hideEasing;
        toastr.options.showMethod = showMethod;
        toastr.options.hideMethod = hideMethod;




        var $toast = toastr[shortCutFunction](msg, title); // Wire up an event handler to a button in the toast, if it exists

        if ($toast.find('#okBtn').length) {
            $toast.delegate('#okBtn', 'click', function () {
                //alert('you clicked me. i was toast #' + toastIndex + '. goodbye!');
                $toast.remove();
            });
        }
        if ($toast.find('#surpriseBtn').length) {
            $toast.delegate('#surpriseBtn', 'click', function () {
                //alert('Surprise! you clicked me. i was toast #' + toastIndex + '. You could perform an action here.');
            });
        }
    }

}


//
{
    ClienteCRUD.prototype.RuteadorBotones = function (element, operacion) {

        console.log(element);
        console.log(operacion);

        switch (operacion) {
            case CRUD.enums.Operacion.adicion:
                this.add(element);
                break;

            case CRUD.enums.Operacion.eliminacion:
                this.delete(element);
                break;

            case CRUD.enums.Operacion.edicion:
                this.edit(element);
                break;

            case CRUD.enums.Operacion.actualizacion:
                this.update(element);
                break;

            case CRUD.enums.Operacion.anteponer:
                this.anteponer(element);
                break;

            case CRUD.enums.Operacion.posponer:
                this.posponer(element);
                break;

            case CRUD.enums.Operacion.moveralinicio:
                this.moveralinicio(element);
                break;

            case CRUD.enums.Operacion.moveralfinal:
                this.moveralfinal(element);
                break;

        }
    }


    ClienteCRUD.prototype.AlertaSinSeleccion = function () {
        this.showToast("Debe selecionar un elemento <b><u>" + this.EtiquetaTipoObjeto + "</u></b> de la lista", "Advertencia", "warning");
    }

    ClienteCRUD.prototype.LockUI = function (zoneid, laddaid) {
        //$("#" + AjaxUIForm.WaitDiv).show();
        this.Ejecutando = true;
        $('#' + zoneid + ' #' + laddaid).toggleClass(CRUD.DestinationToggleClass, CRUD.SourceToggleClass);
        $('#' + zoneid + ' #' + laddaid).ladda();
        $('#' + zoneid + ' #' + laddaid).ladda('start');
        //$("#" + zoneid).fadeTo("slow", 0.2, function () { });
    }


    ClienteCRUD.prototype.unlockUI = function (zoneid, laddaid) {
        console.log("end");
        console.log(zoneid);
        console.log(laddaid);
        this.Ejecutando = false;
        $('#' + zoneid + ' #' + laddaid).toggleClass(CRUD.DestinationToggleClass, CRUD.SourceToggleClass);
        $('#' + zoneid + ' #' + laddaid).ladda('stop');
        //$("#" + zoneid).fadeTo("slow", 1, function () {});
    }
}



//protipo de enlace para las funciones CRUD
{
    ClienteCRUD.prototype.add = function (element) {
        console.log("add");
        this.VisibilidadBotonUpdate(false);
        if (this.Ejecutando == true) { return false; }
        this.BotonActual = $(element).attr("id");
        this.LockUI(this.ZonaHTML, this.BotonActual);
        console.log('form#' + this.IDSubmitForma + " #" + this.CampoOperacion);
        $('form#' + this.IDSubmitForma + " #" + this.CampoOperacion).val(CRUD.enums.Operacion.adicion);

        $('form#' + this.IDSubmitForma).submit();
    };

    ClienteCRUD.prototype.delete = function (element) { };


    ClienteCRUD.prototype.doDelete = function () {
        this.VisibilidadBotonUpdate(false);
        this.LockUI(this.ZonaHTML, this.BotonActual);
        $('form#' + this.IDSubmitForma + " #" + this.CampoOperacion).val(CRUD.enums.Operacion.eliminacion);
        $('form#' + this.IDSubmitForma).submit();
    };


    ClienteCRUD.prototype.edit = function (element) {
        console.log("#"+ this.BotonActualizacion);
        this.VisibilidadBotonUpdate(false);
        if (this.Ejecutando == true) { return false; }
        if (this.IdEnEdicion() == 0) {
            this.AlertaSinSeleccion();
            return false;
        }
        this.BotonActual = $(element).attr("id");
        this.LockUI(this.ZonaHTML, this.BotonActual);
        $('form#' + this.IDSubmitForma + " #" + this.CampoOperacion).val(CRUD.enums.Operacion.edicion);
        $('form#' + this.IDSubmitForma).submit();
    };

    ClienteCRUD.prototype.update = function (element) {
        if (this.Ejecutando == true) { return false; }
        if (this.IdEnEdicion() == 0) {
            this.AlertaSinSeleccion();
            return false;
        }
        this.BotonActual = $(element).attr("id");
        this.LockUI(this.ZonaHTML, this.BotonActual);
        $('form#' + this.IDSubmitForma + " #" + this.CampoOperacion).val(CRUD.enums.Operacion.actualizacion);
        $('form#' + this.IDSubmitForma).submit();
    };


    ClienteCRUD.prototype.anteponer = function (element) {
        this.VisibilidadBotonUpdate(false);
        if (this.Ejecutando == true) { return false; }
        if (this.IdEnEdicion() == 0) {
            this.AlertaSinSeleccion();
            return false;
        }
        this.BotonActual = $(element).attr("id");
        this.LockUI(this.ZonaHTML, this.BotonActual);
        $('form#' + this.IDSubmitForma + " #" + this.CampoOperacion).val(CRUD.enums.Operacion.anteponer);
        $('form#' + this.IDSubmitForma).submit();
    };

    ClienteCRUD.prototype.posponer = function (element) {
        this.VisibilidadBotonUpdate(false);
        if (this.Ejecutando == true) { return false; }
        if (this.IdEnEdicion() == 0) {
            this.AlertaSinSeleccion();
            return false;
        }
        this.BotonActual = $(element).attr("id");
        this.LockUI(this.ZonaHTML, this.BotonActual);
        $('form#' + this.IDSubmitForma + " #" + this.CampoOperacion).val(CRUD.enums.Operacion.posponer);
        $('form#' + this.IDSubmitForma).submit();
    };


    ClienteCRUD.prototype.moveralinicio = function (element) {
        this.VisibilidadBotonUpdate(false);
        if (this.Ejecutando == true) { return false; }
        if (this.IdEnEdicion() == 0) {
            this.AlertaSinSeleccion();
            return false;
        }
        this.BotonActual = $(element).attr("id");
        this.LockUI(this.ZonaHTML, this.BotonActual);
        $('form#' + this.IDSubmitForma + " #" + this.CampoOperacion).val(CRUD.enums.Operacion.moveralinicio);
        $('form#' + this.IDSubmitForma).submit();
    };

    ClienteCRUD.prototype.moveralfinal = function (element) {
        this.VisibilidadBotonUpdate(false);
        if (this.Ejecutando == true) { return false; }
        if (this.IdEnEdicion() == 0) {
            this.AlertaSinSeleccion();
            return false;
        }
        this.BotonActual = $(element).attr("id");
        this.LockUI(this.ZonaHTML, this.BotonActual);
        $('form#' + this.IDSubmitForma + " #" + this.CampoOperacion).val(CRUD.enums.Operacion.moveralfinal);
        $('form#' + this.IDSubmitForma).submit();
    };

    ClienteCRUD.prototype.IdEnEdicion = function () { };

}


//protipo de enlace para las funciones de Eventos AJAX
{


    ClienteCRUD.prototype.OnComplete = function (source) {
        console.log("-------------------------");
        console.log('form#' + source.IDSubmitForma + " #Resultado");
        console.log("REsultado: "+$('form#' + source.IDSubmitForma + " #Resultado").val());
        console.log($('form#' + source.IDSubmitForma + " #operacion").val());
        console.log($('form#' + source.IDSubmitForma + " #UltimoError").val());

        var Resultado = $('form#' + source.IDSubmitForma + " #Resultado").val();
        var operacion = $('form#' + source.IDSubmitForma + " #operacion").val();
        var UltimoError = $('form#' + source.IDSubmitForma + " #UltimoError").val();
        var titulo = source.getTituloNotificacion(Resultado);
        var tipo = source.getTipoNotificacion(Resultado);
        var mensaje = source.getNotificationMesg(source.EtiquetaTipoObjeto, operacion, Resultado, UltimoError);

        if (mensaje != undefined) {
            if (mensaje != "") {
                source.showToast(mensaje, titulo, tipo);
            }
        }

        if (Resultado == CRUD.enums.Resultado.resultado_ok) {
            if ((operacion == CRUD.enums.Operacion.adicion) ||
                (operacion == CRUD.enums.Operacion.actualizacion) ||
                (operacion == CRUD.enums.Operacion.anteponer) ||
                (operacion == CRUD.enums.Operacion.posponer) ||
                (operacion == CRUD.enums.Operacion.moveralfinal) ||
                (operacion == CRUD.enums.Operacion.moveralinicio) ||
                (operacion == CRUD.enums.Operacion.eliminacion)) {
                this.VisibilidadBotonUpdate(false);
                source.RecargaContenidoEnlazado();
            }

            if ((operacion == CRUD.enums.Operacion.edicion)) {
                this.VisibilidadBotonUpdate(true);
            }

        }

        source.unlockUI(source.ZonaHTML, source.BotonActual);
    }

    ClienteCRUD.prototype.OnBegin = function (source) {

    };

    ClienteCRUD.prototype.OnFailure = function (source) {
        source.showToast("Ha ocurrido un error al realizar la operación", "Error", "error");
        source.unlockUI(source.ZonaHTML, source.BotonActual);
    };

    ClienteCRUD.prototype.OnSuccess = function (source) {

    };


}

