var baseurl = $("#baseurl").attr("href");
var token = "";
var renglonSeleccionado = 0;
var etiquetaselecionada = "";
var OcultaNotifiacion = false;
var EmpleadoSeleccionado = "";
var renglonSeleccionadoplugin = 0;
var etiquetaselecionadaplugin = "";

//Menus
{

    var menuplugin = new BootstrapMenu('.renglondatosplugin', {
        menuEvent: "click",
        fetchElementData: function ($rowElem) {
            renglonSeleccionadoplugin = $($rowElem).attr("data-content");
            etiquetaselecionadaplugin = $("#plugineid" + renglonSeleccionadoplugin).text();
            return $($rowElem).attr("data-content");
        },
        actions: [{
            name: 'Editar',
            iconClass: 'fa-pencil',
            onClick: function (row) {
                EditarPluginAgente(renglonSeleccionadoplugin);
            }
        },
            {
                name: 'Párametros',
                iconClass: 'fa-wrench',
                onClick: function (row) {
                    ConfigurarPluginsAgente(renglonSeleccionadoplugin);
                }
            },
        {
            name: 'Eliminar',
            iconClass: 'fa-trash text-danger',
            onClick: function (row) {
                ConfirmarEliminarPluginAgente(renglonSeleccionadoplugin);
            }
        }
        ]
    });

    var menu = new BootstrapMenu('.renglondatos', {
        menuEvent: "click",
        fetchElementData: function ($rowElem) {
            renglonSeleccionado = $($rowElem).attr("data-content");
            etiquetaselecionada = $("#eid" + renglonSeleccionado).text();
            return $($rowElem).attr("data-content");
        },
        actions: [{
            name: 'Editar',
            iconClass: 'fa-pencil',
            onClick: function (row) {
                EditarAgente(renglonSeleccionado);
            }
        },
        {
            name: 'Configurar',
            iconClass: 'fa-cog',
            onClick: function (row) {
                ConfigurarProyectos(renglonSeleccionado);
            }
        },
        {
            name: 'Eliminar',
            iconClass: 'fa-trash text-danger',
            onClick: function (row) {
                ConfirmarEliminarAgente(renglonSeleccionado);
            }
        }]
    });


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

    $("#conflist").on('focus', "input[data-toggle='tooltip']", function () {
        $(this).tooltip('show');
    });

    $("input[data-toggle='tooltip']").on('blur', function () {
        $(this).tooltip('hide');
    });

    ConfiguracionCRUDAgentes();
    ConfiguracionCRUDPluginAgente();
    GetRemoteAgents();


});

function swapPanels(activo) {
    switch (activo) {
        case "agentes":
            $("#rowagenteplugin").hide();
            $("#rowagente").slideDown();
            break;

        case "plugins":
            $("#rowagente").hide();
            $("#rowagenteplugin").slideDown()
            break;

        case "configuracion":
            break;
    }

}

function ConfiguracionCRUDAgentes() {
    //Botón añadir agente
    $('#BtnAddAgent').on('click', function (e) {
        e.preventDefault();
        e.stopPropagation();
        $("#atitle").text("Crear agente");
        $('#BtnASubmit').off('click');
        $('#BtnASubmit').text("Crear");
        $('#BtnASubmit').on('click', CreaAgente);
        $("#modeladdremote").modal("show");
    });

}


function ConfiguracionCRUDPluginAgente(){

    $("#BtnMostrarAgentes").on("click", function (e) {
        swapPanels("agentes");
    });

    $("#BtnAConfSubmit").on("click", function (e) {
        e.preventDefault();
        e.stopPropagation();
        $("#PliginPropsFrm").submit();
    });


    $('#BtnAddConfiguración').on('click', function (e) {
        e.preventDefault();
        e.stopPropagation();
        $("#aptitle").text("Crear configuración agente");
        $('#BtnAPSubmit').off('click');
        $('#BtnAPSubmit').text("Crear");
        $('#BtnAPSubmit').on('click', CreaConfiguracionAgente);
        $("#modalpluginagente").modal("show");
        EmpleadoSeleccionado = "";
        $("#apidempleado").val("");
    });

    //Cambio de tipolode selccionado
    $('#aptipolote').on('change', function (e) {
        e.preventDefault();
        e.stopPropagation();
        GetEtapas($("#aptipolote").val(),"");
    });


    $("#apidempleado").typeahead({
        onSelect: function (item) {
            EmpleadoSeleccionado = item.value;
        }, display: "Value", val:"Key",
        ajax: {
            url: baseurl + "/searchempleado",
            timeout: 500,
            displayField: "Value",
            valueField: "Key",
            triggerLength: 3,
            method: "get",
            loadingClass: "loading-circle",
            preDispatch: function (query) {
                //showLoadingMask(true);
                $("apidempleado").prop('disabled', true);
                return {
                    search: query
                }
            },
            preProcess: function (data) {
                $("apidempleado").prop('disabled', false);
                //showLoadingMask(false);
                if (data.success === false) {
                    // Hide the list, there was some error
                    return false;
                }
                // We good!
                return data;
            }
        }
    });

}


