var InitApp = function () {
    var ReportData = [];
    var Data = function () {
        $.ajax({
            url: `/oficina-presupuesto/reportes/ordenes-por-fuente-de-financiamiento/chartjs/data`.proto().parseURL(),
            type: "GET"
        }).done(function (result) {
            ReportData = result;
            chart.orders.init(result);
        });
    };
    var datatable = {
        orders: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: `/oficina-presupuesto/reportes/ordenes-por-fuente-de-financiamiento/list`.proto().parseURL(),
                data: function (data) {
                    data.search = $("#search").val();
                },
                pageLength: 20,
                orderable: [],
                columns: [
                    {
                        title: "Dependencia",
                        data: "dependency"
                    },
                    {
                        title: "Fuente de Financiamiento",
                        data: "fundingSource"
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
                var ArrayDataSet = [];
                for (var i = 0; i < data1.length ; i++) {
                    if (DataByDependency.indexOf(data1[i].dependency) === -1) {
                        DataByDependency.push(data1[i].dependency);
                    }
                    if (ArrayDataSet.indexOf(data1[i].fundingSourceId) === -1) {
                        ArrayDataSet.push({ id: data1[i].fundingSourceId, text: data1[i].fundingSource });
                    }
                };
                for (let i = 0; i < ArrayDataSet.length; i++) {
                    DataSet.push({ label: ArrayDataSet[i].text, fundingSourceId: ArrayDataSet[i].id, data: [] });
                    for (let j = 0; j < data1.length ; j++) {
                        if (ArrayDataSet[i].id == data1[j].fundingSourceId) {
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
                            label: `Monto Total Utilizado por ${DataSet[i].label}`,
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
    return {
        init: function () {
            datatable.init();
            Data();
        }
    }
}();

$(function () {
    InitApp.init();
});