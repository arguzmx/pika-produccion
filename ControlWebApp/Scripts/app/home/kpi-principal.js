var baseurl = $("#rooturl").attr("href").replace("favicon.ico","");
var token = "";
var use_wait_modal = true;
var tempScrollTop = null;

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

function ResetVertPos() {

    if (tempScrollTop) {
        $(window).scrollTop(tempScrollTop);
        tempScrollTop = null;
    }
}

function RebindKPIUI() {
    ResetVertPos();
    
    $(function () {
        $(".kpiknob").knob({
            readOnly: true
        });
    });


}

function SetUIPerms() {
    if (!CheckACL("W")) {
        $("#kpimenu").hide();
    }

}

$(document).ready(function () {
    token = $('input[name="__RequestVerificationToken"]').val();

    SetUIPerms();


    $("#placeholderkpiparams").height($(window).height() / 2);

    toastr.options = {
        closeButton: true,
        debug: false,
        progressBar: false,
        positionClass: 'toast-bottom-right',
        onclick: null
    };

 

    //CAmia la lista de KPIS en base al elemento de clasificaicón seleccionado
    $("#navright").on('change', "#kpiselect", function (event) {
        event.preventDefault();
        var id = "type-" + $("#kpiselect").val();
        $(".kpiitem").hide();
        $("#" + id).slideDown("fast");
    });

    
    $('li.dropdown.kpimenu a').on('click', function (event) {
        $(this).parent().toggleClass('open');
    });



    //realiza la configuracion de los modales de parámetros del KPI
    $('#modalkpiparams').on('hidden.bs.modal', function () {
        $('.colorselector').colorpicker("destroy");
    })

    $('#modalkpiparams').on('shown.bs.modal', function (e) {
        $('.colorselector').colorpicker().on('changeColor', function (e) {

        });

        $(".dtp").bootstrapDP({
            language: "es",
            format: "dd/mm/yyyy",
            orientation: "bottom left",
            autoclose: true
        });


    })

    $("[rel='tooltip']").tooltip();
});

