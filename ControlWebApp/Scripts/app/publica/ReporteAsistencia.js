var IdProyecto = "";
var hdnIdProyecto = "";
var urlEmpleados = "";

$(document).ready(function () {
    
    urlEmpleados = $("#linkEmpleados").prop('href');
    hdnIdProyecto = $("#hdnIdProy").val();
    console.log("Hey" + hdnIdProyecto);
    if (hdnIdProyecto) {
        console.log("if");
        IdProyecto = hdnIdProyecto;
        $("#IdProyecto").val(hdnIdProyecto);
    } else {
        console.log("else");
        IdProyecto = $("#IdProyecto option:selected").val();
    }

    var IdSitioLaboral = $("#IdSitioLaboral option:selected").val();
    loadHorarios(IdProyecto, IdSitioLaboral);


    $("#frmReporteAsistencia").on('change', "#IdProyecto", function (evt) {
        evt.preventDefault();
        evt.stopPropagation();
        //IdProyecto = $("#IdProyecto option:selected").val();
        //console.log("change" + IdProyecto);
        //loadSitios(IdProyecto);
    });

    $("#frmReporteAsistencia").on('change', "#IdSitioLaboral", function (evt) {
        evt.preventDefault();
        evt.stopPropagation();
        IdProyecto = $("#IdProyecto option:selected").val();
        if (!IdProyecto) {
            IdProyecto = hdnIdProyecto;
        }
        var IdSitioLaboral = $("#IdSitioLaboral option:selected").val();
        loadHorarios(IdProyecto, IdSitioLaboral);
    });

    $("#frmReporteAsistencia").on('change', "#IdHorarioLaboral", function (evt) {
        evt.preventDefault();
        evt.stopPropagation();
        var IdHorarioLaboral = $("#IdHorarioLaboral option:selected").val();
        loadTurnos(IdHorarioLaboral);
    });

    $("#frmReporteAsistencia").on('click', "#sbtButton", function (evt) {
        evt.preventDefault();
        evt.stopPropagation();
        var IdHorario = $("#IdHorarioLaboral option:selected").val();
        var IdTurnoHorarioLaboral = $("#IdTurnoHorarioLaboral option:selected").val();
        IdProyecto = $("#IdProyecto option:selected").val();
        if (!IdProyecto) {
            IdProyecto = hdnIdProyecto;
        }

        if (IdHorario > 0 && IdTurnoHorarioLaboral > 0) {
            if (IdProyecto) {
                var inicio = new Date($("#FechaInicio").val().replace(/-/g, '\/'));
                var fin = new Date($("#FechaFin").val().replace(/-/g, '\/'));
                var today = new Date();
                if (inicio != "Invalid Date" && fin != "Invalid Date") {
                    if (fin < today) {
                        if (inicio <= fin) {
                            $("#frmReporteAsistencia").submit();
                        } else {
                            $("#divResult").html("La fecha de inicio no puede ser mayor a la fecha fin.");
                            $("#divResult").fadeIn('slow').delay(3000).fadeOut('slow');
                        }
                    } else {
                        $("#divResult").html("No puede seleccionar fechas posteriores al día de hoy: " + today.getDate() + "/0" + (today.getMonth() + 1) + "/" + today.getFullYear());
                        $("#divResult").fadeIn('slow').delay(3000).fadeOut('slow');
                    }
                } else {
                    $("#divResult").html("Seleccione fecha de inicio y fecha fin.");
                    $("#divResult").fadeIn('slow').delay(3000).fadeOut('slow');
                }
            } else {
                $("#divResult").html("Seleccione un proyecto.");
                $("#divResult").fadeIn('slow').delay(3000).fadeOut('slow');
            }
        } else {
            $("#divResult").html("Seleccione un horario y turno.");
            $("#divResult").fadeIn('slow').delay(3000).fadeOut('slow');
        }

    });

    $("#frmReporteAsistencia").on('click', "#exportReporte", function (evt) {
        evt.preventDefault();
        evt.stopPropagation();
        var IdHorario = $("#IdHorarioLaboral option:selected").val();
        var IdTurnoHorarioLaboral = $("#IdTurnoHorarioLaboral option:selected").val();
        IdProyecto = $("#IdProyecto option:selected").val();
        if (!IdProyecto) {
            IdProyecto = hdnIdProyecto;
        }
        if (IdHorario > 0 && IdTurnoHorarioLaboral > 0) {
            if (IdProyecto) {
                var inicio = new Date($("#FechaInicio").val().replace(/-/g, '\/'));
                var fin = new Date($("#FechaFin").val().replace(/-/g, '\/'));
                var today = new Date();
                if (inicio != "Invalid Date" && fin != "Invalid Date") {
                    if (fin < today) {
                        if (inicio <= fin) {
                            var data = $("#frmReporteAsistencia").serialize();
                            downloadReporte(data);
                        } else {
                            $("#divResult").html("La fecha de inicio no puede ser mayor a la fecha fin.");
                            $("#divResult").fadeIn('slow').delay(3000).fadeOut('slow');
                        }
                    } else {
                        $("#divResult").html("No puede seleccionar fechas posteriores al día de hoy: " + today.getDate() + "/0" + (today.getMonth() + 1) + "/" + today.getFullYear());
                        $("#divResult").fadeIn('slow').delay(3000).fadeOut('slow');
                    }
                } else {
                    $("#divResult").html("Seleccione fecha de inicio y fecha fin.");
                    $("#divResult").fadeIn('slow').delay(3000).fadeOut('slow');
                }
            } else {
                $("#divResult").html("Seleccione un proyecto.");
                $("#divResult").fadeIn('slow').delay(3000).fadeOut('slow');
            }
        } else {
            $("#divResult").html("Seleccione un horario y turno.");
            $("#divResult").fadeIn('slow').delay(3000).fadeOut('slow');
        }

    });

    $("#frmReporteAsistencia").on('click', "#exportDetalleReporte", function (evt) {
        evt.preventDefault();
        evt.stopPropagation();
        var IdHorario = $("#IdHorarioLaboral option:selected").val();
        var IdTurnoHorarioLaboral = $("#IdTurnoHorarioLaboral option:selected").val();
        IdProyecto = $("#IdProyecto option:selected").val();
        if (!IdProyecto) {
            IdProyecto = hdnIdProyecto;
        }
        if (IdHorario > 0 && IdTurnoHorarioLaboral > 0) {
            if (IdProyecto) {
                var inicio = new Date($("#FechaInicio").val().replace(/-/g, '\/'));
                var fin = new Date($("#FechaFin").val().replace(/-/g, '\/'));
                var today = new Date();
                if (inicio != "Invalid Date" && fin != "Invalid Date") {
                    if (fin < today) {
                        if (inicio <= fin) {
                            var data = $("#frmReporteAsistencia").serialize();
                            downloadDetalleReporte(data);
                        } else {
                            $("#divResult").html("La fecha de inicio no puede ser mayor a la fecha fin.");
                            $("#divResult").fadeIn('slow').delay(3000).fadeOut('slow');
                        }
                    } else {
                        $("#divResult").html("No puede seleccionar fechas posteriores al día de hoy: " + today.getDate() + "/0" + (today.getMonth() + 1) + "/" + today.getFullYear());
                        $("#divResult").fadeIn('slow').delay(3000).fadeOut('slow');
                    }
                } else {
                    $("#divResult").html("Seleccione fecha de inicio y fecha fin.");
                    $("#divResult").fadeIn('slow').delay(3000).fadeOut('slow');
                }
            } else {
                $("#divResult").html("Seleccione un proyecto.");
                $("#divResult").fadeIn('slow').delay(3000).fadeOut('slow');
            }
        } else {
            $("#divResult").html("Seleccione un horario y turno.");
            $("#divResult").fadeIn('slow').delay(3000).fadeOut('slow');
        }

    });
});

