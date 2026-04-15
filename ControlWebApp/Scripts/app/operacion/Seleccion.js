var globalIdCaja = 0;

$(document).ready(function () {
    initCajas();
    actualizarResumen();
    eventosBotones();

    //Cargar expedientes de caja seleccionada
    $('select[name="selectCajas[]_helper2"]').on('click', 'option', function () {
        var IdCaja = $('select[name="selectCajas[]_helper2"] option:selected').val();
        var IdEtapaProceso = $("#etapa_IdEtapaProceso").val();
        var IdGrupoSeleccion = $("#IdGrupoSeleccion").val();
        var codigoInterno = $('select[name="selectCajas[]_helper2"] option:selected').text();

        globalIdCaja = IdCaja;
        console.log(IdCaja);
        var data = { IdEtapaProceso: IdEtapaProceso, IdGrupoSeleccion: IdGrupoSeleccion, IdCaja: IdCaja };
        $.ajax({
            url: 'seleccion/obtieneExpedientesCaja',
            data: data,
            success: function (data) {
                console.log(data);
                var selectExpedientes = $("#selectExpedientes");
                var expTodelete = [];
                selectExpedientes.html("");

                for (var i = 0; i < data.ExpedientesDisponibles.length; i++) {
                    for (var j = 0; j < data.ExpedientesSeleccionados.length; j++) {
                        if (data.ExpedientesSeleccionados[j].IdExpediente == data.ExpedientesDisponibles[i].IdExpediente) {
                            expTodelete.push(data.ExpedientesDisponibles[i].IdExpediente);
                        }
                    }
                    
                }

                var resultadoExpDisp = borraExpSeleccionadosDeDisponibles(expTodelete, data.ExpedientesDisponibles);

                for (var i = 0; i < resultadoExpDisp.length; i++) {
                    selectExpedientes.append("<option value='" + resultadoExpDisp[i].IdExpediente + "'>" + resultadoExpDisp[i].CodigoInterno + "</option>");
                }

                for (var i = 0; i < data.ExpedientesSeleccionados.length; i++) {
                    selectExpedientes.append("<option value='" + data.ExpedientesSeleccionados[i].IdExpediente + "' selected = 'selected'>" + data.ExpedientesSeleccionados[i].CodigoInterno + "</option>");
                
                }

                $('select[name="selectExpedientes[]"]').bootstrapDualListbox('refresh', true);
                initExpedientes();
                $('select[name="selectExpedientes[]"]').bootstrapDualListbox('refresh', true);
                

                $("#expedientes").show();

            }
        });

    });
    //Actualizar cajas
    $("#cajas").on('click', "#btnSetCajas", function (evt) {
        evt.preventDefault();
        evt.stopPropagation();

        var IdsCajas = $("#selectCajas").val();
        var IdEtapaProceso = $("#etapa_IdEtapaProceso").val();
        var IdGrupoSeleccion = $("#IdGrupoSeleccion").val();
        var token = getAntiforgeryToken();
        console.log(IdEtapaProceso);

        var data = { idsCajas: IdsCajas, IdEtapaProceso: IdEtapaProceso, IdGrupoSeleccion: IdGrupoSeleccion, __RequestVerificationToken: token };
        $.ajax({
            type: 'POST', 
            url: "seleccion/setCajas",
            data: data,
            success: function (data) {
                if (data === true) {
                    console.log("Exito");
                    actualizarResumen();
                }
            }
        });
    });
    //Actualizar expedientes
    $("#expedientes").on('click', "#btnSetExpedientes", function (evt) {
        evt.preventDefault();
        evt.stopPropagation();

        var IdsExpedientes = $("#selectExpedientes").val();
        var IdEtapaProceso = $("#etapa_IdEtapaProceso").val();
        var IdGrupoSeleccion = $("#IdGrupoSeleccion").val();

        var token = getAntiforgeryToken();
        console.log(IdEtapaProceso);

        var data = { idsExpedientes: IdsExpedientes, IdCaja: globalIdCaja, IdEtapaProceso: IdEtapaProceso, IdGrupoSeleccion: IdGrupoSeleccion, __RequestVerificationToken: token };
        $.ajax({
            type: 'POST',
            url: "seleccion/setExpedientes",
            data: data,
            success: function (data) {
                if (data === true) {
                    console.log("Exito");
                    actualizarResumen();
                }
            }
        });


    });

});

