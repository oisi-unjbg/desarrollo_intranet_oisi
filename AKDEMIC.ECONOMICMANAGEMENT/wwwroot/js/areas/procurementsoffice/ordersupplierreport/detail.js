var order = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        datatable: {
            load: {
                get: function () {
                    $("#search").doneTyping(function () {
                        order.ajax.load.order($("#search").val());
                        private.datatable.objects["order-datatable-get"].draw();
                    });

                    private.datatable.objects["order-datatable-get"] = $("#order-datatable-get").DataTable({
                        ajax: {
                            data: function (data, settings) {
                                data["searchValue"] = $("#search").val();
                            },
                            url: `/oficinaadquisicion/ordenes/proveedores/${supplierId}/datatable/get`.proto().parseURL(),
                            type: "GET"
                        },
                        columns: [
                            {
                                data: "title",
                                name: "title",
                                title: "Título de la Órden"
                            },
                            {
                                data: "cost",
                                name: "cost",
                                render: function (data, type, row, meta) {
                                    var render = "";
                                    render += `S/. ${row.cost}`;

                                    return render;
                                },
                                title: "Costo"
                            },
                            {
                                data: "parsedStartDate",
                                name: "parsedStartDate",
                                title: "Fecha de Inicio"
                            },
                            {
                                data: "parsedEndDate",
                                name: "parsedEndDate",
                                title: "Fecha de Fin"
                            },
                            {
                                data: "status",
                                name: "status",
                                render: function (data, type, row, meta) {
                                    var render = "";
                                    render += orderStatusValues[row.status];

                                    return render;
                                },
                                title: "Estado"
                            }
                        ]
                    });
                }
            },
            objects: {}
        },
        other: {
            ordersStatus: null
        }
    };

    return {
        ajax: {
            load: {
                order: function (searchValue) {
                    private.ajax.objects["order-ajax-user-procedure"] = $.ajax({
                        data: {
                            SearchValue: searchValue
                        },
                        type: "GET",
                        url: `/oficinaadquisicion/ordenes/proveedores/${supplierId}/get`.proto().parseURL()
                    })
                        .done(function (data, textStatus, jqXHR) {
                            var dataLength = data.length;

                            for (var i = 0; i < dataLength; i++) {
                                var dataRow = data[i];
                                var status = dataRow.status;

                                if (status != null) {
                                    if (private.other.ordersStatus == null) {
                                        private.other.ordersStatus = {};
                                    }

                                    var orderStatusValue = orderStatusValues[status];

                                    if (private.other.ordersStatus[orderStatusValue] == null) {
                                        private.other.ordersStatus[orderStatusValue] = {};
                                    }

                                    var ordersStatusCount = private.other.ordersStatus[orderStatusValue].count;

                                    private.other.ordersStatus[orderStatusValue].color = "#" + orderStatusValue.proto().toRGB();
                                    private.other.ordersStatus[orderStatusValue].count = ordersStatusCount != null ? ++ordersStatusCount : 1;
                                }
                            }

                            orderStatus.chart.load.get();
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                        });
                }
            },
            getObject: function (key) {
                return private.ajax.objects[key];
            }
        },
        datatable: {
            getObject: function (key) {
                return private.datatable.objects[key];
            }
        },
        download: {
            load: {
                excel: function (element, event) {
                    mApp.block(".m-portlet__head");

                    $.fileDownload(`/oficinaadquisicion/ordenes/reportes/proveedores/proveedores/${supplierId}/excel/get`.proto().parseURL(), {
                        httpMethod: "GET",
                        successCallback: function (url) {
                            mApp.unblock(".m-portlet__head");
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        }
                    });
                },
                pdf: function (element, event) {
                    mApp.block(".m-portlet__head");

                    $.fileDownload(`/oficinaadquisicion/ordenes/reportes/proveedores/proveedores/${supplierId}/pdf/get`.proto().parseURL(), {
                        httpMethod: "GET",
                        successCallback: function (url) {
                            mApp.unblock(".m-portlet__head");
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        }
                    });
                }
            }
        },
        init: function () {
            order.ajax.load.order();
            private.datatable.load.get();
        },
        other: {
            getOrdersStatus: function () {
                return private.other.ordersStatus;
            }
        }
    };
}());

var orderStatus = (function () {
    var private = {
        chart: {
            objects: {}
        }
    };

    return {
        chart: {
            getObject: function (key) {
                return private.chart.objects[key];
            },
            load: {
                get: function () {
                    var datasets = [];
                    var labels = [];
                    var ordersStatus = order.other.getOrdersStatus();
                    var orderStatusChartGet = orderStatus.chart.getObject("order-status-chart-get");

                    if (orderStatusChartGet != null) {
                        orderStatusChartGet.destroy();
                    }

                    if (ordersStatus != null) {
                        var color = [];
                        var data = [];
                        var ordersStatusValues = Object.values(ordersStatus);
                        labels = Object.keys(ordersStatus);

                        for (var i = 0; i < ordersStatusValues.length; i++) {
                            var ordersStatusValue = ordersStatusValues[i];

                            color.push(ordersStatusValue.color);
                            data.push(ordersStatusValue.count);
                        }

                        datasets.push({
                            data: data,
                            backgroundColor: color,
                            borderColor: color
                        });
                    }

                    private.chart.objects["order-status-chart-get"] = new Chart(document.getElementById("order-status-chart-get"), {
                        data: {
                            labels: labels,
                            datasets: datasets
                        },
                        options: {
                            elements: {
                                center: {
                                    datasetIndex: 0,
                                    mode: "dataset"
                                }
                            }
                        },
                        type: "doughnut"
                    });
                }
            }
        }
    };
})();

$(function () {
    order.init();
});
