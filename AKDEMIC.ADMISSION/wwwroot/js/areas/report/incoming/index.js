var admissionReports = (function () {
    var charts = {
        schooltypechart: null,
        quantityofincomingperadmissionchart: null,
        quantityofincomingpersexchart: null,
        quantityofincomingperdepartmentchart: null,
        quantityofincomingperprovincechart: null,
        quantityofincomingpercareerchart: null,
        quantityofincomingperchannelchart: null,
        dafultIndex: 0,

        schooltypes: {
            reload: function (labels, datasets) {
                //var chartcreated = charts.schooltypechart;

                //if (chartcreated != null) {
                //    chartcreated.destroy();
                //}

                //charts.schooltypechart = new Chart(document.getElementById("school-type-chart-get"), {

                //    data: {
                //        labels: labels,
                //        datasets: datasets.map(function (x, i) {
                //            if (i === 0) {
                //                return {
                //                    data: x.data,
                //                    label: x.label,
                //                    backgroundColor: 'rgba(54, 162, 235, 0.5)',
                //                    borderColor: 'rgba(1, 162, 235)'
                //                }
                //            } else if (i === 1) {
                //                return {
                //                    data: x.data,
                //                    label: x.label,
                //                    backgroundColor: 'rgba(255, 99, 132, 0.5)',
                //                    borderColor: 'rgba(255, 99, 132)'
                //                }
                //            } else if (i === 2) {
                //                return {
                //                    data: x.data,
                //                    label: x.label,
                //                    backgroundColor: 'rgba(189, 255, 170)',
                //                    borderColor: 'rgba(144, 237, 125)'
                //                }
                //            } else if (i === 3) {
                //                return {
                //                    data: x.data,
                //                    label: x.label,
                //                    backgroundColor: 'rgba(255, 197, 126)',
                //                    borderColor: 'rgba(247, 163, 92)'
                //                }
                //            }
                //        })
                //    },
                //    options: {
                //        elements: {
                //            center: {
                //                datasetIndex: 0,
                //                mode: "dataset"
                //            }
                //        }
                //    },
                //    type: "bar"
                //});


                var dataServer = [];

                if (datasets != undefined && datasets != null) {
                    for (var i = 0; i < datasets.length; i++) {
                        dataServer.push({
                            name: datasets[i].label,
                            data: datasets[i].data
                        });
                    }
                }

                Highcharts.chart('school-type-chart-get', {
                    title: {
                        text: ''
                    },
                    chart: {
                        type: 'column'
                    },
                    xAxis: {
                        categories: labels,
                        crosshair: true
                    },
                    yAxis: {
                        min: 0,
                        title: {
                            text: ''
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
                    series: dataServer,
                    dataLabels: [{
                        enabled: true,
                        inside: true,
                        style: {
                            fontSize: '16px'
                        }
                    }],
                    exporting: {
                        enabled: true
                    },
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
                    },
                    credits: {
                        text: '',
                        href: ''
                    },

                });





                //$.ajax({
                //    type: 'POST',
                //    url: `/admin/reporte-alumnos-egresados-sin-solicitud-bachiller/reporte-cantidad-bachilleres_sin_tramite_solicitado`.proto().parseURL(),
                //    processData: false,
                //    contentType: false,
                //    data: formData,
                //    success: function (data) {

                //        var listData = [];

                //        if (data != undefined && data != null) {
                //            listData.push({ name: 'Con trámite solicitado', y: data.has });
                //            listData.push({ name: 'Sin trámite solicitado', y: data.notHave });
                //        }
                //        Highcharts.chart('chart_div_report_bachelor_without_request', {
                //            chart: {
                //                plotBackgroundColor: null,
                //                plotBorderWidth: null,
                //                plotShadow: false,
                //                type: 'pie'
                //            },
                //            title: {
                //                text: 'Trámites realizados vs Trámites pendientes'
                //            },
                //            tooltip: {
                //                pointFormat: '{series.name}: <b>{point.percentage:.1f}%</b>'
                //            },
                //            accessibility: {
                //                point: {
                //                    valueSuffix: '%'
                //                },
                //                lang: {
                //                    contextButtonTitle: "Opciones",
                //                    viewFullscreen: "Ver en pantalla completa",
                //                    printChart: "Imprimir",
                //                    downloadPNG: "Descargar PNG",
                //                    downloadJPEG: "Descargar JPEG",
                //                    downloadPDF: "Descargar PDF",
                //                    downloadSVG: "Descargar SVG",
                //                    downloadCSV: "Descargar CSV",
                //                    downloadXLS: "Descargar XLS",
                //                    openInCloud: "Abrir editor online"
                //                }
                //            },
                //            plotOptions: {
                //                pie: {
                //                    allowPointSelect: true,
                //                    cursor: 'pointer',
                //                    dataLabels: {
                //                        enabled: true,
                //                        format: '<b>{point.name}</b>: {point.percentage:.1f} %'
                //                    }
                //                }
                //            },
                //            series: [{
                //                name: 'Brands',
                //                colorByPoint: true,
                //                data: listData
                //            }],
                //            exporting: {
                //                enabled: true
                //            },
                //            lang: {
                //                contextButtonTitle: "Opciones",
                //                viewFullscreen: "Ver en pantalla completa",
                //                printChart: "Imprimir",
                //                downloadPNG: "Descargar PNG",
                //                downloadJPEG: "Descargar JPEG",
                //                downloadPDF: "Descargar PDF",
                //                downloadSVG: "Descargar SVG",
                //                downloadCSV: "Descargar CSV",
                //                downloadXLS: "Descargar XLS",
                //                openInCloud: "Abrir editor online"
                //            }
                //        });

                //    },
                //    error: function (error) {
                //        toastr.error(error.responseText, _app.constants.toastr.title.error);
                //    },
                //    complete: function () {
                //        $("#btnSend").removeLoader();
                //    }
            },
            init: function () {
                $.ajax({
                    type: "GET",
                    url: "/reporte/ingresantes/ingresantes-por-colegio/get".proto().parseURL()
                })
                    .done(function (data, textStatus, jqXHR) {
                        charts.schooltypes.reload(data.labels, data.datasets);

                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });

                charts.schooltypes.redraw();
            },
            redraw: function () {
                $.ajax({
                    type: "GET",
                    url: `/reporte/ingresantes/ingresantes-por-colegio/get`.proto().parseURL(),
                    data: {
                        facultyId: $("#select-faculties-report8").val(),
                        applicationTermId: $("#select-applicationterms-report8").val(),
                        termId: $("#select-terms-report8").val(),
                    }
                })
                    .done(function (data, textStatus, jqXHR) {
                        charts.schooltypes.reload(data.labels, data.datasets);
                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });
            }
        },

        quantityincomingPerAdmission: {
            reload: function (labels, datasets) {
                //var admissionReportsStatusTermGet = charts.quantityofincomingperadmissionchart;

                //if (admissionReportsStatusTermGet != null) {
                //    admissionReportsStatusTermGet.destroy();
                //}

                //charts.quantityofincomingperadmissionchart = new Chart(document.getElementById("quantity-incoming-chart-get"), {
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
                //        onClick: function (x) {
                //            var activePoints = charts.quantityofincomingperadmissionchart.getElementsAtEvent(x);
                //        }
                //    },
                //    type: "doughnut"
                //});
                Highcharts.chart('quantity-incoming-chart-get', {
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
                    url: "/reporte/ingresantes/ingresantes-por-tipoadmision/get".proto().parseURL()
                })
                    .done(function (data, textStatus, jqXHR) {
                        charts.quantityincomingPerAdmission.reload(data.labels, data.datasets);

                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });

                charts.quantityincomingPerAdmission.redraw();
            },
            redraw: function () {
                var facultyId = $("#select-faculties-report3").val();
                var careerId = $("#select-careers-report3").val();
                var applicationTermId = $("#select-applicationterms-report3").val();
                var termId = $("#select-terms-report3").val();
                $.ajax({
                    type: "GET",
                    url: `/reporte/ingresantes/ingresantes-por-tipoadmision/get`.proto().parseURL(),
                    data: {
                        facultyId: facultyId,
                        careerId: careerId,
                        applicationTermId: applicationTermId,
                        termId: termId,
                    }
                })
                    .done(function (data, textStatus, jqXHR) {
                        charts.quantityincomingPerAdmission.reload(data.labels, data.datasets);
                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });
            }
        },

        quantityincomingByDepartment: {
            reload: function (labels, datasets) {
                //var admissionReportsStatusTermGet = charts.quantityofincomingperdepartmentchart;

                //if (admissionReportsStatusTermGet != null) {
                //    admissionReportsStatusTermGet.destroy();
                //}

                //charts.quantityofincomingperdepartmentchart = new Chart(document.getElementById("quantity-incoming-bydep-chart-get"), {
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
                //        legend: {
                //            display: false
                //        },
                //        elements: {
                //            center: {
                //                datasetIndex: 0,
                //                mode: "dataset"
                //            }
                //        },
                //        onClick: function (x) {
                //            var activePoints = charts.quantityofincomingperdepartmentchart.getElementsAtEvent(x);

                //            if (activePoints[0] !== undefined) {

                //                charts.dafultIndex = activePoints[0]["_index"];

                //                var facultyId = $("#select-faculties-report4").val();
                //                var careerId = $("#select-careers-report4").val();
                //                var applicationTermId = $("#select-applicationterms-report4").val();
                //                var termId = $("#select-terms-report4").val();

                //                $.ajax({
                //                    type: "GET",
                //                    url: `/reporte/ingresantes/ingresantes-por-departamento/${charts.dafultIndex}/provincia`.proto().parseURL(),
                //                    data: {
                //                        facultyId: facultyId,
                //                        careerId: careerId,
                //                        applicationTermId: applicationTermId,
                //                        termId: termId,
                //                    }
                //                })
                //                    .done(function (data, textStatus, jqXHR) {
                //                        charts.quantityincomingByProvince.reload(data.labels, data.datasets);
                //                    })
                //                    .fail(function (jqXHR, textStatus, errorThrown) {
                //                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                //                    });
                //            }
                //        }
                //    },
                //    type: "doughnut"
                //});
                Highcharts.chart('quantity-incoming-bydep-chart-get', {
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
                    url: "/reporte/ingresantes/ingresantes-por-departamento".proto().parseURL()
                })
                    .done(function (data, textStatus, jqXHR) {
                        charts.quantityincomingByDepartment.reload(data.labels, data.datasets);

                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });

                charts.quantityincomingByDepartment.redraw();
            },
            redraw: function () {
                var facultyId = $("#select-faculties-report4").val();
                var careerId = $("#select-careers-report4").val();
                var applicationTermId = $("#select-applicationterms-report4").val();
                var termId = $("#select-terms-report4").val();
                $.ajax({
                    type: "GET",
                    url: `/reporte/ingresantes/ingresantes-por-departamento`.proto().parseURL(),
                    data: {
                        facultyId: facultyId,
                        careerId: careerId,
                        applicationTermId: applicationTermId,
                        termId: termId,
                    }
                })
                    .done(function (data, textStatus, jqXHR) {
                        charts.quantityincomingByDepartment.reload(data.labels, data.datasets);
                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });
            }
        },

        quantityincomingByProvince: {
            reload: function (labels, datasets) {
                //var admissionReportsStatusTermGet = charts.quantityofincomingperprovincechart;

                //if (admissionReportsStatusTermGet != null) {
                //    admissionReportsStatusTermGet.destroy();
                //}

                //charts.quantityofincomingperprovincechart = new Chart(document.getElementById("quantity-incoming-byprov-chart-get"), {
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
                //        legend: {
                //            display: false
                //        },
                //        elements: {
                //            center: {
                //                datasetIndex: 0,
                //                mode: "dataset"
                //            }
                //        }
                //    },
                //    type: "doughnut"
                //});

                Highcharts.chart('quantity-incoming-byprov-chart-get', {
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
                    url: `/reporte/ingresantes/ingresantes-por-departamento/${charts.dafultIndex}/provincia`.proto().parseURL()
                })
                    .done(function (data, textStatus, jqXHR) {
                        charts.quantityincomingByProvince.reload(data.labels, data.datasets);

                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });

                charts.quantityincomingByProvince.redraw();
            },
            redraw: function () {
                var facultyId = $("#select-faculties-report4").val();
                var careerId = $("#select-careers-report4").val();
                var applicationTermId = $("#select-applicationterms-report4").val();
                var termId = $("#select-terms-report4").val();

                $.ajax({
                    type: "GET",
                    url: `/reporte/ingresantes/ingresantes-por-departamento/${charts.dafultIndex}/provincia`.proto().parseURL(),
                    data: {
                        facultyId: facultyId,
                        careerId: careerId,
                        applicationTermId: applicationTermId,
                        termId: termId,
                    }
                })
                    .done(function (data, textStatus, jqXHR) {
                        charts.quantityincomingByProvince.reload(data.labels, data.datasets);
                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });
            }
        },

        quantityincomingPerSex: {
            reload: function (labels, datasets) {
                //console.log(labels);
                //console.log(datasets);
                //var admissionReportsStatusTermGet = charts.quantityofincomingpersexchart;

                //if (admissionReportsStatusTermGet != null) {
                //    admissionReportsStatusTermGet.destroy();
                //}

                //charts.quantityofincomingpersexchart = new Chart(document.getElementById("quantity-sex-chart-get"), {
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
                //        onClick: function (x) {
                //            var activePoints = charts.quantityofincomingpersexchart.getElementsAtEvent(x);
                //        }
                //    },
                //    type: "doughnut"
                //});
                Highcharts.chart('quantity-sex-chart-get', {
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
                    url: "/reporte/ingresantes/ingresantes-por-sexo/get".proto().parseURL()
                })
                    .done(function (data, textStatus, jqXHR) {
                        charts.quantityincomingPerSex.reload(data.labels, data.datasets);

                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });

                charts.quantityincomingPerSex.redraw();
            },
            redraw: function () {
                var facultyId = $("#select-faculties-report5").val();
                var careerId = $("#select-careers-report5").val();
                var applicationTermId = $("#select-applicationterms-report5").val();
                var termId = $("#select-terms-report5").val();
                $.ajax({
                    type: "GET",
                    url: `/reporte/ingresantes/ingresantes-por-sexo/get`.proto().parseURL(),
                    data: {
                        facultyId: facultyId,
                        careerId: careerId,
                        applicationTermId: applicationTermId,
                        termId: termId,
                    }
                })
                    .done(function (data, textStatus, jqXHR) {
                        charts.quantityincomingPerSex.reload(data.labels, data.datasets);
                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });
            }
        },

        quantityincomingPerCareer: {
            reload: function (labels, datasets) {

                //var admissionReportsStatusTermGet = charts.quantityofincomingpercareerchart;

                //if (admissionReportsStatusTermGet != null) {
                //    admissionReportsStatusTermGet.destroy();
                //}

                //charts.quantityofincomingpercareerchart = new Chart(document.getElementById("quantity-career-chart-get"), {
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
                //        onClick: function (x) {
                //            var activePoints = charts.quantityofincomingpercareerchart.getElementsAtEvent(x);
                //        }
                //    },
                //    type: "doughnut"
                //});

                Highcharts.chart('quantity-career-chart-get', {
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
                    url: "/reporte/ingresantes/ingresantes-por-carrera/get".proto().parseURL()
                })
                    .done(function (data, textStatus, jqXHR) {
                        charts.quantityincomingPerCareer.reload(data.labels, data.datasets);

                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });

                charts.quantityincomingPerCareer.redraw();
            },
            redraw: function () {
                var facultyId = $("#select-faculties-report6").val();
                var applicationTermId = $("#select-applicationterms-report6").val();
                var termId = $("#select-terms-report6").val();
                $.ajax({
                    type: "GET",
                    url: `/reporte/ingresantes/ingresantes-por-carrera/get`.proto().parseURL(),
                    data: {
                        facultyId: facultyId,
                        applicationTermId: applicationTermId,
                        termId: termId,
                    }
                })
                    .done(function (data, textStatus, jqXHR) {
                        charts.quantityincomingPerCareer.reload(data.labels, data.datasets);
                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });
            }
        },

        quantityincomingPerChannel: {
            reload: function (labels, datasets) {
                //var admissionReportsStatusTermGet = charts.quantityofincomingperchannelchart;

                //if (admissionReportsStatusTermGet != null) {
                //    admissionReportsStatusTermGet.destroy();
                //}

                //charts.quantityofincomingperchannelchart = new Chart(document.getElementById("quantity-channel-chart-get"), {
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
                //        onClick: function (x) {
                //            var activePoints = charts.quantityofincomingperchannelchart.getElementsAtEvent(x);
                //        }
                //    },
                //    type: "doughnut"
                //});

                Highcharts.chart('quantity-channel-chart-get', {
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
                    url: "/reporte/ingresantes/ingresantes-por-canal/get".proto().parseURL()
                })
                    .done(function (data, textStatus, jqXHR) {
                        charts.quantityincomingPerChannel.reload(data.labels, data.datasets);

                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });

                charts.quantityincomingPerChannel.redraw();
            },
            redraw: function () {
                var facultyId = $("#select-faculties-report7").val();
                var careerId = $("#select-careers-report7").val();
                var applicationTermId = $("#select-applicationterms-report7").val();
                var termId = $("#select-terms-report7").val();
                $.ajax({
                    type: "GET",
                    url: `/reporte/ingresantes/ingresantes-por-canal/get`.proto().parseURL(),
                    data: {
                        facultyId: facultyId,
                        applicationTermId: applicationTermId,
                        termId: termId,
                        careerId: careerId,
                    }
                })
                    .done(function (data, textStatus, jqXHR) {
                        charts.quantityincomingPerChannel.reload(data.labels, data.datasets);
                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });
            }
        },


        init: function () {
            charts.schooltypes.init();
            charts.quantityincomingPerAdmission.init();
            charts.quantityincomingByDepartment.init();
            charts.quantityincomingByProvince.init();
            charts.quantityincomingPerSex.init();
            charts.quantityincomingPerCareer.init();
            charts.quantityincomingPerChannel.init();
        }
    };

    var datatable = {
        topscores: {
            object: null,
            options: {
                ajax: {
                    url: "/reporte/ingresantes/top-por-carrera/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;
                        var facultyId = $("#select-faculties-report2").val();
                        var careerId = $("#select-careers-report2").val();
                        var admissionType = $("#select-admissionType-report2").val();
                        var applicationTermId = $("#select-applicationterms-report2").val();
                        var termId = $("#select-terms-report2").val();

                        data.admissionTypeId = admissionType;
                        data.facultyId = facultyId;
                        data.applicationTermId = applicationTermId;
                        data.termId = termId;
                        data.careerId = careerId;
                    }
                },
                serverSide: false,
                columns: [
                    {
                        data: "faculty",
                        title: "Facultad",
                    },
                    {
                        data: "career",
                        title: "Escuela Profesional"
                    },
                    {
                        data: "admissionType",
                        title: "TIPO DE ADMISIÓN"
                    },
                    {
                        data: "dni",
                        title: "DNI"
                    },
                    {
                        data: "fullname",
                        title: "NOMBRE"
                    },
                    {
                        data: "score",
                        title: "NOTA"
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'excelHtml5',
                        title: 'Top 10 de puntajes obtenidos',
                        //exportOptions: {
                        //    columns: [0, 1]
                        //}
                    },
                    {
                        extend: 'pdfHtml5',
                        title: 'Top 10 de puntajes obtenidos',
                        //exportOptions: {
                        //    columns: [0, 1]
                        //}
                    }


                ],
            },
            init: function () {
                datatable.topscores.object = $("#topscores_report2_table").DataTable(datatable.topscores.options);
                datatable.topscores.filters();
            },
            filters: function () {
                $("#select-faculties-report2, #select-careers-report2, #select-admissionType-report2,#select-applicationterms-report2, #select-terms-report2").change(function () {
                    datatable.topscores.reload();
                });
            },
            reload: function () {
                datatable.topscores.object.ajax.reload();
            }
        },
        init: function () {
            datatable.topscores.init();
        }
    };

    var select2 = {
        careers: {
            init: function () {
                $("#select-careers-report2, #select-careers-report3, #select-careers-report4, #select-careers-report5, #select-careers-report7").select2({
                    allowClear: true,
                    placeholder: "Todas",
                    disabled: true
                });

                this.events();
            },
            events: function () {
                $("#select-careers-report2").change(function () {
                    charts.quantityincomingPerCareer.redraw();
                });
                $("#select-careers-report3").change(function () {
                    charts.quantityincomingPerAdmission.redraw();
                });
                $("#select-careers-report5").change(function () {
                    charts.quantityincomingPerSex.redraw();
                });
                $("#select-careers-report7").change(function () {
                    charts.quantityincomingPerChannel.redraw();
                });
            },
            loadreport2: function (facultyId) {
                $.ajax({
                    url: `/facultades/${facultyId}/carreras/v2/get`.proto().parseURL()
                }).done(function (data) {
                    $("#select-careers-report2").html(null);
                    if (data.items.length > 0) {
                        $("#select-careers-report2").select2({
                            allowClear: true,
                            placeholder: "Todas",
                            data: data.items,
                            selected: data.selected,
                            disabled: false
                        });
                    } else {
                        $("#select-careers-report2").select2({
                            allowClear: true,
                            placeholder: "Todas",
                            disabled: true
                        });
                    }
                });
            },
            loadreport3: function (facultyId) {
                $.ajax({
                    url: `/facultades/${facultyId}/carreras/v2/get`.proto().parseURL()
                }).done(function (data) {
                    $("#select-careers-report3").html(null);
                    if (data.items.length > 0) {
                        $("#select-careers-report3").select2({
                            allowClear: true,
                            placeholder: "Todas",
                            data: data.items,
                            selected: data.selected,
                            disabled: false
                        });
                    } else {
                        $("#select-careers-report3").select2({
                            allowClear: true,
                            placeholder: "Todas",
                            disabled: true
                        });
                    }
                });
            },
            loadreport4: function (facultyId) {
                $.ajax({
                    url: `/facultades/${facultyId}/carreras/v2/get`.proto().parseURL()
                }).done(function (data) {
                    $("#select-careers-report4").html(null);
                    if (data.items.length > 0) {
                        $("#select-careers-report4").select2({
                            allowClear: true,
                            placeholder: "Todas",
                            data: data.items,
                            selected: data.selected,
                            disabled: false
                        });
                    } else {
                        $("#select-careers-report4").select2({
                            allowClear: true,
                            placeholder: "Todas",
                            disabled: true
                        });
                    }
                });
            },
            loadreport5: function (facultyId) {
                $.ajax({
                    url: `/facultades/${facultyId}/carreras/v2/get`.proto().parseURL()
                }).done(function (data) {
                    $("#select-careers-report5").html(null);
                    if (data.items.length > 0) {
                        $("#select-careers-report5").select2({
                            allowClear: true,
                            placeholder: "Todas",
                            data: data.items,
                            selected: data.selected,
                            disabled: false
                        });
                    } else {
                        $("#select-careers-report5").select2({
                            allowClear: true,
                            placeholder: "Todas",
                            disabled: true
                        });
                    }
                });
            },
            loadreport7: function (facultyId) {
                $.ajax({
                    url: `/facultades/${facultyId}/carreras/v2/get`.proto().parseURL()
                }).done(function (data) {
                    $("#select-careers-report7").html(null);
                    if (data.items.length > 0) {
                        $("#select-careers-report7").select2({
                            allowClear: true,
                            placeholder: "Todas",
                            data: data.items,
                            selected: data.selected,
                            disabled: false
                        });
                    } else {
                        $("#select-careers-report7").select2({
                            allowClear: true,
                            placeholder: "Todas",
                            disabled: true
                        });
                    }
                });
            }
        },
        faculty: {
            init: function () {
                $.ajax({
                    url: "/facultades/v3/get".proto().parseURL()
                }).done(function (data) {
                    $("#select-faculties-report1").select2({
                        allowClear: true,
                        placeholder: "Todas",
                        data: data.items
                    });
                    $("#select-faculties-report2").select2({
                        allowClear: true,
                        placeholder: "Todas",
                        data: data.items
                    });
                    $("#select-faculties-report3").select2({
                        allowClear: true,
                        placeholder: "Todas",
                        data: data.items
                    });
                    $("#select-faculties-report4").select2({
                        allowClear: true,
                        placeholder: "Todas",
                        data: data.items
                    });
                    $("#select-faculties-report5").select2({
                        allowClear: true,
                        placeholder: "Todas",
                        data: data.items
                    });
                    $("#select-faculties-report6").select2({
                        allowClear: true,
                        placeholder: "Todas",
                        data: data.items
                    });
                    $("#select-faculties-report7").select2({
                        allowClear: true,
                        placeholder: "Todas",
                        data: data.items
                    });
                    $("#select-faculties-report8").select2({
                        allowClear: true,
                        placeholder: "Todas",
                        data: data.items
                    });
                });

                this.events();
            },
            events: function () {
                $("#select-faculties-report2").on("change", function () {
                    var facultyId = $(this).val();
                    if (facultyId == null || facultyId == _app.constants.guid.empty || facultyId == "") {
                        $("#select-careers-report2").val(null).trigger("change").prop("disabled", true);
                    } else {
                        select2.careers.loadreport2(facultyId);
                    }
                    charts.quantityincomingPerCareer.redraw();
                });
                $("#select-faculties-report3").on("change", function () {
                    var facultyId = $(this).val();
                    if (facultyId == null || facultyId == _app.constants.guid.empty || facultyId == "") {
                        $("#select-careers-report3").val(null).trigger("change").prop("disabled", true);
                    } else {
                        select2.careers.loadreport3(facultyId);
                    }
                    charts.quantityincomingPerAdmission.redraw();
                });
                $("#select-faculties-report4").on("change", function () {
                    var facultyId = $(this).val();
                    if (facultyId == null || facultyId == _app.constants.guid.empty || facultyId == "") {
                        $("#select-careers-report4").val(null).trigger("change").prop("disabled", true);
                    } else {
                        select2.careers.loadreport4(facultyId);
                    }
                    charts.quantityincomingByDepartment.redraw();
                    charts.quantityincomingByProvince.redraw();
                });
                $("#select-faculties-report5").on("change", function () {
                    var facultyId = $(this).val();
                    if (facultyId == null || facultyId == _app.constants.guid.empty || facultyId == "") {
                        $("#select-careers-report5").val(null).trigger("change").prop("disabled", true);
                    } else {
                        select2.careers.loadreport5(facultyId);
                    }
                    charts.quantityincomingPerSex.redraw();
                });
                $("#select-faculties-report6").on("change", function () {
                    charts.quantityincomingPerCareer.redraw();
                });
                $("#select-faculties-report7").on("change", function () {
                    var facultyId = $(this).val();
                    if (facultyId == null || facultyId == _app.constants.guid.empty || facultyId == "") {
                        $("#select-careers-report7").val(null).trigger("change").prop("disabled", true);
                    } else {
                        select2.careers.loadreport7(facultyId);
                    }
                    charts.quantityincomingPerChannel.redraw();
                });
                $("#select-faculties-report8").on("change", function () {
                    charts.schooltypes.redraw();
                });
            }
        },
        applicationTerms: {
            init: function () {
                $("#select-applicationterms-report1, #select-applicationterms-report2, #select-applicationterms-report3, #select-applicationterms-report4, #select-applicationterms-report5, #select-applicationterms-report6, #select-applicationterms-report7, #select-applicationterms-report8").select2({
                    allowClear: true,
                    placeholder: "Todos",
                    disabled: true
                });

                this.events();
            },
            events: function () {
                $("#select-applicationterms-report2").change(function () {
                    charts.quantityincomingPerCareer.redraw();
                });
                $("#select-applicationterms-report3").change(function () {
                    charts.quantityincomingPerAdmission.redraw();
                });
                $("#select-applicationterms-report4").change(function () {
                    charts.quantityincomingByDepartment.redraw();
                    charts.quantityincomingByProvince.redraw();
                });
                $("#select-applicationterms-report5").change(function () {
                    charts.quantityincomingPerSex.redraw();
                });
                $("#select-applicationterms-report6").change(function () {
                    charts.quantityincomingPerCareer.redraw();
                });
                $("#select-applicationterms-report7").change(function () {
                    charts.quantityincomingPerChannel.redraw();
                });
                $("#select-applicationterms-report8").change(function () {
                    charts.schooltypes.redraw();
                });
            },
            loadreport1: function (termId) {
                $.ajax({
                    url: `/periodos-admision/get`.proto().parseURL(),
                    data: {
                        termId: termId,
                        hasAll: true
                    }
                }).done(function (data) {
                    $("#select-applicationterms-report1").html(null);
                    if (data.items.length > 0) {
                        $("#select-applicationterms-report1").select2({
                            allowClear: true,
                            placeholder: "Todos",
                            data: data.items,
                            selected: data.selected,
                            disabled: false
                        });
                    } else {
                        $("#select-applicationterms-report1").select2({
                            allowClear: true,
                            placeholder: "Todos",
                            disabled: true
                        });
                    }
                });
            },
            loadreport2: function (termId) {
                $.ajax({
                    url: `/periodos-admision/get`.proto().parseURL(),
                    data: {
                        termId: termId,
                        hasAll: true
                    }
                }).done(function (data) {
                    $("#select-applicationterms-report2").html(null);
                    if (data.items.length > 0) {
                        $("#select-applicationterms-report2").select2({
                            allowClear: true,
                            placeholder: "Todos",
                            data: data.items,
                            selected: data.selected,
                            disabled: false
                        });
                    } else {
                        $("#select-applicationterms-report2").select2({
                            allowClear: true,
                            placeholder: "Todos",
                            disabled: true
                        });
                    }
                });
            },
            loadreport3: function (termId) {
                $.ajax({
                    url: `/periodos-admision/get`.proto().parseURL(),
                    data: {
                        termId: termId,
                        hasAll: true
                    }
                }).done(function (data) {
                    $("#select-applicationterms-report3").html(null);
                    if (data.items.length > 0) {
                        $("#select-applicationterms-report3").select2({
                            allowClear: true,
                            placeholder: "Todos",
                            data: data.items,
                            selected: data.selected,
                            disabled: false
                        });
                    } else {
                        $("#select-applicationterms-report3").select2({
                            allowClear: true,
                            placeholder: "Todos",
                            disabled: true
                        });
                    }
                });
            },
            loadreport4: function (termId) {
                $.ajax({
                    url: `/periodos-admision/get`.proto().parseURL(),
                    data: {
                        termId: termId,
                        hasAll: true
                    }
                }).done(function (data) {
                    $("#select-applicationterms-report4").html(null);
                    if (data.items.length > 0) {
                        $("#select-applicationterms-report4").select2({
                            allowClear: true,
                            placeholder: "Todos",
                            data: data.items,
                            selected: data.selected,
                            disabled: false
                        });
                    } else {
                        $("#select-applicationterms-report4").select2({
                            allowClear: true,
                            placeholder: "Todos",
                            disabled: true
                        });
                    }
                });
            },
            loadreport5: function (termId) {
                $.ajax({
                    url: `/periodos-admision/get`.proto().parseURL(),
                    data: {
                        termId: termId,
                        hasAll: true
                    }
                }).done(function (data) {
                    $("#select-applicationterms-report5").html(null);
                    if (data.items.length > 0) {
                        $("#select-applicationterms-report5").select2({
                            allowClear: true,
                            placeholder: "Todos",
                            data: data.items,
                            selected: data.selected,
                            disabled: false
                        });
                    } else {
                        $("#select-applicationterms-report5").select2({
                            allowClear: true,
                            placeholder: "Todos",
                            disabled: true
                        });
                    }
                });
            },
            loadreport6: function (termId) {
                $.ajax({
                    url: `/periodos-admision/get`.proto().parseURL(),
                    data: {
                        termId: termId,
                        hasAll: true
                    }
                }).done(function (data) {
                    $("#select-applicationterms-report6").html(null);
                    if (data.items.length > 0) {
                        $("#select-applicationterms-report6").select2({
                            allowClear: true,
                            placeholder: "Todos",
                            data: data.items,
                            selected: data.selected,
                            disabled: false
                        });
                    } else {
                        $("#select-applicationterms-report6").select2({
                            allowClear: true,
                            placeholder: "Todos",
                            disabled: true
                        });
                    }
                });
            },
            loadreport7: function (termId) {
                $.ajax({
                    url: `/periodos-admision/get`.proto().parseURL(),
                    data: {
                        termId: termId,
                        hasAll: true
                    }
                }).done(function (data) {
                    $("#select-applicationterms-report7").html(null);
                    if (data.items.length > 0) {
                        $("#select-applicationterms-report7").select2({
                            allowClear: true,
                            placeholder: "Todos",
                            data: data.items,
                            selected: data.selected,
                            disabled: false
                        });
                    } else {
                        $("#select-applicationterms-report7").select2({
                            allowClear: true,
                            placeholder: "Todos",
                            disabled: true
                        });
                    }
                });
            },
            loadreport8: function (termId) {
                $.ajax({
                    url: `/periodos-admision/get`.proto().parseURL(),
                    data: {
                        termId: termId,
                        hasAll: true
                    }
                }).done(function (data) {
                    $("#select-applicationterms-report8").html(null);
                    if (data.items.length > 0) {
                        $("#select-applicationterms-report8").select2({
                            allowClear: true,
                            placeholder: "Todos",
                            data: data.items,
                            selected: data.selected,
                            disabled: false
                        });
                    } else {
                        $("#select-applicationterms-report8").select2({
                            allowClear: true,
                            placeholder: "Todos",
                            disabled: true
                        });
                    }
                });
            },
        },
        terms: {
            init: function () {
                $.ajax({
                    url: "/periodos/get".proto().parseURL()
                }).done(function (data) {
                    $("#select-terms-report1, #select-terms-report2, #select-terms-report3, #select-terms-report4, #select-terms-report5, #select-terms-report6, #select-terms-report7, #select-terms-report8").select2({
                        allowClear: true,
                        placeholder: "Todos",
                        data: data.items,
                        selected: data.selected
                    });
                });

                this.events();
            },
            events: function () {
                $("#select-terms-report2").on("change", function () {
                    var termId = $(this).val();
                    if (termId == null || termId == _app.constants.guid.empty || termId == "") {
                        $("#select-applicationterms-report2").val(null).trigger("change").prop("disabled", true);
                    } else {
                        select2.applicationTerms.loadreport2(termId);
                    }
                    charts.quantityincomingPerCareer.redraw();
                });
                $("#select-terms-report3").on("change", function () {
                    var termId = $(this).val();
                    if (termId == null || termId == _app.constants.guid.empty || termId == "") {
                        $("#select-applicationterms-report3").val(null).trigger("change").prop("disabled", true);
                    } else {
                        select2.applicationTerms.loadreport3(termId);
                    }
                    charts.quantityincomingPerAdmission.redraw();
                });
                $("#select-terms-report4").on("change", function () {
                    var termId = $(this).val();
                    if (termId == null || termId == _app.constants.guid.empty || termId == "") {
                        $("#select-applicationterms-report4").val(null).trigger("change").prop("disabled", true);
                    } else {
                        select2.applicationTerms.loadreport4(termId);
                    }
                    charts.quantityincomingByDepartment.redraw();
                    charts.quantityincomingByProvince.redraw();
                });
                $("#select-terms-report5").on("change", function () {
                    var termId = $(this).val();
                    if (termId == null || termId == _app.constants.guid.empty || termId == "") {
                        $("#select-applicationterms-report5").val(null).trigger("change").prop("disabled", true);
                    } else {
                        select2.applicationTerms.loadreport5(termId);
                    }
                    charts.quantityincomingPerSex.redraw();
                });
                $("#select-terms-report6").on("change", function () {
                    var termId = $(this).val();
                    if (termId == null || termId == _app.constants.guid.empty || termId == "") {
                        $("#select-applicationterms-report6").val(null).trigger("change").prop("disabled", true);
                    } else {
                        select2.applicationTerms.loadreport6(termId);
                    }
                    charts.quantityincomingPerCareer.redraw();
                });
                $("#select-terms-report7").on("change", function () {
                    var termId = $(this).val();
                    if (termId == null || termId == _app.constants.guid.empty || termId == "") {
                        $("#select-applicationterms-report7").val(null).trigger("change").prop("disabled", true);
                    } else {
                        select2.applicationTerms.loadreport7(termId);
                    }
                    charts.quantityincomingPerChannel.redraw();
                });
                $("#select-terms-report8").on("change", function () {
                    var termId = $(this).val();
                    if (termId == null || termId == _app.constants.guid.empty || termId == "") {
                        $("#select-applicationterms-report8").val(null).trigger("change").prop("disabled", true);
                    } else {
                        select2.applicationTerms.loadreport8(termId);
                    }
                    charts.schooltypes.redraw();
                });
            }
        },
        admissionType: {
            init: function () {
                $.ajax({
                    url: "/tiposadmision/v2/get".proto().parseURL()
                }).done(function (data) {
                    $("#select-admissionType-report2").select2({
                        allowClear: true,
                        placeholder: "Todas",
                        data: data.items,
                        selected: data.selected
                    });
                });

                this.events();
            },
            events: function () {
                $("#select-admissionType-report2").on("change", function () {
                    charts.quantityincomingPerCareer.redraw();
                });
            }
        },
        init: function () {
            this.faculty.init();
            this.careers.init();
            this.admissionType.init();
            this.applicationTerms.init();
            this.terms.init();
        }
    }

    return {
        init: function () {
            charts.init();
            datatable.init();
            select2.init();
        }
    };
})();


$(function () {
    admissionReports.init();
});
