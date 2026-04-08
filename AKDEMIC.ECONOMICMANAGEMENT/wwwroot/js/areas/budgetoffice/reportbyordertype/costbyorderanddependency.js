var InitApp = function () {
    var ReportData = [];
    var Data = function () {
        $.ajax({
            url: `/oficina-presupuesto/reportes/ordenes-por-tipo/chartjs/data?centerId=${$("#center-cost-filter").val()}&type=${$("#type-filter").val()}&startDate=${$("#startDate").val()}&endDate=${$("#endDate").val()}`.proto().parseURL(),
            type: "GET",
        }).done(function (result) {
            ReportData = result;
            chart.orders.init(result);
        });
    };
    var datatable = {
        orders: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: `/oficina-presupuesto/reportes/ordenes-por-tipo/list`.proto().parseURL(),
                data: function (data) {
                    data.centerId = $("#center-cost-filter").val();
                    data.type = $("#type-filter").val();
                    data.startDate = $("#startDate").val();
                    data.endDate = $("#endDate").val();
                },
                pageLength: 20,
                orderable: [],
                columns: [
                    {
                        title: "Dependencia",
                        data: "dependency"
                    },
                    {
                        title: "Tipo de Orden",
                        data: "type"
                    },
                    {
                        title: "Costo Total",
                        data: "totalCost"
                    }
                ]
            }),
            init: function () {
                datatable.orders.object = $("#data-table").DataTable(datatable.orders.options);
            },
            reload: function () {
                datatable.orders.object.ajax.reload();
            }
        },
        init: function () {
            datatable.orders.init();
        }
    };
    var chart = {
        orders: {
            init: function (data1) {
                var DataSet = [];
                var DataByDependency = [];
                var arrayCosto = [];
                var arrayTipo = [];
                var ArrayDataSet = [];
                for (var i = 0; i < data1.length; i++) {
                    if (DataByDependency.indexOf(data1[i].dependency) === -1) {
                        DataByDependency.push(data1[i].dependency);
                    }
                    if (ArrayDataSet.indexOf(data1[i].typeId) === -1) {
                        ArrayDataSet.push({ id: data1[i].typeId, text: data1[i].type });
                    }
                };
                for (let i = 0; i < ArrayDataSet.length; i++) {
                    DataSet.push({ label: ArrayDataSet[i].text, type: ArrayDataSet[i].id, data: [] });
                    for (let j = 0; j < data1.length; j++) {
                        if (ArrayDataSet[i].id == data1[j].typeId) {
                            DataSet[i].data.push(data1[j].totalCost);
                        }
                    }
                };
                var bgColors = ['rgba(255, 99, 132, 0.2)', 'rgba(54, 162, 235, 0.2)', 'rgba(255, 206, 86, 0.2)', 'rgba(75, 192, 192, 0.2)', 'rgba(153, 102, 255, 0.2)', 'rgba(255, 159, 64, 0.2)'];
                var borderColor = ['rgba(255, 99, 132, 1)', 'rgba(54, 162, 235, 1)', 'rgba(255, 206, 86, 1)', 'rgba(75, 192, 192, 1)', 'rgba(153, 102, 255, 1)', 'rgba(255, 159, 64, 1)'];
                var charDataset = [];
                for (let i = 0; i < DataSet.length; i++) {
                    charDataset.push(
                        {
                            label: `Costo Total de ${DataSet[i].label}`,
                            data: DataSet[i].data,
                            backgroundColor: bgColors[i],
                            borderColor: borderColor[i],
                            borderWidth: 1
                        });
                };

                var ctx = document.getElementById('myChart');
                var myChart = new Chart(ctx, {
                    type: 'bar',
                    data: {
                        labels: DataByDependency,
                        datasets: charDataset
                    },
                    options: {
                        scales: {
                            yAxes: [{
                                ticks: {
                                    beginAtZero: true
                                },
                            }]
                        }
                    }
                });
            }
        }
    };

    var datepicker = {
        init: function () {
            var t;
            t = mUtil.isRTL() ? { leftArrow: '<i class="la la-angle-right"></i>', rightArrow: '<i class="la la-angle-left"></i>' }
                : { leftArrow: '<i class="la la-angle-left"></i>', rightArrow: '<i class="la la-angle-right"></i>' };

            $("#m_datepicker_5").datepicker({ rtl: mUtil.isRTL(), todayHighlight: !0, templates: t });

        }
    };
    var event = {
        init: function () {
            $(document).on('change', '#m_datepicker_5', function () { // Change event for datepicker
                datatable.orders.reload();
                Data();
            });
        }
    };

    var select = {
        init: function () {
            this.center.init();
            this.type.init();
        },
        center: {
            init: function () {
                $.ajax({
                    type: 'GET',
                    url: `/oficina-presupuesto/reportes/obtener-dependencias`.proto().parseURL()
                }).done(function (result) {
                    if ($("#center-cost-filter").length) {
                        $("#center-cost-filter").select2({
                            data: result
                        });
                    } else {
                        return true;
                    }
                });

                $("#center-cost-filter")
                    .on("change", function () {
                        datatable.orders.reload();
                        Data();
                    }).select2({
                    });
            }
        },
        type: {
            init: function () {
                $(".select2-type")
                    .select2({});
                $("#type-filter")
                    .on("change", function () {
                        datatable.orders.reload();
                        Data();
                    }).select2({
                    });
            }
        },
    }
    return {
        init: function () {
            datatable.init();
            datepicker.init();
            Data();
            event.init();
            select.init();
        }
    }
}();

$(function () {
    InitApp.init();
});