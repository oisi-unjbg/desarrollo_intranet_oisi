app.controller('index', function (readParameters, $scope, $http) {

    $scope.type = 0;

    $scope.SectionId = readParameters.get("s");

    $scope.filter = {
        type: '0',
        unitId: null,
        status: '0',
        name: ''
    };

    $scope.units = [];

    $http({
        method: 'GET',
        url: `/web/unit/${$scope.SectionId}/get`,
        params: { s: $scope.SectionId }
    }).then(function (result) {
        $scope.units.push({ id: null, name: 'Todos' });
        for (var i = 0; i < result.data.length; i++) {
            $scope.units.push({ id: result.data[i].id, name: result.data[i].name });
        }
    }).catch(function () {
        $scope.units = [];
    });

    $scope.id = "#data";

    $scope.options = {
        language: language,
        ordering: false,
        responsive: true,
        paging: true,
        processing: true,
        bFilter: false,
        serverSide: true,
        ajax: {
            url: `/reports/list`,
            data: function (data) {
                data.s = $scope.SectionId;
                data.type = $scope.filter.type;
                data.name = $scope.filter.name;
                data.unitId = $scope.filter.unitId;
                data.status = $scope.filter.status;

                delete data.serach;
                for (var i = 0; i < data.columns.length; i++) {
                    delete data.columns[i].search;
                    delete data.columns[i].orderable;
                    delete data.columns[i].searchable;
                }
            }
        },
        columns: [
            {
                data: null,
                render: function (data, type, row, meta) {
                    return `<img src="${data.src}.svg" />`;
                }
            },
            { data: "name" },
            { data: "unit" },
            { data: "start" },
            { data: "end" },
            { data: "max" },
            { data: "min" },
            { data: "avg" },
            { data: "appr" },
            { data: "nappr" },
            { data: "nr" },
            {
                data: null,
                render: function (data, type, row, meta) {
                    return `<i data-id='${data.id}' data-name='${data.name}' class="fa fa-eye detail" style="cursor: pointer;font-size:12px;"></i>`;
                }
            }
        ]
    };

    $scope.download = function () {
        var s = $scope.SectionId;
        var type = $scope.filter.type;
        var name = $scope.filter.name;
        var u = $scope.filter.unitId;
        var status = $scope.filter.status;
        document.location.href = `/reports/list/download?s=${s}&type=${type}&name=${name}&u=${u}&status=${status}`;
    };

    $scope.loadDatatable = function () {
        if ($scope.datatable !== undefined) {
            $scope.datatable.clear().destroy();
        }

        $scope.datatable = $($scope.id).DataTable($scope.options);

        $($scope.id).on('click', '.detail', function () {
            var id = $(this).data("id");
            var name = $(this).data("name");
            $scope.detail(id, name);
        });
    };

    $scope.loadDatatable();

    $scope.search = function () {
        $scope.datatable.ajax.reload();
    };

    $scope.lang = function () {
        Highcharts.setOptions({
            lang: {
                contextButtonTitle: "Opciones",
                viewFullscreen: "Ver en pantalla completa",
                printChart: "Imprimir",
                downloadPNG: "Descargar PNG",
                downloadJPEG: "Descargar JPEG",
                downloadPDF: "Descargar PDF",
                downloadSVG: "Descargar SVG",
                downloadCSV: "Descargar CSV",
                downloadXLS: "Descargar XLS",
                openInCloud: "Abrir editor online"
            }
        });
    };

    $scope.credits = {
        text: 'Fuente: Aula Virtual',
        href: ''
    };

    $scope.buttons = {
        contextButton: {
            menuItems: ["viewFullscreen", "printChart", "separator", "downloadPNG", "downloadJPEG", "downloadPDF", "downloadSVG"]
        }
    };

    $scope.lang();

    $scope.detail = function (id, name) {

        $http({
            method: 'GET',
            url: `/reports/notas`,
            params: {
                s: $scope.SectionId,
                id: id
            }
        }).then(function (result) {
            $scope.showGraphics = true;

            Highcharts.chart('detail', {
                title: {
                    text: `Distribución de notas - ${name}`
                },
                xAxis: [{
                    endOnTick: false,
                    title: { text: 'Notas' },
                    alignTicks: true
                }, {
                    endOnTick: false,
                    title: { text: 'Calificaciones' },
                    alignTicks: true,
                    opposite: true
                }],
                yAxis: [{
                    endOnTick: false,
                    title: { text: 'Notas' }
                }, {
                    endOnTick: false,
                    title: { text: 'Histogram' },
                    opposite: true
                }],
                series: [{
                    name: 'Calificaciones',
                    type: 'histogram',
                    xAxis: 1,
                    yAxis: 1,
                    baseSeries: 's1',
                    zIndex: -1,
                    tooltip: {
                        pointFormat: '<span style="font-size: 10px">{point.x:.2f} - {point.x2:.2f}</span><br/><span style="color:{point.color}">●</span> {series.name} <b>{point.y}</b><br/>',
                    }
                }, {
                    name: 'Notas',
                    type: 'scatter',
                    data: result.data,
                    id: 's1',
                    marker: {
                        radius: 1.5
                    },
                    tooltip: {
                        pointFormat: '{point.y}'
                    }
                }],
                credits: $scope.credits,
                exporting: {
                    showTable: true,
                    buttons: $scope.buttons
                },
            });
        }).catch(function () {
        });
    };

    $scope.consolidatedSearch = function () {

        var activity = "";

        switch ($scope.filter2.type) {
            case "1": activity = "examen"; break;
            case "2": activity = "tarea"; break;
            case "3": activity = "foro"; break;
        }

        $http({
            method: 'GET',
            url: `/reports/reporte-actividades`,
            params: {
                s: $scope.SectionId,
                type: $scope.filter2.type
            }
        }).then(function (result) {
            Highcharts.chart('consolidated1', {
                chart: {
                    type: 'column'
                },
                title: {
                    text: `Distribución porcentual de estado de notas por ${activity}`
                },
                xAxis: {
                    categories: result.data.categories
                },
                yAxis: {
                    min: 0,
                    title: {
                        text: 'Porcentaje de alumnos'
                    },
                    labels: {
                        formatter: function () {
                            return this.value + ' %';
                        }
                    }
                },
                tooltip: {
                    pointFormat: '<span style="color:{series.color}">{series.name}</span>: <b>{point.y}</b> ({point.percentage:.0f}%)<br/>',
                    shared: true
                },
                plotOptions: {
                    column: {
                        stacking: 'percent'
                    }
                },
                series: [{
                    name: 'Aprobados',
                    data: result.data.approved
                }, {
                    name: 'Desaprobados',
                    data: result.data.disapproved
                }, {
                    name: 'No rindió',
                    data: result.data.nr
                }],
                credits: $scope.credits,
                exporting: {
                    showTable: true,
                    buttons: $scope.buttons
                },
            });

            Highcharts.chart('consolidated2', {
                chart: {
                    type: 'column'
                },
                title: {
                    text: `Cantidad de notas según estado por ${activity}`
                },
                xAxis: {
                    categories: result.data.categories,
                    crosshair: true
                },
                yAxis: {
                    min: 0,
                    title: {
                        text: 'Cantidadd de alumnos'
                    }
                },
                tooltip: {
                    headerFormat: '<span style="font-size:10px">{point.key}</span><table>',
                    pointFormat: '<tr><td style="color:{series.color};padding:0">{series.name}: </td>' +
                        '<td style="padding:0"><b>{point.y}</b></td></tr>',
                    footerFormat: '</table>',
                    shared: true,
                    useHTML: true
                },
                plotOptions: {
                    column: {
                        pointPadding: 0.2,
                        borderWidth: 0
                    }
                },
                series: [{
                    name: 'Aprobados',
                    data: result.data.approved

                }, {
                    name: 'Desaprobados',
                    data: result.data.disapproved

                }, {
                    name: 'No rindió',
                    data: result.data.nr

                }],
                credits: $scope.credits,
                exporting: {
                    showTable: true,
                    buttons: $scope.buttons
                },
            });

            Highcharts.chart('consolidated3', {
                chart: {
                    type: 'column'
                },
                title: {
                    text: `Distribución porcentual de nivel de logro por ${activity}`
                },
                xAxis: {
                    categories: result.data.categories
                },
                yAxis: {
                    min: 0,
                    title: {
                        text: 'Porcentaje de alumnos'
                    },
                    labels: {
                        formatter: function () {
                            return this.value + ' %';
                        }
                    }
                },
                tooltip: {
                    pointFormat: '<span style="color:{series.color}">{series.name}</span>: <b>{point.y}</b> ({point.percentage:.0f}%)<br/>',
                    shared: true
                },
                plotOptions: {
                    column: {
                        stacking: 'percent'
                    }
                },
                series: [{
                    name: 'Deficiente 0-10',
                    data: result.data.l0
                }, {
                    name: 'Regular 11-13',
                    data: result.data.l1
                }, {
                    name: 'Bueno 14-16',
                    data: result.data.l2
                }, {
                    name: 'Excelente 17-20',
                    data: result.data.l3
                }],
                credits: $scope.credits,
                exporting: {
                    showTable: true,
                    buttons: $scope.buttons
                },
            });

        }).catch(function () {

        });
    };

    $scope.resultSearch = function () {

        $http({
            method: 'GET',
            url: `/reports/reporte-consolidado`,
            params: {
                s: $scope.SectionId
            }
        }).then(function (result) {
            Highcharts.chart('total1', {
                chart: {
                    plotBackgroundColor: null,
                    plotBorderWidth: null,
                    plotShadow: false,
                    type: 'pie'
                },
                title: {
                    text: 'Distribución porcentual de estado de notas'
                },
                tooltip: {
                    pointFormat: '{series.name}: <b>{point.percentage:.1f}%</b>'
                },
                accessibility: {
                    point: {
                        valueSuffix: '%'
                    }
                },
                plotOptions: {
                    pie: {
                        allowPointSelect: true,
                        cursor: 'pointer',
                        dataLabels: {
                            enabled: true,
                            format: '<b>{point.name}</b>: {point.percentage:.2f} %'
                        }
                    }
                },
                series: [{
                    name: 'Brands',
                    colorByPoint: true,
                    data: [{
                        name: 'Aprobados',
                        y: result.data.approved.reduce((a, b) => a + b, 0)
                    }, {
                        name: 'Desaprobados',
                        y: result.data.disapproved.reduce((a, b) => a + b, 0)
                    }, {
                        name: 'No rindió',
                        y: result.data.nr.reduce((a, b) => a + b, 0)
                    }]
                }],
                credits: $scope.credits,
                exporting: {
                    showTable: true,
                    buttons: $scope.buttons
                },
            });

            Highcharts.chart('total2', {
                chart: {
                    type: 'column'
                },
                title: {
                    text: `Distribución porcentual de notas según actividad`
                },
                xAxis: {
                    categories: ['Exámenes', 'Tareas', 'Foros']
                },
                yAxis: {
                    min: 0,
                    title: {
                        text: 'Porcentaje de alumnos'
                    },
                    labels: {
                        formatter: function () {
                            return this.value + ' %';
                        }
                    }
                },
                tooltip: {
                    pointFormat: '<span style="color:{series.color}">{series.name}</span>: <b>{point.y}</b> ({point.percentage:.0f}%)<br/>',
                    shared: true
                },
                plotOptions: {
                    column: {
                        stacking: 'percent'
                    }
                },
                series: [{
                    name: 'Aprobados',
                    data: result.data.approved
                }, {
                    name: 'Desaprobados',
                    data: result.data.disapproved
                }, {
                    name: 'No rindió',
                    data: result.data.nr
                }],
                credits: $scope.credits,
                exporting: {
                    showTable: true,
                    buttons: $scope.buttons
                },
            });

            Highcharts.chart('total3', {
                chart: {
                    type: 'column'
                },
                title: {
                    text: `Distribución porcentual de nivel de logro por actividad`
                },
                xAxis: {
                    categories: ['Exámenes', 'Tareas', 'Foros']
                },
                yAxis: {
                    min: 0,
                    title: {
                        text: 'Porcentaje de alumnos'
                    },
                    labels: {
                        formatter: function () {
                            return this.value + ' %';
                        }
                    }
                },
                tooltip: {
                    pointFormat: '<span style="color:{series.color}">{series.name}</span>: <b>{point.y}</b> ({point.percentage:.0f}%)<br/>',
                    shared: true
                },
                plotOptions: {
                    column: {
                        stacking: 'percent'
                    }
                },
                series: [{
                    name: 'Deficiente 0-10',
                    data: result.data.l0
                }, {
                    name: 'Regular 11-13',
                    data: result.data.l1
                }, {
                    name: 'Bueno 14-16',
                    data: result.data.l2
                }, {
                    name: 'Excelente 17-20',
                    data: result.data.l3
                }],
                credits: $scope.credits,
                exporting: {
                    showTable: true,
                    buttons: $scope.buttons
                },
            });

        }).catch(function () {

        });
    };

    $scope.resultSearch();
});