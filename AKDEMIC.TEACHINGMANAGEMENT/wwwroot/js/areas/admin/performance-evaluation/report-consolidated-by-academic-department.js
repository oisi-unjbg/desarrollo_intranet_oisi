var index = function () {

    var PerformanceEvaluationId = $("#PerformanceEvaluationId").val();

    var datatable = {
        report: {
            object : null,
            options: {
                bPaginate: false,
                bLengthChange: false,
                bFilter: false,
                bInfo: false,
              
                ajax: {
                    url: `/admin/evaluacion-desempenio/${PerformanceEvaluationId}/reportes/departamentos-academicos-encuestados/get`.proto().parseURL(),
                    method: 'GET',
                    dataSrc: "",
                    data: function (data) {
                        delete data.columns;
                    },
                    complete: function (e) {
                        var result = JSON.parse(e.responseText);

                        $.each(result, function (i, v) {
                            higchart.averageByAcademicDeparment.push([
                                v.academicDepartment, v.average
                            ])
                        })

                        $.each(result, function (i, v) {
                            higchart.teachersByAcademicDeparment.push([
                                v.academicDepartment, v.teachersSurveyed
                            ])
                        })

                        higchart.init();
                    },
                },
                columns: [
                    {
                        title: "Departamento Académico",
                        data: "academicDepartment"
                    },
                    {
                        title: "Docentes Encuestados",
                        data: "teachersSurveyed"
                    },
                    {
                        title: "Promedio",
                        data : "average"
                    },
                    {
                        title: "Periodo Académico",
                        data : "term"
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'EXCEL',
                        action: function (e, dt, node, config) {
                            var url = `/admin/evaluacion-desempenio/${PerformanceEvaluationId}/reportes/departamentos-academicos-encuestados/get-excel`;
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

    var higchart = {
        averageByAcademicDeparment: [],
        teachersByAcademicDeparment : [],
        buttons : {
            contextButton: {
                menuItems: ["viewFullscreen", "printChart", "separator", "downloadPNG", "downloadJPEG", "downloadPDF", "downloadSVG", "separator", "downloadCSV", "downloadXLS"]
            }
        },
        init: function () {

            Highcharts.chart('chart_container', {
                title: {
                    text: 'Promedio por departamento'
                },
                chart: {
                    type: 'column'
                },
                xAxis: {
                    type: 'category'
                },
                yAxis: {
                    min: 0,
                    title: {
                        text: 'Valor'
                    }
                },
                legend: {
                    enabled: false
                },
                credits: {
                    text: '',
                    href: ''
                },
                tooltip: {
                    pointFormat: 'Promedio: <b>{point.y}</b>'
                },
                series: [{
                    name: "Evaluadores",
                    data:
                        higchart.averageByAcademicDeparment
                }],
                exporting: {
                    buttons: higchart.buttons
                },
            });

            Highcharts.chart('chart_container_2', {
                title: {
                    text: 'Docentes encuestados por Departamento Académico'
                },
                chart: {
                    type: 'column'
                },
                xAxis: {
                    type: 'category'
                },
                yAxis: {
                    min: 0,
                    title: {
                        text: 'Valor'
                    }
                },
                legend: {
                    enabled: false
                },
                credits: {
                    text: '',
                    href: ''
                },
                tooltip: {
                    pointFormat: 'Cantidad: <b>{point.y}</b>'
                },
                series: [{
                    name: "Evaluadores",
                    data:
                        higchart.teachersByAcademicDeparment
                }],
                exporting: {
                    buttons: higchart.buttons
                },
            });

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