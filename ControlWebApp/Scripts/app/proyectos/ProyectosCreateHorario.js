var urlProyectos = "";
$(document).ready(function () {
    urlProyectos = $("#linkProyectos").prop('href');


    //---->> Turnos <<----
    var IdHorarioLaboral = 0;
    IdHorarioLaboral = $("#IdHorarioLaboral").val();
    loadTurnos(IdHorarioLaboral, false);

    $("#divTurnos").on('click', "#btnAddTurno", function () {

        var nombreTurno = $("#NombreTurno").val();
        var IdProyecto = $("#IdProyecto").val();
        var IdHorarioLaboral = 0;
        var token = getAntiforgeryToken();
        IdHorarioLaboral = $("#IdHorarioLaboral").val();

        $.ajax({
            type: 'POST',
            url: urlProyectos + "/CreateTurno",
            data: { nombre: nombreTurno, IdProyecto: IdProyecto, IdHorarioLaboral: IdHorarioLaboral, __RequestVerificationToken: token },
            success: function (data) {
                if (data.indexOf("success") != -1) {
                    IdHorarioLaboral = data.split(',')[1];
                    $("#NombreTurno").val("");
                    $("#IdHorarioLaboral").val(IdHorarioLaboral);

                    loadTurnos(IdHorarioLaboral, true);

                    $("#lblResultado").removeClass("text-warning");
                    $("#lblResultado").removeClass("text-error");
                    $("#lblResultado").addClass("text-success");


                    $("#lblResultado").html("Turno agregado. &nbsp;&nbsp;");
                    $("#lblResultado").fadeIn('slow').delay(3000).fadeOut('slow');
                } else {
                    if (data == "error") {
                        $("#lblResultado").removeClass("text-success");
                        $("#lblResultado").addClass("text-danger");

                        $("#lblResultado").html("Ha ocurrido un error, intente de nuevo por favor. &nbsp;&nbsp;");
                        $("#lblResultado").fadeIn('slow').delay(3000).fadeOut('slow');
                    }
                    if (data == "duplicate") {
                        $("#lblResultado").removeClass("text-success");
                        $("#lblResultado").addClass("text-warning");
                        $("#lblResultado").html("El turno ya existe para el horario actual. &nbsp;&nbsp;");
                        $("#lblResultado").fadeIn('slow').delay(3000).fadeOut('slow');
                    }
                    if (data == "empty") {
                        $("#lblResultado").removeClass("text-success");
                        $("#lblResultado").addClass("text-warning");
                        $("#lblResultado").html("Ingrese el nombre del turno. &nbsp;&nbsp;");
                        $("#lblResultado").fadeIn('slow').delay(3000).fadeOut('slow');
                    }
                }
            }

        });
    });

    $("#divTurnos").on('click', "#btnEditTurno", function () {
        var IdTurno = $("#IdTurnoHorarioLaboral option:selected").val();
        $.ajax({
            type: 'GET',
            url: urlProyectos + "/EditTurno",
            data: { IdTurnoHorarioLaboral: IdTurno },
            success: function (data) {
                if (data.indexOf("success") != -1) {
                    $("#divTurnos #btnAddTurno").prop("disabled", true);
                    $("#divTurnos #btnEditTurno").prop("disabled", true);
                    $("#divTurnos #btnDeleteTurno").prop("disabled", true);
                    $("#IdTurnoHorarioLaboral").prop("disabled", true);

                    $("#divTurnos #btnUpdateTurno").show();
                    $("#NombreTurno").val(data.split(',')[1]);


                }
            }
        });

    });

    $("#divTurnos").on('click', "#btnDeleteTurno", function () {
        var IdTurno = $("#IdTurnoHorarioLaboral option:selected").val();
        var token = getAntiforgeryToken();
        $.ajax({
            type: 'POST',
            url: urlProyectos + "/DeleteTurno",
            data: { IdTurnoHorarioLaboral: IdTurno, __RequestVerificationToken: token },
            success: function (data) {
                if (data.indexOf("success") != -1) {
                    var IdHorarioLaboral = 0;
                    IdHorarioLaboral = $("#IdHorarioLaboral").val();
                    loadTurnos(IdHorarioLaboral, true);

                    $("#lblResultado").removeClass("text-warning");
                    $("#lblResultado").removeClass("text-error");
                    $("#lblResultado").addClass("text-success");

                    $("#lblResultado").html("Turno eliminado. &nbsp;&nbsp;");
                    $("#lblResultado").fadeIn('slow').delay(3000).fadeOut('slow');;
                }
            }
        });
    });

    $("#divTurnos").on('click', "#btnUpdateTurno", function () {

        var IdTurno = $("#IdTurnoHorarioLaboral option:selected").val();
        var nombreTurno = $("#NombreTurno").val();
        var IdHorarioLaboral = $("#IdHorarioLaboral").val();
        var token = getAntiforgeryToken();

        $.ajax({
            type: 'POST',
            url: urlProyectos + "/UpdateTurno",
            data: { IdTurnoHorarioLaboral: IdTurno, nombre: nombreTurno, IdHorarioLaboral: IdHorarioLaboral, __RequestVerificationToken: token },
            success: function (data) {
                if (data.indexOf("success") != -1) {
                    $("#NombreTurno").val("");
                    
                    $("#lblResultado").removeClass("text-warning");
                    $("#lblResultado").removeClass("text-error");
                    $("#lblResultado").addClass("text-success");

                    $("#lblResultado").html("Turno actualizado. &nbsp;&nbsp;");
                    $("#lblResultado").fadeIn('slow').delay(3000).fadeOut('slow');

                    $("#divTurnos #btnAddTurno").prop("disabled", false);
                    $("#divTurnos #btnEditTurno").prop("disabled", false);
                    $("#divTurnos #btnDeleteTurno").prop("disabled", false);
                    $("#IdTurnoHorarioLaboral").prop("disabled", false);
                    $("#divTurnos #btnUpdateTurno").hide();


                    $("#divHdns #hdnIdTurnoHorarioLaboral").val(IdTurno);
                    loadTurnos(IdHorarioLaboral, false);
                   
                    return;
                } else {
                    if (data == "error") {
                        $("#lblResultado").removeClass("text-success");
                        $("#lblResultado").addClass("text-danger");

                        $("#lblResultado").html("Ha ocurrido un error, intente de nuevo por favor. &nbsp;&nbsp;");
                        $("#lblResultado").fadeIn('slow').delay(3000).fadeOut('slow');
                    }
                    if (data == "duplicate") {
                        $("#lblResultado").removeClass("text-success");
                        $("#lblResultado").addClass("text-warning");
                        $("#lblResultado").html("El turno ya existe para el horario actual. &nbsp;&nbsp;");
                        $("#lblResultado").fadeIn('slow').delay(3000).fadeOut('slow');
                    }
                    if (data == "empty") {
                        $("#lblResultado").removeClass("text-success");
                        $("#lblResultado").addClass("text-warning");
                        $("#lblResultado").html("Ingrese el nombre del turno. &nbsp;&nbsp;");
                        $("#lblResultado").fadeIn('slow').delay(3000).fadeOut('slow');
                    }
                }
            }
        });
    });
    //---->> Final Turnos <<----

    $("#btnIgualar").on('click', function () {
        var entrada = $("#EntradaLun").val();
        var salida = $("#SalidaLun").val();

        $("#EntradaMar").val(entrada);
        $("#SalidaMar").val(salida);

        $("#EntradaMie").val(entrada);
        $("#SalidaMie").val(salida);

        $("#EntradaJue").val(entrada);
        $("#SalidaJue").val(salida);

        $("#EntradaVie").val(entrada);
        $("#SalidaVie").val(salida);

        $("#EntradaSab").val(entrada);
        $("#SalidaSab").val(salida);

        $("#EntradaDom").val(entrada);
        $("#SalidaDom").val(salida);
    });

    $("#sbtHorario").on('click', function (evt) {
        evt.preventDefault();
        var checkBox;
        var dia;
        var IdCampoHorario;
        var horariosToDelete = [];

        $("#frmCreateHorario input:checkbox:checked").each(function () {
            $(this).val(true);
        });


        $("#frmCreateHorario input:checkbox:not(:checked)").each(function () {
            $(this).val(true);

            checkBox = $(this);
            dia = checkBox.prop('id').slice(-3);
            $("#Entrada" + dia).remove();
            $("#Salida" + dia).remove();

        });

        $("#frmCreateHorario").submit();
    });

    //--->> Edit Horarios <<---
    var IdSitioLaboral = $("#divHdns #hdnIdSitioLaboral").val();
    if (IdSitioLaboral) {
        $("#IdSitioLaboral").val(IdSitioLaboral);
    }

    var nombreHorario = $("#HorarioLaboral_Nombre").val();
    if (nombreHorario) {
        $("#Nombre").val(nombreHorario);
    }
    //--->> END Edit Horarios <<---

});

var loadTurnos = function (IdHorarioLaboral, last) {

    $.ajax({
        url: urlProyectos + "/getTurnos",
        data: { IdHorarioLaboral: IdHorarioLaboral },
        success: function (data) {
            $('#IdTurnoHorarioLaboral').html("");

            $('#IdTurnoHorarioLaboral').append($("<option></option>")
                .attr("value", "0")
                .text("--- Sin Turno ---"));

            for (var i = 0; i < data.length; i++) {
                $('#IdTurnoHorarioLaboral').append($("<option></option>")
                    .attr("value", data[i].IdTurnoHorarioLaboral)
                    .text(data[i].Nombre));
            }

            // --->> EditHorario <<---
            var IdTurnoLaboral = $("#divHdns #hdnIdTurnoHorarioLaboral").val();
            if (IdTurnoLaboral) {

                $("#IdTurnoHorarioLaboral").val(IdTurnoLaboral);
                // --->> End EditHorario <<---
            }
            if (last) {
                $("#IdTurnoHorarioLaboral option:last").attr("selected", "selected");
            }

        }
    });
}

var getAntiforgeryToken = function () {
    return $("input[name='__RequestVerificationToken']").val();
}