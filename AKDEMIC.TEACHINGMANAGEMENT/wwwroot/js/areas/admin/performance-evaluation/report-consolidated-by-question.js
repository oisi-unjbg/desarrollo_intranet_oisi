var index = function () {

    var PerformanceEvaluationId = $("#PerformanceEvaluationId").val();

    var datatable = {
        report: {
            object: null,
            options: {
                bPaginate: false,
                bLengthChange: false,
                bFilter: false,
                bInfo: false,
                ajax: {
                    url: `/admin/evaluacion-desempenio/${PerformanceEvaluationId}/reportes/reporte-por-pregunta/get`.proto().parseURL(),
                    method: 'GET',
                    dataSrc: "",
                    data: function (data) {
                        delete data.columns;
                    }
                },
                columns: [
                    {
                        title: "Pregunta",
                        data: "description"
                    },
                    {
                        title: "Promedio",
                        data: "average"
                    }

                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'EXCEL',
                        action: function (e, dt, node, config) {
                            var url = `/admin/evaluacion-desempenio/${PerformanceEvaluationId}/reportes/reporte-por-pregunta/get-excel`;
                            window.open(url, "_blank");
                        }
                    }
                ]
            },
            init: function () {
                datatable.report.object = $("#report-datatable").DataTable(datatable.report.options);
            }
        },
        init: function () {
            datatable.report.init();
        }
    }

    return {
        init: function () {
            datatable.init();
        }
    }
}();

$(() => {
    index.init();
})