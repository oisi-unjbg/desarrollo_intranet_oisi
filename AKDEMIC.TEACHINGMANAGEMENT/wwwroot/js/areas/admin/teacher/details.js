var detail = function () {

    var teacherId = $("#id").val();


    var select = {
        init: function () {
            $("#search").select2({
                width: "100%",
                placeholder: "Buscar...",
                ajax: {
                    url: "/profesores/get/v2".proto().parseURL(),
                    dataType: "json",
                    data: function (params) {
                        return {
                            term: params.term,
                            page: params.page
                        };
                    },
                    cache: true
                },
                escapeMarkup: function (markup) {
                    return markup;
                },
                minimumInputLength: 3
            });

            $("#search").on("change", function () {
                var id = $("#search").val();
                window.location.href = `/admin/docentes/detalles/${id}`.proto().parseURL();
            });
        }
    }

    return {
        init: function () {
            select.init();
        }
    }
}();

$(() => {
    detail.init();
});
