var clienteCaja = new ClienteCRUD('formCaja', 'ZonaCajas', 'Caja', 'IdCaja', 'operacion', 'sinBoton');
var urlIndex = $("#linkIndex").prop('href');
var modalContainer = $("#contentModalOperacion");


clienteCaja.delete = function (element) {
    if (this.Ejecutando == true) { return false; }

    if (this.IdEnEdicion() == 0) {
        this.AlertaSinSeleccion();
    } else {
        this.BotonActual = $(element).attr("id");
        var CodigoInternoCaja = $("#" + this.ZonaHTML + " #" + this.CampoIdObjeto + " option:selected").text();

        swal({
            title: "¿Esta seguro?",
            text: "No será posible recuperar un elemento eliminado. \n\nCaja:\t\t" + CodigoInternoCaja,
            content: {
                element: "label",
                attributes: {
                    placeholder: "Type your password",
                    className: "text-danger",
                }
            },
            type: "warning",
            showCancelButton: true,
            confirmButtonColor: "#DD6B55",
            confirmButtonText: "Eliminar",
            cancelButtonText: "Cancelar",
            closeOnConfirm: true,
        },
            function (isConfirm) {
                if (isConfirm) {
                    clienteCaja.doDelete();
                }
            }
        );
    }
}

clienteCaja.IdEnEdicion = function () {
    var valor = $("#" + this.ZonaHTML + " #" + this.CampoIdObjeto + " option:selected").val();
    if (valor != undefined) {
        if (isNaN(valor)) {
            return 0;
        } else {
            return valor;
        }
    } else {
        return 0;
    }

}

clienteCaja.RecargaContenidoEnlazado = function () {
    loadCajas();
}

clienteCaja.OnSuccess = function () {
    var operacion = $("#" + clienteCaja.ZonaHTML + " #operacion").val();
    var resultado = $("#" + clienteCaja.ZonaHTML + " #Resultado").val();
}

$(document).ready(function () {
    $("#" + clienteCaja.ZonaHTML).on("click", "#btnAddCaja", function (event) {
        event.preventDefault();
        var form = serializeForm();
        var url = urlIndex + "/_FormaCaja?" + form;
        showModalOperacion(url, false);
    });

    $("#" + clienteCaja.ZonaHTML).on("click", "#btnEditCaja", function (evt) {
        evt.preventDefault();
        var IdCaja = clienteCaja.IdEnEdicion();
        var form = serializeForm();
        var url = urlIndex + "/_FormaCaja?IdCaja=" + IdCaja + "&" + form;
        showModalOperacion(url, false);
    })

    $("#" + clienteCaja.ZonaHTML).on("click", "#btnDeleteCaja", function (evt) {
        evt.preventDefault();
        var IdCaja = clienteCaja.IdEnEdicion();
        var form = serializeForm();
        var url = urlIndex + "/_FormaCaja?IdCaja=" + IdCaja + "&" + form;

        loadFormToDelete(url);
        clienteCaja.delete();
    })

    $("#" + clienteCaja.ZonaHTML).on("click", "#btnAddMultiplesCajas", function (evt) {
        evt.preventDefault();
        //var IdCaja = clienteCaja.IdEnEdicion();
        var form = serializeForm();
        var url = urlIndex + "/_FormaMultiplesCajas?" + form;
        showModalOperacion(url, false);
    });

    $("#" + clienteCaja.ZonaHTML).on('change', "#IdCaja", function (evt) {
        evt.preventDefault();
        clienteExpediente.RecargaContenidoEnlazado();
    });

    //$("#divListas").on('change', "#IdProyecto", function (evt) {
    //    evt.preventDefault();
    //    loadSitiosOrd();
    //});
    //$("#divListas").on('change', "#IdSitioLaboral", function (evt) {
    //    evt.preventDefault();
    //    loadTiposLoteOrd();
    //});
    $("#divListas").on('change', "#IdLote", function (evt) {
        evt.preventDefault();
        loadCajas();
    });


    $("#btnSolicitarCajas").on('click', function (evt) {
        evt.preventDefault();
        advertenciaLote(10);
    });

    $("#btnListoLote").on('click', function (evt) {
        evt.preventDefault();
        advertenciaLote(0);
    });
});

var showModalOperacion = function (url, large) {
    $("#modalCrud").appendTo("body").modal('show');
    modalContainer.html("");
    modalContainer.load(url);
    resizeModal(large);
}

var loadFormToDelete = function (url) {
    $("#modalCrud").appendTo("body").modal('hide');
    modalContainer.load(url);
}

