var report = function () {

    var chart = {
        main: {
            load: function () {
                mApp.block("#container_chart", {
                    message: "Cargando gráficos..."
                });

                $.ajax({
                    url: `/reporte/encuesta-matriculados/get-chart?termId=${$("#term_select").val()}&facultyId=${$("#faculty_select").val()}&careerId=${$("#career_select").val()}`,
                    type: "GET"
                })
                    .done(function (e) {
                        Highcharts.chart('yesnoq-report', {
                            chart: {
                                type: 'column'
                            },
                            credits: {
                                text: 'Fuente: AKDEMIC',
                                href: ''
                            },
                            title: {
                                text: 'Reporte de Encuesta de Diagnótisco de Recursos Informáticos y Conectividad'
                            },
                            xAxis: {
                                categories: e.categories,
                                crosshair: true
                            },
                            yAxis: {
                                min: 0,
                                title: {
                                    text: 'Cantidad'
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
                            series: e.yesNoData
                        });

                        Highcharts.chart('internet-connection-type-report', {
                            title: {
                                text: ' '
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
                                    text: 'Cantidad'
                                }
                            },
                            legend: {
                                enabled: false
                            },
                            credits: {
                                text: 'Fuente: AKDEMIC',
                                href: ''
                            },
                            tooltip: {
                                pointFormat: 'Cantidad Estudiantes: <b>{point.y}</b>'
                            },
                            series: [e.internetConnectionTypeData]
                        });
                        mApp.unblock("#container_chart");
                    })
            },
        },
        career: {
            load: function () {
                mApp.block("#container_chart", {
                    message: "Cargando gráficos..."
                });

                $.ajax({
                    url: `/reporte/encuesta-matriculados/get-chart-career?termId=${$("#term_select").val()}`,
                    type: "GET"
                })
                    .done(function (e) {
                        console.log(e);

                        mApp.block("#container_chart_student", {
                            message: "Cargando gráfica"
                        });
                        $("#modal_chart_career").find(".modal-title").text(`Reporte del periodo ${e.title}`);
                        Highcharts.chart('student-chart-report', {
                            chart: {
                                plotBackgroundColor: null,
                                plotBorderWidth: null,
                                plotShadow: false,
                                type: 'pie'
                            },
                            title: {
                                text: 'Encuestas contestadas por escuela profesional'
                            },
                            tooltip: {
                                pointFormat: 'Cant. Estudiantes: <b>{point.y}</b>'
                            },
                            credits: {
                                text: 'Fuente: AKDEMIC',
                                href: ''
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
                                        format: '<b>{point.name}</b>: {point.percentage:.0f} %',
                                        connectorColor: 'silver'
                                    }
                                }
                            },
                            series: [{
                                data: e.data
                            }]
                        });

                        mApp.unblock("#container_chart_student");
                    })
            },
        },
        init: function () {
            chart.main.load();
            chart.career.load();
        }
    }

    var select = {
        faculty: {
            load: function () {
                $.ajax({
                    url: "/facultades/get",
                    type: "GET"
                })
                    .done(function (e) {
                        e.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });
                        $("#faculty_select").select2({
                            placeholder: "Seleccionar facultad",
                            data: e.items
                        })
                    });
            },
            onChange: function () {
                $("#faculty_select").on("change", function () {
                    var facultyId = $(this).val();
                    if (facultyId === _app.constants.guid.empty) {
                        chart.main.load();
                        $("#career_select").empty();
                        $("#career_select").select2({
                            placeholder: "Seleccione una facultad",
                            disabled: true
                        });
                    } else {
                        chart.main.load();
                        select.career.load(facultyId);
                    }
                });
            },
            init: function () {
                this.load();
                this.onChange();
            }
        },
        career: {
            load: function (facultyId) {
                $("#career_select").select2('data', null);
                $.ajax({
                    url: `/facultades/${facultyId}/carreras/get`,
                    type : "GET"
                })
                    .done(function (data) {
                        data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });
                        $("#career_select").empty();
                        $("#career_select").select2({
                            placeholder: "Seleccione una escuela",
                            data: data.items,
                            disabled: false
                        });
                    });
            },
            onChange: function () {
                $("#career_select").on("change", function () {
                    chart.main.load();
                });
            },
            init: function () {
                $("#career_select").select2();
                this.onChange();
            }
        },
        term: {
            load: function () {
                $.ajax({
                    url: "/periodos/get",
                    type: "GET"
                })
                    .done(function (data) {
                        $("#term_select").select2({
                            placeholder: "Seleccionar periodo",
                            data: data.items
                        })

                        if (data.selected !== null) {
                            $("#term_select").val(data.selected);
                            $("#term_select").trigger("change.select2");
                        }
                    });
            },
            onChange: function () {
                $("#term_select").on("change", function () {
                    chart.main.load();
                    chart.career.load();
                });
            },
            init: function () {
                this.load();
                this.onChange();
            }
        },
        init: function () {
            this.faculty.init();
            this.term.init();
            this.career.init();
        }
    };

    var events = {
        onDowndloadDetailedReport: function () {
            $("#btn_download").on("click", function () {
                var termId = $("#term_select").val();
                var url = `/reporte/encuesta-matriculados/reporte-detallado?termId=${termId}`;
                window.open(url, "_blank");
            })
        },
        init: function () {
            this.onDowndloadDetailedReport();
        }
    }

    return {
        init: function () {
            chart.init();
            select.init();
            events.init();
        }
    }
}();

$(() => {
    report.init();
})