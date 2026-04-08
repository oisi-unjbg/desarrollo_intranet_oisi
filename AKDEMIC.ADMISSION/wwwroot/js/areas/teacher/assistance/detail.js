var InitApp = function () {

    var decodeHTMLEntities = function (str) {
        var element = document.createElement('div');

        if (str && typeof str === 'string') {
            // strip script/html tags
            str = str.replace(/<script[^>]*>([\S\s]*?)<\/script>/gmi, '');
            str = str.replace(/<\/?\w(?:[^"'>]|"[^"]*"|'[^']*')*>/gmi, '');
            element.innerHTML = str;
            str = element.textContent;
            element.textContent = '';
        }

        return str;
    };

    var postulants = {
        load: function () {
            var classroom = $("#classroom").val();

            mApp.block("#postulant-block");

            $.ajax({
                url: `/profesor/asistencia-examen/detalle/${classroom}/postulantes/get`.proto().parseURL()
            }).done(function (data) {
                $("#postulant-block").html(data);
            }).fail(function () {
                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            }).always(function () {
                mApp.unblock("#information-block");
            });
        },
        initformat: function () {
            $(".btn-download").on("click", function () {
                var classroom = $("#classroom").val();
                var btn = $(this);
                btn.addLoader();
                $.fileDownload(`/profesor/asistencia-examen/detalle/${classroom}/postulantes/asistencia/pdf`)
                    .done(function () {
                        btn.removeLoader();
                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                    })
                    .fail(function (e) {
                        btn.removeLoader();
                        var response = decodeHTMLEntities(e);
                        toastr.error(response, "Error");
                    });
            });
        },
        init: function () {
            this.load();
            this.initformat();
        }
    };

    var form = {
        upload_assistance: {
            object: $("#form_upload_assistance").validate({
                submitHandler: function (formElement, e) {
                    var formData = new FormData($(formElement)[0]);

                    mApp.block("#modal_upload_assistance");

                    var id = $("#classroom").val();
                    $.ajax({
                        url: `/profesor/asistencia-examen/detalle/${id}/cargar-asistencia-excel`,
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    }).done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        window.location.reload();
                    }).fail(function (error) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    }).always(function () {
                        mApp.unblock("#modal_upload_assistance");
                    });
                }
            })
        },
        init: function () {
            $("#form-validation").validate({
                submitHandler: function (e) {
                    mApp.block("#form-validation");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    }).fail(function (error) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    }).always(function () {
                        mApp.unblock("#form-validation");
                    });
                }
            });
        }
    };

    return {
        init: function () {
            postulants.init();
            form.init();
        },
        smallSize: function (btn) {
            $("button").removeClass("selected");
            $(btn).addClass("selected");

            $(".postulant-container").addClass("sm-font");
        },
        largeSize: function (btn) {
            $("button").removeClass("selected");
            $(btn).addClass("selected");

            $(".postulant-container").removeClass("sm-font");
        }
    };
}();

$(function () {
    InitApp.init();
})