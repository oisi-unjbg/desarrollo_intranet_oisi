var index = function () {

    var form = {
        object: $("#main_form").validate({
            submitHandler: function (e) {
                $(".btn-submit").addLoader();

                $.ajax({
                    url: `/admin/gestion-pie-pagina/información-contacto-actualizar`,
                    type: "POST",
                    data: $(e).serialize()
                })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    })
                    .fail(function (error) {
                        toastr.error(error.responseText, "Error!");
                    })
                    .always(function () {
                        $(".btn-submit").removeLoader();
                    });
            }
        })
    }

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
                ]
            })
        }
    }


    return {
        init: function () {
            summernote.init();
        }
    }
}();

$(() => {
    index.init();
})