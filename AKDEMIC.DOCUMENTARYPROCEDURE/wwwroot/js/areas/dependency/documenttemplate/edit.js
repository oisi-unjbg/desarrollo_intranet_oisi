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
        }
    }

    var form = {
        create: {
            object: null,
            init: function () {
                this.object = $("#create-form").validate({
                    submitHandler: function (e) {
                        mApp.block("#create-form");

                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: $(e).serialize()
                        }).done(function () {
                            $(".m-alert").addClass("m--hide");

                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        }).fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                            else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);

                            $("#add_form_msg").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#create-form");
                        });
                    }
                });
            }
        }
    };

    return {
        init: function () {
            summernote.init();
            //form.create.init();
        }
    }
}();

$(function () {
    InitApp.init();
});