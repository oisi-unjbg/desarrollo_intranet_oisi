var InitApp = function () {
    //var table = {
    //    object: null,
    //    options: {
    //        ajax: {
    //            type: "GET",
    //            dataType: "JSON",
    //            url: `/admin/prestamo-de-bienes/obtener-prestamos`.proto().parseURL(),
    //            data: function (values) {
    //                values.searchValue = $("#search").val();
    //            }
    //        },
    //        columns: [

    //            { data: "fullName", title: "Solicitante" },
    //            { data: "productName", title: "Bien" },
    //            //{ data: "quantity", title: "Cantidad" },
    //            {
    //                data: null, title: "Fecha de devolución", render: function (data, type, row, meta) {
    //                    var tmp = "";
    //                    if (row.returnDate != null && row.returnDate != undefined) {
    //                        tmp += `${row.returnDate}`;
    //                    } else {
    //                        tmp += "--";
    //                    }
    //                    return tmp;
    //                }
    //            },
    //            {
    //                data: null,
    //                title: "Estado",
    //                render: function (data, type, row, meta) {
    //                    var tmp = "";
    //                    if (row.exceedLimitDate) {
    //                        tmp += `<span class="m-badge m-badge--danger m-badge--wide">No entregado</span>`;
    //                    } else {
    //                        if (row.wasReturned) {
    //                            tmp += `<span class="m-badge m-badge--success m-badge--wide">Devuelto</span>`;
    //                        } else {
    //                            tmp += `<span class="m-badge m-badge--info m-badge--wide">Prestado</span>`;
    //                            //tmp += `<button data-id="${data.id}" class="btn btn-sm btn-metal state"> <i class="fa fa-sync"></i> </button>`;
    //                        }
    //                    }

    //                    return tmp;
    //                }
    //            }

    //        ]
    //    },
    //    reload: function () {
    //        this.object.ajax.reload();
    //    },
    //    init: function () {
    //        this.object = $("#tbl-data").DataTable(this.options);
    //        $("#search").doneTyping(function () {
    //            table.reload();
    //        });
    //    }
    //};


    var report = {
        init: function () {
            $.ajax({
                type: 'GET',
                url: `/topico/reportes/obtener-datos`.proto().parseURL(),
                beforeSend: function () {
                    mApp.block("#report_data", { type: "loader", message: "Cargando..." });
                },
                success: function (data) {
                    var sum = 0;
                    var categoriesData = [];
                    var finalData = [];
                    if (data != undefined && data != null) {
                        for (var i = 0; i < data.length; i++) {
                            categoriesData.push(data[i].name);
                            finalData.push(data[i].counter);
                            //sum += data[i].bachelorCount;
                        }
                    }
                    Highcharts.chart('report_data', {
                        title: {
                            text: "Cantidad de alumnos por diagnóstico médico"
                        },

                        subtitle: {
                            text: `${data.length > 0 ? "" : "(No se encontraron datos)"}`
                        },

                        xAxis: {
                            categories: categoriesData
                        },
                        yAxis: {
                            title: {
                                text: ''
                            },

                        },
                        credits: {
                            text: '',
                            href: ''
                        },
                        series: [{
                            type: 'column',
                            colorByPoint: true,
                            data: finalData,
                            showInLegend: false
                        }],
                        exporting: {
                            enabled: true,
                            buttons: {
                                contextButton: {
                                    menuItems: ["viewFullscreen", "printChart", "separator", "downloadPNG", "downloadJPEG", "downloadPDF", "downloadSVG", "separator", "downloadCSV", "downloadXLS"]
                                }
                            }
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
                        }
                        //noData: {
                        //    style: {
                        //        fontWeight: 'bold',
                        //        fontSize: '15px',
                        //        color: '#303030'
                        //    }
                        //}
                    });


                },
                //error: function () {
                //    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                //},
                complete: function () {
                    //$("#btnSend").removeLoader();
                    mApp.unblock("#report_data", { type: "loader", message: "Cargando..." });
                }
            });
        }
    };

    return {
        init: function () {
            report.init();
            //table.init();

        }
    };
}();

$(function () {
    InitApp.init();
});