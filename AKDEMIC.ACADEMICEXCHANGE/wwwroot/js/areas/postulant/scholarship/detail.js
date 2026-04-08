var detail = function () {

    var scholarshipId = $("#Id").val();

    var requirements = {
        load: function () {
            mApp.block('#scholarship_files', {
                message: 'Cargando documentos..'
            });

            $.ajax({
                url: `/postulante/becas/get-archivos/${scholarshipId}`
            })
                .done(function (e) {
                    var newHtml = "";
                    $.each(e, function (i, v) {
                        var url = `/descargar/becas/documentos/${v.id}`;
                        newHtml += `<li>${v.name} : Descargar <a href="${url}" class="m-link m--font-boldest">Aqui</a></li>`;
                    });
                    $("#ul_files").append(newHtml);
                })
                .fail(function (e) {

                })
                .always(function () {
                    mApp.unblock("#scholarship_files");
                });
        },
        init: function () {
            this.load();
        }
    };
    var galleryButton = {
        init: function () {
            $(".btn-gallery").on("click", function () {
                var id = $(this).data("id");
                window.location.href = `/postulante/galeria/${id}`.proto().parseURL();
            });
        }
    };
     var questionnaireButton = {
         init: function () {
             $(".btn-questionnaire").on("click", function () {
                 var id = $(this).data("id");
                 window.location.href = `/postulante/formulario/${id}`.proto().parseURL();
             });
         }
     };

    return {
        init: function () {
            requirements.init();
            galleryButton.init();
            questionnaireButton.init();
        }
    };
}();

$(function () {
    detail.init();
})