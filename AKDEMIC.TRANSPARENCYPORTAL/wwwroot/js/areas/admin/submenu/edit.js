var edit = function () {

    var form = {
        init: function () {
            $("#main-form").validate({
                submitHandler: function (e) {
                    var formData = new FormData($(e)[0]);
                    $("#main-form").find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                    $.ajax({
                        url: "/administrador/sub-menu/editar",
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    }).done(function () {
                        swal({
                            type: "success",
                            title: "Hecho!",
                            text: "Opción actualizada satisfactoriamente.",
                            confirmButtonText: "Aceptar"
                        }).then(function (isConfirm) {
                            if (isConfirm) {
                                window.location.href = "/administrador/sub-menu"
                            };
                        });
                    }).fail(function () {
                        swal({
                            type: "error",
                            title: "Error",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            confirmButtonText: "Aceptar",
                            text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                        });
                    }).always(function () {
                        $("#main-form").find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                        mApp.unblock("#main-form");
                    });
                }
            });
        }
    };

    var summernote = {
        init: function () {
            $(".mv_summernote").summernote({
                lang: "es-ES",
                airMode: false,
                height: 250,
                toolbar: [
                    ['style', ['style']],
                    ['font', ['bold', 'italic', 'underline', 'strikethrough', 'superscript', 'subscript', 'clear']],
                    ['fontname', ['fontname']],
                    ['fontsize', ['fontsize']],
                    ['color', ['color']],
                    ['para', ['ol', 'ul', 'paragraph', 'height']],
                    ['table', ['table']],
                    ['insert', ['link', 'video', 'hr']],
                    ['view', ['undo', 'redo', 'fullscreen', 'codeview']]
                ]
            });
        }
    };

    var select2 = {
        menu: {
            load: function () {
                $("#Menu").select2();
            },
            init: function () {
                this.load();
            }
        },
        init: function () {
            this.menu.init();
        }
    }

    return {
        init: function () {
            summernote.init();
            select2.init();
            form.init();
        }
    }
}();

$(function () {
    edit.init();
});