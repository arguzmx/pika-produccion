var baseurl = $("#baseurl").attr("href");
var token = "";
var cat_tree=null;
var categoriaseleccionada = 0;
var waiting = false;
var use_wait_modal = true;
//Tipos de compras realizadas
var TIPO_SINCLASIFICAR = 0;
var TIPO_INVETARIO = 1;
var TIPO_USUARIO = 2;
var TIPO_ROL = 3;
var TIPO_CATALOGOCOSTO = 4;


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
    if (waiting && use_wait_modal ) {
        $("#modalwait").modal("show");
    }
}

}

//Crear los páneles y su divisor
$(".panel-left").resizable({
    handleSelector: ".splitter",
    resizeHeight: false
});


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



    $("#tabpanel").height($(window).height);

    GetTree();

});



//Generales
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

    function ConfirmarAceptar(data, title, text, callback) {
        swal({
            title: title,
            text: text,
            type: "warning",
            showCancelButton: true,
            confirmButtonColor: "#DD6B55",
            confirmButtonText: "Aceptar",
            cancelButtonText: "Cancelar",
            closeOnConfirm: true,
            closeOnCancel: true
        }, function (isConfirm) {
            if (isConfirm) {
                callback(data);
            }
        });
    }


    $('#modalgeneral').on('hidden.bs.modal', function () {
        try {
            $('.dtpick-date-modal').data("DateTimePicker").destroy();
        } catch (e) {
            //TODO
        }
    });
}


