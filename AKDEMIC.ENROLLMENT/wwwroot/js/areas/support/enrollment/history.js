var InitApp2 = function () {

    var datatable = {
        courses: {
            object: null,
            options: {
                info: false,
                responsive: true,
                processing: true,
                serverSide: false,
                filter: true,
                lengthChange: false,
                paging: false,
                ordering: false,
                orderMulti: false,
                ajax: {
                    url: `/soporte/matricula/detalle/${$("#studentId").val()}/historial/cursos`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON"
                },
                orderable: [],
                columns: [
                    {
                        title: "Ciclo",
                        data: "year"
                    },
                    {
                        title: "Cod",
                        data: "code"
                    },
                    {
                        title: "Curso",
                        data: "course"
                    },
                    {
                        title: "Cred.",
                        data: "credits"
                    },
                    {
                        title: "N° vec.",
                        data: null,
                        render: function (data) {
                            return data.tries === 0 ? " - " : data.tries;
                        }
                    },
                    {
                        title: "Nota",
                        data: null,
                        render: function (data) {
                            if (data.validated) {
                                if (data.grade <= 0)
                                    return `<a href="#" data-id="${data.id}" class="show-equiv"><span class="m--font-info"> CE </span></a>`;
                                else
                                    return `<a href="#" data-id="${data.id}" class="show-equiv"><span class="m--font-info"> ${data.grade} </span></a>`;
                            }

                            return data.tries === 0 ? " - " : (data.grade < 11 ? `<span style="color: red;">${data.grade}</span>` : data.grade);
                        }
                    },
                    {
                        title: "Semestre",
                        data: null,
                        render: function (data) {
                            return data.tries === 0 ? " - " : data.term;
                        }
                    },
                    {
                        data: null,
                        render: function (data) {
                            var tpm = "";
                            if (!data.validated && data.grade < 11 && !data.available) {
                                tpm += `<button data-id='${data.id}' class="btn btn-validate btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only" title="Verificar"><i class="la la-eye"></i></button>`;
                            }
                            return tpm;
                        }
                    }
                ],
                rowGroup: {
                    dataSrc: "yearName"
                },
                columnDefs: [
                    {
                        visible: false,
                        targets: 0
                    }
                ],
                rowCallback: function (row, data) {
                    if (data.available) {
                        $(row).addClass('m--bg-success');
                    }
                }
            },
            init: function () {
                this.object = $("#curriculum_table").DataTable(this.options);

                $("#curriculum_table").on("click", ".show-equiv", function () {
                    var id = $(this).data("id");

                    $.ajax({
                        url: `/soporte/matricula/detalle/${$("#studentId").val()}/historial/equivalencia`.proto().parseURL(),
                        type: "GET",
                        data: {
                            courseId: id
                        },
                        success: function (data) {
                            $("#equivalence-data").html(data);
                            $("#equivalence-modal").modal("show");
                        },
                        error: function () {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }
                    });
                });

                $("#curriculum_table").on("click", ".btn-validate", function () {
                    var courseId = $(this).data("id");

                    mApp.block("#history-info");
                    $.ajax({
                        url: `/soporte/matricula/detalle/${$("#studentId").val()}/historial/validar`.proto().parseURL(),
                        type: "GET",
                        data: {
                            courseId: courseId
                        }
                    })
                        .done(function (data) {
                            console.log(data);
                            swal({
                                title: "Validación",
                                text: data,
                                type: "success",
                                confirmButtonText: "Entendido",
                            });
                        })
                        .fail(function (data) {
                            console.log(data);
                            swal({
                                title: "Validación",
                                text: data.responseText,
                                type: "error",
                                confirmButtonText: "Entendido",
                            });
                        })
                        .always(function () {
                            mApp.unblock("#history-info");
                        });
                });
            }
        },
        elective: {
            object: null,
            options: {
                info: false,
                responsive: true,
                processing: true,
                serverSide: false,
                filter: false,
                lengthChange: false,
                paging: false,
                ordering: false,
                orderMulti: false,
                columnDefs: [
                    { "orderable": false, "targets": [] }
                ],
                ajax: {
                    url: `/soporte/matricula/detalle/${$("#studentId").val()
                        }/historial/electivos`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON"
                },
                orderable: [],
                columns: [
                    {
                        title: "Ciclo",
                        data: "year"
                    },
                    {
                        title: "Cod",
                        data: "code"
                    },
                    {
                        title: "Curso",
                        data: "course"
                    },
                    {
                        title: "Cred.",
                        data: "credits"
                    },
                    {
                        title: "N° vec.",
                        data: null,
                        render: function (data) {
                            return data.tries === 0 ? " - " : data.tries;
                        }
                    },
                    {
                        title: "Nota",
                        data: null,
                        render: function (data) {
                            return data.tries === 0 ? " - " : (data.grade < 11 ? `<span style = "color: red;"> ${data.grade}</span> ` : data.grade);
                        }
                    },
                    {
                        title: "Semestre",
                        data: null,
                        render: function (data) {
                            return data.tries === 0 ? " - " : data.term;
                        }
                    },
                    //{
                    //    data: null,
                    //    render: function (row) {
                    //        var tpm = "";
                    //        if (row.evaluationReport == "" || row.evaluationReport == null) {
                    //            tpm = "-";
                    //        } else {
                    //            tpm = row.evaluationReport;
                    //        }

                    //        return tpm;
                    //    }
                    //},
                    //{
                    //    data: null,
                    //    render: function (row) {
                    //        var tpm = "";
                    //        if ($("#isCareerDirector").val() != "1") {
                    //            if (row.academicHistoryId != _app.constants.guid.empty) {
                    //                tpm += `< button data - course='${row.code}-${row.course}' data - id='${row.academicHistoryId}' class="btn btn-edit-evaluation-report btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only" > <i class="la la-edit"></i></button > `;
                    //            } else {
                    //                tpm += "-";
                    //            }
                    //        }

                    //        return tpm;
                    //    }
                    //}
                ]
            },
            init: function () {
                this.object = $("#elective_table").DataTable(this.options);

                $("#elective_table").on("click", ".btn-edit-evaluation-report", function () {
                    var id = $(this).data("id");
                    var course = $(this).data("course");
                    //pages.curriculumprogress.modal.evaluationReport.events.show(id, course);
                });
            }
        }
    };

    var events = {
        init: function () {
            $('#search').on('keyup', function () {
                console.log(this.value);
                datatable.courses.object.search(this.value).draw();
            });
        }
    }

    return {
        init: function () {
            datatable.courses.init();
            datatable.elective.init();
            events.init();
        }
    }
}();

$(function () {
    InitApp2.init();

    $("#history-link").click(function () {
        $("#m_ver_menu").hide();
    });

    $("#enrollment-link").click(function () {
        $("#m_ver_menu").show();
    });
});