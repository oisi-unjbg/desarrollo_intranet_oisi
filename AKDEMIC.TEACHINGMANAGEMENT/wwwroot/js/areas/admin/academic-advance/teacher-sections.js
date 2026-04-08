var sections = function () {
    var sectionDatatable = null;
    var topicsDatatable = null;

    var options = {

        bPaginate: false,
        bLengthChange: false,
        bFilter: true,
        bInfo: false,
        ajax: {
            url: `${location.pathname}/get`.proto().parseURL(),
            method: 'GET',
            dataSrc: "",
            data: function (data) {
                data.termId = $(".select2-term").val();
                delete data.columns;
            }
        },
        columns: [
            {
                data: "course",
                title: "Curso",
            },
            {
                data: "code",
                title: "Sección",
            },
            {
                data: "progress",
                title: "Avance (%)",
            },
            {
                data: null,
                title: "Opciones",
                render: function (row) {
                    var tmp = '<button data-code="' + row.fullName + '"' +
                            'data-id="' + row.id + '"' +
                            'data-cid="' + row.cid + '"' +
                            'class="btn btn-brand btn-sm m-btn m-btn--icon btn-detail" title="Detalle"><span><i class="la la-cog"></i><span>Detalle</span></span></button>';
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
            {
                field: "attendancePercentage",
                title: "% asistentes",
            },
            {
                field: "assists",
                title: "Cant. asistentes",
            }
        ]
    };

    var events = {
        init: function () {
            sectionDatatable.on("click", ".btn-detail", function () {
                var aux = $(this);
                var id = aux.data("id");
                var cid = aux.data("cid");
                var code = aux.data("code");
                modal.init(id, cid, code);
            });
        }
    };

    var datatable = {
        init: function () {
            if (sectionDatatable !== null) {
                sectionDatatable.ajax.reload();
            } else {
                sectionDatatable = $("#data-table").DataTable(options);
                events.init();
            }
        }
    }

    var modal = {
        init: function (id, cid, code) {
            if (topicsDatatable !== null) {
                topicsDatatable.destroy();
                topicsDatatable = null;
            }

            $("#modalLabel").html("Sección: " + code)

            topicOptions.data.source.read.url = `/admin/avance-academico/course/${cid}/sections/${id}/topics/get`.proto().parseURL();
            topicsDatatable = $(".m-topics-datatable").mDatatable(topicOptions);

            $("#section-progress-modal-detail").modal("show");
        }
    }

    var select = {
        term: {
            load: function () {
                $.ajax({
                    url: "/periodos/get/v2",
                    type: "GET"
                })
                    .done(function (e) {
                        $(".select2-term").select2({
                            placeholder: "Seleccionar periodo",
                            data: e
                        })

                        $(".select2-term").on("change", function () {
                            datatable.init();
                        });
                    });
            },
            init: function () {
                select.term.load();
            }
        },
        init: function () {
            select.term.init();
        }
    }

    return {
        init: function () {
            datatable.init();
            select.init();
        }
    }
}();

$(function () {
    sections.init();
});