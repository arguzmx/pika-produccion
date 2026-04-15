var baseurl = $("#baseurl").attr("href");
var token = "";
var cat_tree = null;
var categoriaseleccionada = 0;
var waiting = false;
var use_wait_modal = true;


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
    $("#tabpanel").height($(window).height);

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

    $('#modalgeneral').on('hidden.bs.modal', function () {
        try {
            $('.dtpick-date-modal').data("DateTimePicker").destroy();
        } catch (e) {
            //TODO
        }
    });
}


