$(document).ready(function () {
    EventosCatTipos();
});


function EventosCatTipos() {

    $("#mnucategories").on('click', "#BtnAddCategoria", function () {
        AddCategory();
    });

    $("#mnucategories").on('click', "#BtnAddTipo", function () {
        AddType();
    });

    $("#mnucategories").on('click', "#BtnEditCatTipo", function () {
        EditCatType();
    });

    $("#mnucategories").on('click', "#DelCatTipo", function () {
        DeleteCatType();
    });
}



function AddCategory() {
    $("#atitle").text("Adicionar Categoría");
    $("#aid").val(0);
    $("#aname").val("");
    $('#BtnAddCategorySubmit').off('click');
    $('#BtnAddCategorySubmit').text("Crear");
    $('#BtnAddCategorySubmit').on('click', NewCategory);
    $("#moaladdcategory").modal("show");
}

function NewCategory() {
    var Nombre = $("#aname").val().trim();
    if (Nombre != "") {
        var url = baseurl + "/AddCategoria";
        var data = {
            __RequestVerificationToken: token,
            Nombre: Nombre
        };
        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    tree.addNode(data);
                    $("#moaladdcategory").modal("hide");
                    toastr.success("La categoría ha sido adicionada");
                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );

    } else {
        toastr.warning("Debe proporcionar un nombre");
    }
}

function EditCategory(id, name) {
    $("#atitle").text("Editar Categoría");
    $("#aid").val(id);
    $("#aname").val(name);
    $('#BtnAddCategorySubmit').off('click');
    $('#BtnAddCategorySubmit').text("Actualizar");
    $('#BtnAddCategorySubmit').on('click', UpdateCategory);
    $("#moaladdcategory").modal("show");
}

function UpdateCategory() {
    var Nombre = $("#aname").val().trim();
    var Id = $("#aid").val();
    if (Nombre != "") {
        var url = baseurl + "/UpdateCategoria";
        var data = {
            __RequestVerificationToken: token,
            Nombre: Nombre,
            Id: Id
        };
        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {

                    var id = tree.getSelections()[0],
                        record = tree.getDataById(id);

                    record.text = Nombre;
                    tree.updateNode(id, record);

                    $("#moaladdcategory").modal("hide");
                    toastr.success("La categoría ha sido actualizada");
                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );

    } else {
        toastr.warning("Debe proporcionar un nombre");
    }
}


function DeleteCategory(Id) {
    var url = baseurl + "/DelCategoria";
    var data = {
        __RequestVerificationToken: token,
        Id: Id
    };
    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                var node = tree.getNodeById(Id);
                tree.removeNode(node);
                toastr.success("La categoría ha sido eliminada");
            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );
}


