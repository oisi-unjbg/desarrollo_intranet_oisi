var InitApp = function () {
    var chatBar = null;
    var chatCircle = null;
    var datatable = {
        virtualPaylemnt: {
            object: null,
            options: {
                responsive: true,
                processing: false,
                serverSide: false,
                ajax: {
                    url: "/admin/pagos-virtuales/lista".proto().parseURL(),
                    data: function (d) {
                        d.type = $(".select2-type").val();
                        d.datestart = $("#idate_start").val();
                        d.dateend = $("#idate_end").val();
                        d.year = $("#iyear").val();
                        d.month = $("#imonth").val();
                    }
                },
                columns: [
                    { title: "DNI", data: "dni" },
                    { title: "Alumno", data: "student" },
                    { title: "Tipo de Moneda", data: "currencyCode" },
                    { title: "Cantidad de documentos", data: "quantityOfDocs" },
                    { title: "Monto Total", data: "totalAmount" },
                    { title: "Fecha de pago", data: "paymentDate" }
                ]
            },
            init: function () {
                datatable.virtualPaylemnt.object = $("#virtualpayment-datatable").DataTable(datatable.virtualPaylemnt.options);
            },
            reload: function () {
                console.log("cargando");
                datatable.virtualPaylemnt.object.ajax.reload();
            }
        },
        init: function () {
            this.virtualPaylemnt.init();
        }
    };
    var chart = {
        init: function(){
            this.initBar();
            this.initCircle();
            this.events();
        },
        initBar: function () {
            if (chatBar !== null) {
                chatBar.destroy();
                chatBar = null;
            }
            $(".modal-body").blockLoader();
            $("button[data-dismiss='modal']").attr("disabled", true);
            $.ajax({
                url: "/admin/pagos-virtuales/filtro".proto().parseURL(),
                type: "GET",
                data: {
                    "type": $(".select2-type").val(),
                    "datestart": $("#idate_start").val(),
                    "dateend": $("#idate_end").val(),
                    "year": $("#iyear").val(),
                    "month": $("#imonth").val()
                }
            }).done(function (result) {
                var lbx = result.map(item => "Documentos: " + item.quantityOfDocs);
                var lby = result.map(item => item.totalAmount);
                var datasets = [];
                lbx.forEach(function (e, index) {
                    var dataset = {
                        label: e,
                        backgroundColor: "#" + (e + index + 500).proto().toRGB(),
                        borderColor: "#" + (e + index + 500).proto().toRGB(),
                        borderWidth: 1,
                        data: result.filter(elem => "Documentos: " + elem.quantityOfDocs == e).map(item => item.totalAmount)
                    };
                    datasets.push(dataset);
                });

                var barChartData = {
                    labels: lbx,
                    datasets: [{
                        backgroundColor: ["#3e95cd", "#8e5ea2", "#3cba9f", "#e8c3b9", "#c45850"],
                        data: lby
                    }]
                };

                var chartOptions = {
                    responsive: true,
                    legend: {
                        position: "top",
                        display: false
                    },
                    title: {
                        display: true,
                        text: "Monto promedio por cantidad de documentos"
                    },
                    scales: {
                        yAxes: [{
                            ticks: {
                                beginAtZero: true
                            }
                        }]
                    }
                }

                var wdg2 = document.getElementById("report_bar");
                var ctx2 = wdg2.getContext("2d");
                wdg2.height = 600;
                chatBar = new Chart(ctx2, {
                    type: "bar",
                    data: barChartData,
                    options: chartOptions
                });
                $(".modal-body").unblock();
                $("button[data-dismiss='modal']").attr("disabled", false);
                chatBar.render();
            });
        },
        initCircle: function () {
            if (chatCircle !== null) {
                chatCircle.destroy();
                chatCircle = null;
            }
            $(".modal-body").blockLoader();
            $("button[data-dismiss='modal']").attr("disabled", true);
            $.ajax({
                url: "/admin/pagos-virtuales/filtro".proto().parseURL(),
                type: "GET",
                data: {
                    "type": $(".select2-type").val(),
                    "datestart": $("#idate_start").val(),
                    "dateend": $("#idate_end").val(),
                    "year": $("#iyear").val(),
                    "month": $("#imonth").val()
                }
            }).done(function (result) {
                var labels = [];
                var colors = [];
                var data = [];
                result.forEach((item, index) => {
                    labels.push("Documentos: " + item.quantityOfDocs);
                    colors.push("#" + (item.quantityOfDocs * 100000 + 500).proto().toRGB());
                    data.push(item.totalAmount);
                });

                var wdg = document.getElementById("report_circle");
                var ctx = wdg.getContext("2d");
                wdg.height = 600;

                var dataset = {
                    labels: labels,
                    datasets: [
                        {
                            fill: true,
                            backgroundColor: colors,
                            data: data,
                            borderColor: colors,
                            borderWidth: 1
                        }
                    ]
                };

                var options = {
                    title: {
                        display: true,
                        text: "Promedio de Montos por cantidad de documentos",
                        position: "top"
                    },
                    rotation: -0.7 * Math.PI
                };

                chatCircle = new Chart(ctx, {
                    type: "pie",
                    data: dataset,
                    options: options
                });

                $(".modal-body").unblock();
                $("button[data-dismiss='modal']").attr("disabled", false);
                chatCircle.render();
            });
        },
        events: function () {
            $(".btn-chart").on("click", function () {
                $("#chart_modal").modal("show");
                $("#chart_modal").one("shown.bs.modal", function () {
                    $('#content_tab a[href="#m_tabs_bar"]').tab("show");
                });
            });
            $("#dm_tabs_bar").on("shown.bs.modal.tab",
                function () {
                    chart.initBar();
                    $("#dm_tabs_bar").off();
            });
            $("#dm_tabs_circle").on("shown.bs.modal.tab",
                function () {
                    chart.initCircle();
                    $("#dm_tabs_circle").off();
            });
        }
    };
    var datefilters = {
        init: function () {
            this.datetimepicker.init();
            this.yearmonth.init();
            this.events();
        },
        datetimepicker:{
            init: function(){
                datefilters.datetimepicker.events();
                $("#idate_start").datepicker("setDate", moment().toDate());
                $("#idate_end").datepicker("setDate", moment().toDate());
            },
            events: function () {
                $("#idate_start").datepicker({
                    clearBtn: true,
                    orientation: "bottom",
                    format: _app.constants.formats.datepicker
                }).on("changeDate", function (e) {
                    $("#idate_end").datepicker("setStartDate", e.date);
                    datatable.virtualPaylemnt.reload();
                });

                $("#idate_end").datepicker({
                    clearBtn: true,
                    orientation: "bottom",
                    format: _app.constants.formats.datepicker
                }).on("changeDate", function (e) {
                    $("#idate_start").datepicker("setEndDate", e.date);
                    datatable.virtualPaylemnt.reload();
                });
            }
        },
        yearmonth:{
            init: function () {
                datefilters.yearmonth.events();
                $("#imonth").prop("disabled", true);
            },
            events: function () {
                $("#imonth").select2();
                $("#iyear").select2();
                $("#iyear").on("change", function () {
                    datatable.virtualPaylemnt.reload();
                    $("#imonth").prop("disabled", false);
                });
                $("#imonth").on("change", function () {
                    datatable.virtualPaylemnt.reload();
                });
            }
        },
        events: function(){
            $("#filterType").select2();
            $("#filterType").on("change", function () {
                var option = $(this);
                if (option.val() == 2) {
                    $("#date_start").css("display", "none");
                    $("#date_end").css("display", "none");

                    $("#flyear").css("display", "initial");
                    $("#flmonth").css("display", "initial");
                    datatable.virtualPaylemnt.reload();
                } 
                if (option.val() == 1){
                    $("#date_start").css("display", "initial");
                    $("#date_end").css("display", "initial");

                    $("#flyear").css("display", "none");
                    $("#flmonth").css("display", "none");
                    datatable.virtualPaylemnt.reload();
                }
            });
        },

    };
    return {
        init: function () {
            datatable.init();
            chart.init();
            datefilters.init();
        }
    }
}();
$(function () {
    InitApp.init();
})