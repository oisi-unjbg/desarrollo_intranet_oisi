var InitApp = function () {

    var totalAmount = 0;
    var availableAmount = 0;

    var datatable = {
        budget: {
            object: null,
            options: {
                responsive: false,
                scrollX: true,
                processing: true,
                serverSide: false,
                filter: false,
                lengthChange: false,
                paging: false,
                ordering: false,
                orderMulti: false,
                columnDefs: [
                    { "orderable": false, "targets": [] }
                ],
                ajax: {
                    url: "/tesoreria/saldo-presupuestal/kardex/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.dependencyId = $("#dependency").val();
                        data.month = $("#monthpicker").val();
                    }
                },
                data: [],
                columns: [
                    {
                        title: "Fecha",
                        data: "date"
                    },
                    {
                        title: "SIAF",
                        data: "siaf"
                    },
                    {
                        title: "Recibo",
                        data: "invoice"
                    },
                    {
                        title: "Documento",
                        data: "document"
                    },
                    {
                        title: "A la orden",
                        data: "order"
                    },
                    {
                        title: "Concepto",
                        data: "concept"
                    },
                    {
                        title: "Mes",
                        data: "month"
                    },
                    {
                        title: "Unidad",
                        data: "unit"
                    },
                    {
                        title: "Transferencia",
                        data: "transfer",
                        className: "text-right",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Provisión",
                        data: "provision",
                        className: "text-right",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Debe",
                        data: "income",
                        className: "text-right",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Haber",
                        data: "expense",
                        className: "text-right",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Saldo",
                        data: null,
                        className: "text-right",
                        render: function (data) {
                            totalAmount = totalAmount + data.income - data.expense + data.transfer;
                            return "S/. " + totalAmount.toFixed(2);
                        }
                    },
                    {
                        title: "Disponible",
                        data: null,
                        className: "text-right",
                        render: function (data) {
                            availableAmount = availableAmount + data.income - data.expense - data.provision + data.transfer;
                            return "S/. " + availableAmount.toFixed(2);
                        }
                    }
                ],
                rowCallback: function (row, data, index) {
                    if (data.income > 0 || data.transfer > 0) {
                        $('td', row).css('color', 'Green');
                    }
                    else if (data.expense > 0 || data.transfer < 0) {
                        $('td', row).css('color', 'Red');
                    }
                },
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'Excel',
                        action: function () {
                            var url = `/tesoreria/saldo-presupuestal/kardex/reporte-excel` + `?dependencyId=${$("#dependency").val()}&month=${$("#monthpicker").val()}`

                            $.fileDownload(url.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    successCallback: function () {
                                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                    },
                                    data: {
                                        dependencyId: $("#dependency").val()
                                    }
                                }
                            ).done(function () {
                            })
                                .fail(function () { alert('Falló la descarga del archivo!'); })
                                .always(function () {
                                });
                        }
                    },
                    {
                        text: 'Pdf',
                        action: function () {
                            var url = `/tesoreria/saldo-presupuestal/kardex/reporte-pdf` + `?dependencyId=${$("#dependency").val()}&month=${$("#monthpicker").val()}`

                            $.fileDownload(url.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    successCallback: function () {
                                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                    },
                                    data: {
                                        dependencyId: $("#dependency").val()
                                    }
                                }
                            ).done(function () {
                            })
                                .fail(function () { alert('Falló la descarga del archivo!'); })
                                .always(function () {
                                });
                        }
                    }]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
            load: function () {
                totalAmount = 0;
                availableAmount = 0;

                if (this.object === null) {
                    this.init();
                } else {
                    this.object.ajax.reload();
                }
            }
        }
    };

    var select = {
        dependencies: {
            init: function () {
                $.ajax({
                    url: "/centros-costo/get".proto().parseURL()
                }).done(function (data) {

                    //data.items.unshift({ id: _app.constants.guid.empty, text: "Todos" });

                    $("#dependency").select2({
                        data: data.items
                    });

                    $("#dependency").on("change", function (e) {
                        datatable.budget.load();
                    });

                    datatable.budget.init();
                    //$("#years").trigger("change");
                });
            }
        }
    };

    var datepicker = {
        init: function () {
            //$("#date").datepicker();

            //var t;
            //t = mUtil.isRTL() ? { leftArrow: '<i class="la la-angle-right"></i>', rightArrow: '<i class="la la-angle-left"></i>' }
            //    : { leftArrow: '<i class="la la-angle-left"></i>', rightArrow: '<i class="la la-angle-right"></i>' };

            //$("#m_datepicker_5").datepicker({ rtl: mUtil.isRTL(), todayHighlight: !0, templates: t });

            //$("#startDate").on("change", function (e) {
            //    datatable.budget.load();
            //});
            //$("#endDate").on("change", function (e) {
            //    datatable.budget.load();
            //});

            $("#monthpicker").datepicker({
                format: "mm/yyyy",
                viewMode: "months",
                minViewMode: "months",
                orientation: "bottom auto"
            }).datepicker('setDate', new Date());

            $("#monthpicker").on("change", function (e) {
                datatable.budget.load();
            });

        }
    };

    return {
        init: function () {
            //datatable.budget.load();
            datepicker.init();
            select.dependencies.init();
        }
    };
}();

$(function () {
    InitApp.init();
});