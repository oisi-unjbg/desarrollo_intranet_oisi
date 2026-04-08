var InitApp = function () {

    var select = {
        term: {
            init: function () {
                $.ajax({
                    url: "/periodos/get".proto().parseURL()
                }).done(function (data) {
                    $("#term_select").select2({
                        data: data.items
                    });

                    //if (data.selected !== null) {
                    //    $("#term_select").val(data.selected);
                    //    $("#term_select").trigger("change.select2");
                    //}
                });
            }
        }
    };

    var events = {
        downloadExcel: function () {
            $("#print").on("click", function () {
                var term = $("#term_select").val();
                if (term == null) {
                    toastr.error("Debe seleccionar un periodo académico", _app.constants.toastr.title.error);
                    return;
                }
                var url = `/reporte/resumen-academico/distribucion-por-tiempo/excel?termId=${term}`;
                window.open(url, "_blank");
            })
        },
        init: function () {
            this.downloadExcel();
        }
    }

    return {
        init: function () {
            select.term.init();
            events.init();
        }
    };
}();

$(function () {
    InitApp.init();
});
