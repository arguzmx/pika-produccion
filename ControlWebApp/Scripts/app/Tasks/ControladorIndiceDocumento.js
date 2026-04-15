var clienteIndiceExpediente = new ClienteCRUD('formIndiceExpediente', 'ZonaIndiceDocumento', 'Indice', 'IndiceDocumentoId', 'operacion', 'btnUpdateIndice');

clienteIndiceExpediente.delete = function (element) {
    if (this.Ejecutando == true) { return false; }

    if (this.IdEnEdicion() == 0) {
        this.AlertaSinSeleccion();
    } else {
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
                    clienteIndiceExpediente.doDelete();
                }
            }
        );
    }
}
clienteIndiceExpediente.IdEnEdicion = function () {
    var valor = $("#" + this.ZonaHTML + " #" + this.CampoIdObjeto).val();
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

clienteIndiceExpediente.RecargaContenidoEnlazado = function () {
    //var IdPlantilla = clientePlantilla.IdEnEdicion();
    //var data = { IdPlantilla: IdPlantilla };

    var IdExpediente = $("#" + this.IDSubmitForma + " #IdExpediente").val();
    var data = { IdExpediente: IdExpediente };
    var target = "divListaIndiceDocumento";

    loadListaIndices(data, target);
}

$(document).ready(function () {

    bindTablaIndiceDocumento();

    $("#" + clienteIndiceExpediente.ZonaHTML).on("click", "#btnUpdateIndice", function (event) {
        event.preventDefault();

        clienteIndiceExpediente.RuteadorBotones(this, CRUD.enums.Operacion.actualizacion);
    });

    $("#" + clienteIndiceExpediente.ZonaHTML).on("click", "#btnAddIndice", function (event) {
        event.preventDefault();
        clienteIndiceExpediente.RuteadorBotones(this, CRUD.enums.Operacion.adicion);
    });

    $("#" + clienteIndiceExpediente.ZonaHTML).on("click", "#btnEditIndice", function (event) {
        event.preventDefault();
        clienteIndiceExpediente.RuteadorBotones(this, CRUD.enums.Operacion.edicion);
    });

    $("#" + clienteIndiceExpediente.ZonaHTML).on("click", "#btnDeleteIndice", function (event) {
        event.preventDefault();
        clienteIndiceExpediente.RuteadorBotones(this, CRUD.enums.Operacion.eliminacion);
    });

});

bindTablaIndiceDocumento = function () {

    tablaTipoModelo = $('#tableIndiceDocumento').DataTable({
        "paging": true,
        "searching": false,
        "pagingType": "numbers",
        "iDisplayLength": 10,
        "lengthMenu": [[5, 10, -1], [5, 10, "Todas"]],
        "language": {
            "url": "../Content/plugins/dataTables/i18n/spanish.json"
        },
        "order": [[1, "asc"]],
    });


    $('#tableIndiceDocumento tbody').on('click', 'tr', function () {

        if ($(this).hasClass('selected')) {
            $(this).removeClass('selected');
        }
        else {
            //tablaTipoModelo.
            $('#tableIndiceDocumento tr.selected').removeClass('selected');
            $(this).addClass('selected');
        }

        $("#" + clienteIndiceExpediente.IDSubmitForma + " #IndiceDocumentoId").val($(this).attr("id"));
        clienteIndiceExpediente.VisibilidadBotonUpdate(false);
    });
}

function loadListaIndices(data, target) {
    var url = $("#linkBookmarks").prop('href');
    $.ajax({
        url: url + '/_ListaIndiceDocumento',
        dataType: 'html',
        data: data,
        success: function (data) {
            $("#" + target).html(data);
            bindTablaIndiceDocumento();
            //recuperaCampoSeleccionado();
        }
    });
}
