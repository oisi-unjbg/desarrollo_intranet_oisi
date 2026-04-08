var admissionReports = (function () {
    var charts = {
        acceptedvsnotacceptedchart: null,
        schooltypechart: null,
        quantityofpostulantsperadmissionchart: null,
        quantityofpostulantspersexchart: null,
        quantityofpostulantsperdepartmentchart: null,
        quantityofpostulantsperprovincechart: null,
        quantityofpostulantspercareerchart: null,
        quantityofpostulantsperchannelchart: null,
        dafultIndex: 0,

        accepetdvsnot: {
            reload: function (labels, datasets) {
                
                var dataServer = [];

                if (datasets != undefined && datasets != null) {
                    for (var i = 0; i < datasets.length; i++) {
                        dataServer.push({
                            name: datasets[i].label,
                            data: datasets[i].data
                        });        
                    }
                }

                Highcharts.chart('accepted-vs-notaccepted-chart-get', {
                    title: {
                        text: 'Aprobados y Desaprobados Por Facultad'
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

            },
            init: function () {
                //$.ajax({
                //    type: "GET",
                //    url: "/reporte/postulantes/resultado-postulantes/get".proto().parseURL()
                //})
                //    .done(function (data, textStatus, jqXHR) {
                //        charts.accepetdvsnot.reload(data.labels, data.datasets);

                //    })
                //    .fail(function (jqXHR, textStatus, errorThrown) {
                //        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                //    });

                //charts.accepetdvsnot.redraw();
            },
            redraw: function () {
                $.ajax({
                    type: "GET",
                    url: `/reporte/postulantes/resultado-postulantes/get`.proto().parseURL(),
                    data: {
                        facultyId: $("#select-faculties-report1").val(),
                        applicationtermsId: JSON.stringify($("#select-applicationterms-report1").val()),
                        termId: $("#select-terms-report1").val(),
                    }
                })
                    .done(function (data, textStatus, jqXHR) {
                        charts.accepetdvsnot.reload(data.labels, data.datasets);
                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });
            }
        },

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
                        text: 'Postulantes por Tipo de Colegio'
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
            },
            init: function () {
                //$.ajax({
                //    type: "GET",
                //    url: "/reporte/postulantes/postulantes-por-colegio/get".proto().parseURL()
                //})
                //    .done(function (data, textStatus, jqXHR) {
                //        charts.schooltypes.reload(data.labels, data.datasets);

                //    })
                //    .fail(function (jqXHR, textStatus, errorThrown) {
                //        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                //    });

                //charts.schooltypes.redraw();
            },
            redraw: function () {
                $.ajax({
                    type: "GET",
                    url: `/reporte/postulantes/postulantes-por-colegio/get`.proto().parseURL(),
                    data: {
                        facultyId: $("#select-faculties-report8").val(),
                        applicationTermsId: JSON.stringify($("#select-applicationterms-report8").val()),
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

        quantityPostulantsPerAdmission: {
            reload: function (labels, datasets) {
                //var admissionReportsStatusTermGet = charts.quantityofpostulantsperadmissionchart;

                //if (admissionReportsStatusTermGet != null) {
                //    admissionReportsStatusTermGet.destroy();
                //}

                //charts.quantityofpostulantsperadmissionchart = new Chart(document.getElementById("quantity-postulants-chart-get"), {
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
                //            var activePoints = charts.quantityofpostulantsperadmissionchart.getElementsAtEvent(x);
                //        }
                //    },
                //    type: "doughnut"
                //});
                Highcharts.chart('quantity-postulants-chart-get', {
                    //chart: {
                    //    type: 'pie'
                    //},
                    title: {
                        text: 'Cantidad de Postulantes Por Modalidad de Ingreso'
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
                //$.ajax({
                //    type: "GET",
                //    url: "/reporte/postulantes/postulantes-por-tipoadmision/get".proto().parseURL()
                //})
                //    .done(function (data, textStatus, jqXHR) {
                //        charts.quantityPostulantsPerAdmission.reload(data.labels, data.datasets);

                //    })
                //    .fail(function (jqXHR, textStatus, errorThrown) {
                //        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                //    });

                //charts.quantityPostulantsPerAdmission.redraw();
            },
            redraw: function () {
                var facultyId = $("#select-faculties-report3").val();
                var careerId = $("#select-careers-report3").val();
                var applicationTermsId = JSON.stringify($("#select-applicationterms-report3").val());
                var termId = $("#select-terms-report3").val();
                $.ajax({
                    type: "GET",
                    url: `/reporte/postulantes/postulantes-por-tipoadmision/get`.proto().parseURL(),
                    data: {
                        facultyId: facultyId,
                        careerId: careerId,
                        applicationTermsId: applicationTermsId,
                        termId: termId,
                    }
                })
                    .done(function (data, textStatus, jqXHR) {
                        charts.quantityPostulantsPerAdmission.reload(data.labels, data.datasets);
                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });
            }
        },

        quantityPostulantsByDepartment: {
            reload: function (labels, datasets) {
                //var admissionReportsStatusTermGet = charts.quantityofpostulantsperdepartmentchart;

                //if (admissionReportsStatusTermGet != null) {
                //    admissionReportsStatusTermGet.destroy();
                //}

                //charts.quantityofpostulantsperdepartmentchart = new Chart(document.getElementById("quantity-postulants-bydep-chart-get"), {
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
                //            var activePoints = charts.quantityofpostulantsperdepartmentchart.getElementsAtEvent(x);

                //            if (activePoints[0] !== undefined) {

                //                charts.dafultIndex = activePoints[0]["_index"];

                //                var facultyId = $("#select-faculties-report4").val();
                //                var careerId = $("#select-careers-report4").val();
                //                var applicationTermId = $("#select-applicationterms-report4").val();
                //                var termId = $("#select-terms-report4").val();

                //                $.ajax({
                //                    type: "GET",
                //                    url: `/reporte/postulantes/postulantes-por-departamento/${charts.dafultIndex}/provincia`.proto().parseURL(),
                //                    data: {
                //                        facultyId: facultyId,
                //                        careerId: careerId,
                //                        applicationTermId: applicationTermId,
                //                        termId: termId,
                //                    }
                //                })
                //                    .done(function (data, textStatus, jqXHR) {
                //                        charts.quantityPostulantsByProvince.reload(data.labels, data.datasets);
                //                    })
                //                    .fail(function (jqXHR, textStatus, errorThrown) {
                //                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                //                    });
                //            }
                //        }
                //    },
                //    type: "doughnut"
                //});
                Highcharts.chart('quantity-postulants-bydep-chart-get', {
                    //chart: {
                    //    type: 'pie'
                    //},
                    title: {
                        text: 'Cantidad de Postulantes Por Departamento'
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
                //$.ajax({
                //    type: "GET",
                //    url: "/reporte/postulantes/postulantes-por-departamento".proto().parseURL()
                //})
                //    .done(function (data, textStatus, jqXHR) {
                //        charts.quantityPostulantsByDepartment.reload(data.labels, data.datasets);

                //    })
                //    .fail(function (jqXHR, textStatus, errorThrown) {
                //        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                //    });

                //charts.quantityPostulantsByDepartment.redraw();
            },
            redraw: function () {
                var facultyId = $("#select-faculties-report4").val();
                var careerId = $("#select-careers-report4").val();
                var applicationTermsId = JSON.stringify($("#select-applicationterms-report4").val());
                var termId = $("#select-terms-report4").val();
                $.ajax({
                    type: "GET",
                    url: `/reporte/postulantes/postulantes-por-departamento`.proto().parseURL(),
                    data: {
                        facultyId: facultyId,
                        careerId: careerId,
                        applicationTermsId: applicationTermsId,
                        termId: termId,
                    }
                })
                    .done(function (data, textStatus, jqXHR) {
                        charts.quantityPostulantsByDepartment.reload(data.labels, data.datasets);
                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });
            }
        },

        quantityPostulantsByProvince: {
            reload: function (labels, datasets) {
                //var admissionReportsStatusTermGet = charts.quantityofpostulantsperprovincechart;

                //if (admissionReportsStatusTermGet != null) {
                //    admissionReportsStatusTermGet.destroy();
                //}

                //charts.quantityofpostulantsperprovincechart = new Chart(document.getElementById("quantity-postulants-byprov-chart-get"), {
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
                Highcharts.chart('quantity-postulants-byprov-chart-get', {
                    //chart: {
                    //    type: 'pie'
                    //},
                    title: {
                        text: 'Cantidad de Postulantes Por Provincia'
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
                //$.ajax({
                //    type: "GET",
                //    url: `/reporte/postulantes/postulantes-por-departamento/${charts.dafultIndex}/provincia`.proto().parseURL()
                //})
                //    .done(function (data, textStatus, jqXHR) {
                //        charts.quantityPostulantsByProvince.reload(data.labels, data.datasets);

                //    })
                //    .fail(function (jqXHR, textStatus, errorThrown) {
                //        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                //    });

                //charts.quantityPostulantsByProvince.redraw();
            },
            redraw: function () {
                var facultyId = $("#select-faculties-report4").val();
                var careerId = $("#select-careers-report4").val();
                var applicationTermsId = JSON.stringify($("#select-applicationterms-report4").val());
                var termId = $("#select-terms-report4").val();

                $.ajax({
                    type: "GET",
                    url: `/reporte/postulantes/postulantes-por-departamento/${charts.dafultIndex}/provincia`.proto().parseURL(),
                    data: {
                        facultyId: facultyId,
                        careerId: careerId,
                        applicationTermsId: applicationTermsId,
                        termId: termId,
                    }
                })
                    .done(function (data, textStatus, jqXHR) {
                        charts.quantityPostulantsByProvince.reload(data.labels, data.datasets);
                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });
            }
        },

        quantityPostulantsPerSex: {
            reload: function (labels, datasets) {
                //var admissionReportsStatusTermGet = charts.quantityofpostulantspersexchart;

                //if (admissionReportsStatusTermGet != null) {
                //    admissionReportsStatusTermGet.destroy();
                //}

                //charts.quantityofpostulantspersexchart = new Chart(document.getElementById("quantity-sex-chart-get"), {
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
                //            var activePoints = charts.quantityofpostulantspersexchart.getElementsAtEvent(x);
                //        }
                //    },
                //    type: "doughnut"
                //});

                Highcharts.chart('quantity-sex-chart-get', {
                    //chart: {
                    //    type: 'pie'
                    //},
                    title: {
                        text: 'Cantidad de Postulantes Por Sexo'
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
                //$.ajax({
                //    type: "GET",
                //    url: "/reporte/postulantes/postulantes-por-sexo/get".proto().parseURL()
                //})
                //    .done(function (data, textStatus, jqXHR) {
                //        charts.quantityPostulantsPerSex.reload(data.labels, data.datasets);

                //    })
                //    .fail(function (jqXHR, textStatus, errorThrown) {
                //        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                //    });

                //charts.quantityPostulantsPerSex.redraw();
            },
            redraw: function () {
                var facultyId = $("#select-faculties-report5").val();
                var careerId = $("#select-careers-report5").val();
                var applicationTermsId = JSON.stringify($("#select-applicationterms-report5").val());
                var termId = $("#select-terms-report5").val();
                $.ajax({
                    type: "GET",
                    url: `/reporte/postulantes/postulantes-por-sexo/get`.proto().parseURL(),
                    data: {
                        facultyId: facultyId,
                        careerId: careerId,
                        applicationTermsId: applicationTermsId,
                        termId: termId,
                    }
                })
                    .done(function (data, textStatus, jqXHR) {
                        charts.quantityPostulantsPerSex.reload(data.labels, data.datasets);
                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });
            }
        },

        quantityPostulantsPerCareer: {
            reload: function (labels, datasets) {

                //var admissionReportsStatusTermGet = charts.quantityofpostulantspercareerchart;

                //if (admissionReportsStatusTermGet != null) {
                //    admissionReportsStatusTermGet.destroy();
                //}

                //charts.quantityofpostulantspercareerchart = new Chart(document.getElementById("quantity-career-chart-get"), {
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
                //            var activePoints = charts.quantityofpostulantspercareerchart.getElementsAtEvent(x);
                //        }
                //    },
                //    type: "doughnut"
                //});
                //var labelString = labels.map(function (item) {
                //    return item;
                //});

                             
                Highcharts.chart('quantity-career-chart-get', {
                    //chart: {
                    //    type: 'pie'
                    //},
                    title: {
                        text: 'Cantidad de Postulantes Por Escuela Profesional'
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
                //$.ajax({
                //    type: "GET",
                //    url: "/reporte/postulantes/postulantes-por-carrera/get".proto().parseURL()
                //})
                //    .done(function (data, textStatus, jqXHR) {
                //        charts.quantityPostulantsPerCareer.reload(data.labels, data.datasets);

                //    })
                //    .fail(function (jqXHR, textStatus, errorThrown) {
                //        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                //    });
            },
            redraw: function () {
                var facultyId = $("#select-faculties-report6").val();
                var applicationTermId = JSON.stringify($("#select-applicationterms-report6").val());
                var termId = $("#select-terms-report6").val();

                $.ajax({
                    type: "GET",
                    url: `/reporte/postulantes/postulantes-por-carrera/get`.proto().parseURL(),
                    data: {
                        facultyId: facultyId,
                        applicationTermsId: applicationTermId,
                        termId: termId,
                    }
                })
                    .done(function (data, textStatus, jqXHR) {
                        charts.quantityPostulantsPerCareer.reload(data.labels, data.datasets);
                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });
            }
        },

        quantityPostulantsPerChannel: {
            reload: function (labels, datasets) {
                //var admissionReportsStatusTermGet = charts.quantityofpostulantsperchannelchart;

                //if (admissionReportsStatusTermGet != null) {
                //    admissionReportsStatusTermGet.destroy();
                //}

                //charts.quantityofpostulantsperchannelchart = new Chart(document.getElementById("quantity-channel-chart-get"), {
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
                //            var activePoints = charts.quantityofpostulantsperchannelchart.getElementsAtEvent(x);
                //        }
                //    },
                //    type: "doughnut"
                //});
                Highcharts.chart('quantity-channel-chart-get', {
                    //chart: {
                    //    type: 'pie'
                    //},
                    title: {
                        text: 'Cantidad de Postulantes Por Canal'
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
                //$.ajax({
                //    type: "GET",
                //    url: "/reporte/postulantes/postulantes-por-canal/get".proto().parseURL()
                //})
                //    .done(function (data, textStatus, jqXHR) {
                //        charts.quantityPostulantsPerChannel.reload(data.labels, data.datasets);

                //    })
                //    .fail(function (jqXHR, textStatus, errorThrown) {
                //        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                //    });

                //charts.quantityPostulantsPerChannel.redraw();
            },
            redraw: function () {
                var facultyId = $("#select-faculties-report7").val();
                var careerId = $("#select-careers-report7").val();
                var applicationTermsId = JSON.stringify($("#select-applicationterms-report7").val());
                var termId = $("#select-terms-report7").val();
                $.ajax({
                    type: "GET",
                    url: `/reporte/postulantes/postulantes-por-canal/get`.proto().parseURL(),
                    data: {
                        facultyId: facultyId,
                        applicationTermsId: applicationTermsId,
                        termId: termId,
                        careerId: careerId,
                    }
                })
                    .done(function (data, textStatus, jqXHR) {
                        charts.quantityPostulantsPerChannel.reload(data.labels, data.datasets);
                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });
            }
        },

        init: function () {
            charts.accepetdvsnot.init();
            charts.schooltypes.init();
            charts.quantityPostulantsPerAdmission.init();
            charts.quantityPostulantsByDepartment.init();
            charts.quantityPostulantsByProvince.init();
            charts.quantityPostulantsPerSex.init();
            charts.quantityPostulantsPerCareer.init();
            charts.quantityPostulantsPerChannel.init();
        }
    };

    var datatable = {
        topscores: {
            object: null,
            options: {
                ajax: {
                    url: "/reporte/postulantes/top-por-carrera/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;
                        var facultyId = $("#select-faculties-report2").val();
                        var careerId = $("#select-careers-report2").val();
                        var admissionType = $("#select-admissionType-report2").val();
                        var applicationTermsId = JSON.stringify($("#select-applicationterms-report2").val());
                        var termId = $("#select-terms-report2").val();

                        data.admissionTypeId = admissionType;
                        data.facultyId = facultyId;
                        data.applicationTermsId = applicationTermsId;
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
                datatable.topscores.filters();
            },
            filters: function () {
                $("#select-faculties-report2, #select-careers-report2, #select-admissionType-report2,#select-applicationterms-report2, #select-terms-report2").change(function () {
                    datatable.topscores.reload();
                });
            },
            reload: function () {
                if (datatable.topscores.object == null) {
                    datatable.topscores.object = $("#topscores_report2_table").DataTable(datatable.topscores.options);
                } else {
                    datatable.topscores.object.ajax.reload();
                }
            }
        },
        siries: {
            object: null,
            options: {              
                ajax: {
                    url: "/reporte/postulantes/siries/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns; 
                        var applicationTermId = JSON.stringify($("#select-applicationterms-siries").val());
                        var termId = $("#select-terms-siries").val();

                        data.applicationTermsId = applicationTermId;
                        data.termId = termId;
                    }
                },
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'Excel',
                        action: function () {
                            var button = $(this)[0].node;
                            $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                            $.fileDownload(`/reporte/postulantes/siries/excel/get`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        applicationTermId: $("#select-applicationterms-siries").val(),
                                        termId: $("#select-terms-siries").val(),                       
                                    },
                                    successCallback: function () {
                                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                    }
                                }
                            ).done(function () {
                            })
                                .fail(function () {
                                    toastr.error("Error al descargar el archivo", "Error");
                                })
                                .always(function () {
                                    $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                                });
                        }
                    },
                    {
                        text: 'PDF',
                        action: function () {
                            var button = $(this)[0].node;
                            $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                            $.fileDownload(`/reporte/postulantes/siries/pdf/get`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        applicationTermId: $("#select-applicationterms-siries").val(),
                                        termId: $("#select-terms-siries").val(),      
                                    },
                                    successCallback: function () {
                                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                    }
                                }
                            ).done(function () {
                                
                            })
                                .fail(function () {
                                    toastr.error("Error al descargar el archivo", "Error");
                                })
                                .always(function () {
                                    $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                                });
                        }
                    },
                    {
                        text: 'Sunedu',
                        action: function () {
                            var button = $(this)[0].node;
                            $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                            $.fileDownload(`/reporte/postulantes/sunedu-excel`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        applicationTermId: $("#select-applicationterms-siries").val(),
                                        termId: $("#select-terms-siries").val(),
                                    },
                                    successCallback: function () {
                                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                    }
                                }
                            ).done(function () {
                            })
                                .fail(function () {
                                    toastr.error("Error al descargar el archivo", "Error");
                                })
                                .always(function () {
                                    $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                                });
                        }
                    },

                ],
                language: {
                    "sProcessing": "<div class='overlay custom-loader-background'><i class='fa fa-cog fa-spin custom-loader-color'></i></div>",
                    "sLengthMenu": "Mostrar _MENU_ registros",
                    "sZeroRecords": "No se encontraron resultados",
                    "sEmptyTable": "Ningún dato disponible en esta tabla",
                    "sInfo": "Mostrando _START_ - _END_ de _TOTAL_ registros",
                    "sInfoEmpty": "Mostrando 0 - 0 de 0 registros",
                    "sInfoFiltered": "(filtrado de _MAX_ registros)",
                    "sInfoPostFix": "",
                    "sSearch": "Buscar:",
                    "sUrl": "",
                    "sInfoThousands": ",",
                    "sLoadingRecords": "Cargando...",
                    "oPaginate": {
                        "sFirst": "<i class='la la-angle-double-left'></i>",
                        "sLast": "<i class='la la-angle-double-right'></i>",
                        "sNext": "<i class='la la-angle-right'></i>",
                        "sPrevious": "<i class='la la-angle-left'></i>"
                    },
                    "oAria": {
                        "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                        "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                    }
                },
                lengthMenu: [10, 25, 50],
                orderMulti: false,
                pagingType: "full_numbers",
                processing: true,
                responsive: true,
                serverSide: true,
                scrollX:true,
                columns: [
                    {
                        data: "documentType",
                        title: "Tipo de Documento",
                    },
                    {
                        data: "document",
                        title: "N° de Documento"
                    },
                    {
                        data: "paternalSurName",
                        title: "Apellido Paterno"
                    },
                    {
                        data: "maternalSurName",
                        title: "Apellido Materno"
                    },
                    {
                        data: "fullName",
                        title: "Nombres"
                    },
                    {
                        data: "gender",
                        title: "Género"
                    },
                    {
                        data: "birthday",
                        title: "Fecha de Nacimiento"
                    },
                    {
                        data: "hasDiscapacity",
                        title: "¿Discap?"
                    },
                    {
                        data: "discapacityType",
                        title: "Tipo de discapacidad"
                    },
                    {
                        data: "term",
                        title: "Periodo de Postulación"
                    },
                    {
                        data: "campus",
                        title: "Local"
                    },
                    {
                        data: "careerPostulant",
                        title: "Escuela de primera opción"
                    },
                    {
                        data: "careerPostulant2",
                        title: "Escuela de segunda opción"
                    },
                    {
                        data: "admissionModalityType",
                        title: "Modalidad de Admisión"
                    },
                    {
                        data: "studyModality",
                        title: "Modalidad de Estudios"
                    },
                    {
                        data: "score",
                        title: "Puntaje de postulación"
                    },
                    {
                        data: "admitted",
                        title: "¿Es ingresante?"
                    }, 
                    {
                        data: "careerAdmitted",
                        title: "Escuela de ingreso"
                    },                    
                    {
                        data: "ethnicIdentity",
                        title: "Identidad étnica"
                    },
                    {
                        data: "institutionalEmail",
                        title: "Correo Institucional"
                    },                    
                    {
                        data: "email",
                        title: "Correo Personal"
                    },
                    {
                        data: "phone1",
                        title: "Teléfono"
                    },
                    {
                        data: "phone2",
                        title: "Celular"
                    }
                ]
            },
            init: function () {
                datatable.siries.filters();
            },
            filters: function () {
                $("#select-terms-siries, #select-applicationterms-siries").change(function () {
                    datatable.siries.reload();
                });
            },
            reload: function () {
                if (datatable.siries.object == null) {
                    datatable.siries.object = $("#siries_table").DataTable(datatable.siries.options);
                } else {
                    datatable.siries.object.ajax.reload();
                }
            }
        },
        init: function () {
            datatable.topscores.init();
            datatable.siries.init();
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
                    charts.quantityPostulantsPerCareer.redraw();
                });
                $("#select-careers-report3").change(function () {
                    charts.quantityPostulantsPerAdmission.redraw();
                });
                $("#select-careers-report5").change(function () {
                    charts.quantityPostulantsPerSex.redraw();
                });
                $("#select-careers-report7").change(function () {
                    charts.quantityPostulantsPerChannel.redraw();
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
                $("#select-faculties-report1").on("change", function () {
                    charts.accepetdvsnot.redraw();
                });
                $("#select-faculties-report2").on("change", function () {
                    var facultyId = $(this).val();
                    if (facultyId == null || facultyId == _app.constants.guid.empty || facultyId == "") {
                        $("#select-careers-report2").val(null).trigger("change").prop("disabled", true);
                    } else {
                        select2.careers.loadreport2(facultyId);
                    }
                    charts.quantityPostulantsPerCareer.redraw();
                });
                $("#select-faculties-report3").on("change", function () {
                    var facultyId = $(this).val();
                    if (facultyId == null || facultyId == _app.constants.guid.empty || facultyId == "") {
                        $("#select-careers-report3").val(null).trigger("change").prop("disabled", true);
                    } else {
                        select2.careers.loadreport3(facultyId);
                    }
                    charts.quantityPostulantsPerAdmission.redraw();
                });
                $("#select-faculties-report4").on("change", function () {
                    var facultyId = $(this).val();
                    if (facultyId == null || facultyId == _app.constants.guid.empty || facultyId == "") {
                        $("#select-careers-report4").val(null).trigger("change").prop("disabled", true);
                    } else {
                        select2.careers.loadreport4(facultyId);
                    }
                    charts.quantityPostulantsByDepartment.redraw();
                    charts.quantityPostulantsByProvince.redraw();
                });
                $("#select-faculties-report5").on("change", function () {
                    var facultyId = $(this).val();
                    if (facultyId == null || facultyId == _app.constants.guid.empty || facultyId == "") {
                        $("#select-careers-report5").val(null).trigger("change").prop("disabled", true);
                    } else {
                        select2.careers.loadreport5(facultyId);
                    }
                    charts.quantityPostulantsPerSex.redraw();
                });
                $("#select-faculties-report6").on("change", function () {
                    charts.quantityPostulantsPerCareer.redraw();
                });
                $("#select-faculties-report7").on("change", function () {
                    var facultyId = $(this).val();
                    if (facultyId == null || facultyId == _app.constants.guid.empty || facultyId == "") {
                        $("#select-careers-report7").val(null).trigger("change").prop("disabled", true);
                    } else {
                        select2.careers.loadreport7(facultyId);
                    }
                    charts.quantityPostulantsPerChannel.redraw();
                });
                $("#select-faculties-report8").on("change", function () {
                    charts.schooltypes.redraw();
                });
            }
        },
        applicationTerms: {
            init: function () {
                this.events();
            },
            events: function () {
                $("#select-applicationterms-report1").change(function () {
                    charts.accepetdvsnot.redraw();
                });
                $("#select-applicationterms-report2").change(function () {
                    charts.quantityPostulantsPerCareer.redraw();
                });
                $("#select-applicationterms-report3").change(function () {
                    charts.quantityPostulantsPerAdmission.redraw();
                });
                $("#select-applicationterms-report4").change(function () {
                    charts.quantityPostulantsByDepartment.redraw();
                    charts.quantityPostulantsByProvince.redraw();
                });
                $("#select-applicationterms-report5").change(function () {
                    charts.quantityPostulantsPerSex.redraw();
                });
                $("#select-applicationterms-report6").change(function () {
                    charts.quantityPostulantsPerCareer.redraw();
                });
                $("#select-applicationterms-report7").change(function () {
                    charts.quantityPostulantsPerChannel.redraw();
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
                        hasAll: false
                    }
                }).done(function (data) {

                    var html = '';

                    $.each(data.items, function (i, v) {
                        html += `<option value="${v.id}">${v.text}</option>`;
                    });

                    $("#select-applicationterms-report1").html(html);

                    $("#select-applicationterms-report1").selectpicker({
                        actionsBox: true,
                        selectAllText: 'Marcar todos',
                        deselectAllText: 'Desmarcar todos',
                        noneSelectedText: 'Seleccionar',
                        //size: 10,
                    });
                    $('#select-applicationterms-report1').selectpicker("refresh");
                    $('#select-applicationterms-report1').trigger("change");


                });
            },
            loadreport2: function (termId) {
                $.ajax({
                    url: `/periodos-admision/get`.proto().parseURL(),
                    data: {
                        termId: termId,
                        hasAll: false
                    }
                }).done(function (data) {

                    var html = '';

                    $.each(data.items, function (i, v) {
                        html += `<option value="${v.id}">${v.text}</option>`;
                    });

                    $("#select-applicationterms-report2").html(html);

                    $("#select-applicationterms-report2").selectpicker({
                        actionsBox: true,
                        selectAllText: 'Marcar todos',
                        deselectAllText: 'Desmarcar todos',
                        noneSelectedText: 'Seleccionar',
                        //size: 10,
                    });
                    $('#select-applicationterms-report2').selectpicker("refresh");
                    $('#select-applicationterms-report2').trigger("change");
                });
            },
            loadreport3: function (termId) {
                $.ajax({
                    url: `/periodos-admision/get`.proto().parseURL(),
                    data: {
                        termId: termId,
                        hasAll: false
                    }
                }).done(function (data) {

                    var html = '';

                    $.each(data.items, function (i, v) {
                        html += `<option value="${v.id}">${v.text}</option>`;
                    });

                    $("#select-applicationterms-report3").html(html);

                    $("#select-applicationterms-report3").selectpicker({
                        actionsBox: true,
                        selectAllText: 'Marcar todos',
                        deselectAllText: 'Desmarcar todos',
                        noneSelectedText: 'Seleccionar',
                        //size: 10,
                    });
                    $('#select-applicationterms-report3').selectpicker("refresh");
                    $('#select-applicationterms-report3').trigger("change");
                });
            },
            loadreport4: function (termId) {
                $.ajax({
                    url: `/periodos-admision/get`.proto().parseURL(),
                    data: {
                        termId: termId,
                        hasAll: false
                    }
                }).done(function (data) {

                    var html = '';

                    $.each(data.items, function (i, v) {
                        html += `<option value="${v.id}">${v.text}</option>`;
                    });

                    $("#select-applicationterms-report4").html(html);

                    $("#select-applicationterms-report4").selectpicker({
                        actionsBox: true,
                        selectAllText: 'Marcar todos',
                        deselectAllText: 'Desmarcar todos',
                        noneSelectedText: 'Seleccionar',
                        //size: 10,
                    });
                    $('#select-applicationterms-report4').selectpicker("refresh");
                    $('#select-applicationterms-report4').trigger("change");      
                });
            },
            loadreport5: function (termId) {
                $.ajax({
                    url: `/periodos-admision/get`.proto().parseURL(),
                    data: {
                        termId: termId,
                        hasAll: false
                    }
                }).done(function (data) {

                    var html = '';

                    $.each(data.items, function (i, v) {
                        html += `<option value="${v.id}">${v.text}</option>`;
                    });

                    $("#select-applicationterms-report5").html(html);

                    $("#select-applicationterms-report5").selectpicker({
                        actionsBox: true,
                        selectAllText: 'Marcar todos',
                        deselectAllText: 'Desmarcar todos',
                        noneSelectedText: 'Seleccionar',
                        //size: 10,
                    });
                    $('#select-applicationterms-report5').selectpicker("refresh");
                    $('#select-applicationterms-report5').trigger("change");
                });
            },
            loadreport6: function (termId) {
                $.ajax({
                    url: `/periodos-admision/get`.proto().parseURL(),
                    data: {
                        termId: termId,
                        hasAll: false
                    }
                }).done(function (data) {
                    $("#select-applicationterms-report6").html(null);

                    var html = '';

                    $.each(data.items, function (i, v) {
                        html += `<option value="${v.id}">${v.text}</option>`;
                    });

                    $("#select-applicationterms-report6").html(html);

                    $("#select-applicationterms-report6").selectpicker({
                        actionsBox: true,
                        selectAllText: 'Marcar todos',
                        deselectAllText: 'Desmarcar todos',
                        noneSelectedText: 'Seleccionar',
                        //size: 10,
                    });
                    $('#select-applicationterms-report6').selectpicker("refresh");
                    $('#select-applicationterms-report6').trigger("change");
                });
            },
            loadreport7: function (termId) {
                $.ajax({
                    url: `/periodos-admision/get`.proto().parseURL(),
                    data: {
                        termId: termId,
                        hasAll: false
                    }
                }).done(function (data) {
                    $("#select-applicationterms-report7").html(null);

                    var html = '';

                    $.each(data.items, function (i, v) {
                        html += `<option value="${v.id}">${v.text}</option>`;
                    });

                    $("#select-applicationterms-report7").html(html);

                    $("#select-applicationterms-report7").selectpicker({
                        actionsBox: true,
                        selectAllText: 'Marcar todos',
                        deselectAllText: 'Desmarcar todos',
                        noneSelectedText: 'Seleccionar',
                        //size: 10,
                    });
                    $('#select-applicationterms-report7').selectpicker("refresh");
                    $('#select-applicationterms-report7').trigger("change");
                });
            },
            loadreport8: function (termId) {
                $.ajax({
                    url: `/periodos-admision/get`.proto().parseURL(),
                    data: {
                        termId: termId,
                        hasAll: false
                    }
                }).done(function (data) {

                    var html = '';

                    $.each(data.items, function (i, v) {
                        html += `<option value="${v.id}">${v.text}</option>`;
                    });

                    $("#select-applicationterms-report8").html(html);

                    $("#select-applicationterms-report8").selectpicker({
                        actionsBox: true,
                        selectAllText: 'Marcar todos',
                        deselectAllText: 'Desmarcar todos',
                        noneSelectedText: 'Seleccionar',
                        //size: 10,
                    });
                    $('#select-applicationterms-report8').selectpicker("refresh");
                    $('#select-applicationterms-report8').trigger("change");
                });
            },
            siries: function (termId) {
                $.ajax({
                    url: `/periodos-admision/get`.proto().parseURL(),
                    data: {
                        termId: termId,
                        hasAll: false
                    }
                }).done(function (data) {

                    var html = '';

                    $.each(data.items, function (i, v) {
                        html += `<option value="${v.id}">${v.text}</option>`;
                    });

                    $("#select-applicationterms-siries").html(html);

                    $("#select-applicationterms-siries").selectpicker({
                        actionsBox: true,
                        selectAllText: 'Marcar todos',
                        deselectAllText: 'Desmarcar todos',
                        noneSelectedText: 'Seleccionar',
                        //size: 10,
                    });
                    $('#select-applicationterms-siries').selectpicker("refresh");
                    $('#select-applicationterms-siries').trigger("change");
                });
            }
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
                    }).trigger("change");

                    $("#select-terms-siries").select2({
                        allowClear: false,
                        placeholder: "Todos",
                        data: data.items,
                        selected: data.selected
                    }).trigger("change");
                });

                this.events();
            },
            events: function () {
                $("#select-terms-report1").on("change", function () {
                    var termId = $(this).val();
                    if (termId == null || termId == _app.constants.guid.empty || termId == "") {
                        $("#select-applicationterms-report1").val(null).trigger("change").prop("disabled", false);
                    } else {
                        select2.applicationTerms.loadreport1(termId);
                    }
                    //charts.accepetdvsnot.redraw();
                });
                $("#select-terms-report2").on("change", function () {
                    var termId = $(this).val();
                    if (termId == null || termId == _app.constants.guid.empty || termId == "") {
                        $("#select-applicationterms-report2").val(null).trigger("change").prop("disabled", false);
                    } else {
                        select2.applicationTerms.loadreport2(termId);
                    }
                    charts.quantityPostulantsPerCareer.redraw();
                });
                $("#select-terms-siries").on("change", function () {
                    var termId = $(this).val();
                    if (termId == null || termId == _app.constants.guid.empty || termId == "") {
                        $("#select-applicationterms-siries").val(null).trigger("change").prop("disabled", false);
                    } else {
                        select2.applicationTerms.siries(termId);
                    }
                    //datatable.siries.reload();
                });

                $("#select-terms-report3").on("change", function () {
                    var termId = $(this).val();
                    if (termId == null || termId == _app.constants.guid.empty || termId == "") {
                        $("#select-applicationterms-report3").val(null).trigger("change").prop("disabled", false);
                    } else {
                        select2.applicationTerms.loadreport3(termId);
                    }
                    charts.quantityPostulantsPerAdmission.redraw();
                });
                $("#select-terms-report4").on("change", function () {
                    var termId = $(this).val();
                    if (termId == null || termId == _app.constants.guid.empty || termId == "") {
                        $("#select-applicationterms-report4").val(null).trigger("change").prop("disabled", false);
                    } else {
                        select2.applicationTerms.loadreport4(termId);
                    }
                    charts.quantityPostulantsByDepartment.redraw();
                    charts.quantityPostulantsByProvince.redraw();
                });
                $("#select-terms-report5").on("change", function () {
                    var termId = $(this).val();
                    if (termId == null || termId == _app.constants.guid.empty || termId == "") {
                        $("#select-applicationterms-report5").val(null).trigger("change").prop("disabled", false);
                    } else {
                        select2.applicationTerms.loadreport5(termId);
                    }
                    charts.quantityPostulantsPerSex.redraw();
                });
                $("#select-terms-report6").on("change", function () {
                    var termId = $(this).val();
                    if (termId == null || termId == _app.constants.guid.empty || termId == "") {
                        $("#select-applicationterms-report6").val(null).trigger("change").prop("disabled", false);
                    } else {
                        select2.applicationTerms.loadreport6(termId);
                    }
                    //charts.quantityPostulantsPerCareer.redraw();
                });
                $("#select-terms-report7").on("change", function () {
                    var termId = $(this).val();
                    if (termId == null || termId == _app.constants.guid.empty || termId == "") {
                        $("#select-applicationterms-report7").val(null).trigger("change").prop("disabled", false);
                    } else {
                        select2.applicationTerms.loadreport7(termId);
                    }
                    charts.quantityPostulantsPerChannel.redraw();
                });
                $("#select-terms-report8").on("change", function () {
                    var termId = $(this).val();
                    if (termId == null || termId == _app.constants.guid.empty || termId == "") {
                        $("#select-applicationterms-report8").val(null).trigger("change").prop("disabled", false);
                    } else {
                        select2.applicationTerms.loadreport8(termId);
                    }
                    //charts.schooltypes.redraw();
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
                    charts.quantityPostulantsPerCareer.redraw();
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
            select2.init();
            datatable.init();
          
        }
    };
})();


$(function () {
    admissionReports.init();
});
