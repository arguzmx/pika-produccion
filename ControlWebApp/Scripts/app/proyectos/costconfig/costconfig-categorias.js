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

        //$("#invtitle").text(Title);
        //GetInventory(CategoryId, TypeId, txtBuscar, CurrentPage);
    });
}

function GetSelectedTreeNodeText() {
    if (tree.getSelections() == 0) {
        return "";
    }
    var id = tree.getSelections()[0];
    record = tree.getDataById(id);
    return record.text;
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


