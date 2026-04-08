var reportagreement = function () {

    var datatable = {
        active: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/reportes/reporte-convenios-activos",
                    type: "GET"
                },
                pageLength: 10,
                searching: false,
                columns: [
                    {
                        data: "resolutionNumber",
                        title: "Número Resolución",
                    },
                    {
                        data: 'type',
                        title: "Tipo",
                    },
                    {
                        data: "name",
                        title: "Nombre"
                    },
                    {
                        data: "startDate",
                        title: "Fecha Inicio"
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    'excel', 'pdf'
                ]
            },
            init: function () {
                datatable.active.options = $("#datatable_active").DataTable(datatable.active.options);
            }
        },
        inactive: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/reportes/reporte-convenios-inactivos",
                    type: "GET"
                },
                pageLength: 10,
                searching: false,
                columns: [
                    {
                        data: "resolutionNumber",
                        title: "Número Resolución",
                    },
                    {
                        data: 'type',
                        title: "Tipo",
                    },
                    {
                        data: "name",
                        title: "Nombre"
                    },
                    {
                        data: "startDate",
                        title: "Fecha Inicio"
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    'excel', 'pdf'
                ]
            },
            init: function () {
                datatable.inactive.options = $("#datatable_inactive").DataTable(datatable.inactive.options);
            }
        },
        init: function () {
            datatable.active.init();
            datatable.inactive.init();
        }
    };

    var chart = {
        init: function () {
            mApp.block("#report-container", { type: "loader", message: "Cargando gráfica..." });
            $.ajax({
                url: ("/admin/reportes/reporte-convenios-chart").proto().parseURL(),
                type: "GET",
                success: function (result) {
                    Highcharts.chart('chart-report', {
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
                            text: 'Convenios Activos e Inactivos'
                        },
                        tooltip: {
                            pointFormat: '{series.name}: <b>{point.percentage:.1f}%</b>'
                        },
                        subtitle: {
                            text: ''
                        },
                        credits: {
                            text: 'Fuente: AKDEMIC',
                            href: ''
                        },
                        series: [{
                            name: 'Convenios',
                            colorByPoint: true,
                            data: result,
                        }]
                    });
                },
                error: function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                },
                complete: function () {
                    mApp.unblock("#report-container", { type: "loader", message: "Cargando gráfica..." });
                }
            });
        }
    }

    var private = {
        swal: {
            getObject: function (key) {
                return private.swal.objects[key];
            },
            objects: {}
        },
        ExchangeAgreementStatus: {
            "1": { "title": "Vigente", "class": " m-badge--success" },
            "2": { "title": "Pendiente", "class": " m-badge--info" },
            "3": { "title": "Próximo a vencer", "class": " m-badge--warning" },
            "4": { "title": "Vencido", "class": " m-badge--danger" },
        },
        AgreementType: {
            "1": { "title": "Movilidad", "class": " m-badge--success" },
            "2": { "title": "Investigación", "class": " m-badge--info" },
            "3": { "title": "Asociación", "class": " m-badge--info" },
            "4": { "title": "Académicos", "class": " m-badge--info" },
            "5": { "title": "Responsabilidad Social", "class": " m-badge--info" },
            "6": { "title": "Otros", "class": " m-badge--info" },
        }
    };

    return {
        init: function () {
            datatable.init();
            chart.init();
        }
    };
}();

$(function () {
    reportagreement.init();
});