function loadCajas() {
    var form = serializeForm();
    var url = urlIndex + "/ObtieneCajas?" + form;

    $.ajax({
        url: url,
        dataType: 'json',
        success: function (data) {
            if (data) {
                $("#" + clienteCaja.ZonaHTML + " #IdCaja").html(data);
                for (var i = 0; i < data.length; i++) {
                    $("#" + clienteCaja.ZonaHTML + " #IdCaja").append($('<option>', {
                        value: data[i].IdObjeto,
                        text: data[i].Nombre
                    }));
                }
                var firstOpt = $("#" + clienteCaja.ZonaHTML +  " #IdCaja option:eq(0)").val();
                $("#" + clienteCaja.ZonaHTML + " #IdCaja").val(firstOpt);
                loadExpedientes(firstOpt);
            }
        }
    });
}

var addCaja = function (evt) {
    evt.preventDefault();
    var url = urlIndex + "/_FormaCaja";
    $("#contentModalOperacion #operacion").val(CRUD.enums.Operacion.adicion);


    var form = $("#formCaja").serialize();

    $.ajax({
        type: "POST",
        url: url,
        data: form,
        success: function (data) {
            modalContainer.html(data);
            var resultado = $("#contentModalOperacion #Resultado").val();
            mostrarMensajeCaja(CRUD.enums.Operacion.adicion, resultado)
            if (resultado == CRUD.enums.Resultado.resultado_ok) {
                $("#modalCrud").modal("hide");
                clienteCaja.RecargaContenidoEnlazado();
            }
        }
    });
}

var addMultiplesCajas = function (evt) {
    evt.preventDefault();
    var url = urlIndex + "/_FormaMultiplesCajas";
    $("#contentModalOperacion #operacion").val("adicionvarios");

    var form = $("#formMultiplesCajas").serialize();

    $.ajax({
        type: "POST",
        url: url,
        data: form,
        success: function (data) {
            modalContainer.html(data);
            var resultado = $("#contentModalOperacion #Resultado").val();
            mostrarMensajeCaja("adicionvarios", resultado)
            if (resultado == CRUD.enums.Resultado.resultado_ok) {
                $("#modalCrud").modal("hide");
                clienteCaja.RecargaContenidoEnlazado();
            }
        }
    });
}

var updateCaja = function (evt) {
    evt.preventDefault();
    var url = urlIndex + "/_FormaCaja";
    $("#contentModalOperacion #operacion").val(CRUD.enums.Operacion.actualizacion);

    var form = $("#formCaja").serialize();

    $.ajax({
        type: "POST",
        url: url,
        data: form,
        success: function (data) {
            modalContainer.html(data);
            var resultado = $("#contentModalOperacion #Resultado").val();
            mostrarMensajeCaja(CRUD.enums.Operacion.actualizacion, resultado)
            if (resultado == CRUD.enums.Resultado.resultado_ok) {
                $("#modalCrud").modal("hide");
            }
        }
    });
}

var serializeForm = function () {
    var formSerialized = "";
    formSerialized = $("#formOperacion").serialize();
    
    return formSerialized;
}

var mostrarMensajeCaja = function (operacion, resultado) {
    var error = $("#contentModalOperacion #UltimoError").val();
    var resError = "La " + clienteCaja.EtiquetaTipoObjeto + " no se ha podido añadir debido a ";
    console.log("Resultado: " + resultado);
    console.log("Operacion: " + operacion);
    switch (resultado) {
        case CRUD.enums.Resultado.resultado_ok:
            switch (operacion) {
                case CRUD.enums.Operacion.adicion:
                    clienteCaja.showToast("La " + clienteCaja.EtiquetaTipoObjeto + " ha sido añadida", "Finalizado", "success");
                    break;
                case CRUD.enums.Operacion.actualizacion:
                    clienteCaja.showToast("La " + clienteCaja.EtiquetaTipoObjeto + " ha sido actualizada", "Finalizado", "success");
                    break;
                case CRUD.enums.Operacion.eliminacion:
                    clienteCaja.showToast("La " + clienteCaja.EtiquetaTipoObjeto +  " ha sido eliminada", "Finalizado", "success");
                    break;
                case "adicionvarios":
                    clienteCaja.showToast("Las " + clienteCaja.EtiquetaTipoObjeto + "s han sido añadidas", "Finalizado", "success");
                    if (error) {
                        clienteExpediente.showToast("." + error, "Advertencia", "warning");
                    }
                    break;
            }
            break;
        case CRUD.enums.Resultado.resultado_advertencia:
            clienteCaja.showToast(resError + error, "Advertencia", "warning");
            break;
        case CRUD.enums.Resultado.resultado_error:
            clienteCaja.showToast(resError + error, "Error", "error");
            break;
        case CRUD.enums.Resultado.resultado_advertencia_duplicado:
            clienteCaja.showToast(resError + " el código interno ya está registrado.", "Advertencia", "warning");
            break;
        case CRUD.enums.Resultado.resultado_advertencia_inexistente:
            clienteCaja.showToast(resError + " no se ha encontrado la caja.", "Advertencia", "warning");
            break;
        default:
    }
}

