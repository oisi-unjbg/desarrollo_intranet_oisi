var newreport78_79 = function () {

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
        loadReportMagister: function () {

            $.ajax({
                url: `/admin/indicadores/chart-r79`,
                type: "GET",
                data: {
                    termId: $("#terms").val()
                }
            }).done(function (result) {
                console.log(result);
                var pdm = 0;
                if (result.masters !== 0 || result.studentEnrolled !== 0) pdm = result.masters / result.studentEnrolled;
                $("#description-magister").text("Proporción de Docentes Magister : " + pdm);
                var data = [['Alumnos', result.studentEnrolled], ['Magister', result.masters]];
                //var categoriesCount = result.categories.length;
                var heightChart = 350;
                //if (categoriesCount > 15) {
                //    heightChart = categoriesCount * 20;
                //}
                Highcharts.chart('chart-report-magister', {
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
                    xAxis: {
                        categories: ["Alumnos","Magister"],
                        title: {
                            text: " "
                        }
                    },
                    yAxis: {
                        min: 0,
                        title: {
                            text: 'Cantidad'
                        }
                    },
                    title: {
                        text: 'Proporción de docentes con gado magister por cada estudiante matriculado'
                    },
                    subtitle: {
                        text: ""
                    },  
                    credits: highchart.credits,
                    series: [
                        {
                            showInLegend: false,    
                            type: 'column',
                            name: "Cantidad",
                            colorByPoint: true,
                            data: data
                        }
                    ],
                    exporting: {
                        tableCaption: 'Detalles del Reporte',
                        showTable: true,
                        buttons: highchart.buttons
                    }
                });
                mApp.unblock("#portlet_magister");
            }).fail(function (error) {
                toastr.error(error.responseText, _app.constants.toastr.title.error);
            });
        },
        loadReportDoctorates: function () {
            $("#chart-report-doctorate-container").html("");
            $("#chart-report-doctorate-container").append(`<div id="chart-report-doctorate" class="chart"></div>`);
            $.ajax({
                url: `/admin/indicadores/chart-r78`,
                type: "GET",
                data: {
                    termId: $("#terms").val()
                }
            }).done(function (result) {
                var pdd = 0;
                if (result.doctorates !== 0 || result.studentEnrolled !== 0) pdd = result.doctorates / result.studentEnrolled;
                $("#description-doctorate").text("Proporción de Docentes Doctorados : " + pdd);
                var data = [['Alumnos', result.studentEnrolled], ['Doctorados', result.doctorates]];
                //var categoriesCount = result.categories.length;
                var heightChart = 350;
                //if (categoriesCount > 15) {
                //    heightChart = categoriesCount * 20;
                //}
                Highcharts.chart('chart-report-doctorate', {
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
                    xAxis: {
                        categories: ["Alumnos", "Doctorados"],
                        title: {
                            text: " "
                        }
                    },
                    yAxis: {
                        min: 0,
                        title: {
                            text: 'Cantidad'
                        }
                    },
                    title: {
                        text: 'Proporción de docentes con gado doctorado por cada estudiante matriculado'
                    },
                    subtitle: {
                        text: ""
                    },
                    credits: highchart.credits,
                    series: [
                        {
                            showInLegend: false,
                            type: 'column',
                            name: "Cantidad",
                            colorByPoint: true,
                            data: data
                        }
                    ],
                    exporting: {
                        tableCaption: 'Detalles del Reporte',
                        showTable: true,
                        buttons: highchart.buttons
                    }
                });
                mApp.unblock("#portlet_doctorate");
            }).fail(function (error) {
                toastr.error(error.responseText, _app.constants.toastr.title.error);
            });
        },
        loadReportTeachers: function () {
            $("#chart-report-teachers-container").html("");
            $("#chart-report-teachers-container").append(`<div id="chart-report-teachers" class="chart"></div>`);
            $.ajax({
                url: `/admin/indicadores/chart-r77`,
                type: "GET",
                data: {
                    termId: $("#terms").val()
                }
            }).done(function (result) {
                var pdd = 0;
                if (result.doctorates !== 0 || result.studentEnrolled !== 0) pdd = result.teachers / result.studentEnrolled;
                $("#description-teachers").text("Proporción de Docentes por Estudiante Matriculado : " + pdd);
                var data = [['Alumnos', result.studentEnrolled], ['Docentes', result.teachers]];
                //var categoriesCount = result.categories.length;
                var heightChart = 350;
                //if (categoriesCount > 15) {
                //    heightChart = categoriesCount * 20;
                //}
                Highcharts.chart('chart-report-teachers', {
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
                    xAxis: {
                        categories: ["Alumnos", "Docentes"],
                        title: {
                            text: " "
                        }
                    },
                    yAxis: {
                        min: 0,
                        title: {
                            text: 'Cantidad'
                        }
                    },
                    title: {
                        text: 'Proporción de docentes por estudiante matriculado'
                    },
                    subtitle: {
                        text: ""
                    },
                    credits: highchart.credits,
                    series: [
                        {
                            showInLegend: false,
                            type: 'column',
                            name: "Cantidad",
                            colorByPoint: true,
                            data: data
                        }
                    ],
                    exporting: {
                        tableCaption: 'Detalles del Reporte',
                        showTable: true,
                        buttons: highchart.buttons
                    }
                });
                mApp.unblock("#portlet_teachers");
            }).fail(function (error) {
                toastr.error(error.responseText, _app.constants.toastr.title.error);
            });
        },
        init: function () {
            highchart.lang();
            mApp.block("#portlet_magister", { message: "Cargando reporte..." });
            mApp.block("#portlet_doctorate", { message: "Cargando reporte..." });
            mApp.block("#portlet_teachers", { message: "Cargando reporte..." });
        }
    };

    var select2 = {
        terms: {
            load: function () {
                $.ajax({
                    url: `/periodos/get`.proto().parseURL()
                }).done(function (result) {
                    $("#terms").select2({
                        data: result.items
                    }).trigger("change");
                });
            },
            events: {
                onChange: function () {
                    $("#terms").on("change", function () {
                        $("#chart-report-magister-container").html("");
                        $("#chart-report-doctorate-container").html("");
                        $("#chart-report-teachers-container").html("");

                        $("#description-magister").text("");
                        $("#description-doctorate").text("");
                        $("#description-teachers").text("");

                        $("#chart-report-magister-container").append(`<div id="chart-report-magister" class="chart"></div>`);
                        $("#chart-report-doctorate-container").append(`<div id="chart-report-doctorate" class="chart"></div>`);
                        $("#chart-report-teachers-container").append(`<div id="chart-report-doctorate" class="chart"></div>`);

                        mApp.block("#portlet_magister", { message: "Cargando reporte..." });
                        mApp.block("#portlet_doctorate", { message: "Cargando reporte..." });
                        mApp.block("#portlet_teachers", { message: "Cargando reporte..." });


                        highchart.loadReportMagister();
                        highchart.loadReportDoctorates();
                        highchart.loadReportTeachers();
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.load();
                this.events.init();
            }
        },
        init: function () {
            this.terms.init();
        }
    };

    return {
        init: function () {
            select2.init();
            highchart.init();
        }
    };
}();

$(function () {
    newreport78_79.init();
});