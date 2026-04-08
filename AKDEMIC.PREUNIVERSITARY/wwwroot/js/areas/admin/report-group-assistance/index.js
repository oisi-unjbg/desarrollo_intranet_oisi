var GroupAssistanceReport = function () {

    var groupsDatatable = null;
    var studentsDatatable = null;

    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: "/reportes/asistencia-grupo/get".proto().parseURL(),
            data: function (d) {
                d.preuniversitaryTermId = $("#term_filter").val();
            }
        },
        columns: [
            { title: "Grupo", data: "code" },
            { title: "Curso", data: "course" },
            { title: "Profesor", data: "teacher" },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail">`;
                    tmp += `<span><i class="la la-bar-chart"></i><span>Ver Detalle</span></span></button> `;
                    return tmp;
                }
            }
        ]
    };

    var options2 = {
        responsive: true,
        processing: false,
        paging: false,
        serverSide: false,
        ajax: {
            url: "",
            dataSrc: ""
        },
        columns: [
            { title: "Código", data: "userName" },
            { title: "Alumno", data: "name" },
            { title: "Total", data: "total" },
            { title: "Total", data: "total" },
            { title: "Max. Faltas", data: "maxAbsent" },
            { title: "Dictadas", data: "current" },
            { title: "Asistidas", data: "notAbsent" },
            { title: "Faltas", data: "absent" },
            { title: "% Falta", data: "absentPercent" }
        ]
    };

    var datatable = {
        init: function () {
            if (groupsDatatable === null) {
                groupsDatatable = $(".groups-datatable").DataTable(options);
                this.initEvents();
            }
            else {
                groupsDatatable.ajax.reload();
            }
        },
        initEvents: function () {
            groupsDatatable.on("click", ".btn-detail", function () {
                let id = $(this).data("id");
                $("#modal").one("shown.bs.modal", function () {
                    datatable.students.init(id);
                });
                $("#modal").one("hidden.bs.modal", function () {
                    datatable.students.destroy();
                });
                $("#modal").modal("show");
            });
        },
        students: {
            init: function (groupId) {
                options2.ajax.url = `/reportes/asistencia-grupo/${groupId}/alumnos/get`.proto().parseURL();
                studentsDatatable = $(".students-datatable").DataTable(options2);
            },
            destroy: function () {
                studentsDatatable.destroy();
                $(".students-datatable").empty();
                studentsDatatable = null;
            }
        }
    };

    var select2 = {
        init: function () {
            this.terms.init();
        },
        terms: {
            init: function () {
                $.ajax({
                    url: "/select2/periodos".proto().parseURL()
                }).done(function (result) {
                    $(".select2-terms").on("change", function () {
                        datatable.init();
                    }).select2({
                        data: result.items,
                        placeholder: "Período",
                        minimumResultsForSearch: -1
                    });
                    if (result.selected) {
                        $(".select2-terms").val(result.selected.id).trigger("change");
                    }
                });
            }
        }
    };

    return {
        init: function () {
            select2.init();
        }
    }
}();

$(function () {
    GroupAssistanceReport.init();
});