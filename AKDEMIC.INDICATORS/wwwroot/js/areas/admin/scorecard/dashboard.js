var Datatable = function () {
    var id = "#datatable";
    var select = ".m-portlet__body .row .col-sm-3 select";
    var datatable;

    var options = {
        pagination: false,
        data: {
            source: {
                read: {
                    method: "GET"
                }
            }
        },
        columns: [
            {
                field: "balance",
                title: "Dimensión",
                width: 150
            },
            {
                field: "detail",
                title: "Nombre"
            },
            {
                field: "standard",
                title: "Estándar Relacionado"
            },
            {
                field: "value",
                title: "Porcentaje",
                width: 100
            }
        ]
    };

    var loadDatatable = function () {
        if (datatable !== undefined)
            datatable.destroy();
        options.data.source.read.url = (`/admin/gestion-calidad/get/detalle/${$(select).val()}`).proto().parseURL();
        datatable = $(id).mDatatable(options);
    };
    return {
        init: function () {
            loadDatatable();
        },
        reload: function () {
            datatable.reload();
        }
    }
}();

var Data = function () {
    var select = ".m-portlet__body .row .col-sm-3 select";
    var events = {
        init: function () {
            $(".m-portlet__body .row .col-sm-3 .btn-primary").on("click", function () {
                Datatable.init();
                $(".m-portlet__body .row .col-md-3").show();
                mApp.block(".m-portlet__body .row .col-md-3", { type: "loader", message: "Cargando..." });
                $.ajax({
                    url: `/admin/gestion-calidad/resumen/${$(select).val()}`.proto().parseURL()
                }).done(function (result) {
                    if (result.d1 == -1)
                        result.d1 = 0;
                    if (result.d2 == -1)
                        result.d2 = 0;
                    if (result.d3 == -1)
                        result.d3 = 0;
                    if (result.d4 == -1)
                        result.d4 = 0;

                    result.d1 = parseFloat(result.d1.toFixed(1));
                    result.d2 = parseFloat(result.d2.toFixed(1));
                    result.d3 = parseFloat(result.d3.toFixed(1));
                    result.d4 = parseFloat(result.d4.toFixed(1));

                    Highcharts.chart('d1', Highcharts.merge(gaugeOptions, {
                        yAxis: {
                            min: 0,
                            max: 100
                        },
                        credits: {
                            enabled: false
                        },
                        series: [{
                            name: 'Porcentaje',
                            data: [result.d1],
                            dataLabels: {
                                format:
                                    '<div style="text-align:center">' +
                                    '<span style="font-size:25px">{y}%</span>' +
                                    '</div>'
                            },
                            tooltip: {
                                valueSuffix: ''
                            }
                        }]
                    }));

                    Highcharts.chart('d2', Highcharts.merge(gaugeOptions, {
                        yAxis: {
                            min: 0,
                            max: 100
                        },
                        credits: {
                            enabled: false
                        },
                        series: [{
                            name: 'Porcentaje',
                            data: [result.d2],
                            dataLabels: {
                                format:
                                    '<div style="text-align:center">' +
                                    '<span style="font-size:25px">{y}%</span>' +
                                    '</div>'
                            },
                            tooltip: {
                                valueSuffix: ''
                            }
                        }]
                    }));

                    Highcharts.chart('d3', Highcharts.merge(gaugeOptions, {
                        yAxis: {
                            min: 0,
                            max: 100
                        },
                        credits: {
                            enabled: false
                        },
                        series: [{
                            name: 'Porcentaje',
                            data: [result.d3],
                            dataLabels: {
                                format:
                                    '<div style="text-align:center">' +
                                    '<span style="font-size:25px">{y}%</span>' +
                                    '</div>'
                            },
                            tooltip: {
                                valueSuffix: ''
                            }
                        }]
                    }));

                    Highcharts.chart('d4', Highcharts.merge(gaugeOptions, {
                        yAxis: {
                            min: 0,
                            max: 100
                        },
                        credits: {
                            enabled: false
                        },
                        series: [{
                            name: 'Porcentaje',
                            data: [result.d4],
                            dataLabels: {
                                format:
                                    '<div style="text-align:center">' +
                                    '<span style="font-size:25px">{y}%</span>' +
                                    '</div>'
                            },
                            tooltip: {
                                valueSuffix: ''
                            }
                        }]
                    }));

                    mApp.unblock(".m-portlet__body .row .col-md-3", { type: "loader", message: "Cargando..." });
                }).fail(function () {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                });
            });

            $(".system-select2").select2();
        }
    };

    const gaugeOptions = {
        chart: {
            type: 'solidgauge'
        },
        title: null,
        pane: {
            center: ['50%', '50%'],
            size: '100%',
            startAngle: -90,
            endAngle: 90,
            background: {
                backgroundColor:
                    Highcharts.defaultOptions.legend.backgroundColor || '#EEE',
                innerRadius: '60%',
                outerRadius: '100%',
                shape: 'arc'
            }
        },
        tooltip: {
            enabled: false
        },
        yAxis: {
            stops: [
                [0.99, '#DF5353'], 
                [0.66, '#DDDF0D'], 
                [0.33, '#55BF3B']
            ],
            lineWidth: 0,
            title: {
                y: -70
            },
            labels: {
                y: 16
            }
        },
        plotOptions: {
            solidgauge: {
                dataLabels: {
                    y: 5,
                    borderWidth: 0,
                    useHTML: true
                }
            }
        }
    };

    return {
        init: function () {
            events.init();
        }
    }
}();

$(function () {
    Data.init();
});