var InitApp = function () {
    var highchart = {
        lang: function () {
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
            })
        },
        credits: {
            text: 'Fuente: AKDEMIC',
            href: ''
        },
        buttons: {
            contextButton: {
                menuItems: ["viewFullscreen", "printChart", "separator", "downloadPNG", "downloadJPEG", "downloadPDF", "downloadSVG", "separator", "downloadCSV", "downloadXLS"]
            }
        },
        studentCountByCareer: {
            loadReport: function () {
                $("#studentcountbycareer-chart-report-container").html("");
                $("#studentcountbycareer-chart-report-container").append(`<div id="studentcountbycareer-chart-report"></div>`);
                $.ajax({
                    url: `/reporte/encuesta-egresado/cantidad-por-escuela/chart`,
                    type: "GET",
                    data: {
                        termId: $("#terms").val(),
                        graduationTermId: $("#graduationTerms").val(),
                        facultyId: $("#faculties").val(),
                        careerId: $("#careers").val()
                    }
                }).done(function (result) {
                    var categoriesCount = result.categories.length;
                    var heightChart = 350;
                    if (categoriesCount > 15) {
                        heightChart = categoriesCount * 20;
                    }
                    Highcharts.chart('studentcountbycareer-chart-report', {
                        chart: {
                            height: heightChart,
                            type: 'bar',
                            events: {
                                exportData: function () {
                                    var total = $("body").find(".highcharts-data-table");
                                    var current = $(".m-portlet").find(".highcharts-data-table");
                                    var currentLength = current.length;
                                    for (currentLength; currentLength < total.length; currentLength++) {
                                        $(total[currentLength]).remove();
                                    }
                                }
                            }
                        },
                        title: {
                            text: 'Número de egresados que respondieron la encuesta por escuela profesional'
                        },
                        subtitle: {
                            text: ""
                        },
                        credits: highchart.credits,
                        xAxis: {
                            categories: result.categories,
                            title: {
                                text: 'Escuela Profesional'
                            }
                        },
                        yAxis: {
                            min: 0,
                            title: {
                                text: 'Número de egresados'
                            }
                        },
                        series: [{
                            type: 'column',
                            name: 'Cantidad',
                            data: result.data,
                            colorByPoint: true,
                            showInLegend: false
                        }],
                        exporting: {
                            showTable: false,
                            buttons: highchart.buttons
                        }
                    })
                }).fail(function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                })
            }
        },
        studentPercentageByCareer: {
            loadReport: function () {
                $("#studentpercentagebycareer-chart-report-container").html("");
                $("#studentpercentagebycareer-chart-report-container").append(`<div id="studentpercentagebycareer-chart-report"></div>`);
                $.ajax({
                    url: `/reporte/encuesta-egresado/porcentaje-por-escuela/chart`,
                    type: "GET",
                    data: {
                        termId: $("#terms").val(),
                        graduationTermId: $("#graduationTerms").val(),
                        facultyId: $("#faculties").val(),
                        careerId: $("#careers").val()
                    }
                }).done(function (result) {
                    Highcharts.chart('studentpercentagebycareer-chart-report', {
                        chart: {
                            plotBackgroundColor: null,
                            plotBorderWidth: null,
                            plotShadow: false,
                            type: 'pie',
                            events: {
                                exportData: function () {
                                    var total = $("body").find(".highcharts-data-table");
                                    var current = $(".m-portlet").find(".highcharts-data-table");
                                    var currentLength = current.length;
                                    for (currentLength; currentLength < total.length; currentLength++) {
                                        $(total[currentLength]).remove();
                                    }
                                }
                            }
                        },
                        title: {
                            text: 'Porcentaje de egresados que contestaron la encuesta por escuela profesional'
                        },
                        subtitle: {
                            text: `Total de respuestas: ${result.total}`
                        },
                        credits: highchart.credits,
                        plotOptions: {
                            pie: {
                                allowPointSelect: true,
                                cursor: 'pointer',
                                dataLabels: {
                                    enabled: false
                                },
                                showInLegend: true
                            }
                        },
                        tooltip: {
                            pointFormat: '{series.name}: <b>{point.percentage:.1f}%</b><br>Cantidad: <b>{point.z:.0f}</b>'
                        },
                        accessibility: {
                            point: {
                                valueSuffix: '%'
                            }
                        },
                        series: [{
                            name: 'Porcentaje',
                            data: result.data,
                            colorByPoint: true,
                        }],
                        exporting: {
                            showTable: false,
                            buttons: highchart.buttons
                        }
                    })
                }).fail(function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                })
            },
        },
        studentCurrentWorking: {
            loadReport: function () {
                $("#studentcurrentworking-chart-report-container").html("");
                $("#studentcurrentworking-chart-report-container").append(`<div id="studentcurrentworking-chart-report"></div>`);
                $.ajax({
                    url: `/reporte/encuesta-egresado/porcentaje-trabajando/chart`,
                    type: "GET",
                    data: {
                        termId: $("#terms").val(),
                        graduationTermId: $("#graduationTerms").val(),
                        facultyId: $("#faculties").val(),
                        careerId: $("#careers").val()
                    }
                }).done(function (result) {
                    Highcharts.chart('studentcurrentworking-chart-report', {
                        chart: {
                            plotBackgroundColor: null,
                            plotBorderWidth: null,
                            plotShadow: false,
                            type: 'pie',
                            events: {
                                exportData: function () {
                                    var total = $("body").find(".highcharts-data-table");
                                    var current = $(".m-portlet").find(".highcharts-data-table");
                                    var currentLength = current.length;
                                    for (currentLength; currentLength < total.length; currentLength++) {
                                        $(total[currentLength]).remove();
                                    }
                                }
                            }
                        },
                        title: {
                            text: 'Porcentaje de egresados que marcaron laborando en la encuesta de egresados'
                        },
                        subtitle: {
                            text: `Total de respuestas: ${result.total}`
                        },
                        credits: highchart.credits,
                        plotOptions: {
                            pie: {
                                allowPointSelect: true,
                                cursor: 'pointer',
                                dataLabels: {
                                    enabled: false
                                },
                                showInLegend: true
                            }
                        },
                        tooltip: {
                            pointFormat: '{series.name}: <b>{point.percentage:.1f}%</b><br>Cantidad: <b>{point.z:.0f}</b>'
                        },
                        accessibility: {
                            point: {
                                valueSuffix: '%'
                            }
                        },
                        series: [{
                            name: 'Porcentaje',
                            data: result.data,
                            colorByPoint: true,
                        }],
                        exporting: {
                            showTable: false,
                            buttons: highchart.buttons
                        }
                    })
                }).fail(function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                })
            },
        },
        employmentSituation: {
            loadReport: function () {
                $("#employmentsituation-chart-report-container").html("");
                $("#employmentsituation-chart-report-container").append(`<div id="employmentsituation-chart-report"></div>`);
                $.ajax({
                    url: `/reporte/encuesta-egresado/situacion-laboral/chart`,
                    type: "GET",
                    data: {
                        termId: $("#terms").val(),
                        graduationTermId: $("#graduationTerms").val(),
                        facultyId: $("#faculties").val(),
                        careerId: $("#careers").val()
                    }
                }).done(function (result) {
                    Highcharts.chart('employmentsituation-chart-report', {
                        chart: {
                            plotBackgroundColor: null,
                            plotBorderWidth: null,
                            plotShadow: false,
                            type: 'pie',
                            events: {
                                exportData: function () {
                                    var total = $("body").find(".highcharts-data-table");
                                    var current = $(".m-portlet").find(".highcharts-data-table");
                                    var currentLength = current.length;
                                    for (currentLength; currentLength < total.length; currentLength++) {
                                        $(total[currentLength]).remove();
                                    }
                                }
                            }
                        },
                        title: {
                            text: 'Porcentaje de egresados por situación laboral'
                        },
                        subtitle: {
                            text: `Total de respuestas: ${result.total}`
                        },
                        credits: highchart.credits,
                        plotOptions: {
                            pie: {
                                allowPointSelect: true,
                                cursor: 'pointer',
                                dataLabels: {
                                    enabled: false
                                },
                                showInLegend: true
                            }
                        },
                        tooltip: {
                            pointFormat: '{series.name}: <b>{point.percentage:.1f}%</b><br>Cantidad: <b>{point.z:.0f}</b>'
                        },
                        accessibility: {
                            point: {
                                valueSuffix: '%'
                            }
                        },
                        series: [{
                            name: 'Porcentaje',
                            data: result.data,
                            colorByPoint: true,
                        }],
                        exporting: {
                            showTable: false,
                            buttons: highchart.buttons
                        }
                    })
                }).fail(function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                })
            },
        },
        studentAverageSalary: {
            loadReport: function () {
                $("#studentaveragesalary-chart-report-container").html("");
                $("#studentaveragesalary-chart-report-container").append(`<div id="studentaveragesalary-chart-report"></div>`);
                $.ajax({
                    url: `/reporte/encuesta-egresado/rango-sueldo/chart`,
                    type: "GET",
                    data: {
                        termId: $("#terms").val(),
                        graduationTermId: $("#graduationTerms").val(),
                        facultyId: $("#faculties").val(),
                        careerId: $("#careers").val()
                    }
                }).done(function (result) {
                    Highcharts.chart('studentaveragesalary-chart-report', {
                        chart: {
                            plotBackgroundColor: null,
                            plotBorderWidth: null,
                            plotShadow: false,
                            type: 'pie',
                            events: {
                                exportData: function () {
                                    var total = $("body").find(".highcharts-data-table");
                                    var current = $(".m-portlet").find(".highcharts-data-table");
                                    var currentLength = current.length;
                                    for (currentLength; currentLength < total.length; currentLength++) {
                                        $(total[currentLength]).remove();
                                    }
                                }
                            }
                        },
                        title: {
                            text: 'Porcentaje de egresados por rango de sueldo'
                        },
                        subtitle: {
                            text: `Total de respuestas: ${result.total}`
                        },
                        credits: highchart.credits,
                        plotOptions: {
                            pie: {
                                allowPointSelect: true,
                                cursor: 'pointer',
                                dataLabels: {
                                    enabled: false
                                },
                                showInLegend: true
                            }
                        },
                        tooltip: {
                            pointFormat: '{series.name}: <b>{point.percentage:.1f}%</b><br>Cantidad: <b>{point.z:.0f}</b>'
                        },
                        accessibility: {
                            point: {
                                valueSuffix: '%'
                            }
                        },
                        series: [{
                            name: 'Porcentaje',
                            data: result.data,
                            colorByPoint: true,
                        }],
                        exporting: {
                            showTable: false,
                            buttons: highchart.buttons
                        }
                    })
                }).fail(function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                })
            },
        },
        studentCompanyType: {
            loadReport: function () {
                $("#studentcompanytype-chart-report-container").html("");
                $("#studentcompanytype-chart-report-container").append(`<div id="studentcompanytype-chart-report"></div>`);
                $.ajax({
                    url: `/reporte/encuesta-egresado/tipo-de-empresa/chart`,
                    type: "GET",
                    data: {
                        termId: $("#terms").val(),
                        graduationTermId: $("#graduationTerms").val(),
                        facultyId: $("#faculties").val(),
                        careerId: $("#careers").val()
                    }
                }).done(function (result) {
                    Highcharts.chart('studentcompanytype-chart-report', {
                        chart: {
                            plotBackgroundColor: null,
                            plotBorderWidth: null,
                            plotShadow: false,
                            type: 'pie',
                            events: {
                                exportData: function () {
                                    var total = $("body").find(".highcharts-data-table");
                                    var current = $(".m-portlet").find(".highcharts-data-table");
                                    var currentLength = current.length;
                                    for (currentLength; currentLength < total.length; currentLength++) {
                                        $(total[currentLength]).remove();
                                    }
                                }
                            }
                        },
                        title: {
                            text: 'Porcentaje de egresados por tipo de empresa'
                        },
                        subtitle: {
                            text: `Total de respuestas: ${result.total}`
                        },
                        credits: highchart.credits,
                        plotOptions: {
                            pie: {
                                allowPointSelect: true,
                                cursor: 'pointer',
                                dataLabels: {
                                    enabled: false
                                },
                                showInLegend: true
                            }
                        },
                        tooltip: {
                            pointFormat: '{series.name}: <b>{point.percentage:.1f}%</b><br>Cantidad: <b>{point.z:.0f}</b>'
                        },
                        accessibility: {
                            point: {
                                valueSuffix: '%'
                            }
                        },
                        series: [{
                            name: 'Porcentaje',
                            data: result.data,
                            colorByPoint: true,
                        }],
                        exporting: {
                            showTable: false,
                            buttons: highchart.buttons
                        }
                    })
                }).fail(function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                })
            },
        },
        studentDegree: {
            loadReport: function () {
                $("#studentdegree-chart-report-container").html("");
                $("#studentdegree-chart-report-container").append(`<div id="studentdegree-chart-report"></div>`);
                $.ajax({
                    url: `/reporte/encuesta-egresado/grado-estudiante/chart`,
                    type: "GET",
                    data: {
                        termId: $("#terms").val(),
                        graduationTermId: $("#graduationTerms").val(),
                        facultyId: $("#faculties").val(),
                        careerId: $("#careers").val()
                    }
                }).done(function (result) {
                    Highcharts.chart('studentdegree-chart-report', {
                        chart: {
                            plotBackgroundColor: null,
                            plotBorderWidth: null,
                            plotShadow: false,
                            type: 'pie',
                            events: {
                                exportData: function () {
                                    var total = $("body").find(".highcharts-data-table");
                                    var current = $(".m-portlet").find(".highcharts-data-table");
                                    var currentLength = current.length;
                                    for (currentLength; currentLength < total.length; currentLength++) {
                                        $(total[currentLength]).remove();
                                    }
                                }
                            }
                        },
                        title: {
                            text: 'Porcentaje de egresados por grado de estudio'
                        },
                        subtitle: {
                            text: `Total de respuestas: ${result.total}`
                        },
                        credits: highchart.credits,
                        plotOptions: {
                            pie: {
                                allowPointSelect: true,
                                cursor: 'pointer',
                                dataLabels: {
                                    enabled: false
                                },
                                showInLegend: true
                            }
                        },
                        tooltip: {
                            pointFormat: '{series.name}: <b>{point.percentage:.1f}%</b><br>Cantidad: <b>{point.z:.0f}</b>'
                        },
                        accessibility: {
                            point: {
                                valueSuffix: '%'
                            }
                        },
                        series: [{
                            name: 'Porcentaje',
                            data: result.data,
                            colorByPoint: true,
                        }],
                        exporting: {
                            showTable: false,
                            buttons: highchart.buttons
                        }
                    })
                }).fail(function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                })
            },
        },
        economicActivitySection: {
            loadReport: function () {
                $("#economicactivitysection-chart-report-container").html("");
                $("#economicactivitysection-chart-report-container").append(`<div id="economicactivitysection-chart-report"></div>`);
                $.ajax({
                    url: `/reporte/encuesta-egresado/actividad-economica-por-seccion/chart`,
                    type: "GET",
                    data: {
                        termId: $("#terms").val(),
                        graduationTermId: $("#graduationTerms").val(),
                        facultyId: $("#faculties").val(),
                        careerId: $("#careers").val()
                    }
                }).done(function (result) {
                    Highcharts.chart('economicactivitysection-chart-report', {
                        chart: {
                            plotBackgroundColor: null,
                            plotBorderWidth: null,
                            plotShadow: false,
                            type: 'pie',
                            events: {
                                exportData: function () {
                                    var total = $("body").find(".highcharts-data-table");
                                    var current = $(".m-portlet").find(".highcharts-data-table");
                                    var currentLength = current.length;
                                    for (currentLength; currentLength < total.length; currentLength++) {
                                        $(total[currentLength]).remove();
                                    }
                                }
                            }
                        },
                        title: {
                            text: 'Porcentaje de egresados según actividad económica por sección'
                        },
                        subtitle: {
                            text: `Total de respuestas: ${result.total}`
                        },
                        credits: highchart.credits,
                        plotOptions: {
                            pie: {
                                allowPointSelect: true,
                                cursor: 'pointer',
                                dataLabels: {
                                    enabled: false
                                },
                                showInLegend: true
                            }
                        },
                        tooltip: {
                            pointFormat: '{series.name}: <b>{point.percentage:.1f}%</b><br>Cantidad: <b>{point.z:.0f}</b>'
                        },
                        accessibility: {
                            point: {
                                valueSuffix: '%'
                            }
                        },
                        series: [{
                            name: 'Porcentaje',
                            data: result.data,
                            colorByPoint: true,
                        }],
                        exporting: {
                            showTable: false,
                            buttons: highchart.buttons
                        }
                    })
                }).fail(function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                })
            },
        },
        economicActivityDivision: {
            loadReport: function () {
                $("#economicactivitydivision-chart-report-container").html("");
                $("#economicactivitydivision-chart-report-container").append(`<div id="economicactivitydivision-chart-report"></div>`);
                $.ajax({
                    url: `/reporte/encuesta-egresado/actividad-economica-por-division/chart`,
                    type: "GET",
                    data: {
                        termId: $("#terms").val(),
                        graduationTermId: $("#graduationTerms").val(),
                        facultyId: $("#faculties").val(),
                        careerId: $("#careers").val()
                    }
                }).done(function (result) {
                    Highcharts.chart('economicactivitydivision-chart-report', {
                        chart: {
                            plotBackgroundColor: null,
                            plotBorderWidth: null,
                            plotShadow: false,
                            type: 'pie',
                            events: {
                                exportData: function () {
                                    var total = $("body").find(".highcharts-data-table");
                                    var current = $(".m-portlet").find(".highcharts-data-table");
                                    var currentLength = current.length;
                                    for (currentLength; currentLength < total.length; currentLength++) {
                                        $(total[currentLength]).remove();
                                    }
                                }
                            }
                        },
                        title: {
                            text: 'Porcentaje de egresados según actividad económica por división'
                        },
                        subtitle: {
                            text: `Total de respuestas: ${result.total}`
                        },
                        credits: highchart.credits,
                        plotOptions: {
                            pie: {
                                allowPointSelect: true,
                                cursor: 'pointer',
                                dataLabels: {
                                    enabled: false
                                },
                                showInLegend: true
                            }
                        },
                        tooltip: {
                            pointFormat: '{series.name}: <b>{point.percentage:.1f}%</b><br>Cantidad: <b>{point.z:.0f}</b>'
                        },
                        accessibility: {
                            point: {
                                valueSuffix: '%'
                            }
                        },
                        series: [{
                            name: 'Porcentaje',
                            data: result.data,
                            colorByPoint: true,
                        }],
                        exporting: {
                            showTable: false,
                            buttons: highchart.buttons
                        }
                    })
                }).fail(function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                })
            },
        },
        economicActivity: {
            loadReport: function () {
                $("#economicactivity-chart-report-container").html("");
                $("#economicactivity-chart-report-container").append(`<div id="economicactivity-chart-report"></div>`);
                $.ajax({
                    url: `/reporte/encuesta-egresado/actividad-economica/chart`,
                    type: "GET",
                    data: {
                        termId: $("#terms").val(),
                        graduationTermId: $("#graduationTerms").val(),
                        facultyId: $("#faculties").val(),
                        careerId: $("#careers").val()
                    }
                }).done(function (result) {
                    Highcharts.chart('economicactivity-chart-report', {
                        chart: {
                            plotBackgroundColor: null,
                            plotBorderWidth: null,
                            plotShadow: false,
                            type: 'pie',
                            events: {
                                exportData: function () {
                                    var total = $("body").find(".highcharts-data-table");
                                    var current = $(".m-portlet").find(".highcharts-data-table");
                                    var currentLength = current.length;
                                    for (currentLength; currentLength < total.length; currentLength++) {
                                        $(total[currentLength]).remove();
                                    }
                                }
                            }
                        },
                        title: {
                            text: 'Porcentaje de egresados según actividad económica'
                        },
                        subtitle: {
                            text: `Total de respuestas: ${result.total}`
                        },
                        credits: highchart.credits,
                        plotOptions: {
                            pie: {
                                allowPointSelect: true,
                                cursor: 'pointer',
                                dataLabels: {
                                    enabled: false
                                },
                                showInLegend: true
                            }
                        },
                        tooltip: {
                            pointFormat: '{series.name}: <b>{point.percentage:.1f}%</b><br>Cantidad: <b>{point.z:.0f}</b>'
                        },
                        accessibility: {
                            point: {
                                valueSuffix: '%'
                            }
                        },
                        series: [{
                            name: 'Porcentaje',
                            data: result.data,
                            colorByPoint: true,
                        }],
                        exporting: {
                            showTable: false,
                            buttons: highchart.buttons
                        }
                    })
                }).fail(function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                })
            },
        },
        init: function () {
            highchart.lang();
        }
    };

    var select = {
        init: function () {
            this.terms.init();
            this.graduationTerms.init();
            this.faculties.init();
            this.careers.init();
        },
        faculties: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/facultades/v2/get`.proto().parseURL()
                }).done(function (result) {
                    $("#faculties").select2({
                        data: result,
                    });
                });
            },
            events: function () {
                $("#faculties").on('change', function () {
                    let id = $(this).val();
                    select.careers.load(id);
                });
            }
        },
        careers: {
            init: function () {
                this.load();
                this.events();
            },
            clear: function () {
                $("#careers").empty();
                $('#careers').html(`<option value="0" selected>Todos</option>`);
            },
            load: function (id) {
                this.clear();
                $.ajax({
                    url: `/carreras/v2/get`.proto().parseURL(),
                    data: {
                        facultyId : id
                    }
                }).done(function (result) {
                    $("#careers").select2({
                        data: result.items,
                    });

                    if (!(id == "" || id == null || id == "undefined")) {
                        $("#careers").trigger("change");
                    }

                });
            },
            events: function () {
                $("#careers").on('change', function () {
                    highchart.studentCountByCareer.loadReport();
                    highchart.studentPercentageByCareer.loadReport();
                    highchart.studentCurrentWorking.loadReport();
                    highchart.employmentSituation.loadReport();
                    highchart.studentAverageSalary.loadReport();
                    highchart.studentCompanyType.loadReport();
                    highchart.studentDegree.loadReport();
                    highchart.economicActivitySection.loadReport();
                    highchart.economicActivityDivision.loadReport();
                    highchart.economicActivity.loadReport();
                })
            }
        },
        terms: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/periodos/actual/get`.proto().parseURL()
                }).done(function (result) {
                    $("#terms").select2({
                        data: result.items,
                    });

                    if (result.selected !== null) {
                        $("#terms").val(result.selected).trigger("change");
                    }
                });
            },
            events: function () {
                $("#terms").on('change', function () {
                    highchart.studentCountByCareer.loadReport();
                    highchart.studentPercentageByCareer.loadReport();
                    highchart.studentCurrentWorking.loadReport();
                    highchart.employmentSituation.loadReport();
                    highchart.studentAverageSalary.loadReport();
                    highchart.studentCompanyType.loadReport();
                    highchart.studentDegree.loadReport();
                    highchart.economicActivitySection.loadReport();
                    highchart.economicActivityDivision.loadReport();
                    highchart.economicActivity.loadReport();
                })
            }
        },
        graduationTerms: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/periodos/actual/get`.proto().parseURL()
                }).done(function (result) {
                    $("#graduationTerms").select2({
                        data: result.items,
                    });
                });
            },
            events: function () {
                $("#graduationTerms").on('change', function () {
                    highchart.studentCountByCareer.loadReport();
                    highchart.studentPercentageByCareer.loadReport();
                    highchart.studentCurrentWorking.loadReport();
                    highchart.employmentSituation.loadReport();
                    highchart.studentAverageSalary.loadReport();
                    highchart.studentCompanyType.loadReport();
                    highchart.studentDegree.loadReport();
                    highchart.economicActivitySection.loadReport();
                    highchart.economicActivityDivision.loadReport();
                    highchart.economicActivity.loadReport();
                })
            }
        }
    };
    return {
        init: function () {
            select.init();
            highchart.init();
        }
    }
}();

$(function () {
    InitApp.init();
})