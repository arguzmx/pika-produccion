//Rutinas de inicialización y soporte
var realizarbusquedainicial = "1";

$(function () {

    BusquedaCajasController.vinculaUI();
    BusquedaCajasController.clearUI();

    if ($("#idproyecto").val() != "") {
        $("#IdProyecto").val($("#idproyecto").val());
    }

    if ($("#idestado").val() != "") {
        $("#Estado").val($("#idestado").val());
    }

    var IdProyecto = GetGlobalSelectedProjectId(); // $("#divSideLotes #selectIdProyecto").val();
    var IdTipoLote = GetGlobalSelecteddTipoLoteId();  //$("#divSideLotes #selectIdTipoLote option:selected").val();

    loadLotesTipo(IdTipoLote);
    loadEtapas(IdTipoLote);
    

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

//Carga Tipo de lote
var loadLotes = function (IdProyecto) {
    console.log("load tipo lote");
    var urlObtieneLotes = $("#linkObtieneLotes").prop('href');
    $.ajax({
        type:"GET",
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
            //console.log("Hola " + IdTipoLote);
            //loadLotesTipo(IdTipoLote);
            //console.log("Adiós");
            console.log($("#idlote").val());

            if ($("#idlote").val() != "") {
                $("#IdTipoLote").val($("#idlote").val());
                loadEtapas($("#idlote").val());
                loadLotesTipo($("#idlote").val());
            } else {
                console.log("HEY " + firstOpt);
                var firstOpt = $("#IdTipoLote option:eq(1)").val();
                $("#IdTipoLote").val(firstOpt);
                loadEtapas(firstOpt);
                loadLotesTipo(firstOpt);
            }
        }
    });
}
 
var loadEtapas = function (IdTipoLote) {
    var urlElementosEtapa = $("#linkObtieneEtapas").prop('href');
    $.ajax({
        type: "GET",
        url: urlElementosEtapa,
        dataType: "json",
        data: { IdTipoLote: IdTipoLote },
        success: function (data) {
            $('#IdEtapaProceso').html("");

            $('#IdEtapaProceso').append($('<option>', {
                value: "",
                text: "--Seleccione Etapa--"
            }));

            for (var i = 0; i < data.length; i++) {
                $('#IdEtapaProceso').append($('<option>', {
                    value: data[i].IdObjeto,
                    text: data[i].Nombre
                }));
            }

            if ($("#idetapa").val() != "") {
                $("#IdEtapaProceso").val($("#idetapa").val());
            } else {
                $("#IdEtapaProceso").val($("#IdEtapaProceso option:eq(1)").val());
            }
            if (realizarbusquedainicial == "1") {

                realizarbusquedainicial = "0";
                //BusquedaCajasController.buscar();
             }
        }
    });
}

//Carga lotes
var loadLotesTipo = function (IdTipoLote) {
    console.log("load lote");

    var urlElementosEtapa = $("#linkobtieneLotesDelTipo").prop('href');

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



