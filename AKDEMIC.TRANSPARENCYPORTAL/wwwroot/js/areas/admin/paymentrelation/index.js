var InitApp = function () {
    var form = {
        update: {
            init: function () {
                $("#general-form").validate({
                    submitHandler: function (formElement, e) {
                        var formData = new FormData(formElement);
                        formData.append("IsUrl", $("#select_tariff").val() == 1)
                        mApp.block("#general-form");
                        $.ajax({
                            url: $(formElement).attr("action"),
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

                $("#general-form-2").validate({
                    submitHandler: function (formElement, e) {
                        var formData = new FormData(formElement);
                        formData.append("IsUrl", $("#select_tupa").val() == 1)
                        mApp.block("#general-form");
                        $.ajax({
                            url: $(formElement).attr("action"),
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

    var select = {
        init: function () {
            $("#select_tariff").select2({
                minimumResultsForSearch: -1
            });

            $("#select_tariff").on("change", function () {
                var type = $(this).val();

                if (type == 1) {
                    $("#div_url").removeClass("d-none");
                    $("#div_file").addClass("d-none");
                } else {
                    $("#div_url").addClass("d-none");
                    $("#div_file").removeClass("d-none");
                }
            })

            $("#select_tupa").select2({
                minimumResultsForSearch: -1
            });

            $("#select_tupa").on("change", function () {
                var type = $(this).val();

                if (type == 1) {
                    $("#div_url_tupa").removeClass("d-none");
                    $("#div_file_tupa").addClass("d-none");
                } else {
                    $("#div_url_tupa").addClass("d-none");
                    $("#div_file_tupa").removeClass("d-none");
                }
            })
        }
    }

    return {
        init: function () {
            select.init();
            form.update.init();
        }
    }
}();

$(function () {
    InitApp.init();
});