var index = function () {

    var PerformanceEvaluationId = $("#PerformanceEvaluationId").val();

    var datatable = {
        result: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/evaluacion-desempenio/resultados-publicados/get-datatable`,
                    type: "GET",
                    data: function (data) {
                        data.performanceEvaluationId = PerformanceEvaluationId;
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "userName",
                        title: "Usuario"
                    },
                    {
                        data: "fullName",
                        title: "Nombre del Usuario"
                    },
                    {
                        data: "academicDepartment",
                        title: "Departamento Académico"
                    },
                    {
                        data: "baseScore",
                        title: "Puntaje Máximo"
                    },
                    {
                        data: "qualification",
                        title: "Puntaje Obtenido"
                    },
                    {
                        data: null,
                        title: "Nota Vigesimal",
                        render: function (row) {
                            var result = row.qualification * 20 / row.baseScore;
                            result = Number(Math.round(result + 'e' + 2) + 'e-' + 2);
                            return result.toFixed(2);
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'Excel',
                        action: function (e, dt, node, config) {
                            console.log("adsasd");
                            var url = `/admin/evaluacion-desempenio/resultados-publicados/get-excel?performanceEvaluationId=${PerformanceEvaluationId}`;
                            window.open(url, "_blank");
                        }
                    }
                ]
            },
            reload: function () {
                datatable.result.object.ajax.reload();
            },
            init: function () {
                datatable.result.object = $("#result-datatable").DataTable(datatable.result.options);
            }
        },
        init: function () {
            datatable.result.init();
        }
    }

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.result.reload();
            })
        },
        init: function () {
            events.onSearch();
        }
    }

    return {
        init: function () {
            datatable.init();
            events.init();
        }
    }
}();

$(() => {
    index.init();
});