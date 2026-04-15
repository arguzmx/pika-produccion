var clienteCajaPrecarga = new ClienteCRUD('formCaja', 'ZonaCajasPrecarga', 'Caja', 'IdCaja', 'operacion', 'sinBoton');
var urlIndex = $("#linkIndex").prop('href');
var modalContainer = $("#contentModalOperacionPrecarga");


clienteCajaPrecarga.delete = function () {
    if (this.Ejecutando == true) { return false; }

    if (this.IdEnEdicion() == 0) {
        this.AlertaSinSeleccion();
    } else {
        //this.BotonActual = $(element).attr("id");
        var IdCaja = clienteCajaPrecarga.IdEnEdicion();
        var CodigoInternoCaja = $("#tableCajasPrecarga #" + IdCaja + " td:first").html();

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
                    deleteCajaPrecarga();
                }
            }
        );
    }
}


clienteCajaPrecarga.IdEnEdicion = function () {
    var valor = $("#" + clienteCajaPrecarga.ZonaHTML + " #hdnIdCaja").val();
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

clienteCajaPrecarga.RecargaContenidoEnlazado = function () {
    loadCajasPrecarga();
}

clienteCajaPrecarga.OnSuccess = function () {
    var operacion = $("#" + clienteCajaPrecarga.ZonaHTML + " #operacion").val();
    var resultado = $("#" + clienteCajaPrecarga.ZonaHTML + " #Resultado").val();
}

$(document).ready(function () {
    bindTablaCajasPrecarga();

    $("#" + clienteCajaPrecarga.ZonaHTML).on("click", "#btnAddCaja", function (event) {
        event.preventDefault();
        var form = serializeFormPrecarga();
        var url = urlIndex + "/_FormaCaja?" + form;
        showModalOperacion(url, false);
    });

    $("#" + clienteCajaPrecarga.ZonaHTML).on("click", "#btnEditCaja", function (evt) {
        evt.preventDefault();
        var IdCaja = clienteCajaPrecarga.IdEnEdicion();
        if (IdCaja > 0) {
            var form = serializeFormPrecarga();
            var url = urlIndex + "/_FormaCaja?IdCaja=" + IdCaja + "&" + form;
            showModalOperacion(url, false);
        } else {
            clienteCajaPrecarga.AlertaSinSeleccion();
        }
    })

    $("#" + clienteCajaPrecarga.ZonaHTML).on("click", "#btnDeleteCaja", function (evt) {
        evt.preventDefault();
        var IdCaja = clienteCajaPrecarga.IdEnEdicion();
        var form = serializeFormPrecarga();
        var url = urlIndex + "/_FormaCaja?IdCaja=" + IdCaja + "&" + form;

        loadFormToDeletePrecarga(url);
        clienteCajaPrecarga.delete();
    })

    $("#" + clienteCajaPrecarga.ZonaHTML).on("click", "#btnAddMultiplesCajas", function (evt) {
        evt.preventDefault();
        //var IdCaja = clienteCajaPrecarga.IdEnEdicion();
        var form = serializeFormPrecarga();
        var url = urlIndex + "/_FormaMultiplesCajas?" + form;
        showModalOperacion(url, false);
    });

    $("#" + clienteCajaPrecarga.ZonaHTML).on('change', "#IdCaja", function (evt) {
        evt.preventDefault();
        clienteCajaPrecarga.RecargaContenidoEnlazado();
    });

    $("#divListasPrecarga").on('change', "#IdLote", function (evt) {
        evt.preventDefault();
        loadCajasPrecarga();
    });

    $("#btnFinalizarLote").on('click', function (evt) {
        evt.preventDefault();
        advertenciaLote(11);
    });



});

var showModalOperacion = function (url, large) {
    $("#modalCrud").appendTo("body").modal('show');
    modalContainer.html("");
    modalContainer.load(url);
    resizeModal(large);
}

var loadFormToDeletePrecarga = function (url) {
    $("#modalCrud").appendTo("body").modal('hide');
    modalContainer.load(url);
}

function loadCajasPrecarga() {

    var form = serializeFormPrecarga();
    var url = urlIndex + "/_ListaCajasPrecarga?" + form;
    console.log("Hola");
    $.ajax({
        url: url,
        dataType: 'html',
        success: function (data) {
            console.log("data: " + data);
            $("#divListaCajas").html(data);
            bindTablaCajasPrecarga();
        }
    });
}

bindTablaCajasPrecarga = function () {

    tablaPlantilla = $('#tableCajasPrecarga').DataTable({
        "paging": true,
        "searching": false,
        "pagingType": "numbers",
        "iDisplayLength": 10,
        "lengthMenu": [[5, 10, -1], [5, 10, "Todas"]],
        "language": {
            "url": "../Content/plugins/dataTables/i18n/spanish.json"
        },
        "order": [[0, "asc"]],
    });

    $('#tableCajasPrecarga tbody').on('click', 'tr', function () {
        if ($(this).hasClass('selected')) {
            $(this).removeClass('selected');
        }
        else {
            $('#tableCajasPrecarga tr.selected').removeClass('selected');
            $(this).addClass('selected');
        }
        var valor = $("#" + clienteCajaPrecarga.ZonaHTML + " #hdnIdCaja").val($(this).attr("id"));
    });

}

var addCaja = function (evt) {
    evt.preventDefault();
    var url = urlIndex + "/_FormaCaja";
    $("#contentModalOperacionPrecarga #operacion").val(CRUD.enums.Operacion.adicion);

    var form = $("#formCaja").serialize();

    $.ajax({
        type: "POST",
        url: url,
        data: form,
        success: function (data) {
            modalContainer.html(data);
            var resultado = $("#contentModalOperacionPrecarga #Resultado").val();
            mostrarMensajeCajaPrecarga(CRUD.enums.Operacion.adicion, resultado)
            if (resultado == CRUD.enums.Resultado.resultado_ok) {
                $("#modalCrud").modal("hide");
                clienteCajaPrecarga.RecargaContenidoEnlazado();
            }
        }
    });
}

var addMultiplesCajas = function (evt) {
    evt.preventDefault();
    var url = urlIndex + "/_FormaMultiplesCajas";
    $("#contentModalOperacionPrecarga #operacion").val("adicionvarios");

    var form = $("#formMultiplesCajas").serialize();

    $.ajax({
        type: "POST",
        url: url,
        data: form,
        success: function (data) {
            modalContainer.html(data);
            var resultado = $("#contentModalOperacionPrecarga #Resultado").val();
            mostrarMensajeCajaPrecarga("adicionvarios", resultado)
            if (resultado == CRUD.enums.Resultado.resultado_ok) {
                $("#modalCrud").modal("hide");
                clienteCajaPrecarga.RecargaContenidoEnlazado();
            }
        }
    });
}

var updateCaja = function (evt) {
    evt.preventDefault();
    var url = urlIndex + "/_FormaCaja";
    $("#contentModalOperacionPrecarga #operacion").val(CRUD.enums.Operacion.actualizacion);

    var form = $("#formCaja").serialize();

    $.ajax({
        type: "POST",
        url: url,
        data: form,
        success: function (data) {
            modalContainer.html(data);
            var resultado = $("#contentModalOperacionPrecarga #Resultado").val();
            mostrarMensajeCajaPrecarga(CRUD.enums.Operacion.actualizacion, resultado)
            if (resultado == CRUD.enums.Resultado.resultado_ok) {
                $("#modalCrud").modal("hide");
            }
        }
    });
}

var deleteCajaPrecarga = function () {
    //evt.preventDefault();
    var url = urlIndex + "/_FormaCaja";
    $("#contentModalOperacionPrecarga #operacion").val(CRUD.enums.Operacion.eliminacion);

    var form = $("#formCaja").serialize();

    $.ajax({
        type: "POST",
        url: url,
        data: form,
        success: function (data) {
            modalContainer.html(data);
            var resultado = $("#contentModalOperacionPrecarga #Resultado").val();
            mostrarMensajeCajaPrecarga(CRUD.enums.Operacion.eliminacion, resultado)
            if (resultado == CRUD.enums.Resultado.resultado_ok) {
                $("#modalCrud").modal("hide");
                clienteCajaPrecarga.RecargaContenidoEnlazado();
            }
        }
    });
}

var serializeFormPrecarga = function () {
    var formSerialized = "";
    formSerialized = $("#formOperacionPrecarga").serialize();
    return formSerialized;
}

var mostrarMensajeCajaPrecarga = function (operacion, resultado) {
    var error = $("#contentModalOperacionPrecarga #UltimoError").val();
    var resError = "La " + clienteCajaPrecarga.EtiquetaTipoObjeto + " no se ha podido añadir debido a ";
    console.log("Resultado: " + resultado);
    console.log("Operacion: " + operacion);
    switch (resultado) {
        case CRUD.enums.Resultado.resultado_ok:
            switch (operacion) {
                case CRUD.enums.Operacion.adicion:
                    clienteCajaPrecarga.showToast("La " + clienteCajaPrecarga.EtiquetaTipoObjeto + " ha sido añadida", "Finalizado", "success");
                    break;
                case CRUD.enums.Operacion.actualizacion:
                    clienteCajaPrecarga.showToast("La " + clienteCajaPrecarga.EtiquetaTipoObjeto + " ha sido actualizada", "Finalizado", "success");
                    break;
                case CRUD.enums.Operacion.eliminacion:
                    clienteCajaPrecarga.showToast("La " + clienteCajaPrecarga.EtiquetaTipoObjeto +  " ha sido eliminada", "Finalizado", "success");
                    break;
                case "adicionvarios":
                    clienteCajaPrecarga.showToast("Las " + clienteCajaPrecarga.EtiquetaTipoObjeto + "s han sido añadidas", "Finalizado", "success");
                    if (error) {
                        clienteCajaPrecarga.showToast("Algunas cajas no han sido añadidas debido a: " + error, "Advertencia", "warning");
                    }
                    break;
            }
            break;
        case CRUD.enums.Resultado.resultado_advertencia:
            clienteCajaPrecarga.showToast(resError + error, "Advertencia", "warning");
            break;
        case CRUD.enums.Resultado.resultado_error:
            clienteCajaPrecarga.showToast(resError + error, "Error", "error");
            break;
        case CRUD.enums.Resultado.resultado_advertencia_duplicado:
            clienteCajaPrecarga.showToast(resError + " el código interno ya está registrado.", "Advertencia", "warning");
            break;
        case CRUD.enums.Resultado.resultado_advertencia_inexistente:
            clienteCajaPrecarga.showToast(resError + " no se ha encontrado la caja.", "Advertencia", "warning");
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
    var form = serializeFormPrecarga();
    var url = urlIndex + "/ObtieneSitios?" + form;

    $.ajax({
        url: url,
        dataType: 'json',
        success: function (data) {
            console.log(data);
            if (data) {
                $("#divListasPrecarga #IdSitioLaboral").html(data);
                for (var i = 0; i < data.length; i++) {
                    $("#divListasPrecarga #IdSitioLaboral").append($('<option></option>', {
                        value: data[i].IdObjeto,
                        text: data[i].Nombre
                    }));
                }
                var firstOpt = $("#divListasPrecarga #IdSitioLaboral option:eq(0)").val();
                console.log("f: "+firstOpt);
                $("#divListasPrecarga #IdSitioLaboral").val(firstOpt);
                loadTiposLoteOrd();
            }
        }
    });
}

function loadTiposLoteOrd() {
    var form = serializeFormPrecarga();
    var url = urlIndex + "/ObtieneTiposLote?" + form;

    $.ajax({
        url: url,
        dataType: 'json',
        success: function (data) {
            if (data) {
                $("#divListasPrecarga #IdTipoLote").html(data);
                for (var i = 0; i < data.length; i++) {
                    $("#divListasPrecarga #IdTipoLote").append($('<option>', {
                        value: data[i].IdObjeto,
                        text: data[i].Nombre
                    }));
                }
                var firstOpt = $("#divListasPrecarga #IdTipoLote option:eq(0)").val();
                $("#divListasPrecarga #IdTipoLote").val(firstOpt);
                loadCajasPrecarga();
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
                $("#divListasPrecarga #IdLote").html(data);
                for (var i = 0; i < data.length; i++) {
                    $("#divListasPrecarga #IdLote").append($('<option>', {
                        value: data[i].IdObjeto,
                        text: data[i].Nombre
                    }));
                }
                var firstOpt = $("#divListasPrecarga #IdLote option:eq(0)").val();
                $("#divListasPrecarga #IdLote").val(firstOpt);
            }
        }
    });
}
//Load Sitios y Tipos Lote

//Lote

var advertenciaLote = function (estado) {
    

    if (!IdLote) {
        clienteCajaPrecarga.showToast("Seleccione un lote", "Advertencia", "warning");
    } else {
        var nombreLote = $("#divListasPrecarga #IdLote option:selected").text();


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

var capturarLote = function () {
    //evt.preventDefault();
    var url = urlIndex + "/CambiarEstadoLote";
    //var IdLote = $("#divListasPrecarga #IdLote option:selected").val();
    var estado = "captura_orden_servicio";

    var form = serializeForm() + "&estado=" + estado;
    $.ajax({
        type: "POST",
        url: url,
        data: form,
        success: function (data) {
            var result = data.split('|');
            if (result[0] == "resultado_ok") {
                clienteCajaPrecarga.showToast("Finalizado con éxito", "Finalizado", "success");
                loadLotesOrd("llenado_orden_servicio");
            } else {
                clienteCajaPrecarga.showToast("Ha ocurrido un error, intente de nuevo más tarde", "Advertencia", "warning");
            }
        }
    });
}



