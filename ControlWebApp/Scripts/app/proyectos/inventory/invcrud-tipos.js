$(document).ready(function () {
    EventosInventarioTipos();
});

function EventosInventarioTipos() {
    $("#inventario").on('click', "#BtnAddActivo", function () {
        AddActivo();
    });
}


function EditType(id, name) {
    $("#atitle").text("Editar Tipo");
    $("#aid").val(id);
    $("#aname").val(name);
    $('#BtnAddCategorySubmit').off('click');
    $('#BtnAddCategorySubmit').text("Actualizar");
    $('#BtnAddCategorySubmit').on('click', UpdateType);
    $("#moaladdcategory").modal("show");
}

function UpdateType() {
    var Nombre = $("#aname").val().trim();
    var Id = $("#aid").val();

    if (Nombre != "") {
        var url = baseurl + "/UpdateTipoActivo";
        var data = {
            __RequestVerificationToken: token,
            Nombre: Nombre,
            Id: Id
        };
        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    $("#moaladdcategory").modal("hide");
                    toastr.success("El tipo ha sido adicionado");
                    var id = tree.getSelections()[0],
                        record = tree.getDataById(id);

                    record.text = Nombre;
                    tree.updateNode(id, record);

                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );

    } else {
        toastr.warning("Debe proporcionar un nombre");
    }
}

function AddType() {

    items = tree.getSelections();
    if (items.length == 0) {
        toastr.warning("Debe seleccionar una categoría")
        return;
    }

    //Las categorias tienen el caracter - en el id debido a que son 
    //una cadena GUID
    if (items[0].indexOf("-") < 0) {
        toastr.warning("Debe seleccionar una categoría")
        return;
    }

    categoriaseleccionada = items[0];
    $("#atitle").text("Adicionar Tipo");
    $("#aid").val(0);
    $("#aname").val("");
    $('#BtnAddCategorySubmit').off('click');
    $('#BtnAddCategorySubmit').text("Crear");
    $('#BtnAddCategorySubmit').on('click', NewType);
    $("#moaladdcategory").modal("show");
}

function NewType() {

    var Nombre = $("#aname").val().trim();
    var IdCategoria = $("#aname").val().trim();

    if (Nombre != "") {
        var url = baseurl + "/AddTipoActivo";
        var data = {
            __RequestVerificationToken: token,
            Nombre: Nombre,
            CategoriaId: categoriaseleccionada
        };
        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    $("#moaladdcategory").modal("hide");
                    toastr.success("El tipo ha sido adicionado");

                    var parent = tree.getNodeById(categoriaseleccionada);
                    tree.addNode(data, parent);

                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );

    } else {
        toastr.warning("Debe proporcionar un nombre");
    }
}

function DeleteType(Id) {
    var url = baseurl + "/DelTipo";
    var data = {
        __RequestVerificationToken: token,
        Id: Id
    };
    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                var node = tree.getNodeById(Id);
                tree.removeNode(node);
                toastr.success("El tipo ha sido eliminado");
            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );
}

