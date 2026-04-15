var clientePlantilla = new ClienteCRUD('formPlantilla', 'ZonaPlantillaMetadatos', 'Plantilla', 'IdPlantillaMetadatos', 'operacion', 'btnUpdatePlantilla');
clientePlantilla.delete = function (element) {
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
                    clientePlantilla.doDelete();
                }
            }
        );
    }
}

clientePlantilla.IdEnEdicion = function () {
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

clientePlantilla.RecargaContenidoEnlazado = function () {

    //var idagencia = $('form#' + clientePlantilla.IDSubmitForma + " #IdAgencia").val();
    //loadTiposModelo(idagencia, "ListaPerfil");
    loadPlantillas("divListaPlantillas");

}

clientePlantilla.OnSuccess = function () {
    var operacion = $("#" + clientePlantilla.ZonaHTML + " #operacion").val();
    var resultado = $("#" + clientePlantilla.ZonaHTML + " #Resultado").val();
    //if (operacion == "edicion") {
    //    if (resultado == "resultado_ok") {
    //        $("#IdCatalogoTipoPerfilModelo").prop("disabled", true);
    //    }   ¿?
    }

$(document).ready(function () {
    bindTablaPlantilla();
    $("#" + clientePlantilla.ZonaHTML).on("click", "#btnAddPlantilla", function (event) {
        event.preventDefault();
        clientePlantilla.RuteadorBotones(this, CRUD.enums.Operacion.adicion);
    });

    $("#" + clientePlantilla.ZonaHTML).on("click", "#btnEditPlantilla", function (event) {
        event.preventDefault();
        clientePlantilla.RuteadorBotones(this, CRUD.enums.Operacion.edicion);
    });

    $("#" + clientePlantilla.ZonaHTML).on("click", "#btnUpdatePlantilla", function (event) {
        event.preventDefault();
        var IdCatalogoTPM = $("#IdCatalogoTipoPerfilModelo option:selected").val();
        $("#" + clientePlantilla.IDSubmitForma + " #IdCatalogoTipoPerfilModelo").val(IdCatalogoTPM);
        clientePlantilla.RuteadorBotones(this, CRUD.enums.Operacion.actualizacion);
    });

    $("#" + clientePlantilla.ZonaHTML).on("click", "#btnDeletePlantilla", function (event) {
        event.preventDefault();
        clientePlantilla.RuteadorBotones(this, CRUD.enums.Operacion.eliminacion);
        clienteCampoPlantilla.RecargaContenidoEnlazado();
    });
});


bindTablaPlantilla = function () {

    tablaPlantilla = $('#tablePlantillaMetadatos').DataTable({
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


    $('#tablePlantillaMetadatos tbody').on('click', 'tr', function () {
        if ($(this).hasClass('selected')) {
            $(this).removeClass('selected');
        }
        else {
            $('#tablePlantillaMetadatos tr.selected').removeClass('selected');
            $(this).addClass('selected');
        }
        $("#IdCatalogoTipoPerfilModelo").prop("disabled", false);
        $("#" + clientePlantilla.IDSubmitForma + " #IdPlantillaMetadatos").val($(this).attr("id"));
        $("#" + clienteCampoPlantilla.IDSubmitForma + " #IdPlantillaMetadatos").val($(this).attr("id"));
        clientePlantilla.VisibilidadBotonUpdate(false);

        clienteCampoPlantilla.RecargaContenidoEnlazado();
    });

}

function loadPlantillas(target) {
    var url = $("#linkMetadatos").prop('href');
    var IdProyecto = $("#" + clientePlantilla.IDSubmitForma + " #IdProyecto").val();
    if (!IdProyecto) {
        IdProyecto = "";
    }

    $.ajax({
        url: url + '/_ListaPlantillaMetadatos?IdProyecto=' + IdProyecto,
        dataType: 'html',
        success: function (data) {
            $("#" + target).html(data);
            bindTablaPlantilla();
            //recuperaPlantillaSeleccionada();
        }
    });
}

function recuperaPlantillaSeleccionada() {
    var operacion = $("#" + clientePerfil.ZonaHTML + " #operacion").val();
    var IdPlantilla = clientePlantilla.IdEnEdicion();

    if (CRUD.enums.Operacion.anteponer == operacion ||
        CRUD.enums.Operacion.posponer == operacion) {
        console.log("valor: ");
        $("#" + clientePlantilla.ZonaHTML + " #tablePlantillaMetadatos #" + IdPlantilla).addClass('selected');
    }
}