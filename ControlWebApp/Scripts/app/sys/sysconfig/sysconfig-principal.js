var baseurl = $("#baseurl").attr("href");
var token = "";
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

 

$(document).ready(function () {
    token = $('input[name="__RequestVerificationToken"]').val();

    toastr.options = {
        closeButton: true,
        debug: false,
        progressBar: false,
        positionClass: 'toast-bottom-right',
        onclick: null
    };
   

});


 
