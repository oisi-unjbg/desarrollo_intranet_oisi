var admissionfolderReports = (function () {
    var charts = {
        soldvsvalidated: null,
       
        dafultIndex: 0,

        soldvsvalidatedchart: {
            reload: function (labels, datasets) {
                //var chartgenerated = charts.soldvsvalidated;

                //if (chartgenerated != null) {
                //    chartgenerated.destroy();
                //}

                //charts.soldvsvalidated = new Chart(document.getElementById("sold-vs-validates-chart-get"), {
                //    data: {
                //        labels: labels,
                //        datasets: datasets.map(function (x) {
                //            x.backgroundColor = [];
                //            for (var i = 0; i < x.data.length; i++) {
                //                x.backgroundColor.push(`#${labels[i].proto().toRGB()}`);
                //            }
                //            return x;
                //        })
                //    },
                //    options: {
                //        elements: {
                //            center: {
                //                datasetIndex: 0,
                //                mode: "dataset"
                //            }
                //        },
                //    },
                //    type: "doughnut"
                //});
                Highcharts.chart('sold-vs-validates-chart-get', {
                    //chart: {
                    //    type: 'pie'
                    //},
                    title: {
                        text: ''
                    },
                    xAxis: {
                        categories: labels
                    },
                    yAxis: {
                        min: 0,
                        title: {
                            text: ''
                        }
                    },
                    plotOptions: {
                        series: {
                            allowPointSelect: true
                        }
                    },
                    series: [{
                        type: 'column',
                        colorByPoint: true,
                        data: datasets[0].data,
                        showInLegend: false
                    }],
                    credits: {
                        text: '',
                        href: ''
                    },
                });
            },
            init: function () {
                $.ajax({
                    type: "GET",
                    url: "/reporte/carpetas-admision/vendidas-validadas/get".proto().parseURL()
                })
                    .done(function (data, textStatus, jqXHR) {
                        charts.soldvsvalidatedchart.reload(data.labels, data.datasets);

                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });

                charts.soldvsvalidatedchart.redraw();
            },
            redraw: function () {
                var facultyId = $("#select-faculties-report5").val();
                var careerId = $("#select-careers-report5").val();
                var applicationTermId = $("#select-applicationterms-report5").val();
                var termId = $("#select-terms-report5").val();
                $.ajax({
                    type: "GET",
                    url: `/reporte/carpetas-admision/vendidas-validadas/get`.proto().parseURL(),
                    //data: {
                    //    facultyId: facultyId,
                    //    careerId: careerId,
                    //    applicationTermId: applicationTermId,
                    //    termId: termId,
                    //}
                })
                    .done(function (data, textStatus, jqXHR) {
                        charts.soldvsvalidatedchart.reload(data.labels, data.datasets);
                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });
            }
        },


        init: function () {
            charts.soldvsvalidatedchart.init();
        }
    };

    return {
        init: function () {
            charts.init();
        }
    };
})();


$(function () {
    admissionfolderReports.init();
});
