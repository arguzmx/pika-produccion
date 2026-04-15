$(document).ready(function () {



    var sort = sortable('.js-sortable-table', {
        items: "tr.js-sortable-tr",
        placeholder: "<tr class=\"success\"><td colspan=\"6\"><span class=\"center text-primary\">Mover aquí</span></td></tr > ",
        forcePlaceholderSize: false
    });


    sort[0].addEventListener('sortstart', function (e) {
        //console.log("-----------------Start");
    });
    
    
    sort[0].addEventListener('sortstop', function (e) {
       // console.log("-----------------Stop");
        });

    sort[0].addEventListener('sortupdate', function (e) {

        //console.log(e.detail);

        TaskReorder($("#wfid").val(), e.detail.origin.index, e.detail.destination.elementIndex);

  
    });

    $('#linkCrear').on('click', function (e) {
        e.preventDefault();
        e.stopPropagation();
        var url = $("#linkCrear").prop('href');
        getView(url);
    });

    $("#divCRUD").on('click',"#btnCrearEtapa", function (e) {
        e.preventDefault();
        e.stopPropagation();
        var formSerialized = $("#formCreateEtapa").serialize();
        var url = $("#linkWorkflow").prop('href');
        $.ajax({
            type: "POST",
            url: url +"/Create",
            data: formSerialized,
            success: function (data) {
    
                if (data == "success") {
                    window.location.href = url + "/Index/" + $("#wfid").val();
                } else if (data != "error") {
                    $("#divCRUD").html(data);
                }
            }
        });

    });

    $("#divCRUD").on('click', "#btnEditarEtapa", function (e) {
        var url = $("#linkWorkflow").prop('href');
        e.preventDefault();
        e.stopPropagation();
        var formSerialized = $("#formEditEtapa").serialize();
        
        $.ajax({
            type: "POST",
            url: url + "/Edit",
            data: formSerialized,
            success: function (data) {

                if (data == "success") {
                    window.location.href = url + "/Index/" + $("#wfid").val();
                } else if(data != "error") {
                    $("#divCRUD").html(data);
                }
                
            }
        });

    });
    
    $("#divCRUD").on('click', "#btnDeleteEtapa", function (e) {
        e.preventDefault();
        e.stopPropagation();
        var formSerialized = $("#formDeleteEtapa").serialize();
        var url = $("#linkWorkflow").prop('href');
        $.ajax({
            type: "POST",
            url: url + "/Delete",
            data: formSerialized,
            success: function (data) {

                if (data == "success") {
                    window.location.href = url;
                } else if (data != "error") {
                    $("#divCRUD").html(data);
                }
            }
        });

    });

    
    $("#divTable").on('click', "#linkEditar", function (e) {
        e.preventDefault();
        e.stopPropagation();
        
        var url = $(this).prop('href');
        getView(url);
    });

    $("#divTable").on('click', "#linkDetalle", function (e) {
        e.preventDefault();
        e.stopPropagation();
        
        var url = $(this).prop('href');
        getView(url);
    });

    $("#divTable").on('click', "#linkBorrar", function (e) {
        e.preventDefault();
        e.stopPropagation();
        
        var data = e.target.href.split('/');
 
        confirmDelete(data[data.length - 1]);
    });
});


function confirmDelete(id) {
    alert("funcionalidad no disponible");

    return;


    swal({
        title: "¿Eliminar la tarea seleccionada?",
        text: "La tarea solo podrá eliminarse si no hay procesos asociados a la misma",
        type: "warning",
        showCancelButton: true,
        confirmButtonColor: "#DD6B55",
        confirmButtonText: "Eliminar",
        cancelButtonText: "Cancelar",
        closeOnConfirm: false,
        closeOnCancel: false
    }, function (isConfirm) {
        if (isConfirm) {
            TaskDelete(id);
        }  
    });
}

function TaskReorder(id, oldidx, newidx) {
 
    var token = $('input[name="__RequestVerificationToken"]').val();
    var url = $("#linkWorkflow").prop('href');
    var data = {
        __RequestVerificationToken: token,
        id: id, oldidx: oldidx, newidx: newidx
    }  
    $.ajax({
        type: "POST",
        url: url + "/TaskReorder",
        data: data,
        success: function (data) {
            console.log(data);
        }
    });

}

function TaskDelete(id) {



    var token = $('input[name="__RequestVerificationToken"]').val();
    var url = $("#linkWorkflow").prop('href');
    //var data = {
    //    __RequestVerificationToken: token,
    //    id: id, oldidx: oldidx, newidx: newidx
    //}
    //$.ajax({
    //    type: "POST",
    //    url: url + "/TaskDelete",
    //    data: data,
    //    success: function (data) {
    //        console.log(data);
    //    }
    //});

}

var getView = function (url) {

    var divContenido = $("#divCRUD");
    divContenido.load(url);
    divContenido.show();
    $("#labelCrear").hide();
    $("#divTable").hide();
}

