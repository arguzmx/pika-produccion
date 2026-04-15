var IdProyecto = "";
var urlEmpleados = "";

$(document).ready(function () {
    IdProyecto = $("#IdProyecto").val();
    urlEmpleados = $("#linkEmpleados").prop('href');
    var boolAsignarHorario = $("#asignarHorario").val();
    asignarHorario(boolAsignarHorario);

    var IdSitioLaboral = $("#IdSitioLaboral option:selected").val();
    loadHorarios(IdProyecto, IdSitioLaboral);



    $("#formRolEmpleado").on('change', "#IdSitioLaboral", function (evt) {
        evt.preventDefault();
        evt.stopPropagation();
        var IdSitioLaboral = $("#IdSitioLaboral option:selected").val();
        loadHorarios(IdProyecto, IdSitioLaboral);
    });

    $("#formRolEmpleado").on('change', "#IdHorarioLaboral", function (evt) {
        evt.preventDefault();
        evt.stopPropagation();
        var IdHorarioLaboral = $("#IdHorarioLaboral option:selected").val();
        loadTurnos(IdHorarioLaboral);

    });

    $("#btnSubmit").on('click', function (evt) {
        evt.preventDefault();
  

        $("#IdEmpleado").prop("disabled", false);
        $("#IdRol").prop("disabled", false);
        $("#IdSitioLaboral").prop("disabled", false);

        $("#formAgregarRolEmpleado").submit();
    });

    $("#descargarContrasenas").on("click", function (evt) {
        evt.preventDefault();
        var IdProyecto = $("#IdProyecto").val();
        downloadContrasenas(IdProyecto);
    });

});


var loadHorarios = function (IdProyecto, IdSitioLaboral) {

    $.ajax({
        type: 'GET',
        url: urlEmpleados + "/getHorarios",
        dataType: 'json',
        data: { IdProyecto: IdProyecto, IdSitioLaboral: IdSitioLaboral },
        success: function (data) {

            $('#IdHorarioLaboral').html("");
            $('#IdTurnoHorarioLaboral').html("");

            $('#IdHorarioLaboral').append($("<option></option>")
                .attr("value", "0")
                .text("---Horario---"));
            $('#IdTurnoHorarioLaboral').append($("<option></option>")
                .attr("value", "0")
                .text("---Turno---"));

            for (var i = 0; i < data.length; i++) {
                switch (data[i].Tipo) {
                    case 1:
                        $('#IdHorarioLaboral').append($("<option></option>")
                            .attr("value", data[i].IdObjeto)
                            .text(data[i].Nombre));
                        break;
                    case 2:
                        $('#IdTurnoHorarioLaboral').append($("<option></option>")
                            .attr("value", data[i].IdObjeto)
                            .text(data[i].Nombre));
                        break;
                }
            }

            $('#IdHorarioLaboral option:eq(1)').prop("selected", true);
            $('#IdTurnoHorarioLaboral option:eq(1)').prop("selected", true);

        }
    });
}

var loadTurnos = function (IdHorarioLaboral) {

    $.ajax({
        type: "GET",
        dataType: "json",
        data: { IdHorarioLaboral: IdHorarioLaboral },
        url: urlEmpleados + "/getTurnosHorario",
        success: function (data) {
            $('#IdTurnoHorarioLaboral').html("");
            $('#IdTurnoHorarioLaboral').append($("<option></option>")
                .attr("value", "0")
                .text("---Turno---"));

            for (var i = 0; i < data.length; i++) {
                $('#IdTurnoHorarioLaboral').append($("<option></option>")
                    .attr("value", data[i].IdObjeto)
                    .text(data[i].Nombre));
            }
            $('#IdTurnoHorarioLaboral option:eq(1)').prop("selected", true);
        }
    });
}

var asignarHorario = function (asignarHorario) {

    if (asignarHorario === "True") {
        var IdEmpleado = $("#hdnIdEmpleado").val();
        var IdRol = $("#hdnIdRol").val();
        var IdSitioLaboral = $("#hdnIdSitioLaboralEmpleado").val();
        
        $("#IdEmpleado").val(IdEmpleado);
        $("#IdRol").val(IdRol);
        $("#IdSitioLaboral").val(IdSitioLaboral);
      
        $("#IdEmpleado").prop("disabled", "disabled");
        $("#IdRol").prop("disabled", "disabled");
        $("#IdSitioLaboral").prop("disabled", "disabled");

        $("#btnSubmit").html("Asignar");
    }
}

var downloadContrasenas = function (IdProyecto) {
    var token = getAntiforgeryToken();
    $.ajax({
        type: 'POST',
        url: '../Empleados/ImprimirContrasenasProyecto',
        data: { IdProyecto: IdProyecto, __RequestVerificationToken: token },
        success: function (data) {
            if (data == "Contrasenas.csv") {
                window.location = "../Empleados/DescargarContrasenasProyecto?fileName=" + data;
            } else {
                $("#divResult").html("No se ha podido descargar el reporte, intente más tarde.");
                $("#divResult").fadeIn('slow').delay(3000).fadeOut('slow');
            }
        }

    });
}

var getAntiforgeryToken = function () {
    return $("input[name='__RequestVerificationToken']").val();
}