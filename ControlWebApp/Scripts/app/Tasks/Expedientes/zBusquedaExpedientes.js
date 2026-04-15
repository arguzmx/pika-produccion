//Rutinas de inicialización y soporte
var realizarbusquedainicial = "1";

$(function () {

    BusquedaCajasController.vinculaUI();
    BusquedaCajasController.clearUI();

    //if ($("#idproyecto").val() != "") {
    //    $("#IdProyecto").val($("#idproyecto").val());
    //}

    if ($("#idestado").val() != "") {
        $("#Estado").val($("#idestado").val());
    }

    //var IdProyecto = $("#IdProyecto option:selected").val();
    //loadTipoLotesExp(IdProyecto);

    var IdTipoLote = $("#divSideLotes #selectIdTipoLote option:selected").val();
    loadLotesExp(IdTipoLote);

    //Handlers de eventos

    {
        $(document).on("info_advertencia", hAdvertencia);
        function hAdvertencia(e) {
            showToast(e.mensaje, "Advertencia", "warning");
        }


        $(document).on("info_exito", hExito);
        function hExito(e) {
            showToast(e.mensaje, "Finalizado", "success");
        }


        $(document).on("info_error", hError);
        function hError(e) {
            showToast(e.mensaje, "Error", "error");
        }
    }


});

var loadTipoLotesExp = function (IdProyecto) {
    var urlObtieneLotes = $("#linkObtieneLotes").prop('href');
    $.ajax({
        type: "GET",
        url: urlObtieneLotes,
        dataType: "json",
        data: { IdProyecto: IdProyecto },
        success: function (data) {
            $('#IdTipoLote').html("");


            $('#IdTipoLote').append($('<option>', {
                value: "",
                text: "--Seleccione Lote--"
            }));

            for (var i = 0; i < data.length; i++) {
                $('#IdTipoLote').append($('<option>', {
                    value: data[i].IdObjeto,
                    text: data[i].Nombre
                }));
            }


            if ($("#idtipolote").val() != "") {
                $("#IdTipoLote").val($("#idtipolote").val());
                loadLotesExp($("#idtipolote").val());
            } else {
                var firstOpt = $("#IdTipoLote option:eq(1)").val();
                $("#IdTipoLote").val(firstOpt);
                loadLotesExp($("#idtipolote").val());
            }
        }
    });
}

var loadLotesExp = function (IdTipoLote) {

    var urlElementosEtapa = $("#linkobtieneLotesExp").prop('href');
    console.log("HOLA LOTES");

    $.ajax({
        type: "GET",
        url: urlElementosEtapa,
        dataType: "json",
        data: { IdTipoLote: IdTipoLote },
        success: function (data) {
            $('#IdLote').html("");

            $('#IdLote').append($('<option>', {
                value: "0",
                text: "--Seleccione Lote--"
            }));

            for (var i = 0; i < data.length; i++) {
                $('#IdLote').append($('<option>', {
                    value: data[i].IdObjeto,
                    text: data[i].Nombre
                }));
            }

            var firstOpt = $("#IdLote option:eq(1)").val();
            $("#IdLote").val(firstOpt);

            //if ($("#idetapa").val() != "") {
            //    $("#IdEtapaProceso").val($("#idetapa").val());
            //} else {
            //    $("#IdEtapaProceso").val($("#IdEtapaProceso option:eq(1)").val());
            //}
            //if (realizarbusquedainicial == "1") {

            //    realizarbusquedainicial = "0";
            //    BusquedaCajasController.buscar();
            // }
        }
    });
}



