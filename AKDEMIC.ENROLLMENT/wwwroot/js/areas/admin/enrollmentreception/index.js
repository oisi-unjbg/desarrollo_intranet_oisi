var InitApp = function () {

    var datatable = {
        students: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: "/admin/recepcion-ficha/get".proto().parseURL(),
                data: function (data) {
                    delete data.columns;
                    data.search = $("#search").val();
                    data.faculty = $("#faculty_select").val();
                    data.career = $("#career_select").val();
                    data.confirmed = $("#confirm_select").val();
                    data.received = $("#received_select").val();
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        data: "code",
                        title: "Código"
                    },
                    {
                        data: "name",
                        title: "Estudiante"
                    },
                    {
                        data: "career",
                        title: "Escuela Profesional"
                    },
                    {
                        data: "faculty",
                        title: "Facultad"
                    },
                    {
                        data: "academicYear",
                        title: "Ciclo",
                        className: "text-center",
                    },
                    {
                        data: "credits",
                        title: "Créditos",
                        className: "text-center",
                        orderable: false
                    },
                    {
                        data: "isConfirmed",
                        title: "Confirmado",
                        className: "text-center",
                        orderable: false,
                        render: function (data) {
                            if (data) {
                                return `<span class="m-badge m-badge--success m-badge--wide">Si</span>`;
                            } else {
                                return `<span class="m-badge m-badge--danger m-badge--wide">No</span>`;
                            }
                        }
                    },
                    {
                        data: "isReceived",
                        title: "Recibido",
                        className: "text-center",
                        orderable: false,
                        render: function (data) {
                            if (data) {
                                return `<span class="m-badge m-badge--success m-badge--wide">Si</span>`;
                            } else {
                                return `<span class="m-badge m-badge--danger m-badge--wide">No</span>`;
                            }
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (data) {
                            //var edit = `/admin/matricula/alumno/editar/${row.id}`.proto().parseURL();
                            //var report = `/admin/matricula/reporte/${row.id}/${$("#select_term").val()}`.proto().parseURL();

                            //return `<a href="${edit}" class="btn btn-primary btn-sm m-btn m-btn--icon"><span><i class="la la-edit"></i><span> Editar </span></span></a>` +
                            //    ` <a href="${report}" class="btn btn-secondary btn-sm m-btn m-btn--icon report"><span><i class="la la-pdf"></i><span> Reporte </span></span></a>`;

                            if (data.isConfirmed && !data.isReceived) {
                                return `<button data-id=${data.id} class="btn btn-primary btn-sm m-btn m-btn--icon btn-receive"><span><i class="la la-check"></i><span> Recibido </span></span></a>`;
                            }
                            return "---";

                        }
                    }
                ]
            }),
            init: function () {
                datatable.students.object = $("#data-table").DataTable(datatable.students.options);

                $("#data-table")
                    .on("click", ".btn-receive", function () {
                        var id = $(this).data("id");
                        swal({
                            title: "Recibir ficha de matrícula",
                            text: "Una vez recepcionada el estudiante no podrá modificar su matrícula.",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Si",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            cancelButtonText: "Cancelar"
                        }).then(function (result) {
                            if (result.value) {
                                $.ajax({
                                    url: "/admin/recepcion-ficha/recibir".proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        id: id
                                    },
                                    success: function () {
                                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                                        datatable.students.reload();
                                    },
                                    error: function () {
                                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                    }
                                });
                            }
                        });
                    });
            },
            reload: function () {
                datatable.students.object.ajax.reload();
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

                    select.faculty.events();
                });
            },
            events: function () {
                $("#faculty_select").on("change", function () {
                    var facultyId = $("#faculty_select").val();

                    if (facultyId === _app.constants.guid.empty) {
                        $("#career_select").empty();
                        $("#career_select").select2({
                            placeholder: "Seleccione una escuela",
                            disabled: true
                        });
                    } else {
                        select.career.load($("#faculty_select").val());
                    }

                    datatable.students.reload();
                });
            }
        },
        career: {
            init: function () {
                $("#career_select").select2({
                    placeholder: "Seleccione una escuela"
                });
                select.career.events();
            },
            load: function (faculty) {

                $("#career_select").empty();

                $.ajax({
                    url: `/facultades/${faculty}/carreras/get`.proto().parseURL()
                }).done(function (data) {

                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $("#career_select").select2({
                        placeholder: "Seleccione una escuela",
                        data: data.items,
                        minimumResultsForSearch: 10,
                        disabled: false
                    });
                });
            },
            events: function () {
                $("#career_select").on("change", function () {
                    datatable.students.reload();
                });
            }
        },
        confirm: {
            init: function () {
                $("#confirm_select").select2({
                    placeholder: "Seleccione una opción",
                    minimumResultsForSearch: -1,
                });

                $("#confirm_select").on("change", function () {
                    datatable.students.reload();
                });
            }
        },
        received: {
            init: function () {
                $("#received_select").select2({
                    placeholder: "Seleccione una opción",
                    minimumResultsForSearch: -1,
                });

                $("#received_select").on("change", function () {
                    datatable.students.reload();
                });
            }
        },
        init: function () {
            select.faculty.init();
            select.career.init();
            select.confirm.init();
            select.received.init();
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.students.reload();
            });
        }
    };

    var events = {
        init: function () {
            $("#btn-reception").click(function () {
                swal({
                    title: "Validar recepción de la ficha",
                    text: "Se invalidarán todas las matrículas que no hayan sido recepcionadas en el sistema. ¿Desea continuar?",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Confirmar",
                    confirmButtonClass: "btn btn-success m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {
                        mApp.block(".m-portlet");

                        $.ajax({
                            url: "/admin/recepcion-ficha/validar-matriculas".proto().parseURL(),
                            type: "POST"
                        }).done(function () {
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        }).fail(function (error) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }).always(function () {
                            mApp.unblock(".m-portlet");
                        });
                    }
                });
            });
        }
    }

    return {
        init: function () {
            select.init();
            search.init();
            datatable.students.init();

            events.init();
        }
    };
}();

$(function () {
    InitApp.init();
});