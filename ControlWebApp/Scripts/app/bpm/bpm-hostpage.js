var baseurl = $("#baseurl").attr("href");
var token = "";
var waiting = false;
var use_wait_modal = true;
var Details = [];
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

    var url = "bpm/Diagram?id=" + $("#id").val();
    $('#diagram').width($("#coldiagram").width() - 50);
    $('#diagram').height($(window).height() - 200);
    $('#diagram').attr('src', url);

    $("#mainrow").on("click", "#savechanges", () => {
        document.getElementById("diagram").contentWindow.SaveDiagram();
    })

    $("#mainrow").on("click", "#goback", () => {


        document.location = baseurl + "/../TipoLotes";
    })


    $("#mainrow").on("click", "#edit-action", () => {

        var item = document.getElementById("diagram").contentWindow.GetSelectedItem();
        if (item == null) {
            toastr.warning("Debe seleccionar una tarea");
            return;
        }

        ShowShapeModal(item);

    })


    $("#shapemodal").on("click", "#BtnSubmitShapeModal", () => {
        UpdateShape();
    })

  
});


function ShowSuccess(info) {
    toastr.success(info);
}

function ShowWarning(info) {
    toastr.warning(info);
}


function ShowError(info) {
    toastr.error(info);
}


function SetModifiedStatus(modified) {
    if (modified) {
        $("#savechanges").removeClass("btn-default");
        $("#savechanges").addClass("btn-danger");
    } else {
        $("#savechanges").removeClass("btn-danger");
        $("#savechanges").addClass("btn-default");
    }
}

function SaveDiagram(diagram) {

    var data = {
        __RequestVerificationToken: token,
        Id: $("#id").val(),
        Diagram: btoa(diagram),
        Detail: Details
    };


    var url = baseurl + "/SaveDiagram";

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                if (data.length > 0) {
                    var errores = "";
                    $.each(data, (i, item) => {
                        errores += "<P>" + item + "</p>";
                    });
                    toastr.warning("<p class='text-gray-darker text-bold'>Los cambios no han sido guardados</p>" + errores);
                } else {
                    Details = [];
                    toastr.success("El diagrama ha sido actualizado");
                    SetModifiedStatus(false);
                }
                
            } else {
                toastr.error("Error:" + errorThrown);
                return;
            }
        }
    );

}

function ShowShapeModal(item) { 
   

    var data = {
        __RequestVerificationToken: token,
        Id: item.id
    };

    var url = baseurl + "/GetEtapaProcesoById";

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {

                $("#modalbody #IdEtapaProceso").val(data.IdEtapaProceso);
                $("#modalbody #Descripcion").val(data.Descripcion);
                $("#modalbody #PluginId").val(data.PluginId);
                $("#modalbody #TipoObjetoAplicable").val(data.TipoObjetoAplicable);
                $("#ModalLabel").text(item.name);
                $("#shapeid").val(item.id);
                $("#shapemodal").modal("show");


            } else {

                if (errorThrown != "Not Found") {
                    toastr.error("Error:" + errorThrown);
                }
               return;
            }
        }
    );

  
}


function CreatUpdateShape() {
    var data = {
        Id: $("#modalbody #IdEtapaProceso").val(),
        Descripcion: $("#modalbody #Descripcion").val(),
        PluginId: $("#modalbody #PluginId").val(),
        TipoObjeto: $("#modalbody #TipoObjetoAplicable").val()
    };

    if (data.Id == "") {
        data = null;
    }

    if (data.PluginId == "") {
        data = null;
    }

    if (data.TipoObjeto == "") {
        data = null;
    }


    return data;
}

function UpdateShape() {

    var update = CreatUpdateShape();
    var tmp = [];

    if (update != null) {

        $.each(Details, (i, item) => {
            if (item.Id != update.Id) {
                tmp.push(item);
            }
        });
        tmp.push(update);
    }

    Details = tmp;
    $("#shapemodal").modal("hide");
    
    SetModifiedStatus(true);

    //var data = {
    //    __RequestVerificationToken: token,
    //    Id: $("#modalbody #IdEtapaProceso").val(),
    //    Descripcion: $("#modalbody #Descripcion").val(),
    //    PluginId: $("#modalbody #PluginId").val(),
    //    TipoObjeto: $("#modalbody #TipoObjetoAplicable").val()
    //};

    //var url = baseurl + "/UpdateEtapaProceso";
    //AjaxPost(url, data,
    //    function (data, textStatus, errorThrown) {
    //        if (textStatus == "success") {

    //            toastr.success("La etapa ha sido actualizada");
    //           

    //        } else {
    //            toastr.error("Error:" + errorThrown);
    //            return;
    //        }
    //    }
    //);


}