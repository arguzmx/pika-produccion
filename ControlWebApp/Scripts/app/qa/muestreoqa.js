var waiting = false;
var use_wait_modal = true;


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


$(function () {

    getetapas();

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

function getetapas() {
    var LoteId = $("#lote").val();
    var $dropdown = $("#etapa");
    $dropdown.empty();

    if (LoteId) {
        refrescaListado(LoteId);
        $.get("MuestreoQA/ObtieneEtapasLote?LoteId=" + LoteId, function (data, status) {
            $.each(data, function () {
                $dropdown.append($("<option />").val(this.IdEtapaProceso).text(this.Etapa));
            });
            getPropiedades();
        });
    }
   
}



function getPropiedades() {
    var LoteId = $("#lote").val();
    var EtapaId = $("#etapa").val();

    $("#cajas").val("0");
    $("#expedientes").val("0");
    $("#paginas").val("0");

    $("#proceso").text("0");
    $("#rechazados").text("0");
    $("#aceptados").text("0");

    if (LoteId && EtapaId) {

        $.get("MuestreoQA/ObtieneResumenLoteEtapa?LoteId=" + LoteId + "&EtapaId=" + EtapaId, function (data, status) {

            $("#cajas").val(data.Cajas);
            $("#expedientes").val(data.Expedientes);
            $("#paginas").val(data.Paginas);
            TamanoMuestra();

            $("#proceso").text(data.EnProceso);
            $("#rechazados").text(data.Rechazados);
            $("#aceptados").text(data.Aceptados);

        });
    }

}



function TamanoMuestra() {
    try {
        var z = parseFloat($("#z").val());
        var p = parseFloat($("#p").val());
        var q = 1 - p;
        var d = parseFloat($("#d").val());
        var n = parseFloat($("#expedientes").val());

        $("#q").val(q);

        var m = (n * Math.pow(z, 2) * p * q) / ((Math.pow(d, 2) * (n - 1)) + (Math.pow(z, 2) * p * q));
        $("#sample").val(parseInt( m));


    } catch (e) {
        $("#sample").val("-");
    }


}


function CreaMuestra() {
    var muestra = CreaObjetoMuestra();

     
    var token = $('input[name="__RequestVerificationToken"]').val();

    if (muestra.Nombre === "") {
        toastr.warning("Debe proporcionar un nombre para la muestra");
        return;
    }

    $.ajax({
        url: 'MuestreoQA/CreaMuestra',
        type: 'POST',
        data: {
            model: muestra, Auto: true, Exclude: true,
            __RequestVerificationToken: token
        },
        success: function (data) {
            toastr.success("El muestreo ha sido creado");
            var LoteId = $("#lote").val();
            refrescaListado(LoteId);
        }
    });

}

function CreaObjetoMuestra() {

    var Id = 0;
    var Nombre = $("#nombre").val();
    var Total = $("#expedientes").val();
    var Muestra = $("#sample").val();
    var NivelConfianza = parseFloat($("#z").val());
    var ErrorEsperado = parseFloat($("#p").val());
    var ExitoEsperado = 1 - ErrorEsperado;
    var Precision = parseFloat($("#d").val());
    var IdEtapaProceso = $("#etapa").val();
    var IdLote = $("#lote").val();
    var ErrAcc = $("#eacc").val();

    return {
        Id: Id, Nombre: Nombre, Total: Total, Muestra: Muestra,
        NivelConfianza: NivelConfianza, ErrorEsperado: ErrorEsperado,
        ExitoEsperado: ExitoEsperado, Precision: Precision,
        IdEtapaProceso: IdEtapaProceso, IdLote: IdLote, LimiteError: ErrAcc
    };
}



function refrescaListado(Id) {
    var url = "MuestreoQA/_ListaSeleccionQA?IdLote=" + Id;

    $.get(url, function (data) {
        $("#listado").html(data);
    });


}


function Evaluar(Id) {
    window.location.href = "EvaluacionQA/index/" + Id;
}

function EliminarLoteQA(Id) {

    ConfirmarEliminar(Id, "Eliminar muestreo", "La eliminación será permanente y no podrá revertire", Eliminar);
    
    
}


function Eliminar(Id) {
 
    var url = "MuestreoQA/EliminaMuestra";

    var token = $('input[name="__RequestVerificationToken"]').val();

    $.ajax({
        url: url,
        type: 'POST',
        data: {
            Id:Id,
            __RequestVerificationToken: token
        },
        success: function (data) {
            toastr.success("El muestreo ha sido eliminado");
            var LoteId = $("#lote").val();
            refrescaListado(LoteId);
        }
    });
}