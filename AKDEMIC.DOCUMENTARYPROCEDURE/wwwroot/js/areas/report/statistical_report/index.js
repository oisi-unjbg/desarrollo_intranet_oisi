var index = function () {

    var select = {
        year: {
            init: function () {
                $("#year_select").select2();

                $("#year_select").on("change", function () {
                    events.loadReport();
                })
            }
        },
        init: function () {
            select.year.init();
        }
    }

    var events = {
        loadReport: function () {
            mApp.block("#report_container", {
                message: "Cargando reporte..."
            })

            $.ajax({
                url: `/reportes/estadistica-anual/get?year=${$("#year_select").val()}&dependencyId=${1}`,
                type :"GEt"
            })
                .done(function (e) {

                    $("#report_container").html(e);
                })
        },
        onReportExcel: function () {
            $("#report_container").on("click", ".btn_report_excel", function () {
                var url = `/reportes/estadistica-anual/excel?year=${$("#year_select").val()}`;
                window.open(url, "_blank");
            })
        },
        init: function () {
            this.loadReport();
            this.onReportExcel();
        }
    }

    return {
        init: function () {
            events.init();
            select.init();
        }
    }
}();

$(() => {
    index.init();
});