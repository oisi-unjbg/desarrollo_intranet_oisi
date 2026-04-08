var InitApp = function () {
    var datepicker = {
        init: function () {
            $("#start-year-picker").datepicker({
                format: "yyyy",
                viewMode: "years",
                minViewMode: "years"
            });
            $("#start-year-picker").datepicker('setDate', new Date());

            $("#end-year-picker").datepicker({
                format: "yyyy",
                viewMode: "years",
                minViewMode: "years"
            });
            $("#end-year-picker").datepicker('setDate', new Date());

            $("#start-year-picker").on("changeDate", function (e) {
                var startYear = $("#start-year-picker").val();
                var endYear = $("#end-year-picker").val();

                if (endYear - startYear > 5 || endYear - startYear < 0) {
                    $("#end-year-picker").datepicker('setDate', new Date(startYear, 1, 1));
                }
            });
            $("#end-year-picker").on("changeDate", function (e) {
                var startYear = $("#start-year-picker").val();
                var endYear = $("#end-year-picker").val();

                if (endYear - startYear > 5 || endYear - startYear < 0) {
                    $("#start-year-picker").datepicker('setDate', new Date(endYear, 1, 1));
                }
            });
        }
    };


    var events = {
        downloadExcel: function () {
            $("#print").on("click", function () {
                var start = $("#start-year-picker").val();
                var end = $("#end-year-picker").val();
                var url = `/reporte/resumen-academico/estudiantes-desaprobados/excel?startYear=${start}&endYear=${end}`;
                window.open(url, "_blank");
            })
        },
        init: function () {
            this.downloadExcel();
        }
    }

    return {
        init: function () {
            datepicker.init();
            events.init();
        }
    };
}();

$(function () {
    InitApp.init();
});
