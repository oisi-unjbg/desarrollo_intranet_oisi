var reportcareer = function () {
    var chart = {
        object: null,
        getObject: function (result) {
            chart.object = Highcharts.chart('report_agerange', {
                chart: {
                    type: 'column',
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
                    text: 'Cantidad de Postulantes Por Rangos de Edad'
                },
                subtitle: {
                    text: ''
                },
                credits: {
                    text: 'Fuente: AKDEMIC',
                    href: ''
                },
                xAxis: {
                    type: 'category'
                },
                yAxis: {
                    title: {
                        text: 'Total de Postulantes'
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
                            format: '{point.y:.0f} Postulante(s)'
                        }
                    }
                },
                tooltip: {
                    headerFormat: '<span style="font-size:11px">{series.name}</span><br>',
                    pointFormat: '<span style="color:{point.color}">{point.name}</span>: <b>{point.y:.0f}</b> Postulante(s)<br/>'
                },
                series: [{
                    colorByPoint: true,
                    name: "Rango",
                    data: result.parentResult
                }],
                drilldown: {
                    series: result.details
                },
                lang: {
                    drillUpText: "< Regresar a Rangos"
                },
                exporting: {
                    showTable: false,
                    buttons: {
                        contextButton: {
                            menuItems: ["viewFullscreen", "printChart", "separator", "downloadPNG", "downloadJPEG", "downloadPDF", "downloadSVG", "separator", "downloadCSV", "downloadXLS"]
                        }
                    }
                }
            });
        },
        init: function () {
            //mApp.block("#report_agerange_container", { type: "loader", message: "Cargando..." });
            //$.ajax({
            //    url: ("/reporte/postulantes/postulantes-por-edad/get").proto().parseURL(),
            //    type: "GET",
            //    success: function (result) {
            //        chart.getObject(result);
            //    },
            //    error: function (error) {
            //        toastr.error(error.responseText, _app.constants.toastr.title.error);
            //    },
            //    complete: function () {
            //        mApp.unblock("#report_agerange_container");
            //    }
            //});

        },
        reload: function () {

            mApp.block("#report_agerange_container", { type: "loader", message: "Cargando..." });

            $.ajax({
                url: ("/reporte/postulantes/postulantes-por-edad/get").proto().parseURL(),
                data: {
                    facultyId: $("#select-faculties-report9").val(),
                    applicationtermsId: JSON.stringify($("#select-applicationterms-report9").val()),
                    termId: $("#select-terms-report9").val(),
                },
                type: "GET",
                success: function (result) {
                    //chart.object.destroy();
                    chart.getObject(result);
                },
                error: function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                },
                complete: function () {
                    mApp.unblock("#report_agerange_container");
                }
            });
            //chart.object.redraw();
        }
    };
    var select2 = {
        faculty: {
            init: function () {
                $.ajax({
                    url: "/facultades/v3/get".proto().parseURL()
                }).done(function (data) {
                    $("#select-faculties-report9").select2({
                        allowClear: true,
                        placeholder: "Todas",
                        data: data.items
                    });

                    select2.faculty.events();
                });
            },
            events: function () {              
                $("#select-faculties-report9").on("change", function () {
                    chart.reload();
                });
            }
        },
        applicationTerms: {
            init: function () {
                //$("#select-applicationterms-report9").select2({
                //    allowClear: true,
                //    placeholder: "Todos",
                //    disabled: true
                //});

                this.events();
            },
            events: function () {
          
            },
            loadreport9: function (termId) {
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

                    $("#select-applicationterms-report9").html(html);

                    $("#select-applicationterms-report9").selectpicker({
                        actionsBox: true,
                        selectAllText: 'Marcar todos',
                        deselectAllText: 'Desmarcar todos',
                        noneSelectedText: 'Seleccionar',
                        //size: 10,
                    });
                    $('#select-applicationterms-report9').selectpicker("refresh");
                    //$('#select-applicationterms-report9').trigger("change");

                });
            },
        },
        terms: {
            init: function () {
                $.ajax({
                    url: "/periodos/get".proto().parseURL()
                }).done(function (data) {
                    $("#select-terms-report9").select2({
                        allowClear: true,
                        placeholder: "Todos",
                        data: data.items,
                        selected: data.selected
                    });

                    select2.terms.events();

                    $("#select-terms-report9").trigger("change");
                });

            },
            events: function () {
                select2.applicationTerms.loadreport9(null);

                $("#select-applicationterms-report9").on("change", function () {
                    chart.reload();
                })

                $("#select-terms-report9").on("change", function () {
                    var termId = $(this).val();

                    if (termId == null || termId == _app.constants.guid.empty || termId == "") {
                        $("#select-applicationterms-report9").val(null).trigger("change").prop("disabled", true);
                    } else {
                        $("#select-applicationterms-report9").val(null).trigger("change");
                        select2.applicationTerms.loadreport9(termId);
                    }
                    //chart.reload();
                });
            }
        },
        init: function () {
            this.faculty.init();
            this.terms.init();
        }
    }
    return {
        init: function () {
            select2.init();
            chart.init();
        }
    };
}();

$(function () {
    reportcareer.init();
});