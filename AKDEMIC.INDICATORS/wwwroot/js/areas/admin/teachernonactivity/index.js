var TeacherNonActivity = function() {

    var summaryDatatable = null;
    var detailsDatatable = null;
    var weeksInit = false;
    var pieChart = null;
    var barChart1 = null;
    var barChart2 = null;
    var lineChart = null;

    var termsLoaded = false;
    var facultiesLoaded = false;
    var dedicationsLoaded = false;

    // Validar la carga de todos los select2

    var weekSelects = [];

    $(".select2-weeks").each(function(index, e) {
        weekSelects.push({
            id: $(e).attr("id"),
            loaded: false
        });
    });

    var summaryOptions = {
        responsive: true,
        processing: true,
        serverSide: false,
        ajax: {
            url: "/admin/actividades-no-lectivas/resumen/get".proto().parseURL(),
            data: function (d) {
                d.termId = $("#main-select2-terms").val();
                d.week = $("#main-select2-weeks").val();
                d.facultyId = $("#main-select2-faculties").val();
                d.teacherDedicationId = $("#main-select2-dedications").val();
            }
        },
        columns: [
            {
                title: "Facultad",
                data: "faculty",
                render: function (data, type, row) {
                    if (data !== null)
                        return data.name;
                    else
                        return "No Asignado";
                }
            },
            { title: "Dedicación", data: "dedication.name" },
            { title: "Cumplen", data: "validated", className: "text-center" },
            {
                title: "No Cumplen",
                data: "total",
                className: "text-center",
                render: function(data, type, row) {
                    return parseInt(row.total) - parseInt(row.validated);
                }
            }
        ]
    };

    var detailsOptions = {
        responsive: true,
        processing: true,
        serverSide: false,
        ajax: {
            url: "/admin/actividades-no-lectivas/get".proto().parseURL(),
            data: function (d) {
                d.termId = $("#main-select2-terms").val();
                d.week = $("#main-select2-weeks").val();
                d.facultyId = $("#main-select2-faculties").val();
                d.teacherDedicationId = $("#main-select2-dedications").val();
            }
        },
        columns: [
            { title: "Nombres", data: "user.fullName" },
            { title: "DNI", data: "user.dni" },
            {
                title: "Carrera",
                data: "career.name",
                render: function (data, type, row) {
                    if (data !== null)
                        return data;
                    else
                        return "No Asignado";
                }
            },
            { title: "Dedicación", data: "teacherDedication.name" },
            {
                title: "Horas a Cumplir",
                data: "teacherDedication.minLessonHours",
                className: "text-center"
            },
            {
                title: "Cumplidas",
                data: "validatedHours",
                className: "text-center"
            },
            {
                title: "¿Cumple?",
                data: "",
                className: "text-center",
                render: function (data, type, row) {
                    if (row.validatedHours >= row.teacherDedication.minLessonHours) {
                        return "<span class='m-badge m-badge--success m-badge--wide'>Cumplido</span>";
                    }
                    else {
                        return "<span class='m-badge m-badge--danger m-badge--wide'>No Cumplido</span>";
                    }
                }
            }
        ]
    };


    var datatable = {
        summary: {
            init: function () {
                if (weeksInit) {
                    if (summaryDatatable === null)
                        summaryDatatable = $("#summary-datatable").DataTable(summaryOptions);
                    else
                        summaryDatatable.ajax.reload();
                }
            }
        },
        details: {
            init: function() {
                if (weeksInit) {
                    if (detailsDatatable === null)
                        detailsDatatable = $("#details-datatable").DataTable(detailsOptions);
                    else
                        detailsDatatable.ajax.reload();
                }
            }
        }
    };

    var select2 = {
        init: function() {
            events.startFiltersLoading();
            this.terms.init();
            this.faculties.init();
            this.dedications.init();
        },
        terms: {
            init: function() {
                $.ajax({
                    url: "/periodos-pasados/get".proto().parseURL()
                }).done(function(result) {
                    $(".select2-terms").select2({
                        minimumResultsForSearch: -1,
                        data: result.items
                    }).on("change", function () {
                        var weekId = $(this).attr("id").replace("terms", "weeks");
                        select2.weeks.init(`#${weekId}`, $(this).val());
                    });
                    if (result.selected) {
                        $(".select2-terms").val(result.selected);
                    }
                    $("#main-select2-terms").trigger("change");
                    $("#terms-filter-1").trigger("change");
                    $("#terms-filter-2").trigger("change");
                    $("#terms-filter-3").trigger("change");
                    termsLoaded = true;
                    events.endFiltersLoading();
                });
            }
        },
        weeks: {
            init: function (id, termId) {
                if (id) {
                    $(id).empty();
                    $(id).prop("disabled", true);
                } else {
                    $(".select2-weeks").empty();
                    $(".select2-weeks").prop("disabled", true);
                }
                $.ajax({
                    url: `/semanas-pasadas/get?termId=${termId}`.proto().parseURL()
                }).done(function (result) {
                    weeksInit = true;
                    if (id && id !== "#weeks-filter-4") {
                        $(id).select2({
                            data: result.items,
                            dropdownParent: $(id).closest("body, .modal-body")
                        });
                        $(id).prop("disabled", false);
                        if (id === "#main-select2-weeks") {
                            $(id).trigger("change");
                        }
                        weekSelects.find(w => w.id === $(id).attr("id")).loaded = true;
                    } else {
                        $(".select2-weeks").each(function (index, e) {
                            $(e).select2({
                                data: result.items,
                                placeholder: "Seleccione una semana",
                                dropdownParent: $(e).closest("body, .modal-body")
                            }).trigger("change");
                            weekSelects.find(w => w.id === $(e).attr("id")).loaded = true;
                        });
                        $(".select2-weeks").prop("disabled", false);
                    }
                    events.endFiltersLoading();
                });
            }
        },
        faculties: {
            init: function() {
                $.ajax({
                    url: "/facultades/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-faculties").each(function (index, e) {
                        $(e).select2({
                            data: result.items,
                            dropdownParent: $(e).closest("body, .modal-body")
                        });
                    });
                   
                    $("#main-select2-faculties").trigger("change");
                    facultiesLoaded = true;
                    events.endFiltersLoading();
                });
            }
        },
        dedications: {
            init: function() {
                $.ajax({
                    url: "/dedicaciones-profesor/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-dedications").select2({
                        minimumResultsForSearch: -1,
                        data: result.items
                    });
                    $("#main-select2-dedications").trigger("change");
                    dedicationsLoaded = true;
                    events.endFiltersLoading();
                });
            }
        }
    }

    var chart = {
        pie: {
            init: function() {
                if (pieChart !== null) {
                    pieChart.destroy();
                    pieChart = null;
                }
                var termId = $("#terms-filter-1").val();
                var week = $("#weeks-filter-1").val();
                var facultyId = $("#faculties-filter-1").val();
                var dedicationId = $("#dedications-filter-1").val();
                $(".modal-body").blockLoader();
                $("button[data-dismiss='modal']").attr("disabled", true);
                $.ajax({
                    url: `/admin/actividades-no-lectivas/grafico1?termId=${termId}&week=${week}&facultyId=${facultyId}&teacherDedicationId=${dedicationId}`.proto().parseURL()
                }).done(function (result) {
                    var wdg = document.getElementById("graph1");
                    var ctx = wdg.getContext("2d");
                    wdg.height = 400;
                    var labels = ["Cumplido", "No Cumplido"];
                    var colors = ["green", "red"];
                    var data = [];
                    var datasets = [];

                    if (result && result.length > 0) {
                        data = [result[0].validated, result[0].total - result[0].validated];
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
                            text: "Cantidad de Docentes que cumplen sus horas no lectivas",
                            position: "top"
                        },
                        rotation: -0.7 * Math.PI
                    };

                    pieChart = new Chart(ctx, {
                        type: "pie",
                        data: dataset,
                        options: options
                    });

                    $(".modal-body").unblock();
                    $("button[data-dismiss='modal']").attr("disabled", false);
                    pieChart.render();
                });
            }
        },
        bar: {
            init1: function() {
                if (barChart1 !== null) {
                    barChart1.destroy();
                    barChart1 = null;
                }
                var termId = $("#terms-filter-2").val();
                var week = $("#weeks-filter-2").val();
                var dedicationId = $("#dedications-filter-2").val();
                $(".modal-body").blockLoader();
                $("button[data-dismiss='modal']").attr("disabled", true);
                $.ajax({
                    url: `/admin/actividades-no-lectivas/grafico2?termId=${termId}&week=${week}
                    &teacherDedicationId=${dedicationId}`.proto().parseURL()
                }).done(function(result) {
                    var wdg = document.getElementById("graph2");
                    var ctx = wdg.getContext("2d");
                    wdg.height = 400;
                    var labelsX = result.map(item => item.faculty.name).filter((elem, pos, arr) => arr.indexOf(elem) == pos);
                    var colors = ["green", "red"];
                    var labelsBar = ["Cumplido", "No Cumplido"];
                    var datasets = [];

                    labelsBar.forEach(function (e, index) {
                        var dataset = {
                            label: e,
                            backgroundColor: e === "Cumplido" ? "green" : "red",
                            borderColor: e === "Cumplido" ? "green" : "red",
                            borderWidth: 1,
                            data: e === "Cumplido" ? result.map(item => item.validated) : result.map(item => item.total - item.validated)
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
                            text: "Cantidad de Docentes que cumplen sus horas no lectivas por Facultad"
                        },
                        scales: {
                            yAxes: [{
                                ticks: {
                                    beginAtZero: true
                                }
                            }]
                        }
                    }

                    barChart1 = new Chart(ctx, {
                        type: "bar",
                        data: barChartData,
                        options: chartOptions
                    });

                    if (barChart1 !== null && barChart2 !== null)
                        $(".modal-body").unblock();
                    $("button[data-dismiss='modal']").attr("disabled", false);
                    barChart1.render();
                });
            },
            init2: function() {
                if (barChart2 !== null) {
                    barChart2.destroy();
                    barChart2 = null;
                }
                var termId = $("#terms-filter-3").val();
                var week = $("#weeks-filter-3").val();
                var facultyId = $("#faculties-filter-3").val();
                $(".modal-body").blockLoader();
                $("button[data-dismiss='modal']").attr("disabled", true);
                $.ajax({
                    url: `/admin/actividades-no-lectivas/grafico2?termId=${termId}&week=${week}
                    &facultyId=${facultyId}`.proto().parseURL()
                }).done(function (result) {
                    var wdg = document.getElementById("graph3");
                    var ctx = wdg.getContext("2d");
                    wdg.height = 400;
                    var labelsX = result.map(item => item.dedication.name).filter((elem, pos, arr) => arr.indexOf(elem) == pos);
                    var colors = ["green", "red"];
                    var labelsBar = ["Cumplido", "No Cumplido"];
                    var datasets = [];

                    labelsBar.forEach(function (e, index) {
                        var dataset = {
                            label: e,
                            backgroundColor: e === "Cumplido" ? "green" : "red",
                            borderColor: e === "Cumplido" ? "green" : "red",
                            borderWidth: 1,
                            data: e === "Cumplido" ? result.map(item => item.validated) : result.map(item => item.total - item.validated)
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
                            text: "Cantidad de Docentes que cumplen sus horas no lectivas por Dedicación"
                        },
                        scales: {
                            yAxes: [
                                {
                                    ticks: {
                                        beginAtZero: true
                                    }
                                }
                            ]
                        }
                    };

                    barChart2 = new Chart(ctx, {
                        type: "bar",
                        data: barChartData,
                        options: chartOptions
                    });

                    if (barChart1 !== null && barChart2 !== null)
                        $(".modal-body").unblock();
                    $("button[data-dismiss='modal']").attr("disabled", false);
                    barChart2.render();
                });
            }
        },
        line: {
            init: function() {
                if (lineChart !== null) {
                    lineChart.destroy();
                    lineChart = null;
                }
                var termId = $("#terms-filter-4").val();
                var dedicationId = $("#dedications-filter-4").val();
                $(".modal-body").blockLoader();
                $("button[data-dismiss='modal']").attr("disabled", true);
                $.ajax({
                    url: `/admin/actividades-no-lectivas/grafico3?termId=${termId}
                        &teacherDedicationId=${dedicationId}`.proto().parseURL()
                }).done(function (result) {
                    var lbx = result[0].weeks.map(item => `Semana ${item}`);
                    var lby = result.map(item => item.faculty.name).filter((elem, pos, arr) => arr.indexOf(elem) === pos);
                    var datasets = [];

                    lby.forEach(function (e, index) {
                        var dataset = {
                            label: e,
                            backgroundColor: `#${(e + index + 1000).proto().toRGB()}`,
                            borderColor: `#${(e + index + 1000).proto().toRGB()}`,
                            data: result.find(item => item.faculty.name === e).validated,
                            fill: false
                        };
                        datasets.push(dataset);
                    });

                    var wdgl = document.getElementById("graph4");
                    var ctxl = wdgl.getContext("2d");
                    wdgl.height = 600;

                    if (lineChart != null) {
                        lineChart.destroy();
                    }

                    lineChart = new Chart(ctxl, {
                        type: "line",
                        data: {
                            labels: lbx,
                            datasets: datasets
                        },
                        options: {
                            responsive: true,
                            title: {
                                display: true,
                                text: `Cantidad de Docentes que cumplen sus horas no lectivas por Facultad durante el Periodo ${$("#terms-filter-4").find(":selected").text()}` 
                            },
                            tooltips: {
                                mode: "label"
                            },
                            hover: {
                                mode: "nearest",
                                intersect: true
                            },
                            scales: {
                                xAxes: [{
                                    display: true,
                                    scaleLabel: {
                                        display: true,
                                        labelString: "Semanas"
                                    }
                                }],
                                yAxes: [{
                                    display: true,
                                    scaleLabel: {
                                        display: true,
                                        labelString: "Profesores que Cumplen"
                                    }
                                }]
                            }
                        }
                    });
                    $(".modal-body").unblock();
                    $("button[data-dismiss='modal']").attr("disabled", false);
                    lineChart.render();
                });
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
                            $('#tabContent a[href="#pie_chart"]').tab("show");
                        });
                });
            $("#main-select2-faculties, #main-select2-weeks, #main-select2-dedications").on(
                "change",
                function() {
                    datatable.summary.init();
                    datatable.details.init();
                });
            $("#weeks-filter-1, #faculties-filter-1, #dedications-filter-1").on("change",
                function () {
                    chart.pie.init();
                });
            $("#weeks-filter-2, #dedications-filter-2").on("change",
                function () {
                    chart.bar.init1();
                });
            $("#weeks-filter-3, #faculties-filter-3").on("change",
                function () {
                    chart.bar.init2();
                });
            $("#terms-filter-4, #dedications-filter-4").on("change",
                function () {
                    chart.line.init();
                });
            $("#pie_tab").on("shown.bs.modal.tab",
                function () {
                    chart.pie.init();
                    $("#pie_tab").off();
                });
            $("#bar_tab").on("shown.bs.modal.tab",
                function () {
                    chart.bar.init1();
                    chart.bar.init2();
                    $("#bar_tab").off();
                });
            $("#line_tab").on("shown.bs.modal.tab",
                function () {
                    chart.line.init();
                    $("#line_tab").off();
                });
        },
        startFiltersLoading: function() {
            $("#filtersContent").blockLoader();
        },
        endFiltersLoading: function() {
            if (termsLoaded && facultiesLoaded && dedicationsLoaded && weekSelects.findIndex(w => w.loaded === false) === -1)
                $("#filtersContent").unblock();
        }
    } 

    return {
        init: function () {
            events.init();
            select2.init();
        }
    }
}();

$(function() {
    TeacherNonActivity.init();
});