var initCajas = function () {
    console.log("initCajas");
    var cajas = $('select[name="selectCajas[]"]').bootstrapDualListbox({
        nonSelectedListLabel: 'Cajas disponibles',
        selectedListLabel: 'Cajas seleccionadas',
        moveAllLabel: 'Mover todos',
        removeAllLabel: 'Remover todos',
        filterPlaceHolder: 'Filtrar',
        filterTextClear: 'Mostrar todos',
        infoText: '# de elementos: {0}',
        infoTextEmpty: 'Lista vacía',
        infoTextFiltered: '<span class="label label-warning">Filtrados</span> {0} de {1}',
        moveOnSelect: false,
    });

   

    changeButtons();
}

var initExpedientes = function () {

    var expedientes = $('select[name="selectExpedientes[]"]').bootstrapDualListbox({
        nonSelectedListLabel: 'Expedientes disponibles',
        selectedListLabel: 'Expedientes seleccionados',
        moveAllLabel: 'Mover todos',
        removeAllLabel: 'Remover todos',
        filterPlaceHolder: 'Filtrar',
        filterTextClear: 'Mostrar todos',
        infoText: '# de elementos: {0}',
        infoTextEmpty: 'Lista vacía',
        infoTextFiltered: '<span class="label label-warning">Filtrados</span> {0} de {1}',
        moveOnSelect: false,
    });

    changeButtons();
}

var borraExpSeleccionadosDeDisponibles = function (arrayToDelete, expDisponibles) {
    for (var i = expDisponibles.length - 1; i >= 0; i--) {
        for (var j = 0; j < arrayToDelete.length; j++) {
            if (expDisponibles[i].IdExpediente == arrayToDelete[j]) expDisponibles.splice(i, 1);
        }
    }

    return expDisponibles;
}

var eventosBotones = function () {
    $('#cajas').on('click', '.move', function () {
        $("#expedientes").hide(500);
        //actualizarResumen();
    });

    $('#cajas').on('click', '.moveall', function () {
        $("#expedientes").hide(500);
        //actualizarResumen();
    });

    $('#cajas').on('click', '.remove', function () {
        $("#expedientes").hide(500);
        //actualizarResumen();
    });

    $('#cajas').on('click', '.removeall', function () {
        $("#expedientes").hide(500);
        //actualizarResumen();
    });

    //------ expedientes

    $('#expedientes').on('click', '.move', function () {
    });

    $('#expedientes').on('click', '.moveall', function () {
    });

    $('#expedientes').on('click', '.remove', function () {
    });

    $('#expedientes').on('click', '.removeall', function () {
    });

}

var actualizarResumen = function () {
    var IdEtapaProceso = $("#etapa_IdEtapaProceso").val();
    var IdGrupoSeleccion = $("#IdGrupoSeleccion").val();
    var data = {};

    var url = "seleccion/_seleccionActual?IdEtapaProceso=" + IdEtapaProceso + "&IdGrupoSeleccion=" + IdGrupoSeleccion;
    $("#vpseleccionactual").load(url, function () {
        //Actualizar Lista
        $("#btnUpdateLista").on('click', function () {
            actualizarResumen();
        });
    });
}

var changeButtons = function () {

    $(".glyphicon-arrow-right").each(function () {
        $(this).removeClass("glyphicon glyphicon-arrow-right");
        $(this).addClass("fa fa-chevron-right");
    });

    $(".glyphicon-arrow-left").each(function () {
        $(this).removeClass("glyphicon glyphicon-arrow-left");
        $(this).addClass("fa fa-chevron-left");
    });
}

var getAntiforgeryToken = function () {
    return $("input[name='__RequestVerificationToken']").val();
}


