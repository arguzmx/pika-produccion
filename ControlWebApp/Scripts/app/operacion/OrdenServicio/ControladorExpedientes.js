var clienteExpediente = new ClienteCRUD('formExpediente', 'ZonaExpedientes', 'Expediente', 'IdExpediente', 'operacion', 'sinBoton');
var urlIndex = $("#linkIndex").prop('href');
var modalContainer = $("#contentModalOperacion");

clienteExpediente.delete = function (element) {
    if (this.Ejecutando == true) { return false; }

    if (this.IdEnEdicion() == 0) {
        this.AlertaSinSeleccion();
    } else {
        var CodigoInterno = $("#");

        this.BotonActual = $(element).attr("id");
        swal({
            title: "¿Esta seguro?",
            text: "No será posible recuperar un elemento eliminado",
            type: "warning",
            showCancelButton: true,
            confirmButtonColor: "#DD6B55",
            confirmButtonText: "Eliminar",
            cancelButtonText: "Cancelar",
            closeOnConfirm: true
        },
            function (isConfirm) {
                if (isConfirm) {
                    clienteExpediente.doDelete();
                }
            }
        );
    }
}

clienteExpediente.IdEnEdicion = function () {
    var valor = $("#" + clienteExpediente.ZonaHTML + " #hdnIdExpediente").val();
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

clienteExpediente.RecargaContenidoEnlazado = function () {
    loadExpedientes();
}

clienteExpediente.OnSuccess = function () {
    var operacion = $("#" + clienteExpediente.ZonaHTML + " #operacion").val();
    var resultado = $("#" + clienteExpediente.ZonaHTML + " #Resultado").val();
}

$(document).ready(function () {
    if (clienteCaja.IdEnEdicion() > 0) {
        clienteExpediente.RecargaContenidoEnlazado();
    }

    $("#" + clienteExpediente.ZonaHTML).on("click", "#btnAddExpediente", function (event) {
        event.preventDefault();
        var IdCaja = clienteCaja.IdEnEdicion();
        var form = serializeForm();
        var url = urlIndex + "/_FormaExpediente?IdCaja=" + IdCaja + "&" + form;
        showModalOperacion(url, false);
    });

    $("#" + clienteExpediente.ZonaHTML).on("click", "#btnEditExp", function (evt) {
        evt.preventDefault();
        var IdExpediente = clienteExpediente.IdEnEdicion();
        var form = serializeForm();
        var url = urlIndex + "/_FormaExpediente?IdExpediente=" + IdExpediente + "&" + form;
        showModalOperacion(url, false);
    });

    $("#" + clienteExpediente.ZonaHTML).on("click", "#btnDeleteExp", function (evt) {
        evt.preventDefault();
        var IdExpediente = clienteExpediente.IdEnEdicion();
        var form = serializeForm();
        var url = urlIndex + "/_FormaExpediente?IdExpediente=" + IdExpediente + "&" + form;

        loadFormToDelete(url);
        clienteExpediente.delete();
    });

    $("#" + clienteExpediente.ZonaHTML).on("click", "#btnAddVarios", function (evt) {
        evt.preventDefault();
        var IdCaja = clienteCaja.IdEnEdicion();
        var form = serializeForm();
        var url = urlIndex + "/_FormaExpedientesVarios?IdCaja=" + IdCaja + "&" + form;
        showModalOperacion(url, true);
    });

    $("#" + clienteExpediente.ZonaHTML).on("click", "#btnDownloadExp", function (evt) {
        evt.preventDefault();
        if (clienteCaja.IdEnEdicion()) {
            descargarExpedientes(clienteCaja.IdEnEdicion());
        }
    });
});


bindTablaExpediente = function () {

    tablaPlantilla = $('#tableExpedientes').DataTable({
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


    $('#tableExpedientes tbody').on('click', 'tr', function () {
        if ($(this).hasClass('selected')) {
            $(this).removeClass('selected');
        }
        else {
            $('#tableExpedientes tr.selected').removeClass('selected');
            $(this).addClass('selected');
        }
        $("#" + clienteExpediente.ZonaHTML + " #hdnIdExpediente").val($(this).attr("id"));
    });

}

function loadExpedientes() {
    var IdCaja = clienteCaja.IdEnEdicion();
    var url = urlIndex + "/_ListaExpedientes?IdCaja=" + IdCaja;

    $.ajax({
        url: url,
        dataType: 'html',
        success: function (data) {
            $("#divListaExpedientes").html(data);
            bindTablaExpediente();
        }
    });
}


var addExpediente = function (evt) {
    evt.preventDefault();
    var url = urlIndex + "/_FormaExpediente";
    $("#contentModalOperacion #operacion").val(CRUD.enums.Operacion.adicion);


    var form = $("#formExpediente").serialize();

    $.ajax({
        type: "POST",
        url: url,
        data: form,
        success: function (data) {
            modalContainer.html(data);
            var resultado = $("#contentModalOperacion #Resultado").val();
            mostrarMensajeExpediente(CRUD.enums.Operacion.adicion, resultado)
            if (resultado == CRUD.enums.Resultado.resultado_ok) {
                $("#modalCrud").modal("hide");
                clienteExpediente.RecargaContenidoEnlazado();
            }
        }
    });
}

var updateExpediente = function (evt) {
    evt.preventDefault();
    var url = urlIndex + "/_FormaExpediente";
    $("#contentModalOperacion #operacion").val(CRUD.enums.Operacion.actualizacion);

    var form = $("#formExpediente").serialize();

    $.ajax({
        type: "POST",
        url: url,
        data: form,
        success: function (data) {
            modalContainer.html(data);
            var resultado = $("#contentModalOperacion #Resultado").val();
            mostrarMensajeExpediente(CRUD.enums.Operacion.actualizacion, resultado)
            if (resultado == CRUD.enums.Resultado.resultado_ok) {
                $("#modalCrud").modal("hide");
                clienteExpediente.RecargaContenidoEnlazado();
            }
        }
    });
}

var addExpedientesVarios = function (evt) {
    evt.preventDefault();
    var url = urlIndex + "/_FormaExpedientesVarios";
    $("#contentModalOperacion #operacion").val("adicionvarios");

    var form = $("#formExpedientesVarios").serialize();

    $.ajax({
        type: "POST",
        url: url,
        data: form,
        success: function (data) {
            modalContainer.html(data);
            var resultado = $("#contentModalOperacion #Resultado").val();
            mostrarMensajeExpediente("adicionvarios", resultado)
            if (resultado == CRUD.enums.Resultado.resultado_ok) {
                $("#modalCrud").modal("hide");
                clienteExpediente.RecargaContenidoEnlazado();
            }
        }
    });
}

var mostrarMensajeExpediente = function (operacion, resultado) {
    var error = $("#contentModalOperacion #UltimoError").val();
    var resError = "El " + clienteExpediente.EtiquetaTipoObjeto + " no se ha podido añadir debido a ";
    console.log("Resultado: " + resultado);
    console.log("Operacion: " + operacion);
    switch (resultado) {
        case CRUD.enums.Resultado.resultado_ok:
            switch (operacion) {
                case CRUD.enums.Operacion.adicion:
                    clienteExpediente.showToast("El " + clienteExpediente.EtiquetaTipoObjeto + " ha sido añadido", "Finalizado", "success");
                    break;
                case CRUD.enums.Operacion.actualizacion:
                    clienteExpediente.showToast("El " + clienteExpediente.EtiquetaTipoObjeto + " ha sido actualizado", "Finalizado", "success");
                    break;
                case CRUD.enums.Operacion.eliminacion:
                    clienteExpediente.showToast("El " + clienteExpediente.EtiquetaTipoObjeto + "ha sido eliminado", "Finalizado", "success");
                    break;
                case "adicionvarios":
                    clienteExpediente.showToast("Los " + clienteExpediente.EtiquetaTipoObjeto + "s han sido añadidos", "Finalizado", "success");
                    if (error) {
                        clienteExpediente.showToast("." + error, "Advertencia", "warning");
                    }
                    break;
            }
            break;
        case CRUD.enums.Resultado.resultado_advertencia:
            clienteExpediente.showToast(resError + error, "Advertencia", "warning");
            break;
        case CRUD.enums.Resultado.resultado_error:
            clienteExpediente.showToast(resError + error, "Error", "error");
            break;
        case CRUD.enums.Resultado.resultado_advertencia_duplicado:
            clienteExpediente.showToast(resError + " el código interno ya está registrado.", "Advertencia", "warning");
            break;
        case CRUD.enums.Resultado.resultado_advertencia_inexistente:
            clienteExpediente.showToast(resError + " no se ha encontrado el expediente.", "Advertencia", "warning");
            break;
        default:
    }
}

var descargarExpedientes = function (IdCaja) {
    var token = getAntiforgeryToken();
    $.ajax({
        type: 'POST',
        url: urlIndex + '/GeneraCsvExpedientes',
        data: { IdCaja: IdCaja, __RequestVerificationToken: token },
        success: function (data) {
            console.log("DAta " + data);
            if (data == "expedientes.csv") {
                window.location = urlIndex + "/DescargarExpedientes?fileName=" + data + "&IdCaja=" + IdCaja;
            } else {
                clienteExpediente.showToast("Ha ocurrido un error, intente de nuevo más tarde", "Error", "error");
            }
        }

    });
}

var getAntiforgeryToken = function () {
    return $("input[name='__RequestVerificationToken']").val();
}