var InitApp = function () {
    var modal = {
        create: {
            object: $("#add-form").validate({
                submitHandler: function (form, e) {
                    $("#btnSave").addLoader();
                    e.preventDefault();
                    var formData = new FormData($(form)[0]);
                    $.ajax({
                        url: $(form).attr("action"),
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        modal.create.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") {
                            $("#add_form_msg_txt").html(error.responseText);
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        }
                        else {
                            $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }
                        $("#add_form_msg").removeClass("m--hide").show();
                        $("#btnSave").removeLoader();
                    }).always(function () {

                    });

                    return false;
                }
            }),
            show: function () {
                $("#btnSave").removeLoader();
                $("#addModal").modal("toggle");
            },
            clear: function () {
                $("#btnSave").removeLoader();
                $("#Option").val(0).trigger("change");
                modal.create.object.resetForm();
            },
            events: function () {
                $("#addModal").on("hidden.bs.modal", function () {
                    modal.create.clear();
                });
            }
        },
        init: function () {
            this.create.events();
        }
    };

    var select2 = {
        init: function () {
            this.options.init();
        },
        options: {
            init: function () {
                $("#Option").select2();
            }
        }
    };

    var importExcel = {
        init: function () {
            $("#btn_import_excel").on("click", function () {
                modal.create.show();
            });
        }
    };
    return {
        init: function () {
            select2.init();
            importExcel.init();
            modal.init();
        }
    };
}();

$(function () {
    InitApp.init();
});