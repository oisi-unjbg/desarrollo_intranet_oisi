var InitApp = function () {
    var totalAmount = 0;
    var datatable = {
        classifiers: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/reportes/clasificadores/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.search = $("#search").val();
                        data.startDate = $("#startDate").val();
                        data.endDate = $("#endDate").val();
                        data.showAll = $("#show-all-checkbox").prop("checked");
                        data.type = $("#type-select").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Código",
                        data: "account"
                    },
                    {
                        title: "Nombre",
                        data: "name"
                    },
                    {
                        title: "Monto total",
                        data: "totalAmount",
                        className: 'text-right',
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (row) {
                            var tmp = "";
                            tmp += `<a href='/reportes/clasificadores/get-pagos-excel?classifierId=${row.id}&startDate=${row.searchStartDate}&endDate=${row.searchEndDate}&type=${$("#type-select").val()}' target='_blank' class="btn btn-primary btn-sm m-btn m-btn--icon"><span><i class="la la-file-excel-o"></i><span>Pagos</span></span></a>`;
                            return tmp;
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'Excel',
                        action: function () {
                            var button = $(this)[0].node;
                            $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);

                            $.fileDownload(`/reportes/clasificadores/reporte-excel`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        search: $("#search").val(),
                                        startDate: $("#startDate").val(),
                                        endDate: $("#endDate").val(),
                                        showAll: $("#show-all-checkbox").prop("checked"),
                                        type: $("#type-select").val(),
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
                    //{
                    //    text: 'Consolidado',
                    //    action: function () {
                    //        var button = $(this)[0].node;
                    //        $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);

                    //        $.fileDownload(`/reportes/clasificadores/reporte-excel-consolidado`.proto().parseURL(),
                    //            {
                    //                httpMethod: 'GET',
                    //                data: {
                    //                    search: $("#search").val(),
                    //                    startDate: $("#startDate").val(),
                    //                    endDate: $("#endDate").val(),
                    //                    //showAll: $("#show-all-checkbox").prop("checked"),
                    //                    type: $("#type-select").val(),
                    //                },
                    //                successCallback: function () {
                    //                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                    //                }
                    //            }
                    //        ).done(function () {
                    //        })
                    //            .fail(function () {
                    //                toastr.error("Error al descargar el archivo", "Error");
                    //            })
                    //            .always(function () {
                    //                $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                    //            });
                    //    }
                    //},
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
            reload: function () {
                totalAmount = 0;
                this.object.ajax.reload();
            }
        }
    };

    var events = {
        totalAmount: {
            calculate: function () {
                $.ajax({
                    url: "/reportes/clasificadores/get/total".proto().parseURL(),
                    type: "GET",
                    data: {
                        startDate: $("#startDate").val(),
                        endDate: $("#endDate").val(),
                        search: $("#search").val(),
                        payment: $("#with-payments-checkbox").prop("checked"),
                        type: $("#type-select").val()
                    }
                })
                    .done(function (data) {
                        $("#totalAmount").val(data);
                    })
                    .fail(function (error) {
                        toastr.error("Error al procesar los datos.", "Error!");
                    })
                    .always(function () {

                    });
            }
        },
        init: function () {
            events.totalAmount.calculate();

            $("#btn-show").on("click", function () {
                datatable.classifiers.reload();
                events.totalAmount.calculate();
            });
        }
    };

    var datetime = {
        init: function () {
            var t;
            t = mUtil.isRTL() ? { leftArrow: '<i class="la la-angle-right"></i>', rightArrow: '<i class="la la-angle-left"></i>' }
                : { leftArrow: '<i class="la la-angle-left"></i>', rightArrow: '<i class="la la-angle-right"></i>' };
            $("#m_datepicker_5").datepicker({ rtl: mUtil.isRTL(), todayHighlight: !0, templates: t });
        }
    };

    return {
        init: function () {
            datatable.classifiers.init();
            events.init();
            datetime.init();

            $("#type-select").select2({
                minimumResultsForSearch: -1
            });
        }
    };
}();

$(function () {
    InitApp.init();
});