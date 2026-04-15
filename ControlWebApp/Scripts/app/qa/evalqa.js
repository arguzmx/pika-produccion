var listado;
var gobackurl = "../../MuestreoQA";
$(function () {
    listado = eval($("#json").val()); 
    $("#json").val("");
});



function UpdateFinalizado(Id, valor) {
    for (var i = 0; i < listado.length; i++) {
        if (listado[i].Id == Id) {
            listado[i].Finalizado = valor;
            break;
        }
    }
    SetFilter();
}


function UpdateDefecto(Id, valor) {
    for (var i = 0; i < listado.length; i++) {
        if (listado[i].Id == Id) {
            listado[i].Defecto = valor;
            break;
        }
    }
    if (valor == 1) {
        $("#rdefecto-" + Id).addClass('QAError');
    } else {
        $("#rdefecto-" + Id).removeClass('QAError');
    }
    SetFilter();
    ValidaLimite();
}

function SetReview(RowId, ItemId) {
   var id = ItemId.split('-')[1];
   var checked= document.getElementById(ItemId).checked;
    var valor = 0;
    if (checked) { valor = 1 };
    UpdateFinalizado(id, valor);
}

function SetDefectoOtro(BoxId) {
    var id = BoxId.split('-')[1];
    SetDefecto("rdefecto-" + id, "", "", "");
}

function SetDefecto(RowId, CheckId, IdElemento, IdDefecto) {
    var selected = [];
    var otro = false;
    $('#' + RowId + ' input:checked').each(function () {
        selected.push($(this).attr('name'));
    });

    var id = RowId.split('-')[1];

    if ($("#defecto-" + id + "-0").val().trim() != "") {
        otro = true;
    }

    if (otro || selected.length > 0) {
        UpdateDefecto(id, 1);
      
    } else {
        UpdateDefecto(id, 0);
   
    }
}


function SetFilter() {
    var filtro = parseInt($("#filtro").val());
    

    $('.rowdefecto').each(function () {
        $(this).removeClass('QAHide');
    });
    var i = 0;
    var total = 0;
    var errores = 0;
    for (i = 0; i < listado.length; i++) {
        if (listado[i].Defecto == 1) {
            errores++;
        }
    }

    switch (filtro) {
        case 0:
            //Todos
            break;

        case 1:
            //Pendientes
            for (i = 0; i < listado.length; i++) {
                if (listado[i].Finalizado == 1) {
                    $("#rdefecto-" + listado[i].Id).addClass('QAHide');
                    total++;
                }
            }
            break;

        case 2:
            for (i = 0; i < listado.length; i++) {
                if (listado[i].Finalizado == 0) {
                    $("#rdefecto-" + listado[i].Id).addClass('QAHide');
                    total++;
                }
            }
            break;


        case 3:
            for (i = 0; i < listado.length; i++) {
                if (listado[i].Finalizado == 1) {
                    if (listado[i].Defecto == 0 ) {
                        $("#rdefecto-" + listado[i].Id).addClass('QAHide');
                        total++;
                    }
                   
                } else {
                    $("#rdefecto-" + listado[i].Id).addClass('QAHide');
                    total++;
                }
                
            }
            break;

    }


 
    $("#totald").text(errores);
    total = listado.length - total;
    $("#total").text(total);

    ValidaLimite();


}


function ValidaFinalizar() {
    var count = 0;
    for (var i = 0; i < listado.length; i++) {
        if (listado[i].Finalizado == 1) {
            count++;
        }
    }

    if (count == listado.length) {
        return true;
    } else {
        return false;
    }
}

function PostEvaluacion(finalizar, rechazar) {

    if (finalizar && !rechazar) {
        if (!ValidaFinalizar()) {
            toastr.error("No ha maracado todos los elementos como finalizados");
            return;
        }
    }

    var items = SerializeData();
    var token = $('input[name="__RequestVerificationToken"]').val();
    var id = $('#idseleccion').val();
 
    var data = {
        __RequestVerificationToken: token,
        items: items,
        IdEvaluacion: id,
        Finalizar: finalizar,
        Rechazar: rechazar
    };

    $.ajax({
        type: 'POST',
        url: '../ActualizaEvaluacion',
        data: data,
        success: function (data, textStatus, jQxhr) {
            if (finalizar) {
                toastr.success("Los datos han sido almacenados satisfactoriamente");
            } else {
                toastr.success("Los datos han sido almacenados satisfactoriamente");
                EndEval();
            }
        },
        error: function (jqXhr, textStatus, errorThrown) {
            toastr.error("Ocurrió un erro al almacenar los datos, intente nuevamente");
        }
    });

}

function SerializeData() {
    var data = [];
    for (var i = 0; i < listado.length; i++) {
        data.push(GetRowData(listado[i].Id));
    }
    return data;
}

function GetRowData(Id) {
    var checked = document.getElementById("item-" + Id).checked;
    var selected = [];
    $('#rdefecto-' + Id + ' input:checked').each(function () {
        var name = $(this).attr('name');

        if (name.indexOf("defecto") >= 0) {
            selected.push(name.split('-')[2]);
        }


        
    });
    var otro = $("#defecto-" + Id + "-0").val();

    return {
        Id: Id, Defectos: selected, Otro: otro, Finalizado:checked
    };

}


function ValidaLimite() {
   

    if (parseInt($("#totald").text()) > parseInt($("#limite").val())) {
        $("#btnfinalizar").hide();
        $("#btnrechazar").show();
    } else {
        $("#btnrechazar").hide();
        $("#btnfinalizar").show();
    }
}


function EndEval() {
    window.location.href = gobackurl;
}
