var InitApp = function () {

    var datatable = {
        budget: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                pageLength: 50,
                paging: false,
                orderable: [],
                ajax: {
                    url: "/tesoreria/saldo-presupuestal/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        //delete data.columns;

                        data.dependencyId = $("#dependency").val();
                        data.month = $("#monthpicker").val();
                    }
                },
                columns: [
                    {
                        //title: "Centro de costo",
                        data: "dependency"
                    },
                    {
                        //title: "Saldo anterior",
                        data: "prevbalance",
                        width: "100px",
                        className: "text-right",
                        render: function (data, type) {
                            if (type == 'display' || type == 'filter') {

                                if (data != 0) {
                                    return "S/. " + data.toFixed(2);
                                }
                                else return "";
                            }

                            return data;
                        }
                    },
                    {
                        //title: "Ingreso",
                        data: "income",
                        width: "100px",
                        className: "text-right",
                        render: function (data, type) {
                            if (type == 'display' || type == 'filter') {
                                return "S/. " + data.toFixed(2);
                            }

                            return data;
                        }
                    },
                    {
                        //title: "Devoluciones",
                        data: "devolutions",
                        width: "100px",
                        className: "text-right",
                        render: function (data, type) {
                            if (type == 'display' || type == 'filter') {
                                return "S/. " + data.toFixed(2);
                            }

                            return data;
                        }
                    },

                    {
                        //title: "Anulaciones y/o extornos",
                        data: "canceled",
                        width: "100px",
                        className: "text-right",
                        render: function (data, type) {
                            if (type == 'display' || type == 'filter') {
                                return "S/. " + data.toFixed(2);
                            }

                            return data;                        }
                    },
                    {
                        //title: "Gastos",
                        data: "expenses",
                        width: "100px",
                        className: "text-right",
                        render: function (data, type) {
                            if (type == 'display' || type == 'filter') {
                                return "S/. " + data.toFixed(2);
                            }

                            return data;                        }
                    },
                    {
                        title: "Transferencias Internas",
                        data: "transfers",
                        width: "100px",
                        className: "text-right",
                        render: function (data, type) {
                            if (type == 'display' || type == 'filter') {
                                return "S/. " + data.toFixed(2);
                            }

                            return data;                        }
                    },
                    
                    {
                        title: "Gastos Provisionados",
                        data: "provision",
                        width: "100px",
                        className: "text-right",
                        render: function (data, type) {
                            if (type == 'display' || type == 'filter') {
                                return "S/. " + data.toFixed(2);
                            }

                            return data;                        }
                    },
                    {
                        title: "Saldo",
                        data: "balance",
                        width: "100px",
                        className: "text-right",
                        render: function (data, type) {
                            if (type == 'display' || type == 'filter') {
                                return "S/. " + data.toFixed(2);
                            }

                            return data;
                        }
                    },
                    {
                        title: "Saldo disponible",
                        data: "available",
                        width: "100px",
                        className: "text-right",
                        render: function (data, type) {

                            if (type == 'display' || type == 'filter') {
                                return "S/. " + data.toFixed(2);
                            }

                            return data;
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'Excel',
                        action: function () {
                            var btn = $(this);
                            btn.addLoader();

                            var url = `/tesoreria/saldo-presupuestal/reporte-excel` + `?dependencyId=${$("#dependency").val()}&month=${$("#monthpicker").val()}`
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
                                    btn.removeLoader();
                                });
                        }
                    },
                    {
                        text: 'PDF',
                        action: function () {
                            var url = `/tesoreria/saldo-presupuestal/reporte-pdf` + `?dependencyId=${$("#dependency").val()}&month=${$("#monthpicker").val()}`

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
                    }
                ],
                footerCallback: function (row, data, start, end, display) {
                    var api = this.api();
                    // Remove the formatting to get integer data for summation
                    var intVal = function (i) {
                        return typeof i === 'string' ?
                            i.replace(/[\$,]/g, '') * 1 :
                            typeof i === 'number' ?
                            i : 0;
                    };

                    // ingresos
                    total = api
                        .column(2)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);
                    $(api.column(2).footer()).html("S/. " + total.toFixed(2));


                    // anulaciones
                    total = api
                        .column(3)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);
                    $(api.column(3).footer()).html("S/. " + total.toFixed(2));


                    // gastos
                    total = api
                        .column(4)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);
                    $(api.column(4).footer()).html("S/. " + total.toFixed(2));


                    // transferencias
                    total = api
                        .column(5)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);
                    $(api.column(5).footer()).html("S/. " + total.toFixed(2));


                    // devoluciones
                    total = api
                        .column(6)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);
                    $(api.column(6).footer()).html("S/. " + total.toFixed(2));

                    // provisionados
                    total = api
                        .column(7)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);
                    $(api.column(7).footer()).html("S/. " + total.toFixed(2));

                    // saldo
                    total = api
                        .column(8)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);
                    $(api.column(8).footer()).html("S/. " + total.toFixed(2));

                    // saldo disponile
                    total = api
                        .column(9)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);
                    $(api.column(9).footer()).html("S/. " + total.toFixed(2));
                }
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var select = {
        dependencies: {
            init: function () {
                $.ajax({
                    url: "/centros-costo/get".proto().parseURL()
                }).done(function (data) {

                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todos" });
                    
                    $("#dependency").select2({
                        data: data.items
                    });

                    $("#dependency").on("change", function (e) {
                        datatable.budget.reload();
                    });
                    //$("#years").trigger("change");
                });
            }
        }
    };

    var datepicker = {
        init: function () {
            $("#monthpicker").datepicker({
                format: "mm/yyyy",
                viewMode: "months",
                minViewMode: "months",
                orientation: "bottom auto"
            }).datepicker('setDate', new Date());

            $("#monthpicker").on("change", function (e) {
                datatable.budget.reload();
            });
        }
    };

    return {
        init: function () {
            datepicker.init();
            datatable.budget.init();
            select.dependencies.init();
        }
    };
}();

$(function () {
    InitApp.init();
});