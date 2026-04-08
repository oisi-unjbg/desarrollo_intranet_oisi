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
                    url: `${location.pathname}/get`.proto().parseURL()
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
                field: "code",
                title: "Sección",
            },
            {
                field: "teachers",
                title: "Docentes",
            },
            {
                field: "progress",
                title: "Avance (%)",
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

    var topicOptions = {
        data: {
            source: {
                read: {
                    method: "GET",
                    url: `${location.pathname}/topics/get`.proto().parseURL()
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
                field: "topic",
                title: "Tema",
            },
            {
                field: "date",
                title: "Fecha",
            },
            {
                field: "dictaded",
                title: "Dictado",
                sortable: false,
                filterable: false,
                template: function (row) {
                    var checked = row.isDictated ? "checked" : "";
                    var tmp = 
                                  '<label class="m-checkbox" style="height: 5px;">' +
                                      '<input class="form-control" type="checkbox" disabled ' + checked + '/>' +
                                      '<span></span>' +
                                  '</label>'
                              
                    return tmp;
                }
            },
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