var StudentAssistanceReportDetail = function () {

    var coursesDatatable = null;
    var classesDatatable = null;

    var options = {
        responsive: true,
        processing: false,
        paging: false,
        serverSide: false,  
        ajax: {
            url: `${location.pathname}/cursos/get`.proto().parseURL(),
            dataSrc: ""
        },
        columns: [
            { title: "Curso", data: "course" },
            { title: "Grupo", data: "group" },
            { title: "Total", data: "total" },
            { title: "Total", data: "total" },
            { title: "Max. Faltas", data: "maxAbsent" },
            { title: "Dictadas", data: "current" },
            { title: "Asistidas", data: "notAbsent" },
            { title: "Faltas", data: "absent" },
            { title: "% Falta", data: "absentPercent" },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail">`;
                    tmp += `<span><i class="la la-eye"></i><span>Ver Detalle</span></span></button> `;
                    return tmp;
                }
            }
        ]
    };

    var options2 = {
        responsive: true,
        serverSide: false,
        ajax: {
            url: "",
            dataSrc: "",
            data: function (d) {
                d.absent = $("#status_filter").val();
                d.week = $("#week_filter").val();
            }
        },
        columns: [
            { title: "Semana", data: "week" },
            { title: "Sesión", data: "session" },
            { title: "Fecha", data: "date" },
            { title: "Día", data: "day" },
            { title: "Inicio", data: "start" },
            { title: "Fin", data: "end" },
            {
                title: "Estado",
                data: "status",
                render: function (data, type, row) {
                    var dictionary = [
                        { type: "secondary", text: "No Tomado" },
                        { type: "danger", text: "No Asistido" },
                        { type: "success", text: "Asistido" }
                    ];
                    var tmp = "";
                    let index = row.status === null ? 0 : row.status ? 1 : 2;
                    tmp += `<span class="m-badge  m-badge--${dictionary[index].type} m-badge--wide">${dictionary[index].text}</span>`;
                    return tmp;
                }
            }
        ]
    };

    var datatable = {
        init: function () {
            if (coursesDatatable === null) {
                coursesDatatable = $(".courses-datatable").DataTable(options);
                this.initEvents();
            }
            else {
                coursesDatatable.ajax.reload();
            }
        },
        initEvents: function() {
            coursesDatatable.on("click", ".btn-detail", function () {
                let id = $(this).data("id");
                $("#modal").one("shown.bs.modal", function () {
                    datatable.classes.init(id);
                });
                $("#modal").one("hidden.bs.modal", function () {
                    datatable.classes.destroy();
                    $(".select2-status").prop("selectedIndex", 0).trigger("change");
                    $(".select2-weeks").prop("selectedIndex", 0).trigger("change");
                });
                $("#modal").modal("show");
            });
        },
        classes: {
            init: function (id) {
                options2.ajax.url = `${location.pathname}/cursos/${id}/get`.proto().parseURL();
                classesDatatable = $(".classes-datatable").DataTable(options2);
            },
            reload: function () {
                if (classesDatatable !== null) {
                    classesDatatable.ajax.reload();
                }
            },
            destroy: function () {
                classesDatatable.destroy();
                $(".classes-datatable").empty();
                classesDatatable = null;
            }
        }
    };

    var select2 = {
        init: function () {
            this.status.init();
            this.weeks.init();
        },
        status: {
            init: function ()  {
                $(".select2-status")
                    .on("change", function () {
                        datatable.classes.reload();
                    })
                    .select2({
                        minimumResultsForSearch: -1
                    });
            }
        },
        weeks: {
            init: function () {
                $.ajax({
                    url: `${location.pathname}/semanas/get`.proto().parseURL()
                }).done(function (result) {
                    $(".select2-weeks")
                        .on("change", function () {
                            datatable.classes.reload();
                        })
                        .select2({
                            data: result.items,
                            minimumResultsForSearch: -1
                        });
                });
            }
        }
    };

    return {
        init: function () {
            datatable.init();
            select2.init();
        }
    }
}();

$(function () {
    StudentAssistanceReportDetail.init();
});