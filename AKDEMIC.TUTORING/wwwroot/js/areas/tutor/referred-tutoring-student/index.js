var TutoringStudent = function () {

    var studentsDatatable = null;
    var problemsDatatable = null;
    var historyDatatable = null;

    var options = {
        dom: 'Bfrtip',
        buttons: [
            {
                extend: "csv",
                exportOptions: {
                    columns: [1, 2, 3, 4, 5, 6, 7]
                },
                className: "btn m-btn m-btn--icon",
                text: "<i class='la la-quote-right'></i><span>CSV</span>",
                titleAttr: "CSV"
            },
            {
                extend: "excel",
                exportOptions: {
                    columns: [1, 2, 3, 4, 5, 6, 7]
                },
                className: "btn m-btn m-btn--icon",
                text: "<i class='la la-file-excel-o'></i><span>Excel</span>",
                titleAttr: "Excel"
            },
            {
                extend: "pdf",
                exportOptions: {
                    columns: [1, 2, 3, 4, 5, 6, 7]
                },
                className: "btn m-btn m-btn--icon",
                text: "<i class='la la-file-pdf-o'></i><span>PDF</span>",
                titleAttr: "PDF"
            }
        ],
        responsive: true,
        processing: true,
        serverSide: true,
        bFilter: false,
        order: [[6, 'desc']],
        ajax: {
            url: "/tutor/referidos/get".proto().parseURL(),
            data: function (d) {
                d.termId = $("#term_filter").val();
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
            { title: "Sede", data: "campus" },
            { title: "Carrera", data: "career" },
            //{ title: "Período de Ingreso", data: "admissionTerm" },
            { title: "Horario de Sesión", data: "session" },
            { title: "Aula", data: "location",  orderable: false },
            { title: "Referido el", data: "datetime", orderable: false },
            { title: "Referido a", data: "supportOffice", orderable: false },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<button data-seid="${row.sectionId}" data-stid="${row.studentId}" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail-refe">`;
                    tmp += `<span><i class="la la-eye"></i><span>Ver Detalle</span></span></button> `;
                    tmp += `<button data-seid="${row.sectionId}" data-stid="${row.studentId}" class="btn btn-brand btn-sm m-btn m-btn--icon btn-history-refe">`;
                    tmp += `<span><i class="la la-list"></i><span>Historial</span></span></button> `;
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

    var options3 = {
        responsive: true,
        processing: true,
        serverSide: true,
        order: [[4, 'desc']],
        ajax: {
            url: ""
        },
        columns: [
            { title: "Referido por", data: "nameAttend" },
            { title: "Horario de Sesión", data: "session" },
            { title: "Observación", data: "observation" },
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
            studentsDatatable.on("click", ".btn-send", function () {
                var id = $(this).data("id");
                form.send.show(id);
            });
            studentsDatatable.on("click", ".btn-detail-refe", function () {
                let seid = $(this).data("seid");
                let stid = $(this).data("stid");
                form.detail.load(seid, stid);
            });

            studentsDatatable.on("click", ".btn-history-refe", function () {
                let seid = $(this).data("seid");
                let stid = $(this).data("stid");
                form.history.show(seid, stid);
            });
        },
        problems: {
            init: function (id) {
                options2.ajax.url = `/tutor/referidos/${id}/problemas/get`.proto().parseURL();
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
        },
        history: {
            init: function (seid, stid) {
                options3.ajax.url = `/tutor/referidos/${seid}/${stid}/history/get`.proto().parseURL();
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


    var form = {
        detail: {
            load: function (seid, stid) {
                mApp.blockPage();
                $.ajax({
                    url: `/tutor/referidos/tutorado-referido/${seid}/get/${stid}`.proto().parseURL()
                })
                    .always(function () {
                        mApp.unblockPage();
                    })
                    .done(function (result) {
                        var studentId = result.data[0].studentId;
                        var supportOfficeId = result.data[0].supportOfficeId;
                        var sectionId = result.data[0].sectionId;
                        var formElements = $("#detail-form").get(0).elements;
                        //formElements["Id"].value = id;
                        formElements["TutorStudent"].value = result.data[0].tutor;
                        formElements["TutoringStudent"].value = result.data[0].name;
                        formElements["DniStudent"].value = result.data[0].dni;
                        formElements["UserStudent"].value = result.data[0].userName;
                        formElements["CareerStudent"].value = result.data[0].career;
                        formElements["SessionDateStudent"].value = result.data[0].session;
                        formElements["ReferredDateStudent"].value = result.data[0].datetime;
                        formElements["LocalizationStudent"].value = result.data[0].location;
                        formElements["ReferredToDateStudent"].value = result.data[0].supportOffice;
                        formElements["Observations"].value = result.data[0].observations;
                        $("#detail-modal").one("shown.bs.modal", function () {
                            datatable.problems.init(sectionId);
                        });
                        $("#detail-modal").modal("show");
                    })
                    .fail(function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    });
            }
        },

        history: {
            show: function (seid, stid) {
                $("#history-modal").one("shown.bs.modal", function () {
                    datatable.history.init(seid, stid);
                });
                $("#history-modal").modal("show");
            },
            detail: function (id) {
                location.href = `/tutor/referidos/${id}/history/detail`.proto().parseURL();
            }
        },
    };

    var select2 = {
        init: function () {
            this.terms.init();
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
        }
    };
    var events = {
        init: function () {
            $("#detail-modal").on("hidden.bs.modal", function () {
                datatable.problems.destroy();
            });
            $("#history-modal").on("hidden.bs.modal", function () {
                datatable.history.destroy();
            });
        }
    };
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.init();
            });
        }
    };
    return {
        init: function () {
            search.init();
            events.init();
            select2.init();
        }
    }
}();

$(function () {
    TutoringStudent.init();
});