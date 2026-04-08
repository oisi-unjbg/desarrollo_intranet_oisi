var surveyReport = function () {
    var select2 = {
        interestGroup: {
            getValue: function () {
                return $("#interestGroupId").val();
            },
            events: {
                getData: function () {
                    //$.ajax({
                    //    url: (`/grupos-interes-activos/get`).proto().parseURL()
                    //}).done(function (data) {
                    $("#interestGroupId").select2({
                        //data: data.items,
                        placeholder: "Seleccione un grupo de interés",
                    }).val('').trigger("change");
                    //});
                },
                onSelect: function () {
                    $('#interestGroupId').on('select2:select', function (e) {
                        //select2.survey.events.getData();
                        //$("#surveyId").attr("disabled", false);
                    });
                },
                onUnSelect: function () {
                    $('#interestGroupId').on('select2:unselect', function (e) {
                        $("#surveyId").attr("disabled", true);
                    });
                },
                init: function () {
                    this.getData();
                    this.onSelect();
                    this.onUnSelect();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        //survey: {
        //    getValue: function () {
        //        return $("#surveyId").val();
        //    },
        //    events: {
        //        getData: function () {
        //            $.ajax({
        //                url: (`/get-encuestas?interestGroupId=${select2.interestGroup.getValue()}`).proto().parseURL()
        //            }).done(function (data) {
        //                $('#surveyId').html("<option value='' disabled selected>Seleccione encuesta</option>");
        //                $("#surveyId").select2({
        //                    data: data.items,
        //                    placeholder: "Seleccione encuesta"
        //                });
        //            });
        //        },
        //        init: function () {

        //        }
        //    },
        //    init: function () {
        //        this.events.init();
        //    }
        //},
        init: function () {
            this.interestGroup.init();
            //this.survey.init();
        }
    };

    var events = {
        init: function () {
            $("#apply").on("click", function () {
                $("#apply").addLoader();
                //var surveyId = select2.survey.getValue();
                var interestGroupId = select2.interestGroup.getValue();

                if (interestGroupId === null || interestGroupId === undefined || interestGroupId === "") {
                    toastr.error("Seleccionar grupo de interés.", _app.constants.toastr.title.error);
                    return;
                }
                
                highChart.refresh();
                //datatable.reload();
            });
        }
    };
   
    /**** */
    var highChart = {
        chartObject: null,
        defaults: function () {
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
                },
                credits: {
                    text: 'Fuente: AKDEMIC',
                    href: ''
                }
            });
        },
        destroy: function () {
            if (highChart.chartObject !== null) {
                highChart.chartObject.destroy();
            }
        },
        refresh: function () {
            var interest = $('#interestGroupId').val();            
            $.ajax({
                url: `${location.href}/get/${interest}`
            })
            .done(function (data) {
                highChart.destroy();
                highChart.init(data);
            }).always(function () {
                $("#apply").removeLoader();
            });
        },
        init: function (data) {
            // Create the chart
            highChart.chartObject = Highcharts.chart('highchard-container', {
                chart: {
                    type: 'column'
                },
                title: {
                    text: 'Cantidad Total de Alumnos'
                },
                xAxis: {
                    type: 'category',
                    labels: {
                        rotation: -45,
                        style: {
                            fontSize: '13px',
                            fontFamily: 'Verdana, sans-serif'
                        }
                    },
                    title: {
                        text: 'Encuestas'
                    }
                },
                yAxis: {
                    title: {
                        text: 'Cantidad de Alumnos'
                    }
                },
                legend: {
                    enabled: false
                },
                plotOptions: {
                    series: {
                        borderWidth: 0,
                        dataLabels: {
                            enabled: true,
                        }
                    }
                },

                tooltip: {
                    headerFormat: '<span style="font-size:11px">{series.name}</span><br>',
                    pointFormat: '<span style="color:{point.color}">{point.name}</span>: <b>{point.y}</b> del total<br/>'
                },

                series: [
                    {
                        name: "Facultades",
                        data: data,
                        showInLegend: true
                    }
                ],
                exporting: {
                    buttons: {
                        contextButton: {
                            menuItems: ["viewFullscreen", "printChart", "separator", "downloadPNG", "downloadJPEG", "downloadPDF", "downloadSVG", "separator", "downloadCSV", "downloadXLS"]
                        }
                    }
                }
            });
        },
        run: function () {
            this.defaults();
            this.refresh();
        }
    };
    //var datatable = {
    //    object: null,
    //    options: getSimpleDataTableConfiguration({
    //        url: `/admin/reportes/encuestas/get-usuarios`.proto().parseURL(),
    //        data: function (data) {
    //            data.search = $("#search").val();
    //            data.interestGroupId = select2.interestGroup.getValue();
    //            data.surveyId = select2.survey.getValue();
    //        },
    //        pageLength: 50,
    //        orderable: [],
    //        columns: [
    //            {
    //                title: "Alumno",
    //                data: "student"
    //            },
    //            {
    //                title: "Fecha",
    //                data: "date"
    //            }
    //        ]
    //    }),
    //    reload: function () {
    //        datatable.object.ajax.reload();
    //    },
    //    init: function () {
    //        datatable.object = $("#data-table").DataTable(datatable.options);
    //    }
    //};

    //var reportSection = {
    //    load: function () {
    //        $.ajax({
    //            url: (`/admin/reportes/encuestas/get-preguntas?interestGroupId=${select2.interestGroup.getValue()}&surveyId=${select2.survey.getValue()}`).proto().parseURL(),
    //            type: "GET",
    //            dataType: 'html'
    //        }).done(function (data) {
    //            $("#questions").html(data);
    //        }).fail(function (error) {
    //            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
    //        });
    //    }
    //};

    return {
        init: function () {
            select2.init();
            events.init();
            highChart.run();
            // datatable.init();
        }
    };
}();

$(function () {
    surveyReport.init();
});