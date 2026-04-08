var InitApp = function () {
    var select = {
        init: function () {
            this.terms.init();
        },
        terms: {
            init: function () {
                $.ajax({
                    url: "/procesos-admision/get".proto().parseURL()
                }).done(function (result) {
                    $("#applicationTerms").select2({
                        data: result,
                    })
                        .on("change", function () {
                            chart.reload();
                        });

                    $("#applicationTerms").trigger("change");
                });
            }
        }
    };
    var chart = {
        object: null,
        getObject: function (result) {
            chart.object = Highcharts.chart('report_graph', {
                chart: {
                    type: 'column'
                },
                title: {
                    text: 'Escuelas más sugeridas a los postulantes'
                },
                subtitle: {
                    text: ''
                },
                xAxis: {
                    categories: result.categories,
                    crosshair: true
                },
                yAxis: {
                    min: 0,
                    title: {
                        text: 'Postulantes'
                    }
                },
                tooltip: {
                    headerFormat: '<span style="font-size:10px">{point.key}</span><table>',
                    pointFormat: '<tr><td style="color:{series.color};padding:0">{series.name}: </td>' +
                        '<td style="padding:0"><b>{point.y:.0f}</b></td></tr>',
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
                    name: 'Postulantes',
                    data: result.data

                }]
            });
        },
        init: function () {
            mApp.block("#report_graph_container", { type: "loader", message: "Cargando..." });
            $.ajax({
                url: ("/reporte/postulantes/test-voacional/get-chart").proto().parseURL(),
                data: {
                    applicationTermId: $("#applicationTerms").val(),
                },
                type: "GET",
                success: function (result) {
                    chart.getObject(result);
                },
                error: function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                },
                complete: function () {
                    mApp.unblock("#report_graph_container");
                }
            });

        },
        reload: function () {
            mApp.block("#report_graph_container", { type: "loader", message: "Cargando..." });

            $.ajax({
                url: ("/reporte/postulantes/test-voacional/get-chart").proto().parseURL(),
                data: {
                    applicationTermId: $("#applicationTerms").val(),
                },
                type: "GET",
                success: function (result) {
                    if (chart.object != null) {
                        chart.object.destroy();
                    }
                    chart.getObject(result);
                    chart.object.redraw();
                },
                error: function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                },
                complete: function () {
                    mApp.unblock("#report_graph_container");
                }
            });
        }
    };

    return {
        init: function () {
            select.init();
            //chart.init();
        }
    };
}();

$(function () {
    InitApp.init();
});