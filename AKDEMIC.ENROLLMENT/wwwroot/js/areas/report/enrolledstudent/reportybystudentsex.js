var index = function () {

    var select = {
        load: function () {
            $.ajax({
                url: "/periodos/get"
            })
                .done(function (data) {
                    $("#term_select").select2({
                        data: data.items
                    });
                    if (data.selected !== null) {
                        $("#term_select").val(data.selected);
                        $("#term_select").trigger("change.select2");
                    }
                    $("#print_pdf").attr("disabled", false);
                })
        },
        init: function () {
            select.load();
        }
    };


    var events = {
        onPrintPdf: function () {
            $("#print_pdf").on("click", function () {
                var termId = $("#term_select").val();
                var url = `/reporte/matricula-alumnos/por-genero/pdf?termId=${termId}`;
                window.open(url, "_blank");
            })
        },
        init: function () {
            this.onPrintPdf();
        }
    }

    return {
        init: function () {
            select.init();
            events.init();
        }
    }
}();

$(() => {
    index.init();
})