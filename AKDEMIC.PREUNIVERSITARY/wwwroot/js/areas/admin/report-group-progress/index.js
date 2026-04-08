var GroupProgressReport = function () {

    var groupsDatatable = null;
    var topicsDatatable = null;

    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: "/reportes/avance-grupo/get".proto().parseURL(),
            data: function (d) {
                d.preuniversitaryTermId = $("#term_filter").val();
            }
        },
        columns: [
            { title: "Grupo", data: "code" },
            { title: "Curso", data: "course" },
            { title: "Profesor", data: "teacher" },
            { title: "% Avance", data: "percentProgress" },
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
        paging: true,
        serverSide: false,
        ajax: {
            url: "",
            dataSrc: "",
            data: function (d) {
                d.status = $("#status_filter").val();
            }
        },
        columns: [
            { title: "Tema", data: "topic" },
            {
                title: "Estado",
                data: "status",
                render: function (data, type, row) {
                    var dictionary = [
                        { type: "danger", text: "No Dictado" },
                        { type: "success", text: "Dictado" }
                    ];
                    var tmp = "";
                    let index = row.status ? 1 : 0;
                    tmp += `<span class="m-badge  m-badge--${dictionary[index].type} m-badge--wide">${dictionary[index].text}</span>`;
                    return tmp;
                }
            },
            {
                title: "Fecha",
                data: "date",
                render: function (data, type, row) {
                    return data || "Por Definir";
                }
            }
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
                    datatable.topics.init(id);
                });
                $("#modal").one("hidden.bs.modal", function () {
                    datatable.topics.destroy();
                    $(".select2-status").prop("selectedIndex", 0).trigger("change");
                });
                $("#modal").modal("show");
            });
        },
        topics: {
            init: function (groupId) {
                options2.ajax.url = `/reportes/avance-grupo/${groupId}/temas/get`.proto().parseURL();
                topicsDatatable = $(".topics-datatable").DataTable(options2);
            },
            reload: function() {
                if (topicsDatatable !== null) {
                    topicsDatatable.ajax.reload();
                }
            },
            destroy: function () {
                topicsDatatable.destroy();
                $(".topics-datatable").empty();
                topicsDatatable = null;
            }
        }
    };

    var select2 = {
        init: function () {
            this.terms.init();
            this.status.init();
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
        },
        status: {
            init: function () {
                $(".select2-status")
                    .on("change", function () {
                        datatable.topics.reload();
                    })
                    .select2({
                        minimumResultsForSearch: -1
                    });
            }
        },
    };

    return {
        init: function () {
            select2.init();
        }
    }
}();

$(function () {
    GroupProgressReport.init();
});