var sections = function () {
    var sectionDatatable = null;
    var topicsDatatable = null;

    var options = {
        search: {
            input: $("#search")
        },
        data: {
            source: {
                read: {
                    method: "GET",
                    url: `${location.pathname}/sections/get`.proto().parseURL()
                }
            },
            pageSize: 10,
            saveState: {
                cookie: true,
                webstorage: true
            }
        },
        columns: [
            {
                field: "course",
                title: "Curso",
            },
            {
                field: "code",
                title: "Sección",
            },
            {
                field: "progress",
                title: "Avance (%)",
            },
            {
                field: "pendingActivity",
                title: "Tema crítico",
            },
            {
                field: "weekRisk",
                title: "Semana Crítica",
            },
            {
                field: "lvlDelayed",
                title: "Nivel de Riesgo",
            },
            {
                field: "options",
                title: "Opciones",
                sortable: false,
                filterable: false,
                template: function (row) {
                    var tmp = '<button data-code="' +
                            row.code + '"' +
                            'data-id="' +
                            row.id +
                            '" class="btn btn-brand btn-sm m-btn m-btn--icon btn-detail" title="Detalle"><span><i class="la la-cog"></i><span>Detalle</span></span></button>';
                    return tmp;
                }
            }
        ]
    };

    var events = {
        init: function () {
            sectionDatatable.on("click", ".btn-detail", function () {
                var aux = $(this);
                var id = aux.data("id");
                var code = aux.data("code");
                modal.init(id, code);
            });
        }
    };

    var datatable = {
        init: function () {
            if (sectionDatatable !== null) {
                sectionDatatable.destroy();
                sectionDatatable = null;
            }

            sectionDatatable = $(".m-datatable").mDatatable(options);
            events.init();
        }
    }

    var modal = {
        init: function (id, code) {
            if (topicsDatatable !== null) {
                topicsDatatable.destroy();
                topicsDatatable = null;
            }

            $("#modalLabel").html("Sección: " + code)

            topicOptions.data.source.read.url = `${location.pathname}/${id}/topics/get`.proto().parseURL();
            topicsDatatable = $(".m-topics-datatable").mDatatable(topicOptions);

            $("#section-progress-modal-detail").modal("show");
        }
    }

    return {
        init: function () {
            datatable.init();
        }
    }
}();

$(function () {
    sections.init();
});