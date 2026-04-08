var InitApp = function () {
    var form = {
        init: function () {
            $("#add-form").validate({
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
                        var id = result;
                        location.href = `/admin/gestion-enlaces-externos/${id}/editar`.proto().parseURL();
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
                    $("#add-form select[name='Type']").select2({
                        data: result.items
                    });
                });
            },
        }
    };

    var loadPicture = function () {
        $("#add-form input[name='ImageFile']").on("change",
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