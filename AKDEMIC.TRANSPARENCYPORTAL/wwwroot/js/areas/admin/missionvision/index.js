var index = function () {

    var summernote = {
        init: function () {
            $(".mv_summernote").summernote({
                lang: "es-ES",
                airMode: false,
                height: 350,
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
            })
        }
    };

    var events = {
        onChangeImage: function () {
            $(".input_image").bind("change", function () {
                var input = this;
                var number = $(this).data("number");

                if (input.files && input.files[0]) {
                    var reader = new FileReader();
                    reader.onload = function (e) {
                        $(`[name='[${number}].ImageDiv']`).attr('src', e.target.result);
                    }
                    reader.readAsDataURL(input.files[0]);
                }
            })
        },
        onDeleteImage: function () {
            $("#clean_image").on("click", function () {

                mApp.block(".m-portlet__body", {
                    message: "Guardando datos..."
                });

                $.ajax({
                    url: `/administrador/limpiar-imagen-reglamento`,
                    type : "POST"
                })
                    .done(function () {
                        window.location.reload();
                    })
            })
        },
        init: function () {
            this.onDeleteImage();
            this.onChangeImage();
        }
    }

    return {
        init: function () {
            summernote.init();
            events.init();
        }
    }
}();

$(() => {
    index.init();
});

