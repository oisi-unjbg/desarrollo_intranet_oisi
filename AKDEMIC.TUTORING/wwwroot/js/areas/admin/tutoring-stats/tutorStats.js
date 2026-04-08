var TutorStats = function () {

    var studentStatsDatatable = null;
    var problemStatsDatatable = null;
    var officeStatsDatatable = null;
    var referredStatsDatatable = null;
    var problemsDatatable = null;

    var options = {
        dom: 'Bfrtip',
        buttons: [
            {
                extend: "csv",
                className: "btn m-btn m-btn--icon",
                text: "<i class='la la-quote-right'></i><span>CSV</span>",
                titleAttr: "CSV",
                footer: true
            },
            {
                extend: "excel",
                className: "btn m-btn m-btn--icon",
                text: "<i class='la la-file-excel-o'></i><span>Excel</span>",
                titleAttr: "Excel",
                footer: true
            }
        ],
        responsive: true,
        processing: true,
        serverSide: true,
        searching: false,
        info: false,
        paging: false,
        ajax: {
            url: `${location.pathname}/get`.proto().parseURL(),
            dataSrc: "",
            data: function (d) {
                delete d.columns;
                d.search = $("#search-op1").val();
            }
        },
        columns: [
            { title: "Código", data: "userName" },
            { title: "Tutorado", data: "name" },
            { title: "Sesiones Grupales", className: "text-center", data: "multipleSessions" },
            { title: "Sesiones Individuales", className: "text-center", data: "singleSessions" },
            { title: "Referidos", className: "text-center",data: "referred" },
            { title: "Atendidos", className: "text-center",data: "attended" }
        ],
        footerCallback: function (row, data, start, end, display) {
            var api = this.api(), data;

            // converting to interger to find total
            var intVal = function (i) {
                return typeof i === 'string' ?
                    i.replace(/[\$,]/g, '') * 1 :
                    typeof i === 'number' ?
                    i : 0;
            };

            var sessionGroup = api
                        .column(2)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);

            var sessionIndi = api
                        .column(3)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);

            var referred = api
                        .column(4)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);

            var attendance = api
                        .column(5)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);

            $(api.column(2).footer()).html(sessionGroup);
            $(api.column(3).footer()).html(sessionIndi);
            $(api.column(4).footer()).html(referred);
            $(api.column(5).footer()).html(attendance);
        }
    };

    var options2 = {
        dom: 'Bfrtip',
        buttons: [
            {
                extend: "csv",
                className: "btn m-btn m-btn--icon",
                text: "<i class='la la-quote-right'></i><span>CSV</span>",
                titleAttr: "CSV",
                footer: true
            },
            {
                extend: "excel",
                className: "btn m-btn m-btn--icon",
                text: "<i class='la la-file-excel-o'></i><span>Excel</span>",
                titleAttr: "Excel",
                footer: true
            }
        ],
        responsive: true,
        processing: true,
        serverSide: true,
        searching: false,
        paging: false,
        info: false,
        ajax: {
            url: `${location.pathname}/problemas/get`.proto().parseURL(),
            dataSrc: "",
            data: function (d) {
                delete d.columns;
                d.category = $("#category-filter").val();
                d.search = $("#search-op2").val();
            }
        },
        columns: [
            { title: "Categoría", data: "category" },
            { title: "Código", data: "code" },
            { title: "Descripción", data: "description" },
            { title: "Veces Identificado", className: "text-center",data: "count" }
        ],
        footerCallback: function (row, data, start, end, display) {
            var api = this.api(), data;

            // converting to interger to find total
            var intVal = function (i) {
                return typeof i === 'string' ?
                    i.replace(/[\$,]/g, '') * 1 :
                    typeof i === 'number' ?
                    i : 0;
            };

            var indeti = api
                        .column(3)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);

            
            $(api.column(3).footer()).html(indeti);
        }
    };

    var options3 = {
        responsive: true,
        processing: false,
        serverSide: false,
        dom: 'Bfrtip',
        buttons: [
            {
                extend: "csv",
                exportOptions: {
                    columns: [0, 1, 2]
                },
                className: "btn m-btn m-btn--icon",
                text: "<i class='la la-quote-right'></i><span>CSV</span>",
                titleAttr: "CSV",
                footer: true
            },
            {
                extend: "excel",
                exportOptions: {
                    columns: [0, 1, 2]
                },
                className: "btn m-btn m-btn--icon",
                text: "<i class='la la-file-excel-o'></i><span>Excel</span>",
                titleAttr: "Excel",
                footer: true
            },
            {
                extend: "pdf",
                exportOptions: {
                    columns: [0, 1, 2]
                },
                className: "btn m-btn m-btn--icon",
                text: "<i class='la la-file-pdf-o'></i><span>PDF</span>",
                titleAttr: "PDF",
                footer: true
            }
        ],
        ajax: {
            url: `${location.pathname}/oficina/get`.proto().parseURL(),
            dataSrc: ""
        },
        columns: [
            { title: "Oficina", data: "supportOffice" },
            { title: "Referidos", className: "text-center",data: "referred" },
            { title: "Atendidos", className: "text-center",data: "attended" },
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
        ],
        footerCallback: function (row, data, start, end, display) {
            var api = this.api(), data;

            // converting to interger to find total
            var intVal = function (i) {
                return typeof i === 'string' ?
                    i.replace(/[\$,]/g, '') * 1 :
                    typeof i === 'number' ?
                    i : 0;
            };

            var referred = api
                        .column(1)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);

            var attendance = api
                        .column(2)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);


            $(api.column(1).footer()).html(referred);
            $(api.column(2).footer()).html(attendance);
        }
    };

    var options4 = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: `${location.pathname}/referidos/get`.proto().parseURL()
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
            //{ title: "Sede", data: "campus" },
            { title: "Carrera", data: "career" },
            //{ title: "Período de Ingreso", data: "admissionTerm" },
            { title: "Horario de Sesión", data: "session" },
            //{ title: "Aula", data: "location" },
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
                    return tmp;
                }
            }
        ]
    };
    var options22 = {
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
        student: {
            init: function () {
                if (studentStatsDatatable === null) {
                    studentStatsDatatable = $(".student-stats-datatable").DataTable(options);
                }
                else {
                    studentStatsDatatable.ajax.reload();
                }
                printPdf.studentStats.init();
            }
        },
        problem: {
            init: function () {
                if (problemStatsDatatable === null) {
                    problemStatsDatatable = $(".problem-stats-datatable").DataTable(options2);
                }
                else {
                    problemStatsDatatable.ajax.reload();
                }
                printPdf.problemStats.init();
            }
        },
        office: {
            init: function () {
                if (officeStatsDatatable === null) {
                    officeStatsDatatable = $(".office-stats-datatable").DataTable(options3);
                    this.initEvents();
                }
                else {
                    officeStatsDatatable.ajax.reload();
                }
            },
            initEvents: function () {
                officeStatsDatatable.on("click", ".btn-detail", function () {
                    var id = $(this).data("id");
                    window.open(`/admin/estadisticas/periodo/${$("#TermId").val()}/oficina/${id}/tutorados?careerId=${$("#CareerId").val()}&tutorId=${$("#Id").val()}`.proto().parseURL(), "_blank");
                });
            }
        },
        referred: {
            init: function () {
                if (referredStatsDatatable === null) {
                    referredStatsDatatable = $(".referred-datatable").DataTable(options4);
                    this.initEvents();
                }
                else {
                    referredStatsDatatable.ajax.reload();
                }
            },
            initEvents: function () {
                referredStatsDatatable.on("click", ".btn-detail-refe", function () {
                    let seid = $(this).data("seid");
                    let stid = $(this).data("stid");
                    form.detail.load(seid, stid);
                });
            }
        },
        problems: {
            init: function (id) {
                options22.ajax.url = `/admin/estadisticas/${id}/problemas/get`.proto().parseURL();
                if (problemsDatatable != null) {
                    problemsDatatable.destroy();
                }


                problemsDatatable = $(".problems-datatable").DataTable(options22);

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
            load: function (seid, stid) {
                mApp.blockPage();
                $.ajax({
                    url: `/admin/estadisticas/tutorado-referido/${seid}/get/${stid}`.proto().parseURL()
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
        }
    };

    var events = {
        init: function () {
            $("#detail-modal").on("hidden.bs.modal", function () {
                datatable.problems.destroy();
            });
        }
    };
    var select2 = {
        init: function () {
            this.categories.init();
        },
        categories: {
            init: function () {
                $(".select2-categories")
                    .select2({
                        minimumResultsForSearch: -1
                    });
                $("#category-filter").on("change", function () {

                    datatable.problem.init();
                }).trigger("change");
            }
        }
    }

    var printPdf = {
        problemStats: {
            init: function (termId) {
                $("#pdfProblemTutorStats").attr('href', `${location.pathname}/pdf-problem-tutor-stats`);
            }
        },
        studentStats: {
            init: function () {
                $("#pdfStudentStatsStats").attr('href', `${location.pathname}/pdf-student-tutor-stats`);
            }
        }
    }

    var search = {
        init: function () {
            $("#search-op1").doneTyping(function () {
                datatable.student.init();
            });

            $("#search-op2").doneTyping(function () {
                datatable.problem.init();
            });
        }
    };

    return {
        init: function () {
            events.init();
            select2.init();
            datatable.student.init();
            datatable.problem.init();
            datatable.office.init();
            datatable.referred.init();
            search.init();
        }
    }
}();

$(function () {
    TutorStats.init();
});