var InitApp = function () {
    var datatable = {
        students: {
            object: null,
            options: {
                bInfo: true,
                columnDefs: [
                    { "orderable": false, "targets": [] }
                ],
                ajax: {
                    url: "/soporte/matricula/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.facultyId = $("#faculty_select").val();
                        data.careerId = $("#career_select").val();
                        data.academicYear = $("#cycle_select").val();
                        data.search = $("#search").val();
                    }
                },
                order: [[2, "asc"]],
                columns: [
                    {
                        title: "Escuela",
                        data: "career",
                        width: "250px"
                    },
                    {
                        title: "Código",
                        data: "code",
                        width: "50px"
                    },
                    {
                        title: "Estudiante",
                        data: "name"
                    },
                    {
                        title: "Plan",
                        data: "curriculum",
                        width: "30px"
                    },
                    {
                        title: "Ciclo",
                        data: "academicYear",
                        width: "30px"
                    },
                    {
                        title: "Matrícula",
                        data: null,
                        render: function (data) {
                            console.log(data);
                            if (data.enrolled) {
                                return `<label>Matriculado</label>`;
                            }

                            return `<label>Sin matricular</label>`;
                        }
                    },
                    {
                        title: "Turno",
                        data: null,
                        render: function (data) {
                            switch (data.turn) {
                                case 1: return `En línea`;
                                case 0: return `Presencial`;
                                case -1:
                                default:
                                    return `No generado`;
                            }
                        }
                    },

                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        width: "70px",
                        render: function (data) {
                            var url = `/soporte/matricula/detalle/${data.id}`.proto().parseURL();
                            return `<button class="btn btn-info m-btn btn-sm m-btn--icon m-btn--icon-only" data-object="${data.proto().encode()}" title="Detalle"><i class="la la-eye"></i></button>`
                                + ` <a href="${url}" class="btn btn-brand m-btn btn-sm m-btn--icon m-btn--icon-only" target="_blank" title="Ver matrícula"><i class="la la-external-link"></i></a>`;
                        }
                    }
                ]
            },
            init: function () {
                datatable.students.object = $("#students_table").DataTable(datatable.students.options);

                $("#students_table").on('click', '.btn-info', function (e) {
                    var object = $(this).data("object");
                    object = object.proto().decode();

                    $("#student-id").val(object.id);
                    datatable.observations.load();

                    $("#student-code").val(object.code);
                    $("#student-name").val(object.name);
                    $("#student-phone").val(object.phone);
                    $("#student-email").val(object.email);
                    $("#student-status").val(object.status);
                    $("#student-lastterm").val(object.lastTerm);

                    $("#student-career").val(object.career);
                    $("#student-curriculum").val(object.curriculum);
                    $("#student-year").val(object.academicYear);

                    switch (object.turn) {
                        case 1: $("#student-turn").val(`En línea`);
                            break;
                        case 0: $("#student-turn").val(`Presencial`);
                            break;
                        case -1:
                        default:
                            $("#student-turn").val("No generado");
                            break;
                    }

                    $("#student-creditslimit").val(object.availableCredits);

                    if (object.enrolled) {
                        $("#student-enrollment").val("Matriculado");
                        $("#student-enrolledcredits").val(object.enrolledCredits);
                        $("#student-enrolledcredits").removeClass("m--hide");
                    }
                    else {
                        $("#student-enrollment").val("Sin matricular");
                        $("#student-enrolledcredits").addClass("m--hide");
                    }

                    $("#information-modal").modal("show");
                });
            },
            load: function () {
                datatable.students.object.ajax.reload(null, false);
            }
        },
        observations: {
            object: null,
            options: {
                bInfo: false,
                paging: false,
                columnDefs: [
                    { "orderable": false, "targets": [] }
                ],
                ajax: {
                    url: "/soporte/matricula/observaciones/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.studentId = $("#student-id").val();
                    }
                },
                order: [[2, "desc"]],
                columns: [
                    {
                        title: "Observaciones",
                        data: "observation"
                    },
                    {
                        title: "Usuario",
                        data: "user"
                    },
                    {
                        title: "Fecha",
                        data: "date"
                    }
                ]
            },
            init: function () {
                this.object = $("#observations_table").DataTable(this.options);
            },
            load: function () {
                if (this.object == null) {
                    this.init();
                }
                else {
                    this.object.clear();
                    this.object.ajax.reload();
                }
            }
        }
    };

    var select = {
        faculty: {
            init: function () {
                $.ajax({
                    url: ("/facultades/get").proto().parseURL()
                }).done(function (data) {

                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $("#faculty_select").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });

                    select.career.events();
                    select.faculty.events();

                    //table.load(null, null);
                });
            },
            events: function () {
                $("#faculty_select").on("change", function () {
                    var facultyId = $("#faculty_select").val();

                    if (facultyId === _app.constants.guid.empty) {
                        datatable.students.load();

                        $("#career_select").empty();
                        $("#career_select").select2({
                            placeholder: "Seleccione una Escuela",
                            disabled: true
                        });
                    } else {
                        console.log(facultyId);
                        datatable.students.load();
                        select.career.load($("#faculty_select").val());
                    }
                });
            }
        },
        career: {
            init: function () {
                $("#career_select").select2({
                    placeholder: "Seleccione una Escuela"
                });
            },
            load: function (faculty) {
                $.ajax({
                    url: `/facultades/${faculty}/carreras/get`.proto().parseURL()
                }).done(function (data) {
                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $("#career_select").empty();
                    $("#career_select").select2({
                        placeholder: "Seleccione una Escuela",
                        data: data.items,
                        minimumResultsForSearch: 10,
                        disabled: false
                    });
                });
            },
            events: function () {
                $("#career_select").on("change", function () {
                    datatable.students.load();
                });
            }
        },
        type: {
            init: function () {
                $.ajax({
                    url: ("/alumno/tipos/v2/get").proto().parseURL()
                }).done(function (data) {
                    $("#type_select").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    select.type.events();
                });
            },
            events: function () {
                $("#type_select").on("change", function () {
                    datatable.students.load();
                });
            }
        },
        cycle: {
            init: function () {
                $("#cycle_select").select2({
                    minimumResultsForSearch: 10
                }).on("change", function () {
                    datatable.students.load();
                });
            }
        },
        init: function () {
            select.faculty.init();
            select.career.init();
            //select.type.init();
            select.cycle.init();
        }
    };

    var events = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.students.load();
            });
        }
    }

    var form = {
        edit: {
            object: $("#edit-form").validate({
                submitHandler: function (e) {
                    mApp.block("#information-modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.students.load();
                        form.edit.clear();
                    }).fail(function (error) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);

                        //if (error.responseText !== null && error.responseText !== "") $("#editAlertText").html(error.responseText);
                        //else $("#editAlertText").html(_app.constants.ajax.message.error);

                        //$("#editAlert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#information-modal .modal-content");
                    });
                }
            }),
            clear: function () {
                form.edit.object.resetForm();
            }
        }
    };

    return {
        init: function () {
            select.init();
            datatable.students.init();
            events.init();
        }
    };
}();

$(function () {
    InitApp.init();
});