var loadSitios = function (IdProyecto) {
    console.log("loadSitios");
    $.ajax({
        type: "GET",
        dataType: "json",
        data: { IdHorarioLaboral: IdHorarioLaboral },
        url: urlEmpleados + "/getSitios",
        success: function (data) {
            $('#IdSitioLaboral').html("");
            $('#IdSitioLaboral').append($("<option></option>")
                .attr("value", "0")
                .text("Todos"));

            for (var i = 0; i < data.length; i++) {
                $('#IdSitioLaboral').append($("<option></option>")
                    .attr("value", data[i].IdObjeto)
                    .text(data[i].Nombre));
            }
            var firstOp = $('#IdTurnoHorarioLaboral option:eq(1)');
            firstOp.prop("selected", true);
            //loadHorarios(IdProyecto, firstOp.val());
        }
    });
}

var loadHorarios = function (IdProyecto, IdSitioLaboral) {
    if (IdProyecto) {
        $.ajax({
            type: 'GET',
            url: urlEmpleados + "/getHorarios",
            dataType: 'json',
            data: { IdProyecto: IdProyecto, IdSitioLaboral: IdSitioLaboral },
            success: function (data) {
                console.log(data);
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
    } else {
        $("#divResult").html("Seleccione un proyecto");
        $("#divResult").fadeIn('slow').delay(3000).fadeOut('slow');
    }
}

var loadTurnos = function (IdHorarioLaboral) {
    console.log("loadTurnos");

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

var downloadReporte = function (data) {
    $.ajax({
        type: 'POST',
        url: '../Asistencia/DescargarReporte',
        data: data,
        success: function (data) {
            console.log("data");
            if (data == "ReporteIncidenciasCSV.csv") {
                window.location = "../Asistencia/descargarCsvReporte?fileName=" + data;
            } else {
                $("#divResult").html("No se ha podido descargar el reporte, intente más tarde.");
                $("#divResult").fadeIn('slow').delay(3000).fadeOut('slow');
            }
        }

    });
}

var downloadDetalleReporte = function (data) {
    $.ajax({
        type: 'POST',
        url: '../ReporteAsistencia/DescargarDetalleReporte',
        data: data,
        success: function (data) {
            console.log("data" + data);
            if (data == "DetalleReporteCSV.csv") {
                window.location = "../ReporteAsistencia/descargarCsvDetalleReporte?fileName=" + data;
            } else {
                $("#divResult").html("No se ha podido descargar el reporte, intente más tarde.");
                $("#divResult").fadeIn('slow').delay(3000).fadeOut('slow');
            }
        }

    });
}