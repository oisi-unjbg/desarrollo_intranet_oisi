var TutoringPlan = function () {

    var uploadForm = null;

    var formm = {
        submit: function (form) {
            var formData = new FormData($(form)[0]);
            $("#plan_form input").attr("disabled", true);
            $("#btnUpload").addLoader();
            $.ajax({
                url: $(form).attr("action"),
                type: "POST",
                data: formData,
                contentType: false,
                processData: false
            })
                .always(function () {
                    $("#plan_form input").attr("disabled", false);
                    $("#btnUpload").removeLoader();
                })
                .done(function () {
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    $("#btn_download_plan").removeClass("m--hide").show();
                    $("#no_file_uploaded_template").addClass("m--hide").hide();
                    formm.reset();
                })
                .fail(function (e) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    if (e.responseText != null) {
                        $("#alert_text").html(e.responseText);
                    }
                    else $("#alert_text").html(_app.constants.toastr.message.error.task);
                    $("#alert").removeClass("m--hide").show();
                    mApp.scrollTop();
                });
        },
        reset: function () {
            uploadForm.resetForm();
            $("#file-plan").val('');
            $("#file-plan-label").text('Selecciona un archivo...');
        }
    };

    var validate = {
        init: function () {
            uploadForm = $("#plan_form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    formm.submit(formElement);
                }
            });
        }
    };

    var events = {
        init: function () {
            $("#btn_download_template").on("click", function () {
                $.fileDownload(`/coordinador/plan/descargar-plantilla`.proto().parseURL())
                        .done(function () {
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                        }).fail(function () {
                            toastr.error("No se pudo descargar el archivo", "Error");
                        });
            });
            $("#btn_download_plan").on("click", function () {
                $.fileDownload(`/coordinador/plan/descargar-plan`.proto().parseURL())
                        .done(function () {
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                        }).fail(function () {
                            toastr.error("No se pudo descargar el archivo", "Error");
                        });
            });
        }
    }

    return {
        init: function () {
            events.init();
            validate.init();
        }
    }
}();

$(function () {
    TutoringPlan.init();
});