function PropsUpdated() {
    $("#modalconfplugin").modal("hide");
    toastr.success("La configuración ha sido actualizada");
}


function PropdFailed() {
    toastr.error("La configuración no pudo ser actualizada, intente nuevamente");
}

//Configuracion de propiedades del plugin
{

    function ConfigurarPluginsAgente(id) {

        $("#confid").val(id);
        var url = baseurl + "/GetPluginConfig";
        var data = {
            __RequestVerificationToken: token,
            id: id
        };

        $.ajax({
            type: "POST",
            url: url,
            data: data,
            cache: false
        }).done(function (content) {
            console.log(content);
            $("#conflist").html(content);
            $("#modalconfplugin").modal("show");
         }).fail(function (jqXHR, textStatus) {
            toastr.error(jqXHR.statusText);
        });
    }

}






//region gestion de plusings del agente
{

    function ConfirmarEliminarPluginAgente(id) {
        swal({
            title: "¿Eliminar la configuración para " + etiquetaselecionadaplugin + "?",
            text: "La eliminación será permanente y no podrá ser recuperada",
            type: "warning",
            showCancelButton: true,
            confirmButtonColor: "#DD6B55",
            confirmButtonText: "Eliminar",
            cancelButtonText: "Cancelar",
            closeOnConfirm: true,
            closeOnCancel: false
        }, function (isConfirm) {
            if (isConfirm) {
                EliminarPluginAgente(id);
            }
        });
    }

    function EliminarPluginAgente(id) {
        var url = baseurl + "/EliminarPluginAgente";
        var data = {
            __RequestVerificationToken: token,
            id: id
        };

        $.ajax({
            type: "POST",
            url: url,
            data: data,
            cache: false
        }).done(function (newitem) {
            toastr.success("La configuración ha sido eliminada");
            var AgenteRemotoId = $("#selectedagentid").val();
            GetPluginsAgente(AgenteRemotoId)
        }).fail(function (jqXHR, textStatus) {
            toastr.error(jqXHR.statusText);
        });
    }

    function ActualizarPluginAgente() {
        
        var PluginId = $("#selectedpluginid").val();
        var AgenteRemotoId = $("#selectedagentid").val();
        var IdProyecto = $("#approyecto").val();
        var IdEtapaProceso = $("#apetapa").val();
        var IdTipoLote = $("#aptipolote").val();
        var IdEmpleado = EmpleadoSeleccionado;

        var url = baseurl + "/UpdatePluginAgent";
        var data = {
            __RequestVerificationToken: token,
            id: PluginId,
            AgenteRemotoId: AgenteRemotoId,
            IdProyecto: IdProyecto,
            IdEtapaProceso: IdEtapaProceso,
            IdTipoLote: IdTipoLote,
            IdEmpleado: IdEmpleado
        }
        $.ajax({
            type: "POST",
            url: url,
            data: data
        }).done(function (newitem) {
            $("#modalpluginagente").modal("hide");
            toastr.success("La configuración ha sido actualizada");
            GetPluginsAgente(AgenteRemotoId)
        }).fail(function (jqXHR, textStatus) {
            toastr.error(jqXHR.statusText);
        });
    }

    function EditarPluginAgente(id) {
        $("#selectedpluginid").val("");
        $("#aptitle").text("Editar configuración");
        $('#BtnAPSubmit').off('click');
        $('#BtnAPSubmit').text("Actualizar");
        $('#BtnAPSubmit').on('click', ActualizarPluginAgente);

        var url = baseurl + "/PluginAgentePorId";
        var data = {
            __RequestVerificationToken: token, id: id
        }
        $.ajax({
            type: "POST",
            url: url,
            data: data
        }).done(function (item) {

            $("#approyecto").val(item.IdProyecto);
            $("#aptipolote").val(item.IdTipoLote);
            $("#apidempleado").val(item.LEmpleado);
            EmpleadoSeleccionado = item.IdEmpleado;
            GetEtapas(item.IdTipoLote, item.IdEtapaProceso);
            $("#modalpluginagente").modal("show");
            $("#selectedpluginid").val(id);

        }).fail(function (jqXHR, textStatus) {
            toastr.error(jqXHR.statusText);
        });
    }

    function ConfigurarProyectos(id) {
        $("#lblconfigagente").text(etiquetaselecionada);
        swapPanels("plugins");
        GetPluginsAgente(id);
    }

    function GetPluginsAgente(id) {
        $("#selectedagentid").val("");
        var url = baseurl + "/GetRPluginsAgente";
        var data = {
            __RequestVerificationToken: token,
            id: id
        }
        $.ajax({
            type: "POST",
            url: url,
            data: data
        }).done(function (data) {
            $("#ListaPluginAgente").html(data);
            $("#selectedagentid").val(id);
        }).fail(function (jqXHR, textStatus) {
            toastr.error(jqXHR.statusText);
        });
    }

    function CreaConfiguracionAgente() {

        var AgenteRemotoId = $("#selectedagentid").val();
        var IdProyecto = $("#approyecto").val();
        var IdEtapaProceso = $("#apetapa").val();
        var IdTipoLote = $("#aptipolote").val();
        var IdEmpleado = EmpleadoSeleccionado;
        
        var url = baseurl + "/AddPluginAgent";
        var data = {
            __RequestVerificationToken: token,
            AgenteRemotoId: AgenteRemotoId,
            IdProyecto: IdProyecto,
            IdEtapaProceso: IdEtapaProceso,
            IdTipoLote: IdTipoLote,
            IdEmpleado: IdEmpleado
        }
        $.ajax({
            type: "POST",
            url: url,
            data: data,
            cache: false
        }).done(function (newitem) {
            $("#modalpluginagente").modal("hide");
            toastr.success("La confuguración ha sido añadida");
            GetPluginsAgente(AgenteRemotoId)
        }).fail(function (jqXHR, textStatus) {
            toastr.error(jqXHR.statusText);
        });
    }

    function GetEtapas(id, selected) {
        var url = baseurl + "/GetEtapas";
        var data = {
            __RequestVerificationToken: token,
            id: id
        }
        $.ajax({
            type: "POST",
            url: url,
            data: data,
        }).done(function (etapas) {
            $("#apetapa").empty();
            etapas.forEach(function (item) {
                $("#apetapa").append('<option value=' + item.Key + '>' + item.Value + '</option>');
            });

            if (selected != "") {
                $("#apetapa").val(selected);
            }

        }).fail(function (jqXHR, textStatus) {
            toastr.error(jqXHR.statusText);
        });
    }

}


