var InitApp = function () {
    var form = {
        update: {
            init: function () {
                $("#general-form").validate({
                    submitHandler: function (e) {
                        var formData = new FormData(e);

                        mApp.block("#general-form");
                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        }).done(function () {
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                            $(".m-alert").addClass("m--hide");
                        }).fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $("#alert-txt").html(error.responseText);
                            else $("#alert-txt").html(_app.constants.ajax.message.error);

                            $("#alert").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#general-form");
                        });

                        return false;
                    }
                });
            }
        }
    };

    var events = {
        init: function () {
            $("[name='DocType']").on("change", function () {
                var value = $(this).is(":checked");

                if (value) {
                    $("#div_input").removeClass("d-none");
                    $("#div_file").addClass("d-none");

                    $("#File").val(null).trigger("change");
                    $(".custom-file-label").text("Seleccione un archivo");

                } else {
                    $("#div_input").addClass("d-none");
                    $("#div_file").removeClass("d-none");

                    $("#Title").val(null).trigger("change");
                }
            })
        }
    }

    return {
        init: function () {
            form.update.init();
            events.init();
        }
    }
}();

$(function () {
    InitApp.init();
});