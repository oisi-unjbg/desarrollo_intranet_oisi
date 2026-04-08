var TutoringAttendance = function () {

    var attendanceDatatable = null;
    var problemsDatatable = null;

    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        order: [0, 'asc'],
        ajax: {
            url: "/tutor/atenciones/get".proto().parseURL(),
            data: function (d) {
                d.termId = $("#select_term").val();
                d.search = $("#search").val().toUpperCase();
                delete d.columns;
            }
        },
        columns: [
            { title: "Nombre", data: "tutoringStudent.student.user.fullName" },
            { title: "DNI", data: "tutoringStudent.student.user.dni" },
            { title: "Usuario", data: "tutoringStudent.student.user.userName" },
            { title: "Oficina de Apoyo", data: "supportOffice.name" },
            { title: "Fecha", data: "parsedCreatedAt" },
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

    var datatable = {
        init: function () {
            if (attendanceDatatable === null) {
                attendanceDatatable = $(".attendance-datatable").DataTable(options);
                this.initEvents();
            }
            else {
                attendanceDatatable.ajax.reload();
            }
        },
        initEvents: function () {
            attendanceDatatable.on("click", ".btn-detail", function () {
                let id = $(this).data("id");
                form.detail.load(id);
            });
        },
        problems: {
            init: function (id) {
                options2.ajax.url = `/tutor/atenciones/${id}/problemas/get`.proto().parseURL();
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
            }
        }
    };

    var form = {
        detail: {
            load: function (id) {
                mApp.blockPage();
                $.ajax({
                    url: `/tutor/atenciones/${id}/get`.proto().parseURL()
                })
                .always(function () {
                    mApp.unblockPage();
                })
                .done(function (result) {
                    var formElements = $("#detail-form").get(0).elements;
                    formElements["Id"].value = id;
                    formElements["TutoringStudent"].value = result.tutoringStudent;
                    formElements["Observation"].value = result.observation;

                    $("#SupportOfficeId").val(result.supportOfficeId).trigger("change");
                    $("#detail-modal").one("shown.bs.modal", function () {
                        datatable.problems.init(id);
                    });
                    $("#detail-modal").modal("show");
                })
                .fail(function () {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                });
            }
        }
    };
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.init();
            });
        }
    };

    var select = {
        init: function () {
            this.term.init();
            this.supportOffices.init();
        },
        term: {
            init: function () {
                $.ajax({
                    url: "/api/periodos/get".proto().parseURL()
                }).done(function (result) {
                    $("#select_term").select2({
                        data: result.items
                    });
                    if (result.selected !== null) $("#select_term").val(result.selected).trigger("change.select2");
                    $("#select_term").on("change", function () {
                        datatable.init();
                    }).trigger("change");
                });
            }
        },
        supportOffices: {
            init: function () {
                $.ajax({
                    url: "/api/oficinas-de-apoyo/get".proto().parseURL()
                }).done(function (result) {
                    $("#SupportOfficeId").select2({
                        data: result.items,
                        dropdownParent: $("#detail-modal .modal-body")
                    });
                });
            }
        }
    }
    var events = {
        init: function () {
            $("#detail-modal").on("hidden.bs.modal", function () {
                datatable.problems.destroy();
            });
        }
    };

    return {
        init: function () {
            search.init();
            events.init();
            select.init();
            //datatable.init();
        }
    };
}();

$(function () {
    TutoringAttendance.init();
});