//region CRUD de Agentes
{



    function GetRemoteAgents() {
        var url = baseurl + "/GetRemoteAgents";
        var data = {
            __RequestVerificationToken: token
        }
        $.ajax({
            type: "POST",
            url: url,
            data: data,
            success: function (data) {
                $("#ListaAgentes").html(data);
            }
        });
    }



    function CreaAgente() {
        var aname = $("#aname").val();
        var aactive = $("#aactive").prop("checked");



        var url = baseurl + "/AddAgent";
        var data = {
            __RequestVerificationToken: token,
            name: aname,
            active: aactive
        }
        $.ajax({
            type: "POST",
            url: url,
            data: data,
            cache: false
        }).done(function (newitem) {
            $("#modeladdremote").modal("hide");
            toastr.success("El agente ha sido añadido");
            GetRemoteAgents();
        }).fail(function (jqXHR, textStatus) {
            toastr.error(jqXHR.statusText);
        });
    }


    function EditarAgente(id) {
        $("#atitle").text("Editar agente");
        $('#BtnASubmit').off('click');
        $('#BtnASubmit').text("Actualizar");
        $('#BtnASubmit').on('click', ActualizarAgente);

        var url = baseurl + "/AgentePorId";
        var data = {
            __RequestVerificationToken: token, id: id
        }
        $.ajax({
            type: "POST",
            url: url,
            data: data
        }).done(function (item) {
            $("#aid").val(item.Id);
            $("#aname").val(item.Nombre);
            $("#aactive").prop("checked", item.Activo);
            $("#modeladdremote").modal("show");
        }).fail(function (jqXHR, textStatus) {
            toastr.error(jqXHR.statusText);
        });
    }


    function ActualizarAgente() {
        var aname = $("#aname").val();
        var aactive = $("#aactive").prop("checked");
        var id = $("#aid").val();


        var url = baseurl + "/UpdateAgent";
        var data = {
            __RequestVerificationToken: token,
            id: id,
            name: aname,
            active: aactive
        }
        $.ajax({
            type: "POST",
            url: url,
            data: data,
            cache: false
        }).done(function (newitem) {
            $("#modeladdremote").modal("hide");
            toastr.success("El agente ha sido actualizado");
            GetRemoteAgents();
        }).fail(function (jqXHR, textStatus) {
            toastr.error(jqXHR.statusText);
        });
    }


    function ConfirmarEliminarAgente(id) {
        swal({
            title: "¿Eliminar el agente" + etiquetaselecionada + "?",
            text: "La eliminación será permanente y no podrá ser recuperada",
            type: "warning",
            showCancelButton: true,
            confirmButtonColor: "#DD6B55",
            confirmButtonText: "Eliminar",
            cancelButtonText: "Cancelar",
            closeOnConfirm: true,
            closeOnCancel: false
        }, function (isConfirm) {
            if (isConfirm) {
                EliminarAgente(id);
            }
        });
    }


    function EliminarAgente(id) {

        var url = baseurl + "/EliminarAgente";
        var data = {
            __RequestVerificationToken: token,
            id: id
        }
        $.ajax({
            type: "POST",
            url: url,
            data: data,
            cache: false
        }).done(function (newitem) {
            toastr.success("El agente ha sido eliminado");
            GetRemoteAgents();
        }).fail(function (jqXHR, textStatus) {
            toastr.error(jqXHR.statusText);
        });

    }

}

