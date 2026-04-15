var baseurl = $("#baseurl").attr("href");
var token = "";

$(document).ready(function () {

    token = $('input[name="__RequestVerificationToken"]').val();

    toastr.options = {
        closeButton: true,
        debug: false,
        progressBar: false,
        positionClass: 'toast-top-right',
        onclick: null
    };

    $("#IdProyecto").on('change', function () {
        var IdProyecto = $("#IdProyecto option:selected").val();
        loadSitiosProyecto(IdProyecto);
    });


    $("#IdSitioLaboral").on('change', function () {
        var IdSitio = $("#IdSitioLaboral option:selected").val();
        loadEmpleados(IdSitio);
    });


    $("#Login").on('click', function () {
        Login();
    });


});

var loadEmpleados = function (IdSitioLaboral) {
    var url = $("#linkAsistencia").prop('href');
    $("#optEmpleados").html("");
    $.ajax({
        type: "GET",
        url: url + "/getEmpleadosSitioLaboral?IdSitioLaboral=" + IdSitioLaboral,
        dataType: "json",
        success: function (data) {
            $("#optEmpleados").html("");

            for (var i = 0; i < data.length; i++) {
                $('#optEmpleados').append($('<option>', {
                    value: data[i].IdObjeto,
                    text: data[i].Nombre
                }));
            }
        }
    });
}

var loadSitiosProyecto = function (IdProyecto) {
    var url = $("#linkAsistencia").prop('href');
    $("#IdSitioLaboral").html("");
    $.ajax({
        type: "GET",
        url: url + "/getSitiosProyecto?IdProyecto=" + IdProyecto,
        dataType: "json",
        success: function (data) {
            if (data.length > 0) {
                $("#divSitios").show();
                $("#IdSitioLaboral").html("");
                $('#IdSitioLaboral').append($('<option>', {
                    value: "0",
                    text: "--Seleccione Sitio--"
                }));
                $("#optEmpleados").html("");

                for (var i = 0; i < data.length; i++) {
                    $('#IdSitioLaboral').append($('<option>', {
                        value: data[i].IdObjeto,
                        text: data[i].Nombre
                    }));
                }
            }
        }
    });
}

var buscarEmpleado = function () {
    console.log("ONkeyUP");
    var input, filter, select, li, a, i;
    input = document.getElementById("BuscarNombre");
    filter = input.value.toUpperCase();
    //ul = document.getElementById("IdUnico");
    //select = document.getElementsByTagName("IdUnico");
    var countMostradas = 0;
    var optLength = $('#IdUnico > option').length;

    $("#optEmpleados option").each(function () {
        console.log("valor");
        //var opt = $(this);
        //var valor = opt.val();
        //console.log(valor);
        //if (valor.indexOf(filter) > -1) {
        //    opt.toggleOption(true);
        //    countMostradas += 1;
        //} else {
        //    opt.toggleOption(false);
        //}
        //$("#countEmpleados").html("-- Empleados (" + countMostradas + ") --");
    });
    //for (i = 0; i < optLength; i++) {
    //    opt = select.getElementsByTagName("option")[0];
    //    if (opt.innerHTML.toUpperCase().indexOf(filter) > -1) {
    //        opt.toggleOption(true);
    //        countMostradas += 1;
    //    } else {
    //        opt.toggleOption(false);
    //    }
    //    $("#countEmpleados").html("-- Empleados (" + countMostradas + ") --");
    //}
}

jQuery.fn.toggleOption = function (show) {
    jQuery(this).toggle(show);
    if (show) {
        if (jQuery(this).parent('span.toggleOption').length)
            jQuery(this).unwrap();
    } else {
        if (jQuery(this).parent('span.toggleOption').length == 0)
            jQuery(this).wrap('<span class="toggleOption" style="display: none;" />');
    }
};


    $('.noreturn').on("keypress", function (e) {

        /* ENTER PRESSED*/
        if (e.keyCode == 13) {
            /* FOCUS ELEMENT */
            var inputs = $(this).parents("form").eq(0).find(":input");
            var idx = inputs.index(this);

            if (idx == inputs.length - 1) {
                inputs[0].select()
            } else {
                inputs[idx + 1].focus(); //  handles submit buttons
                inputs[idx + 1].select();
            }
            return false;
        }
    });



function Login() {
  


    var data = {
        __RequestVerificationToken: token,
        IdUnico: $("#IdUnico").val(),
        password: $("#password").val(),
        IdSitioLaboral: $("#IdSitioLaboral").val(),
        IdProyecto: $("#IdProyecto").val(),
        Tipo: $("#Tipo").val()
    }

   

    var url = baseurl + "/RegistroAsistencia";

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                //exito = 1,
                //    entrada = 5,
                //    retardo = 10,
                //    diaNoLaboral = 11,
                //    intermedioSalida = 15,
                //    intermedioVuelta = 16,
                //    salida = 20,
                //    noSalida = 25,
                //    invalido = 30,
                //    sinHorario = 31,
                //    masDeUnSitio = 35,
                //    error = 40,
                //    registroPrevio = 45,
                //    sin_sitio = 50,
                //    sin_rol = 51,
                //    multiples_roles = 52,
                //    sin_turno = 53,
                //    registro_existente = 100
                console.log(data);
                switch (parseInt(data)) {
                    case 100:
                        toastr.warning("La " + $("#Tipo option:selected").text() + " fue registrada previamente.");
                        break;

                    case 50:
                        toastr.warning("No ha sido definido un sitio de trabajo para el empleado.");
                        break;

                    case 51:
                        toastr.warning("No ha sido definido un rol para el empleado.");
                        break;

                    case 40:
                        toastr.error("Error de sistema contacte con el administrador.");
                        break;

                    case 45:
                        toastr.warning("La " + $( "#Tipo option:selected" ).text() + " fue registrada previamente.");
                        break;

                    case 31:
                        toastr.warning("No hay horario asignado al empleado.");
                        break;

                    case 30:
                        toastr.warning("La contraseña no es válida.");
                        break;

                    case 25:
                        toastr.warning("Registro de salida fuera de horario.");
                        break;

                    case 20:
                        $("#password").val("");
                        toastr.success("Registro de salida satisfactorio.");
                        break;

                    case 5:
                        $("#password").val("");
                        toastr.success("Registro de entrada satisfactorio.");
                        break;

                    case 10:
                        $("#password").val("");
                        toastr.warning("Registro de entrada con retardo.");
                        break;

                    case 11:
                        toastr.error("El día no es laborable para el empleado.");
                        break;

                    default:
                        toastr.error("Error de sistema contacte con el administrador.");
                        break;
                }

            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );

}