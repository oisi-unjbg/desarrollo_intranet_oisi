var TutorStats = function () {
    var termId = $("#TermId").val();
    var careerId = $("#CareerId").val();
    var tutorId = $("#Id").val();
    var datatable = {
        init: function () {
            this.tutorinStudentStats.init();
            this.problemStats.init();
            this.officeStats.init();
            this.referalSessions.init();
        },
        tutorinStudentStats: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `${location.pathname}/tutorados/datatable/get`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.search = $("#search-op1").val();
                    }
                },
                pageLength: 20,
                orderable: [],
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
                columns: [
                    { title: "Código", data: "userName" },
                    { title: "Tutorado", data: "name" },
                    { title: "Sesiones Grupales", className: "text-center", data: "multipleSessions" },
                    { title: "Sesiones Individuales", className: "text-center", data: "singleSessions" },
                    { title: "Referidos", className: "text-center", data: "referred" },
                    { title: "Atendidos", className: "text-center", data: "attended" }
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
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#tutoringStudentStats-data-table").DataTable(this.options);
            }
        },
        problemStats: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `${location.pathname}/problemas/datatable/get`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.category = $("#category-filter").val();
                        data.search = $("#search-op2").val();
                    }
                },
                pageLength: 20,
                orderable: [],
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
                columns: [
                    { title: "Categoría", data: "category" },
                    { title: "Código", data: "code" },
                    { title: "Descripción", data: "description" },
                    { title: "Veces Identificado", className: "text-center", data: "count" }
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
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#problemStats-data-table").DataTable(this.options);
            }
        },
        officeStats: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `${location.pathname}/oficina/datatable/get`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                    }
                },
                pageLength: 20,
                orderable: [],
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
                columns: [
                    { title: "Oficina", data: "supportOffice" },
                    { title: "Referidos", className: "text-center", data: "referred" },
                    { title: "Atendidos", className: "text-center", data: "attended" },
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
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#officeStats-data-table").DataTable(this.options);
                this.events();
            },
            events: function () {
                $("#officeStats-data-table").on('click', '.btn-detail', function () {
                    var id = $(this).data("id");
                    window.open(`/coordinador/estadisticas/periodo/${termId}/oficina/${id}/tutorados?tutorId=${tutorId}`.proto().parseURL(), "_blank");
                });
            }

        },
        referalSessions: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `${location.pathname}/referidos/datatable/get`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                    }
                },
                pageLength: 20,
                orderable: [],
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
                            tmp += `<button data-id="${row.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail">`;
                            tmp += `<span><i class="la la-eye"></i><span>Ver Detalle</span></span></button> `;
                            return tmp;
                        }
                    }
                ]
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#referalSessions-data-table").DataTable(this.options);
                this.events();
            },
            events: function () {
                $("#referalSessions-data-table").on('click', '.btn-detail', function () {
                    var id = $(this).data("id");
                    form.detail.load(id);
                });
            }

        },
        studentSessionProblem: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/coordinador/estadisticas/sesion-tutoria/problemas/datatable/get`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.tutoringSessionId = $("#detail-form input[name=TutoringSessionId]").val();
                    }
                },
                pageLength: 20,
                orderable: [],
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
            },
            reload: function () {
                if (this.object == null) {
                    this.object = $("#studentSessionProblem-data-table").DataTable(this.options);
                } else {
                    this.object.ajax.reload();
                }

            },
        }
    }

    var form = {
        detail: {
            load: function (tutoringSessionStudentId) {
                mApp.blockPage();
                $.ajax({
                    url: `/coordinador/estadisticas/tutorado-referido/${tutoringSessionStudentId}/get`.proto().parseURL()
                })
                    .always(function () {
                        mApp.unblockPage();
                    })
                    .done(function (result) {
                        var formElements = $("#detail-form").get(0).elements;
                        formElements["TutoringSessionId"].value = result.tutoringSessionId;
                        formElements["TutorStudent"].value = result.tutor;
                        formElements["TutoringStudent"].value = result.name;
                        formElements["DniStudent"].value = result.dni;
                        formElements["UserStudent"].value = result.userName;
                        formElements["CareerStudent"].value = result.career;
                        formElements["SessionDateStudent"].value = result.session;
                        formElements["ReferredDateStudent"].value = result.datetime;
                        formElements["LocalizationStudent"].value = result.location;
                        formElements["ReferredToDateStudent"].value = result.supportOffice;
                        formElements["Observations"].value = result.observations;

                        datatable.studentSessionProblem.reload();

                        $("#detail-modal").modal("show");
                    })
                    .fail(function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    });
            }
        }
    };


    var select = {
        init: function () {
            this.categories.init();
        },
        categories: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $("#category-filter").select2();
            },
            events: function () {
                $("#category-filter").on("change", function () {

                    datatable.problemStats.reload();
                });
            }
        }
    }

    var search = {
        init: function () {
            $("#search-op2").doneTyping(function () {
                datatable.problemStats.reload();
            });
        }
    };

    return {
        init: function () {
            select.init();
            datatable.init();
            search.init();
        }
    }
}();

$(function () {
    TutorStats.init();
});