var resizeModal = function (large) {
    if (large) {
        $("#divModalSize").addClass("modal-lg");
    } else {
        $("#divModalSize").removeClass("modal-lg");
    }

}

//Load Sitios y Tipos Lote

function loadSitiosOrd() {
    var form = serializeForm();
    var url = urlIndex + "/ObtieneSitios?" + form;

    $.ajax({
        url: url,
        dataType: 'json',
        success: function (data) {
            console.log(data);
            if (data) {
                $("#divListas #IdSitioLaboral").html(data);
                for (var i = 0; i < data.length; i++) {
                    $("#divListas #IdSitioLaboral").append($('<option></option>', {
                        value: data[i].IdObjeto,
                        text: data[i].Nombre
                    }));
                }
                var firstOpt = $("#divListas #IdSitioLaboral option:eq(0)").val();
                console.log("f: "+firstOpt);
                $("#divListas #IdSitioLaboral").val(firstOpt);
                loadTiposLoteOrd();
            }
        }
    });
}

function loadTiposLoteOrd() {
    var form = serializeForm();
    var url = urlIndex + "/ObtieneTiposLote?" + form;

    $.ajax({
        url: url,
        dataType: 'json',
        success: function (data) {
            if (data) {
                $("#divListas #IdTipoLote").html(data);
                for (var i = 0; i < data.length; i++) {
                    $("#divListas #IdTipoLote").append($('<option>', {
                        value: data[i].IdObjeto,
                        text: data[i].Nombre
                    }));
                }
                var firstOpt = $("#divListas #IdTipoLote option:eq(0)").val();
                $("#divListas #IdTipoLote").val(firstOpt);
                loadCajas();
            }
        }
    });
}

//Load Sitios y Tipos Lote


//LOTES

var advertenciaLote = function (estado) {


    if (!IdLote) {
        clienteCajaPrecarga.showToast("Seleccione un lote", "Advertencia", "warning");
    } else {
        var nombreLote = $("#divListas #IdLote option:selected").text();


        swal({
            title: "¿Esta seguro?",
            text: "\n\nLote:\t\t " + nombreLote,
            content: {
                element: "label",
                attributes: {
                    placeholder: "Type your password",
                    className: "text-danger",
                }
            },
            type: "warning",
            showCancelButton: true,
            confirmButtonColor: "#04B45F",
            confirmButtonText: "Continuar",
            cancelButtonText: "Cancelar",
            closeOnConfirm: true,
        },
            function (isConfirm) {
                if (isConfirm) {
                    if (estado == 11) {
                        llenarLote();
                    }
                    if (estado == 10) {
                        capturarLote();
                    }
                    if (estado == 0) {
                        finalizarLote();
                    }

                }
            }
        );
    }
}

var llenarLote = function () {
    //evt.preventDefault();
    var url = urlIndex + "/CambiarEstadoLote";
    //var IdLote = $("#divListas #IdLote option:selected").val();
    var estado = "llenado_orden_servicio";

    var form = serializeFormPrecarga() + "&estado=" + estado;

    $.ajax({
        type: "POST",
        url: url,
        data: form,
        success: function (data) {
            console.log("Resultado: " + data);
            var result = data.split('|');
            if (result[0] == "resultado_ok") {
                clienteCaja.showToast("Finalizado con éxito", "Finalizado", "success");
                loadLotesOrd("captura_orden_servicio");
            } else {
                clienteCaja.showToast("Ha ocurrido un error, intente de nuevo más tarde", "Advertencia", "warning");
            }
        }
    });
}
var finalizarLote = function () {
    //evt.preventDefault();
    var url = urlIndex + "/CambiarEstadoLote";
    //var IdLote = $("#divListas #IdLote option:selected").val();
    var estado = "listo";


    var form = serializeForm() + "&estado=" + estado;

    $.ajax({
        type: "POST",
        url: url,
        data: form,
        success: function (data) {
            console.log("Resultado: " + data);
            var result = data.split('|');
            if (result[0] == "resultado_ok") {
                clienteCaja.showToast("Finalizado con éxito", "Finalizado", "success");
                loadLotesOrd("llenado_orden_servicio");
            } else {
                clienteCaja.showToast("Ha ocurrido un error, intente de nuevo más tarde", "Advertencia", "warning");
            }
        }
    });
}

function loadLotesOrd(estado) {
    var url = urlIndex + "/ObtieneLotes?estado=" + estado;

    $.ajax({
        url: url,
        dataType: 'json',
        success: function (data) {
            if (data) {
                $("#divListas #IdLote").html(data);
                for (var i = 0; i < data.length; i++) {
                    $("#divListas #IdLote").append($('<option>', {
                        value: data[i].IdObjeto,
                        text: data[i].Nombre
                    }));
                }
                var firstOpt = $("#divListas #IdLote option:eq(0)").val();
                $("#divListas #IdLote").val(firstOpt);
            }
        }
    });
}