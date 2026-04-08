var InitApp = function () {
    var form = {
        init: function () {
            $("#edit-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    var formData = new FormData($(formElement).get(0));
                    $("#btnSave").addLoader();
                    $.ajax({
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false,
                        url: $(formElement).attr("action").proto().parseURL()
                    })
                    .done(function (result) {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    })
                    .fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        $("#btnSave").removeLoader();
                    });
                }
            });
        }
    };
    var select = {
        init: function () {
            this.type.init();
        },
        type: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: `/tipo-de-enlace-externo/get`.proto().parseURL()
                }).done(function (result) {
                    $("#edit-form select[name='Type']").select2({
                        data: result.items
                    });
                    let defaultType = $("#TypeDefault").val();
                    $("#edit-form select[name='Type']").val(defaultType).trigger("change");
                });
            },
        }
    };

    var loadPicture = function () {
        $("#edit-form input[name='ImageFile']").on("change",
            function (e) {

                var tgt = e.target || window.event.srcElement,
                    files = tgt.files;

                // FileReader support
                if (FileReader && files && files.length) {
                    var fr = new FileReader();
                    fr.onload = function () {
                        $("#current-picture").attr("src", fr.result);
                    }
                    fr.readAsDataURL(files[0]);
                }
                // Not supported
                else {
                    console.log("File Reader not supported.");
                }
            });
    };



    return {
        init: function () {
            form.init();
            loadPicture();
            select.init();
        }
    }
}();

$(function () {
    InitApp.init();
})