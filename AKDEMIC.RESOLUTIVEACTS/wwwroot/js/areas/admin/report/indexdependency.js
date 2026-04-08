var indexReportDependecy = function () {
    var dataTable = {
        object: null,
        options: getSimpleDataTableConfiguration({
            url: `/admin/reportes/get`.proto().parseURL(),
            data: function (data) {
                data.dependencyId = $("#dependencyId").val();
            },
            pageLength: 10,
            orderable: [],
            columns: [
                {
                    data: "number",
                    title: "Número"
                },
                {
                    data: "resolutionFormattedDate",
                    title: "Fec. Resolución"
                },
                {
                    data: "matter",
                    title: "Asunto"
                },
                {
                    data: "dependency.name",
                    title: "Dependencia"
                },
                {
                    targets: -1,
                    data: null,
                    title: "Opciones",
                    orderable: false,
                    render: function (row) {
                        var tmp = "";
                        tmp += "<button data-id='" + row.id + "' class='ml-1 btn btn-primary btn-sm m-btn--icon btn-print'><i class='la la-print'></i></button>";
                        return tmp;
                    }
                }
            ]
        }),
        reloadTable: function () {
            dataTable.object.ajax.reload();
        },
        events: {
            onPrint: function () {
                $(".main_acts_portlet").on("click", ".btn-print", function () {
                    var id = $(this).data("id");
                    var url = `/admin/actos-resolutivos/${id}/imprimir-html`;
                    window.open(url, '_blank');
                });
            },
            init: function () {
                this.onPrint();
            }
        },
        init: function () {
            this.events.init();
            dataTable.object = $("#documents-datatable").DataTable(dataTable.options);
        }
    };

    var select2 = {
        dependency: {
            object: $("#dependencyId"),
            events: {
                onChange: function () {
                    select2.dependency.object.on("change", function () {
                        dataTable.reloadTable();
                        report.getData();
                    })
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                $.ajax({
                    url: `/admin/reportes/dependencias`.proto().parseURL()
                }).done(function (data) {
                    select2.dependency.object.select2({
                        placeholder: "Seleccione dependencia",
                        minimumResultsForSearch: 1,
                        allowClear: true,
                        data: data
                    })
                });
                this.events.init();
            }
        },
        init: function () {
            this.dependency.init();
        }
    };

    var report = {
        data :[],
        getData : function(){
            mApp.block("#report_portlet",{
                message: "Cargando..."
            });
            $.ajax({
                url:`/admin/reportes/chart-by-autor?dependencyId=`+$("#dependencyId").val(),
                type : "GET"
            })
                .done(function (data) {
                    if (data.length > 0) {
                        $("#report_portlet").removeClass("d-none");
                    } else {
                        $("#report_portlet").addClass("d-none");
                    }
                report.data = [];
                var months = _app.constants.date.months;
                $.each(data, function (index, value) {
                    if (value.item1 !== 1) {
                        for (var i = 0; i < value.item1; i++) {
                            var test = {
                                month: months[i],
                                value: 0
                            };
                            report.data.push(test);
                        }
                    }

                    var cap = {
                        month: months[value.item1-1],
                        value: value.item2
                    };
                    report.data.push(cap);
                });
                report.loadChart();
            })
            .always(function(){
                mApp.unblock("#report_portlet");
            })
        },
        loadChart : function(){
            am4core.ready(function(){
                am4core.useTheme(am4themes_animated);
                var chart = am4core.create("m_morris_report", am4charts.XYChart);
                chart.data = report.data;

                var categoryAxis = chart.xAxes.push(new am4charts.CategoryAxis());
                categoryAxis.dataFields.category = "month";
                categoryAxis.renderer.grid.template.location = 0;
                categoryAxis.renderer.minGridDistance = 30;

                categoryAxis.renderer.labels.template.adapter.add("dy", function(dy, target) {
                if (target.dataItem && target.dataItem.index & 2 == 2) {
                    return dy + 25;
                }
                return dy;
                });
                  
                var valueAxis = chart.yAxes.push(new am4charts.ValueAxis());
                  
                var series = chart.series.push(new am4charts.ColumnSeries());
                series.dataFields.valueY = "value";
                series.dataFields.categoryX = "month";
                series.name = "Month";
                series.columns.template.tooltipText = "{categoryX}: [bold]{valueY}[/]";
                series.columns.template.fillOpacity = .8;
                  
                var columnTemplate = series.columns.template;
                columnTemplate.strokeWidth = 2;
                columnTemplate.strokeOpacity = 1;
                $("body").find("[opacity='0.3']").css("display","none");
            })
        },
        init : function(){
            this.getData();
        }
    }

    return {
        init: function () {
            select2.init();
            dataTable.init();
            report.init();
        }
    };
}();

$(function () {
    indexReportDependecy.init();
})