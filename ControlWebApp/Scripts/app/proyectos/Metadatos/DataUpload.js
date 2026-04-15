$(document).ready(function () {

    setValores();

    var IdProyecto = $("#divSideLotes #selectIdProyecto").val();
    var IdTipoLote = $("#divSideLotes #selectIdTipoLote option:selected").val();
    loadPlantillasDU(IdProyecto);
    loadLotesDU(IdTipoLote);

    $("#IdPlantillaMetadatos").on('change', function () {
        var IdPlantilla = $("#IdPlantillaMetadatos option:selected").val();
        $("#vbIdPlantilla").val(IdPlantilla);
        var IdProyecto = $("#IdProyecto option:selected").val();
        var IdTipoLote = $("#IdTipoLote option:selected").val();
        var IdLote = $("#IdLote option:selected").val();

        var url = $("#linkDataUpload").prop('href');
        url = url.slice(0, -2);
        window.location = url + "/" + IdPlantilla + "?IdProyecto=" + IdProyecto + "&IdTipoLote=" + IdTipoLote + "&IdLote=" + IdLote;
    });

    $("#IdLote").on('change', function () {
        var IdLote = $("#IdLote option:selected").val();
        $("#vbIdLote").val(IdLote);
    });

    $("#btnDescargarFormato").on("click", function (evt) {
        evt.preventDefault();
        var IdPlantilla = $("#IdPlantillaMetadatos option:selected").val();
        var nombrePlatnilla = $("#IdPlantillaMetadatos option:selected").text();
        if (IdPlantilla) {
            descargarFormato(IdPlantilla, nombrePlatnilla);
        } else {
            $("#hResult").removeClass("text_success");
            $("#hResult").addClass("text_danger");
            $("#hResult").html("No se ha podido descargar el formato, intente más tarde.");
            $("#hResult").fadeIn('slow').delay(3000).fadeOut('slow', function myfunction() {
                $("#hResult").addClass("text_success");
            });
        }
    });

    $("#btnCreate").on('click', function (evt) {
        evt.preventDefault();
        evt.stopPropagation();
        var IdPlantilla = $("#IdPlantillaMetadatos option:selected").val();
        if (IdPlantilla > 0) {
            $("#frmDataUpload").submit();
        } else {
            $("#IdPlantillaMetadatos").val(-1);
            $("#frmDataUpload").submit();
        }
    });
});

// DU : Data Upload
var loadTiposLoteDU = function (IdProyecto) {
    var urlObtieneLotes = $("#linkObtieneLotes").prop('href');
    console.log("Loading...1");
    $.ajax({
        type: "GET",
        url: urlObtieneLotes,
        dataType: "json",
        data: { IdProyecto: IdProyecto },
        success: function (data) {
            console.log("Loading...2");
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
        }
    });
}

var loadPlantillasDU = function (IdProyecto) {
    console.log($("#IdProyecto option:selected").text());
    var urlObtienePlantillas = $("#linkObtienePlantillas").prop('href');
    $.ajax({
        type: "GET",
        url: urlObtienePlantillas,
        dataType: "json",
        data: { IdProyecto: IdProyecto },
        success: function (data) {
            $('#IdPlantillaMetadatos').html("");
            var IdPlantillaDefinida = $("#vbIdPlantilla").val();
            var asignarPlantilla = false;

            $('#IdPlantillaMetadatos').append($('<option>', {
                value: "",
                text: "--Seleccione Plantilla--"
            }));

            for (var i = 0; i < data.length; i++) {
                $('#IdPlantillaMetadatos').append($('<option>', {
                    value: data[i].IdObjeto,
                    text: data[i].Nombre
                }));
                if (data[i].IdObjeto == IdPlantillaDefinida) {
                    asignarPlantilla = true;
                }
            }

            console.log("Definida: " + IdPlantillaDefinida)
            if (asignarPlantilla) {
                $("#IdPlantillaMetadatos").val(IdPlantillaDefinida);
            } else {
                $("#IdPlantillaMetadatos").val($("#IdPlantillaMetadatos option:eq(0)").val());
            }
        }
    });
}

var loadLotesDU = function (IdTipoLote) {
    console.log("Loading...3");
    var urlElementosEtapa = $("#linkobtieneLotesDelTipo").prop('href');

    $.ajax({
        type: "GET",
        url: urlElementosEtapa,
        dataType: "json",
        data: { IdTipoLote: IdTipoLote },
        success: function (data) {
            console.log("Loading...4");
            $('#IdLote').html("");

            $('#IdLote').append($('<option>', {
                value: "0",
                text: "--Sin Lote--"
            }));

            for (var i = 0; i < data.length; i++) {
                $('#IdLote').append($('<option>', {
                    value: data[i].IdObjeto,
                    text: data[i].Nombre
                }));
            }
        }
    });
}

var setValores = function () {
    var IdPlantilla = $("#vbIdPlantilla").val();
    var IdLote = $("#vbIdLote").val();

    $("#IdPlantillaMetadatos").val(IdPlantilla);
    $("#IdLote").val(IdLote);
}

var descargarFormato = function (IdPlantilla, nombrePlantilla) {
    var token = getAntiforgeryToken();
    var url = $("#linkMetadatos").prop('href');
    $.ajax({
        type: 'POST',
        url: url + '/GeneraCsvPlantilla',
        data: { IdPlantilla: IdPlantilla, __RequestVerificationToken: token },
        success: function (data) {
            console.log("DAta " + data);
            if (data == "formatoCamposPlantilla.csv") {
                window.location = url + "/DescargarFormatoPlantilla?nombreDoc=" + data + "&nombrePlantilla" + nombrePlantilla;
            } else {
                $("#hResult").removeClass("text_success");
                $("#hResult").addClass("text_danger");
                $("#hResult").html("No se ha podido descargar el formato, intente más tarde.");
                $("#hResult").fadeIn('slow').delay(3000).fadeOut('slow', function myfunction() {
                    $("#hResult").addClass("text_success");
                });
            }
        }

    });
}

var getAntiforgeryToken = function () {
    return $("input[name='__RequestVerificationToken']").val();
}