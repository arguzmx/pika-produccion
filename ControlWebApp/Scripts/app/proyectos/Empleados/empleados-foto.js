var $image = "";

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
    var url = baseurl + "/SavePicEmpleado";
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