var InitApp = function () {

    var summernote = {
        init: function () {
            $(".summernote").summernote({
                height: 1122.52,
                //toolbar: [
                //    ['fontsize', ['fontsize']],
                //]
            });
            $('.summernote').summernote('fontName', 'Arial');

            $('.note-frame').addClass('note-document');
            $('.note-editing-area').addClass('a4');
        }
    }

    var digitalSignature = {
        events: function () {
            $("#pdf-save-btn").click(function () {
                mApp.block(".m-portlet__body");

                $.ajax({
                    url: "/dependencia/documentos-digitales/guardar".proto().parseURL(),
                    type: "POST",
                    data: {
                        id: $("#document-id").val(),
                        html: $("#document-html").val(),
                        fileName: $("#document-name").val()
                    }
                }).done(function (data) {
                    toastr.success("Archivo guardado satisfactoriamente", "Éxito");
                }).fail(function (error) {
                    toastr.error("Ocurrió un problema en el serviddor", "Error");
                }).always(function () {
                    mApp.unblock(".m-portlet__body");
                });
            });

            $("#pdf-sign-btn").click(function () {
                mApp.block(".m-portlet__body");

                if ($.trim($('#document-name').val()) == '') {
                    alert('Debe ingresar un nombre del documento');
                    return;
                }

                $.ajax({
                    url: "/dependencia/documentos-digitales/guardar-pdf".proto().parseURL(),
                    type: "POST",
                    data: {
                        id: $("#document-id").val(),
                        html: $("#document-html").val(),
                        fileName: $("#document-name").val()
                    }
                }).done(function (data) {
                    toastr.success("Archivo guardado satisfactoriamente", "Éxito");
                    window.location.href = `/dependencia/documentos-digitales/firmar/${$("#document-id").val()}`.proto().parseURL();
                }).fail(function (error) {
                    toastr.error("Ocurrió un problema en el serviddor", "Error");
                }).always(function () {
                    mApp.unblock(".m-portlet__body");
                });
            });
        }
    }

    var form = {
        template: {
            object: null,
            init: function () {
                this.object = $("#template-form").validate({
                    submitHandler: function (e) {
                        mApp.block("#template-form");

                        $.ajax({
                            url: $(e).attr("action"),
                            type: "GET",
                            data: {
                                id: $("#template-select").val()
                            }
                        }).done(function (data) {
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            $(".modal").modal('hide');
                            $(".summernote").summernote('code', data.html);
                        }).fail(function (error) {
                            toastr.success(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }).always(function () {
                            mApp.unblock("#template-form");
                        });
                    }
                });
            }
        }
    };

    var select = {
        template: {
            init: function () {
                $.ajax({
                    url: "/dependencia/documentos-digitales/plantillas/get".proto().parseURL()
                }).done(function (data) {
                    $("#template-select").select2({
                        data: data
                    });
                });
            }
        },
    };

    return {
        init: function () {
            summernote.init();
            digitalSignature.events();
            select.template.init();
            form.template.init();
        }
    }
}();

$(function () {
    InitApp.init();
});