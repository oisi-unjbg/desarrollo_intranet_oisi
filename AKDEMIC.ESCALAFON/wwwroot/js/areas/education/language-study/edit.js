var InitApp = function () {
    var form = {
        init: function () {
            $("#edit-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    showPageLoaderForSaving();
                    var formData = new FormData($(formElement).get(0));
                    $("#edit-form input, select, .btn-submit").attr("disabled", true);

                    $.ajax({
                        type: formElement.method,
                        url: formElement.action,
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (result) {
                            location.href = `/educacion/usuarios/${result.userId}/idiomas/${result.studyId}/detalle`.proto().parseURL();
                        })
                        .fail(function (e) {
                            $("#edit-form input, select, .btn-submit").attr("disabled", false);
                            hidePageLoader();
                            showToastrFail(e.responseText);
                        });
                }
            });
        }
    };

    var select = {
        init: function () {
            this.level.init();
            this.workerStudyModality.init();
            this.language.init();
        },
        language: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: ("/idiomas/get").proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#LanguageId").select2({
                        data: result,
                    });

                    var defaultLanguage = $("#LanguageIdDefault").val();

                    if (defaultLanguage !== _app.constants.guid.empty && defaultLanguage != null && defaultLanguage != undefined) {
                        $("#LanguageId").val(defaultLanguage).trigger("change");
                    }
                });
            }
        },
        level: {
            init: function () {
                $("#Level").select2();
            }
        },
        workerStudyModality: {
            init: function () {
                $("#WorkerStudyModality").select2();
            }
        }

    };

    return {
        init: function () {
            $(".btn-back").on("click", function () {
                var userid = $(this).data("userid");
                window.location.href = `/educacion/usuarios/${userid}`
            });
            form.init();
            select.init();
        }
    };
}();

$(function () {
    InitApp.init();
});
