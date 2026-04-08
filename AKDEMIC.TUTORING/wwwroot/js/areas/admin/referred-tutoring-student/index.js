var TutoringStudent = function () {

    var studentsDatatable = null;
    var problemsDatatable = null;
    var historyDatatable = null;

    var options = {
        processing: true,
        serverSide: true,
        order: [[6, 'desc']],
        ajax: {
            url: "/admin/referidos/get".proto().parseURL(),
            data: function (d) {
                d.termId = $("#term_filter").val();
                d.careerId = $("#career_filter").val();
                d.tutorId = $("#tutor_filter").val() == "Todos" ? null : $("#tutor_filter").val();
                d.search = $("#search").val().toUpperCase();
                delete d.columns;
            }
        },
        columns: [
            {
                title: "Foto",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    if (row.picture)
                        tmp += `<img src="${"/imagenes/" + row.picture}" width="50px" />`;
                    else
                        tmp += `<img src="/images/demo/user.png" width="50px" />`;
                    return tmp;
                }
            },
            { title: "Nombre", data: "name" },
            { title: "DNI", data: "dni" },
            { title: "Usuario", data: "userName" },
            { title: "Carrera", data: "career" },
            { title: "Horario de Sesión", data: "session" },
            { title: "Referido el", data: "datetime", orderable: false },
            { title: "Referido a", data: "supportOffice", orderable: false },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<button data-studentid="${row.studentId}" data-sessionid="${row.sessionId}" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail">`;
                    tmp += `<span><i class="la la-eye"></i><span>Ver Detalle</span></span></button> `;
                    //tmp += `<button data-id="${row.studentId}" class="btn btn-brand btn-sm m-btn m-btn--icon btn-history">`;
                    //tmp += `<span><i class="la la-list"></i><span>Historial</span></span></button> `;
                    tmp += `<button data-sessionid="${row.sessionId}" data-studentid="${row.studentId}" class="btn btn-brand btn-sm m-btn m-btn--icon btn-history-refe">`;
                    tmp += `<span><i class="la la-list"></i><span>Historial</span></span></button> `;
                    return tmp;
                }
            }
        ],
        dom: 'Bfrtip',
        buttons: [
            {
                extend: 'excelHtml5',
                title: 'Lista de Tutorados Referidos',
                exportOptions: {
                    columns: [1, 2, 3, 4, 5, 6, 7]
                }
            },
            {
                extend: 'pdfHtml5',
                title: 'Lista de Tutorados Referidos',
                exportOptions: {
                    columns: [1, 2, 3, 4, 5, 6, 7]
                }
            }
        ]
    };
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.init();
            });
        }
    };
    var options2 = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: ""
        },
        columns: [
            { title: "Código", data: "code" },
            {
                title: "Categoría",
                data: null,
                render: function (data, type, row) {
                    return row.category;
                }
            },
            { title: "Descripción", data: "description" }
        ]
    };

    //var options3 = {
    //    responsive: true,
    //    processing: true,
    //    serverSide: false,
    //    ajax: {
    //        url: "",
    //        dataSrc: ""
    //    },
    //    columns: [
    //        { title: "Sesión", data: "session" },
    //        { title: "Oficina de Apoyo", data: "supportOffice" },
    //        { title: "Tutor", data: "tutor" },
    //        { title: "Observaciones", data: "observation" },
    //        { title: "Problemas", data: "problems" }
    //    ]
    //};


    var options3 = {
        responsive: true,
        processing: true,
        serverSide: true,
        scrollX: true,
        order: [[4, 'desc']],
        ajax: {
            url: ""
        },
        columns: [
            { title: "Referido por", data: "nameAttend" },
            { title: "Horario de Sesión", data: "session" },
            {
                title: "Observación",
                data: "observation"
            },
            { title: "Problemas", data: "problems" },
            { title: "Referido el", data: "datetime", orderable: false },
            { title: "Referido a", data: "supportOffice", orderable: false },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail2">`;
                    tmp += `<span><i class="la la-eye"></i><span>Ver Detalle</span></span></button> `;
                    return tmp;
                }
            }
        ]
    };

    var datatable = {
        init: function () {
            if (studentsDatatable === null) {
                studentsDatatable = $(".students-datatable").DataTable(options);
                this.initEvents();
            }
            else {
                studentsDatatable.ajax.reload();
            }
        },
        initEvents: function () {
            studentsDatatable.on("click", ".btn-detail", function () {
                var sessionId = $(this).data("sessionid");
                var studentId = $(this).data("studentid");
                form.detail.show(sessionId, studentId);
            });

            //studentsDatatable.on("click", ".btn-history", function () {
            //    var id = $(this).data("id");
            //    form.history.show(id);
            //});

            studentsDatatable.on("click", ".btn-history-refe", function () {
                var sessionId = $(this).data("sessionid");
                var studentId = $(this).data("studentid");
                form.history.show(sessionId, studentId);
            });


        },
        problems: {
            init: function (id) {
                options2.ajax.url = `/admin/referidos/${id}/problemas/get`.proto().parseURL();
                if (problemsDatatable != null) {
                    problemsDatatable.destroy();
                }
                problemsDatatable = $(".problems-datatable").DataTable(options2);
            },
            reload: function () {
                problemsDatatable.ajax.reload();
            },
            destroy: function () {
                problemsDatatable.destroy();
                $(".problems-datatable").empty();
                problemsDatatable = null;
            },
        },
        //history: {
        //    init: function (id) {
        //        options3.ajax.url = `/admin/referidos/${id}/historial/get`.proto().parseURL();
        //        if (historyDatatable != null) {
        //            historyDatatable.destroy();
        //        }
        //        historyDatatable = $(".history-datatable").DataTable(options3);
        //    },
        //    reload: function () {
        //        historyDatatable.ajax.reload();
        //    },
        //    destroy: function () {
        //        historyDatatable.destroy();
        //        $(".history-datatable").empty();
        //        historyDatatable = null;
        //    }
        //},
        history: {
            init: function (sessionId, studentId) {
                options3.ajax.url = `/admin/referidos/${sessionId}/${studentId}/history/get`.proto().parseURL();
                if (historyDatatable != null) {
                    historyDatatable.destroy();
                }
                else {
                    historyDatatable = $(".history-datatable").DataTable(options3);
                    this.initEvents();
                }
            },
            initEvents: function () {
                historyDatatable.on("click", ".btn-detail2", function () {
                    var id = $(this).data("id");
                    form.history.detail(id);
                });  
            },
            reload: function () {
                historyDatatable.ajax.reload();
            },
            destroy: function () {
                historyDatatable.destroy();
                $(".history-datatable").empty();
                historyDatatable = null;
            }
        }
    };

    var select2 = {
        init: function () {
            this.terms.init();
            this.careers.init();
        },
        terms: {
            init: function () {
                $.ajax({
                    url: "/api/periodos/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-terms").select2({
                        data: result.items,
                        placeholder: "Período",
                        minimumResultsForSearch: -1
                    });
                    if (result.selected) {
                        $("#term_filter").val(result.selected).trigger("change");
                    }
                    $("#term_filter").on("change", function () {
                        datatable.init();
                    });
                    $("#term_filter").trigger("change");
                });
            }
        },
        careers: {
            init: function () {
                $.ajax({
                    url: "/api/carreras/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-careers").select2({
                        data: result.items,
                        placeholder: "Carrera",
                    });
                    $("#career_filter").on("change", function () {
                        select2.tutors.init($(this).val());
                    });
                    $("#career_filter").trigger("change");
                });
            }
        },
        tutors: {
            init: function (careerId) {
                $(".select2-tutors").empty();
                $.ajax({
                    url: `/api/tutores/get?careerId=${careerId}`.proto().parseURL()
                }).done(function (result) {
                    result.items.unshift({ id: "Todos", text: "Todos" });
                    $(".select2-tutors").select2({
                        data: result.items,
                        placeholder: "Tutor",
                    });
                    $("#tutor_filter").on("change", function () {
                        datatable.init();
                    });
                    $("#tutor_filter").trigger("change");
                });
            }
        }
    };

    var form = {
        detail: {
            show: function (sessionId, studentId) {
                mApp.blockPage();
                $.ajax({
                    url: `/admin/referidos/${sessionId}/${studentId}/get`.proto().parseURL()
                })
                    .always(function () {
                        mApp.unblockPage();
                    })
                    .done(function (result) {
                    var formElements = $("#detail-form").get(0).elements;
                    formElements["TutoringStudent"].value = result.tutoringStudent;
                    formElements["Observation"].value = result.observation;
                    $("#detail-modal").one("shown.bs.modal", function () {
                        datatable.problems.init(sessionId);
                    });
                    $("#detail-modal").modal("show");
                }).fail(function (error) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                });
            }
        },
        //history: {
        //    show: function (studentId) {
        //        $("#history-modal").one("shown.bs.modal", function () {
        //            datatable.history.init(studentId);
        //        });
        //        $("#history-modal").modal("show");
        //    }
        //}
        history: {
            show: function (sessionId, studentId) {
                $("#history-modal").one("shown.bs.modal", function () {
                    datatable.history.init(sessionId, studentId);
                });
                $("#history-modal").modal("show");
            },
            detail: function (id) {
                location.href = `/admin/referidos/${id}/history/detail`.proto().parseURL();
            }
        }
    }

    var events = {
        init: function () {
            $("#history-modal").on("hidden.bs.modal", function () {
                datatable.history.destroy();
            });
        }
    };

    return {
        init: function () {
            search.init();
            select2.init();
            events.init();
        }
    }
}();

$(function () {
    TutoringStudent.init();
});