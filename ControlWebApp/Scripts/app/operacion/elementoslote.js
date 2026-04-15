
$(function () {


    $("#formone").on("click", "#btndelcaja", function () {
        event.preventDefault();
        deletecaja();
    });

    $("#formone").on("click", "#btnboxtitle", function () {
        event.preventDefault();
    });

    $("#formone").on("click", "#btnaddcajas", function () {
        event.preventDefault();
        document.getElementById("linkaddcaja").click()
    });

    $("#formone").on("click", "#btnaddexp", function () {
        event.preventDefault();
        document.getElementById("linkaddexp").click()
    });

    $("#formone").on("click", "#btnexport", function () {
        event.preventDefault();
        document.getElementById("linkexport").click()
    });

    $("#formone").on("click", "#btnaddboxexp", function () {
        event.preventDefault();
        addExpedientesCaja();
    });

    $("#formone").on("click", "#btndelexps", function () {
        event.preventDefault();
        ClearExpedientes();
    });

    $("#modelAddExpe").on("click", "#btnaddexp", function () {
        event.preventDefault();
        doAddExpedientesCaja();
    });


    toastr.options = {
        "closeButton": true,
        "debug": false,
        "newestOnTop": true,
        "progressBar": false,
        "positionClass": "toast-bottom-right",
        "preventDuplicates": true,
        "onclick": null,
        "showDuration": "300",
        "hideDuration": "1000",
        "timeOut": "5000",
        "extendedTimeOut": "1000",
        "showEasing": "swing",
        "hideEasing": "linear",
        "showMethod": "fadeIn",
        "hideMethod": "fadeOut"
    }

    if (parseInt($("#rep").val()) > 0) {
        toastr.warning("No se añadieron " + $("#rep").val() + " cajas previamente registradas");
    }

    switch ($("#task").val()) {
        case "deletedok":
            toastr.success("La caja ha sido eliminada");
            break;

    }
    $("#task").val("");

});


function ClearExpedientes() {
    swal({
        title: "¿Elminar los expedientes de la caja?",
        text: "Una vez eliminados no será posible recuperarlos",
        icon: "warning",
        buttons: ["Cancelar", true],
        dangerMode: true,

    })
        .then((willDelete) => {
            if (willDelete) {
                DoClearExpedientes();
            } else {

            }
        });

}


function DoClearExpedientes() {

    var url = "../DelExpedientesCaja";
    var token = $('input[name="__RequestVerificationToken"]').val();

    var data = {
        idcaja: $("#caja").val(),
        __RequestVerificationToken: token
    };

    var jqxhr = $.ajax({
        type: "POST",
        url: url,
        data: data,
        dataType: "json"
    })
        .done(function (data, textStatus, jqXHR) {
            if (data == true) {
                toastr.success("Los expedientes han sido eliminados");
                showCaja();
            }
        })
        .fail(function (jqXHR, textStatus, errorThrown) {
            switch (jqXHR.status) {

                case 200:
                    break;

                case 400:
                    toastr.warning(errorThrown);
                    break;

                default:
                    toastr.error("Ocurrió un error al intentar la operación");
                    break;

            }

        })
        .always(function (data, textStatus, errorThrown) {
            //
        });
}

function showCaja() {


    var id = $("#caja").val();
    $("#newname").val($("#caja option:selected").text());


    var $detailDiv = $('#infocaja'),
        url = "../CajaElementoLote?id=" + id;

    $.get(url, function (data) {
       // console.log(data);
       $detailDiv.html(data);
    });
}

 

function addExpedientesCaja() {
    $("#modelAddExpeLabel").text("Añadir expedientes a " + $("#caja option:selected").text());
    $("#modelAddExpe").modal('show');
}


function doAddExpedientesCaja() {
    var url = "../Lotes/AddExpedientesCaja";
    var token = $('input[name="__RequestVerificationToken"]').val();

    if ($("#expini").val() == "") {
        toastr.warning("Debe proporcionar el expediente inicial");
        return;
    }

    if ($("#expfin").val() == "") {
        toastr.warning("Debe proporcionar el expediente final");
        return;
    }

    var data = {
        start: $("#expini").val(),
        end: $("#expfin").val(),
        idcaja: $("#caja").val(),
        dups:false,
        __RequestVerificationToken: token
    };

    var jqxhr = $.ajax({
        type: "POST",
        url: url,
        data: data,
        dataType : "json"
    })
        .done(function (data, textStatus, jqXHR) {
            if (data == true) {
                toastr.success("Los expedientes han sido añadidos");
                $("#modelAddExpe").modal('hide');
                showCaja();
            }
        })
        .fail(function (jqXHR, textStatus, errorThrown) {
            switch (jqXHR.status) {

                case 200:
                    break;

                case 400:
                    toastr.warning(errorThrown);
                    break;
                default:
                    toastr.error("Ocurrió un error al intentar la operación");
                    break;

            }
      
        })
        .always(function (data, textStatus, errorThrown) {
            //
        });


}

//jqxhr.always(function () {
//    alert("second complete");
//});


function deletecaja() {
   
    if ($("#caja").val() != null) {

        swal({
            title: "¿Elminar la caja seleccionada?",
            text: "Una vez eliminada no será posible recuperarla",
            icon: "warning",
            buttons: ["Cancelar", true],
            dangerMode: true,
            
        })
            .then((willDelete) => {
                if (willDelete) {
                    $("#op").val("delete");
                    $("#newname").val("");
                    $("#frmcaja").submit();
                } else {

                }
            });

    } else {
        toastr.warning("No hay una caja seleccionada");

    } 

    return false;
}