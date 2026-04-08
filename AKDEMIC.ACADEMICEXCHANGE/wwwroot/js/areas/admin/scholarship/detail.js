var detail = function () {

    var scholarshipId = $("#Id").val();

    var requirements = {
        load: function () {
            mApp.block('#scholarship_files', {
                message: 'Cargando documentos..'
            });

            $.ajax({
                url: `/admin/becas/get-archivos/${scholarshipId}`
            })
                .done(function (e) {
                    var newHtml = "";
                    $.each(e, function (i, v) {
                        newHtml += `<li>${v.name} : Descargar <a href="/descargar/becas/documentos/${v.id}" class="m-link m--font-boldest">Aqui</a></li>`;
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

    var events = {
        onGallery: function () {
            $(".btn-gallery").on("click", function () {
                var id = $(this).data("id");
                window.location.href = `/admin/galeria/${id}`.proto().parseURL();
            });
        },
        onQuestionnaire: function () {
            $(".btn-questionnaire").on("click", function () {
                var id = $(this).data("id");
                window.location.href = `/admin/formulario/${id}/Detalles`.proto().parseURL();
            });
        },
        init: function () {
            this.onGallery();
            this.onQuestionnaire();
        }
    };

    return {
        init: function () {
            requirements.init();
            events.init();
        }
    };
}();

$(function () {
    detail.init();
})