var InitApp = function () {
    var totalAmount = 0;
    var datatable = {
        concepts: {
            object: null,
            options: {
                ajax: {
                    url: "/reportes/conceptos/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.search = $("#search").val();
                        data.startDate = $("#startDate").val();
                        data.endDate = $("#endDate").val();
                        data.type = $("#type-select").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Cta. Contable",
                        data: "accountingPlan"
                    },
                    {
                        title: "Clasificador",
                        data: "classifier"
                    },
                    {
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Concepto",
                        data: "description"
                    },
                    {
                        title: "Cantidad",
                        data: "count"
                    },
                    {
                        title: "Importe",
                        data: "total",
                        className: 'text-right',
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Cta. Bancaria",
                        data: "currentAccount"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (row) {
                            var tmp = "";
                            var url = `/reportes/conceptos/get-pagos-excel?id=${row.id}&type=${$("#type-select").val()}`;
                            if (row.searchStartDate != '') {
                                url += `&startDate=${row.searchStartDate}`; 
                            }
                            if (row.searchEndDate != '') {
                                url += `&endDate=${row.searchEndDate}`; 
                            }

                            url = url.proto().parseURL();

                            tmp += `<a href='${url}' target='_blank' class="btn btn-primary btn-sm m-btn m-btn--icon"><span><i class="la la-file-excel-o"></i><span>Pagos</span></span></a>`;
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

                            $.fileDownload(`/reportes/conceptos/reporte-excel`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        search: $("#search").val(),
                                        startDate: $("#startDate").val(),
                                        endDate: $("#endDate").val(),
                                        type: $("#type-select").val()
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
                    url: "/reportes/conceptos/get-total".proto().parseURL(),
                    type: "GET",
                    data: {
                        startDate: $("#startDate").val(),
                        endDate: $("#endDate").val(),
                        search: $("#search").val(),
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
                datatable.concepts.reload();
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

    var select = {
        init: function () {
            this.type.init();
        },
        type: {
            init: function () {
                $("#type-select").select2();
            }
        },
    };

    return {
        init: function () {
            select.init();
            datatable.concepts.init();
            events.init();
            datetime.init();
        }
    };
}();

$(function () {
    InitApp.init();
});