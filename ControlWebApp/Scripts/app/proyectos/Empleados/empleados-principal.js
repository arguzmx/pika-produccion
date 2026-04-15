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


    $('.filestyle').filestyle();
    //GetTree();

});



function DownloadMassExcel() {

    var url = baseurl + "/GetMassUploadCSV"
    var iframe;
    iframe = document.getElementById("dowload");
   
    iframe.src = url;
    return false;

}


//Generales
{

    function MostrarModalGeneral(data, title, icon, txtButton, functionButton) {
        $("#BtnSubmitModalGeneral").off('click');
        $("#BtnSubmitModalGeneral").text(txtButton);
        $("#BtnSubmitModalGeneral").on('click', functionButton);


        $("#IconTituloModalGeneral").removeClass();
        $("#IconTituloModalGeneral").addClass("text-warning " + icon);
        $("#LblTituloModalGeneral").text(title);
        $("#modalgeneralbody").html(data);
        $("#modalgeneral").modal('show');
    }

    function CerrarModalGeneral() {
        $("#LblTituloModalGeneral").text("");
        $("#modalgeneralbody").html("");
        $("#modalgeneral").modal('hide');
    }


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


    $("#empleados").on('click', "#BtnAddDownloadCSV", function (event) {
        event.preventDefault();
        $("#BtnSendFile").show();
        DownloadMassExcel();
    });

    $("#empleados").on('click', "#BtnAddCSV", function (event) {
        event.preventDefault();
        $("#modalmassupload #BtnSendFile").show();
        $("#modalmassupload #uploader").show();
        $("#modalmassupload #uploaderresult").html("");
        $("#modalmassupload #uploaderresult").hide();
        $("#modalmassupload #uploadspin").hide();
        $("#modalmassupload").modal("show");
    });



    $("#modalmassupload").on('click', "#BtnSendFile", function (event) {
        event.preventDefault();

        var url = baseurl + "/MassUpload"
        var formData = new FormData();
        var filebase = $("#modalmassupload #file").get(0);
        var files = filebase.files;

        $("#modalmassupload #uploader").hide();
        $("#modalmassupload #uploadspin").show();

        formData.append(files[0].name, files[0]);
        use_wait_modal = false;

        $.ajax({
            type: 'post',
            url: url,
            data: formData,
            cache: false,
            contentType: false,
            processData: false
        }).done(function (data, textStatus, jqXHR) {
            $("#modalmassupload #uploadspin").hide();
            $("#modalmassupload #BtnSendFile").hide();
            $("#modalmassupload #uploader").hide();
            $("#modalmassupload #uploaderresult").html(data);
            $("#modalmassupload #uploaderresult").show();
        })
            .fail(function (jqXHR, textStatus, errorThrown) {
                toastr.error("Ocurrión un error al enviar los datos");
            });
    });

}


