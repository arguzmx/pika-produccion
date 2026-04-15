var baseurl = $("#baseurl").attr("href");
var token = "";
var waiting = false;
var use_wait_modal = true;
var selecteddate = "";
var selectedempl = "";
var selectedemplname = ""; 
var selectedicon = null;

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



    $('.dtpick-date').datetimepicker({
        icons: {
            time: 'fa fa-clock-o',
            date: 'fa fa-calendar',
            up: 'fa fa-chevron-up',
            down: 'fa fa-chevron-down',
            previous: 'fa fa-chevron-left',
            next: 'fa fa-chevron-right',
            today: 'fa fa-crosshairs',
            clear: 'fa fa-trash'
        },
        format: 'DD/MM/YYYY',
        locale: 'es'
    });

    $("#mainrow").on('click', "#BtnSearch", function (event) {
        event.preventDefault;
        DoReport();
    });


    $("#mainrow").on('click', "#BtnExport", function (event) {
        event.preventDefault;
        ExportData();
    });


  
  $("#mainrow").on('click', "#BtnJustificar", function (event) {
        event.preventDefault;
        DoJustificar();
    });


    $("#modals").on('click', "#btnSaveJust", function (event) {
        event.preventDefault;
        SaveJustificante();
    });

    $("#listado").on('click', ".fecha", function (event) {
        event.preventDefault;
        $(".fecha").removeClass("bg-danger");
        $(this).addClass("bg-danger");

        var children = $(this).children();
        var parents = $(this).parent();

        selectedemplname = $(parents).text().trimLeft().trimRight();
        
        selectedempl = $(parents).attr("data-id");
        selecteddate = $(this).attr("data-id");
        selectedicon = children[0];

        $("#BtnJustificar").attr("disabled", true);

        switch ($(selectedicon).attr("class")) {
            case "fa fa-times":
                $("#BtnJustificar").attr("disabled", false);
                break;
        }

    });

    resetUI();
});

function resetUI() {
    $("#BtnJustificar").attr("disabled", true);
    selecteddate = "";
    selectedempl = "";
    selectedicon = null;
    selectedemplname = "";
}

function DoJustificar() {
    if (selectedempl != "" && selecteddate != "") {
        $("#modaljustificante #lblnombre").text(selectedemplname + " " + selecteddate);
        $("#modaljustificante #motivo").val("");
        $("#modaljustificante").modal("show");
    }
}


function ExportData() {

    if ($('#DTPFechaI').data("DateTimePicker").date() == null) {
        toastr.warning("Debe proporcionar la fecha de inicio");
        return;
    }  

    if ($('#DTPFechaF').data("DateTimePicker").date() == null) {
        toastr.warning("Debe proporcionar la fecha de finalización");
        return;
    }  

    var url = baseurl + "/GetReportExport?IdProyecto=" + $("#idproyecto").val();
    url = url + "&IdHorario=" + $("#IdHorario").val();
    url = url + "&Fi=" + $('#DTPFechaI').data("DateTimePicker").date().toDate().toISOString();
    url = url + "&Ff=" + $('#DTPFechaF').data("DateTimePicker").date().toDate().toISOString();
    url = url + "&IdEmpleado=" + $("#IdEmpleado").val();
    url = url + "&NoLaborables=" + $("#MostrarNoLaborables").prop("checked");
   

    if (url != "") {
        $("#iframeexport").attr("src", url);
    }


}



function SaveJustificante() {

    var p = {};

     //string , int , string , string Fecha, string Motivo

    p.IdProyecto = $("#idproyecto").val();
    p.IdHorario = $("#IdHorario").val();
    p.__RequestVerificationToken = token;
    p.IdUsuario = selectedempl;
    p.Fecha = selecteddate;
    p.Motivo = $("#modaljustificante #motivo").val();

    if (p.Motivo.trimLeft().trimRight() == "") {
        toastr.warning("Debe proporcionar un motivo");
        return;
    }

    var url = baseurl + "/Justificar";

    AjaxPost(url, p,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                $("#modaljustificante").modal("hide");
                $(selectedicon).removeClass();
                $(selectedicon).addClass("fa fa-check");
                toastr.success("La justificación ha sido procesada");
            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );

}

{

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
}


function DoReport() {
    resetUI();

    var p = {};

    if ($('#DTPFechaI').data("DateTimePicker").date() != null) {
        p.Fi = $('#DTPFechaI').data("DateTimePicker").date().toDate().toISOString();
    } else {
        toastr.warning("Debe proporcionar la fecha de inicio");
        return;
    }

    if ($('#DTPFechaF').data("DateTimePicker").date() != null) {
        p.Ff = $('#DTPFechaF').data("DateTimePicker").date().toDate().toISOString();
    } else {
        toastr.warning("Debe proporcionar la fecha de finalización");
        return;
    }

    p.NoLaborables = $("#MostrarNoLaborables").prop("checked");
    p.IdEmpleado = $("#IdEmpleado").val();
    p.IdProyecto = $("#idproyecto").val();
    p.IdHorario = $("#IdHorario").val();
    p.__RequestVerificationToken= token;

    var url = baseurl + "/GetReport";

    AjaxPost(url, p,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                //fa-check-circle-o
                $("#listado").html(data);
                toastr.success("Listado actualziado");
            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );

    
}


