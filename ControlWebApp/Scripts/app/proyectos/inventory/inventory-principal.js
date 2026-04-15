var baseurl = $("#baseurl").attr("href");
var token = "";
var cat_tree=null;
var categoriaseleccionada = 0;
var waiting = false;


//Configura el despligue de la ventana de espera 
//para operaciones largas
{
$(document).ajaxStart(function () {
    waiting = true;
    setTimeout(ShowWait, 500);
}).ajaxStop(function () {
    waiting = false
    $("#modalwait").modal("hide");
});

function ShowWait() {
    if (waiting) {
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

    GetTree();

});



//Generales
{

    function UpdatePRojectStites(item) {

        return;

        //HAbilitar al inclior sitios para asignación de inventario
        var url = baseurl + "/GetSitiosProyecto";
        var data = {
            __RequestVerificationToken: token,
            id: $(item).val()
        };

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    $('#SitioId').empty();

                    $.each(data, function (key, data) {

                        $('#SitioId')
                            .append($("<option></option>")
                                .attr("value", data.IdSitioLaboral)
                                .text(data.Nombre));
                    }
                    );

                } else {
                    toastr.error(errorThrown);
                }
            }
        );
    }

    function GetSelectedCategoryId() {
        
        if (tree.getSelections() == 0) {
            return "";
        }

        var id = tree.getSelections()[0];
       
        if (id.indexOf("-") > 0) {
            //categoria
            return id;
        } else {
            //Tipo
            var result = tree.parents(id);
            return result[0];
        }

    }

    function GetSelectedTypeId() {
        if (tree.getSelections() == 0) {
            return "0";
        }

        var id = tree.getSelections()[0];

        if (id.indexOf("-") > 0) {
            //categoria
            return "0";
        } else {
            //Tipo
            return id;
        }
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


    function EditCatType() {
        items = tree.getSelections();
         if (items.length == 0) {
            toastr.warning("Debe seleccionar un elemento")
            return;
        }
        var id = tree.getSelections()[0],
            record = tree.getDataById(id);
        if (items[0].indexOf("-") > 0) {
            //Categorias
            EditCategory(items[0], record.text);
        } else {
            //Tipo
            EditType(items[0], record.text);
        }
    }

    function DeleteCatType() {
        items = tree.getSelections();
        if (items.length == 0) {
            toastr.warning("Debe seleccionar un elemento")
            return;
        }
        var id = tree.getSelections()[0],
            record = tree.getDataById(id);

        if (items[0].indexOf("-") > 0) {
            //Categorias
            ConfirmarEliminar(items[0], "Eliminar la categoría " + record.text + "", "Una vez eliminada no podrá recuperarse", DeleteCategory);
        } else {
            //Tipo
            ConfirmarEliminar(items[0], "Eliminar el tipo " + record.text + "", "Una vez eliminado no podrá recuperarse", DeleteType);
        }
    }

    function GetTree() {
        var url = baseurl + "/GetTree";
        var data = {
            __RequestVerificationToken: token,
        };
        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    TreeSetup(data);
                } else {
                    toastr.error(errorThrown);
                }
            }
        );
    }


    function TreeSetup(data) {
        tree = $('#tree').tree({
            uiLibrary: 'materialdesign',
            primaryKey: 'id',
            dataSource: data
        });

        tree.on('select', function (e, node, id) {
            var CurrentPage = 1;
            var CategoryId = "";
            var TypeId = "0";
            var txtBuscar = "";
            var Title = "";
            var node;

            if (id.indexOf("-") > 0) {
                node = tree.getDataById(id);
                Title = Title + node.text;
                
                CategoryId = id;
            } else {

                

                var result = tree.parents(id);
                if (result.length > 0) {
                    CategoryId = result[0];
                    node = tree.getDataById(CategoryId);
                    Title = Title + node.text;

                }
                TypeId = id;
                node = tree.getDataById(id);
                Title = Title + "/" + node.text;

            }

            $("#invtitle").text(Title);
            GetInventory(CategoryId, TypeId, txtBuscar, CurrentPage);
        });
    }



}


