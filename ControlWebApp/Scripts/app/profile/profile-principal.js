var baseurl = $("#baseurl").attr("href");
var token = "";
var waiting = false;
var use_wait_modal = true;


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

    $("#mainrow").on('click', '#btnchangepass', function (e) {
        e.preventDefault;
        ChangePass();
        return false;
    });

    $("#mainrow").on('click', '#btnchageavatar', function (e) {
        e.preventDefault;
        EditarAvatar();
        return false;
    });

    
});


function EditarAvatar() {


    var data = {
        __RequestVerificationToken: token,
        id: $("#empleadoid").val()
    };

    var url = baseurl + "/../proyectos/empleados/_ImagenEmpleado";

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                MostrarModalGeneral(data, "Editar foto de " + $("#side-label-name").text(), "fa fa-camera",
                    "Actualizar", UpdateEmpleadoFoto);
                EventosFoto();
            } else {
                toastr.error("Error:" + errorThrown);
                return;
            }
        }
    );


}

function UpdateEmpleadoFoto() {
 
    SavePictureEmpleado($("#empleadoid").val());
}

function EventosFoto() {
    $image = $("#divImgEmp #logoImg");
    $($image).cropper({
        aspectRatio: 1 / 1,
        preview: ".img-preview",
        done: function (data) {
            // Output the result data for cropping image.
        }
    });

    var $inputImage = $("#divImgEmp #inputImage");
    if (window.FileReader) {
        $inputImage.change(function () {
            var fileReader = new FileReader(),
                files = this.files,
                file;

            if (!files.length) {
                return;
            }

            file = files[0];

            if (/^image\/\w+$/.test(file.type)) {
                fileReader.readAsDataURL(file);
                fileReader.onload = function () {
                    $inputImage.val("");
                    $image.cropper("reset", true).cropper("replace", this.result);
                };
            } else {
                showMessage("Seleccione un archivo de imagen.");
            }
        });
    } else {
        $inputImage.addClass("hide");
    }


    $("#divImgEmp #zoomIn").click(function () {
        $image.cropper("zoom", 0.1);
    });

    $("#divImgEmp #zoomOut").click(function () {
        $image.cropper("zoom", -0.1);
    });

    $("#divImgEmp #rotateLeft").click(function () {
        $image.cropper("rotate", 90);
    });

    $("#divImgEmp #rotateRight").click(function () {
        $image.cropper("rotate", -90);
    });

    $("#divImgEmp #setDrag").click(function () {
        $image.cropper("setDragMode", "crop");
    });
}

function SavePictureEmpleado(id) {
    var url = baseurl + "/../proyectos/empleados/SavePicEmpleado";
    $image = $("#divImgEmp #logoImg");
    var pic = $image.cropper("getDataURL");
    var data = {
        __RequestVerificationToken: token,
        id: id,
        pic: pic
    };
    if (validaPicture(true) === "") {
        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    toastr.success("La foto de empleado se ha actualizado");
                    $("#avatar").attr("src", pic);
                    $("#side-avatar").attr("src", pic);
                    CerrarModalGeneral();
                } else {
                    toastr.error("Error:" + errorThrown);
                    return;
                }
            });
    }
}

function validaPicture(toast) {
    var errores = "";
    $image = $("#divImgEmp #logoImg");
    var cropper = $image.data('cropper');
    if (cropper.dragger.width < 100 || cropper.dragger.height < 100) {
        errores += "La imagen seleccionada en el recuadro azul es muy pequeña";
    }
    if (errores.length > 0) {
        errores = errores.substring(0, errores.length - 2);
        if (toast) {
            toastr.warning(errores);
        }
    }

    return errores;
}

function MostrarModalGeneral(data, title, icon, txtButton, functionButton) {
    $("#BtnSubmitModalGeneral").off('click');
    $("#BtnSubmitModalGeneral").text(txtButton);
    $("#BtnSubmitModalGeneral").on('click', functionButton);


    $("#IconTituloModalGeneral").removeClass();
    $("#IconTituloModalGeneral").addClass("text-warning " + icon);
    $("#LblTituloModalGeneral").text(title);
    $("#modalgeneralbody").html(data);
    $("#modalgeneral").modal('show');
}

function CerrarModalGeneral() {
    $("#LblTituloModalGeneral").text("");
    $("#modalgeneralbody").html("");
    $("#modalgeneral").modal('hide');
}


function ChangePass() {
    var actual = $("#passactual").val();
    var nuevo = $("#passnuevo").val();
    var conf = $("#passconf").val();

    if (actual == "" || nuevo == "") {
        toastr.warning("Debe proporcionar la contraseña actual y la nueva");
        return;
    }

    if (nuevo != conf) {
        toastr.warning("La nueva contraeña y su confirmación no coinciden");
        return;
    }


    var data = {
        __RequestVerificationToken: token,
        a: actual,
        n: nuevo
    };

    var url = baseurl + "/chpass";

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                $("#chpass").trigger("reset");
                toastr.success("La contraseña ha sido actualizada");
                                
            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );

}