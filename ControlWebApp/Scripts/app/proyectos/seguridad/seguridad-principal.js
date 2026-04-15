var baseurl = $("#baseurl").attr("href");
var token = "";
var waiting = false;
var use_wait_modal = true;
var CurrTab = null;
//Configura el despligue de la ventana de espera 
//para operaciones largas
{
    $(document).ajaxStart(function () {
        waiting = true;
        setTimeout(ShowWait, 500);
    }).ajaxStop(function () {
        waiting = false;
        use_wait_modal = true;
        $("#modalwait").modal("hide");
    });

    function ShowWait() {
        if (waiting && use_wait_modal) {
            $("#modalwait").modal("show");
        }
    }

}


$(document).ready(function () {
    token = $('input[name="__RequestVerificationToken"]').val();

    toastr.options = {
        closeButton: true,
        debug: false,
        progressBar: false,
        positionClass: 'toast-bottom-right',
        onclick: null
    };


    $("#mainrow").on("change", "#IdRol", () => {
        UpdateDescription();
        ObtieneConfiguracion();
    });

    $("#mainrow").on("change", "#IdModulo", () => {
        UpdateDescription();
        ObtieneConfiguracion();
    });

    $("#mainrow").on("change", "#tipo", () => {
        CambiaModoConsulta();
    });

    $("#mainrow").on("click", "#BtnDel", () => {
        ClearChecks();
    });

    $("#mainrow").on("click", "#BtnClearPerm", () => {
        ConfirmarEliminar(null, "Restablecer permisos", "¿Desea eliminar todos los permisos asignados y dejar solo los de los administradores? esto ocasionará que sólo los usuarios con privilegios de administrador puedan ingresar al sistema.", ResetPerm);
    });


    $("#mainrow").on("click", "#BtnInvert", () => {
        InvertChecks();
    });

    $("#mainrow").on("click", "#BtnSave", () => {
        switch ($("#tipo").val()) {
            case "rol":
                UpdatePermByRol();
                break;

            case "modulos":
                UpdatePermByModule();
                break;
        }
    });

    $("#mainrow").on('shown.bs.tab', 'a[data-toggle="tab"]', function (e) {
        var target = $(e.target).attr("href");
        $("#secgroup").val(target);
    });

    UpdateDescription();
    ObtieneConfiguracion();

});

function ConfirmarEliminar(data, title, text, callback) {
    swal({
        title: title,
        text: text,
        type: "warning",
        showCancelButton: true,
        confirmButtonColor: "#DD6B55",
        confirmButtonText: "Eliminar",
        cancelButtonText: "Cancelar",
        closeOnConfirm: true,
        closeOnCancel: true
    }, function (isConfirm) {
        if (isConfirm) {
            callback(data);
        }
    });
}

function ResetPerm() {
    var url = baseurl + "/ClearNonAdminPerm";
    var data = {
        __RequestVerificationToken: token,
    };


    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {

                ObtieneConfiguracion();
                toastr.success("Los permisos han sido restablecidos");

            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );
}

function UpdateDescription() {
    switch ($("#tipo").val()) {
        case "rol":
            $("#description").text($("#IdRol :selected").attr("data-tooltip"));
            break;

        case "modulos":
            $("#description").text($("#IdModulo :selected").attr("data-tooltip"));
            break;
    }
}

function ClearChecks() {
    var g = $("#secgroup").val();
    if (g != "") {
        var l = $(g + " .opt");
        $.each(l, (i, item) => {

            $(item).attr("checked", false);
        });
    }
}

function InvertChecks() {

    var g = $("#secgroup").val();

    if (g != "") {
        var l = $(g + " .opt");
        $.each(l, (i, item) => {
            if ($(item).prop("checked")) {
                $(item).prop("checked", false);
            } else {
                $(item).prop("checked", true);
            }
        });
    }
}


function UpdatePermByRol() {

    var url = baseurl + "/UpdatePermByRole";

    var data = {
        __RequestVerificationToken: token
    };

    data.RolId = $("#IdRol").val();
    data.Permisos = [];

        var l = $(".opt");
        $.each(l, (i, item) => {
            if ($(item).prop("checked")) {
                var id = $(item).attr("id");
                id = id.replace("chk-", "");
                var m = id.split('|')[0];
                var p = id.split('|')[1];

                data.Permisos.push({
                    IdModulo: m,
                    IdPermiso: p
                })

                
            }
        });


    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                toastr.success("Los permisos han sido actualizados");
            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );

}



function UpdatePermByModule() {

    var url = baseurl + "/UpdatePermByModule";

    var data = {
        __RequestVerificationToken: token
    };

    data.RolId = $("#IdModulo").val();
    data.Permisos = [];

    var l = $(".opt");
    $.each(l, (i, item) => {
        if ($(item).prop("checked")) {
            var id = $(item).attr("id");
            id = id.replace("chk-", "");
            var m = id.split('|')[0];
            var p = id.split('|')[1];

            data.Permisos.push({
                IdModulo: m,
                IdPermiso: p
            })


        }
    });

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                toastr.success("Los permisos han sido actualizados");
            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );

}

function CambiaModoConsulta() {
     
    switch ($("#tipo").val()) {
        case "rol":
            $("#fmodulos").hide();
            $("#frol").show();
            break;

        case "modulos":
            $("#frol").hide();
            $("#fmodulos").show();
            break;
    }

    ObtieneConfiguracion();
}



function ObtieneConfiguracion() {
    var url = baseurl;
    var data = {
        __RequestVerificationToken: token,
    };
  

    switch ($("#tipo").val()) {
        case "rol":
            url = url + "/GetConfigRol";
            data.Id = $("#IdRol").val();
            break;

        case "modulos":
            url = url + "/GetConfigModulo";
            data.Id = $("#IdModulo").val();
            break;
    }

 

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {

                $("#viewpermisos").slideUp();
                $("#viewpermisos").html(data);
                $("#viewpermisos").slideDown();

            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );

}