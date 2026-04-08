var dtLibrary = function () {

    var LibraryDatatable = null;
    var chatBar = null;
    var chatCircle = null;
    var options = {
        responsive: true,
        processing: false,
        serverSide: false,
        ajax: {
            url: "/admin/biblioteca/lista/solicitados".proto().parseURL(),
            data: function (d) {
                d.idterm = null;
                d.idfaculty = null;
            }
        },
        columns: [
            { title: "Escuela Profesional", data: "carrera" },
            {
                title: "Prestamo",
                data: "prestamos",
                className: "text-center"
            }
        ]
    };

    var datatable = {
        init: function () {
            if (LibraryDatatable !== null) {
                LibraryDatatable.destroy();
                LibraryDatatable = null;
            }
            LibraryDatatable = $("#library-datatable").DataTable(options);
        }
    };

 

    var actions = {
        init: function () {
            this.dedications.init();
        },
        dedications: {
            init: function () {
                $.ajax({
                    url: "/periodos/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-term").select2({
                        data: result.items,
                        allowClear: false
                    });

                    $("#main-select2-terms").on("change", function () {
                        if (LibraryDatatable != null) {
                            LibraryDatatable.ajax.reload();
                        }
                        else
                            datatable.init();
                    }).trigger("change");
                });
                $.ajax({
                    url: "/carreras/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-careers").select2({
                        data: result.items,
                        allowClear: false
                    });

                    $(".select2-careers").val(null).trigger("change");

                    $("#filterCareer").on("change", function () {
                        if (LibraryDatatable != null) {
                            LibraryDatatable.ajax.reload();
                        }
                        else
                            datatable.init();
                    }).trigger("change");
                });
            }
        }
    }


    var chart = {
        initBar: function () {
            if (chatBar !== null) {
                chatBar.destroy();
                chatBar = null;
            }
            $(".modal-body").blockLoader();
            $("button[data-dismiss='modal']").attr("disabled", true);
            $.ajax({
                url: "/admin/biblioteca/filtro/solicitados".proto().parseURL(),
                type: "GET",
                data: {
                    "idterm": null,
                    "idfaculty": null
                }
            }).done(function (result) {
                var lbx = result.map(item => item.carrera);
                var lby = result.map(item => item.prestamos);
                var datasets = [];
                lbx.forEach(function (e, index) {
                    var dataset = {
                        label: e,
                        backgroundColor: "#" + (e + index + 500).proto().toRGB(),
                        borderColor: "#" + (e + index + 500).proto().toRGB(),
                        borderWidth: 1,
                        data: result.filter(elem => elem.carrera == e).map(item => item.prestamos)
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
                        text: "Cantidad alumnos que realizaron un prestamo"
                    },
                    scales: {
                        yAxes: [{
                            ticks: {
                                beginAtZero: true
                            }
                        }],
                        xAxes: [{
                            ticks: {
                                autoSkip: false,
                                maxRotation: 60,
                                minRotation: 60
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
                url: "/admin/biblioteca/filtro/solicitados".proto().parseURL(),
                type: "GET",
                data: {
                    "idterm": null,
                    "idfaculty": null
                }
            }).done(function (result) {
                var labels = [];
                var colors = [];
                var data = [];
                result.forEach((item, index) => {
                    labels.push(item.carrera);
                    colors.push("#" + (item.prestamos*100000 + 500).proto().toRGB());
                    data.push(item.prestamos);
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
                        text: "Cantidad alumnos que realizaron un prestamo",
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
        }
    }

    var events = {
        init: function() {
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
    }

    return {
        init: function () {
            actions.init();
            events.init();
        }
    }
}();

$(function () {
    dtLibrary.init();
})