var InitApp = function () {
    var generalChart = null;
    var sexChart = null;
    var ageChart = null;
    var datatable = {
        teachers: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/admin/profesor-edad-sexo/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.searchValue = $("#search").val();
                        data.sex = $(".select2-sexs").val();
                        data.ageRange = $(".select2-ages").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Nombre",
                        data: "fullName"
                    },
                    {
                        title: "Email",
                        data: "email"
                    },
                    {
                        title: "Dni",
                        data: "dni"
                    },
                    {
                        title: "Sexo",
                        data: "sex",
                        orderable: false
                    },
                    {
                        title: "Edad",
                        data: "age",
                        orderable: false
                    }

                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#teachers-datatable").DataTable(this.options);
            },
        },
        init: function () {
            this.teachers.init();
        }
    };

    var reportExcel = {
        init: function () {
            this.userTemplate.init();
        },
        userTemplate: {
            init: function () {
                this.events();
            },
            events: function () {
                $(".download-report").on("click", function () {
                    var $btn = $(this);
                    $btn.addLoader();
                    $.fileDownload(`/admin/profesor-edad-sexo/reporte-excel`.proto().parseURL(), {
                        httpMethod: 'GET',
                        data: {
                            sex : $(".select2-sexs").val(),
                            ageRange : $(".select2-ages").val()
                        },
                        successCallback: function (url) {
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                            $btn.removeLoader();
                        },
                        failCallback: function (responseHtml, url) {
                            toastr.error("No se pudo descargar el archivo", "Error");
                            $btn.removeLoader();
                        }
                    });
                });
            }
        }
    };

    var select2 = {
        init: function () {
            this.sexs.init();
            this.ageRanges.init();
        },
        sexs: {
            init: function () {
                $(".select2-sexs").select2({
                    minimumResultsForSearch: -1
                });
                this.events();
            },
            events: function () {
                $("#sex-dt-filter").on("change", function () {
                    datatable.teachers.reload();
                });
            }
        },
        ageRanges: {
            init: function () {
                $(".select2-ages").select2({
                    minimumResultsForSearch: -1
                });
                this.events();
            },
            events: function () {
                $("#age-dt-filter").on("change", function () {
                    datatable.teachers.reload();
                });
            }
        }
    }

    var chart = {
        agesex: {
            init: function () {
                if (generalChart !== null) {
                    generalChart.destroy();
                    generalChart = null;
                }
                $(".modal-body").blockLoader();
                $("button[data-dismiss='modal']").attr("disabled", true);
                $("#tabContent a").prop("disabled", true);
                $.ajax({
                    url: "/admin/profesor-edad-sexo/grafico1".proto().parseURL()
                }).done(function (result) {
                    var labelsX = result.map(item => item.ageRange).filter((elem, pos, arr) => arr.indexOf(elem) == pos);
                    var labelsBar = result.map(item => item.sex).filter((elem, pos, arr) => arr.indexOf(elem) == pos);
                    var datasets = [];
                    labelsBar.forEach(function (e, index) {
                        var dataset = {
                            label: e,
                            backgroundColor: "#" + (e + index + 500).proto().toRGB(),
                            borderColor: "#" + (e + index + 500).proto().toRGB(),
                            borderWidth: 1,
                            data: result.filter(elem => elem.sex == e).map(item => item.total)
                        };
                        datasets.push(dataset);
                    });

                    var barChartData = {
                        labels: labelsX,
                        datasets: datasets
                    };

                    var chartOptions = {
                        responsive: true,
                        legend: {
                            position: "top"
                        },
                        title: {
                            display: true,
                            text: "Cantidad de Docentes por Sexo y Rango de Edades"
                        },
                        scales: {
                            yAxes: [{
                                ticks: {
                                    beginAtZero: true
                                }
                            }]
                        }
                    }

                    $(".modal-body").unblock();
                    $("button[data-dismiss='modal']").attr("disabled", false);
                    $("#tabContent a").prop("disabled", false);
                    var wdg = document.getElementById("graph1");
                    var ctx = wdg.getContext("2d");
                    wdg.height = 600;
                    generalChart = new Chart(ctx, {
                        type: "bar",
                        data: barChartData,
                        options: chartOptions
                    });
                });
            },
            destroy: function () {
                if (generalChart !== null) {
                    generalChart.destroy();
                    generalChart = null;
                }
            }
        },
        sex: {
            init: function () {
                if (sexChart !== null) {
                    sexChart.destroy();
                    sexChart = null;
                }
                $(".modal-body").blockLoader();
                $("button[data-dismiss='modal']").attr("disabled", true);
                $.ajax({
                    url: `/admin/profesor-edad-sexo/grafico2?ageRange=${$("#age-g-filter").val()}`.proto().parseURL()
                }).done(function (result) {
                    var wdg = document.getElementById("graph2");
                    var ctx = wdg.getContext("2d");
                    wdg.height = 400;
                    var labels = [];
                    var colors = [];
                    var data = [];

                    var datasets = [];

                    result.forEach((item, index) => {
                        labels.push(item.name);
                        colors.push("#" + (item.name + 1000).proto().toRGB());
                        data.push(item.total);
                    });

                    if (result.length > 0) {
                        datasets = [
                            {
                                fill: true,
                                backgroundColor: colors,
                                data: data,
                                borderColor: colors,
                                borderWidth: 1
                            }
                        ];
                    };

                    var dataset = {
                        labels: labels,
                        datasets: datasets
                    };

                    var options = {
                        title: {
                            display: true,
                            text: "Cantidad de Docentes por Sexo",
                            position: "top"
                        },
                        rotation: -0.7 * Math.PI
                    };

                    sexChart = new Chart(ctx, {
                        type: "pie",
                        data: dataset,
                        options: options
                    });

                    $(".modal-body").unblock();
                    $("button[data-dismiss='modal']").attr("disabled", false);
                    $("#tabContent a").prop("disabled", false);
                    sexChart.render();
                });
            },
            destroy: function () {
                if (sexChart !== null) {
                    sexChart.destroy();
                    sexChart = null;
                }
            }
        },
        age: {
            init: function () {
                if (ageChart !== null) {
                    ageChart.destroy();
                    ageChart = null;
                }
                $(".modal-body").blockLoader();
                $("button[data-dismiss='modal']").prop("disabled", true);
                $.ajax({
                    url: `/admin/profesor-edad-sexo/grafico3?sex=${$("#sex-g-filter").val()}`.proto().parseURL()
                }).done(function (result) {
                    var wdg = document.getElementById("graph3");
                    var ctx = wdg.getContext("2d");
                    wdg.height = 400;
                    var labels = [];
                    var colors = [];
                    var data = [];

                    var datasets = [];

                    result.forEach((item, index) => {
                        labels.push(item.name);
                        colors.push("#" + (item.name + 500).proto().toRGB());
                        data.push(item.total);
                    });

                    if (result.length > 0) {
                        datasets = [
                            {
                                fill: true,
                                backgroundColor: colors,
                                data: data,
                                borderColor: colors,
                                borderWidth: 1
                            }
                        ];
                    }

                    var dataset = {
                        labels: labels,
                        datasets: datasets
                    };

                    var options = {
                        title: {
                            display: true,
                            text: "Cantidad de Docentes por Rango de Edades",
                            position: "top"
                        },
                        rotation: -0.7 * Math.PI
                    };

                    ageChart = new Chart(ctx, {
                        type: "pie",
                        data: dataset,
                        options: options
                    });

                    $(".modal-body").unblock();
                    $("button[data-dismiss='modal']").attr("disabled", false);
                    ageChart.render();
                });
            },
            destroy: function () {
                if (ageChart !== null) {
                    ageChart.destroy();
                    ageChart = null;
                }
            }
        }
    };

    var events = {
        init: function () {
            $(".btn-chart").on("click",
                function () {
                    $("#graph_modal").modal("show");
                    $("#graph_modal").one("shown.bs.modal",
                        function () {
                            $('#tabContent a[href="#general_graph"]').tab("show");
                        });
                });
            $("#general_tab").on("shown.bs.modal.tab",
                function () {
                    chart.agesex.init();
                    $("#general_tab").off();
                });
            $("#sex_tab").on("shown.bs.modal.tab",
                function () {
                    chart.sex.init();
                    $("#sex_tab").off();
                });
            $("#age_tab").on("shown.bs.modal.tab",
                function () {
                    chart.age.init();
                    $("#age_tab").off();
                });
            $("#age-g-filter").on("change",
                function () {
                    chart.sex.init();
                });
            $("#sex-g-filter").on("change",
                function () {
                    chart.age.init();
                });
        }
    };




    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.teachers.reload();
            });
        }
    };

    return {
        init: function () {
            datatable.init();
            search.init();
            select2.init();
            events.init();
            reportExcel.init();
        }
    }
}();


$(function () {
    InitApp.init();
})