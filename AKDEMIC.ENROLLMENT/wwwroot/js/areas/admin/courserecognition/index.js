var InitApp = function () {
    var datatable = {
        students: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: "/admin/convalidaciones/get".proto().parseURL(),
                data: function (data) {
                    delete data.columns;
                    data.faculty = $("#faculty_select").val();
                    data.career = $("#career_select").val();
                    data.admissionType = $("#admissiontype_select").val();
                    data.search = $("#search").val();
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Nombre completo",
                        data: "name"
                    },
                    {
                        title: "Facultad",
                        data: "faculty"
                    },
                    {
                        title: "Escuela Profesional",
                        data: "career"
                    },
                    {
                        title: "Plan",
                        data: "curriculum"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var url = `/admin/convalidaciones/convalidar/${data.id}`.proto().parseURL();
                            return `<a href="${url}" class="btn btn-primary btn-sm m-btn m-btn--icon"><span><i class='la la-list"'></i><span> Convalidación </span> </span></a>`;
                        }
                    }
                ]
            }),
            init: function () {
                datatable.students.object = $("#data_table").DataTable(datatable.students.options);

                $("#data_table").on('click', '.finalize', function () {
                    var data = $(this).data('id');

                    swal({
                        title: "¿Finalizar el proceso de traslado?",
                        text: "El estudiante pasará a ser un estudiante regular.",
                        type: "success",
                        showCancelButton: true,
                        confirmButtonText: "Si",
                        confirmButtonClass: "btn btn-success m-btn m-btn--custom",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            $.ajax({
                                url: ("/admin/alumnos-traslado/finalizar").proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: data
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

                $("#search").doneTyping(function () {
                    datatable.students.object.ajax.reload();
                });

            },
            reload: function () {
                datatable.students.object.ajax.reload();
            }
        },
        historic: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: "/admin/convalidaciones/historial/get".proto().parseURL(),
                data: function (data) {
                    delete data.columns;
                    data.search = $("#search2").val();
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Fecha",
                        data: "date"
                    },
                    {
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Nombre completo",
                        data: "name"
                    },
                    {
                        title: "Facultad",
                        data: "faculty"
                    },
                    {
                        title: "Escuela Profesional",
                        data: "career"
                    },
                    {
                        title: "Resolución",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            if (data.file == null || data.file == "") {
                                return `${data.resolution}`
                            }

                            var url = `/admin/convalidaciones/descargar/${data.id}`.proto().parseURL();
                            return `${data.resolution} <a href="${url}" target="_blank" class="m--font-danger"><i class="la la-file-text-o"></i></a>`;
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var url = `/admin/convalidaciones/detalle/${data.id}`.proto().parseURL();
                            var url2 = `/admin/convalidaciones/historial/editar/${data.id}`.proto().parseURL();
                            return `<a href="${url2}" class="btn btn-info btn-sm m-btn m-btn--icon"><span><i class='fa fa-edit'></i>&nbsp;<span> Editar </span></span></a>
                                    <a href="${url}" class="btn btn-primary btn-sm m-btn m-btn--icon"><span><i class='fa fa-eye'></i>&nbsp;<span> Detalle </span></span></a>`;
                        }
                    }
                ]
            }),
            init: function () {
                datatable.historic.object = $("#historic_table").DataTable(datatable.historic.options);

                $("#search2").doneTyping(function () {
                    datatable.historic.object.ajax.reload();
                });

            },
            reload: function () {
                datatable.historic.object.ajax.reload();
            }
        }
    };

    var select = {
        admissionType: {
            init: function () {
                $.ajax({
                    url: "/tiposadmision/get".proto().parseURL()
                }).done(function (data) {
                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $("#admissiontype_select").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    }).val(_app.constants.guid.empty).trigger("change");

                    $("#admissiontype_select").on("change", function () {
                        datatable.students.reload();
                    });
                });
            }
        },
        faculty: {
            init: function () {
                $.ajax({
                    url: "/facultades/get".proto().parseURL()
                }).done(function (data) {

                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $("#faculty_select").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });

                    datatable.students.reload();

                    $("#faculty_select").on("change", function () {
                        var facultyId = $("#faculty_select").val();

                        if (facultyId === _app.constants.guid.empty) {
                            $("#career_select").empty();
                            $("#career_select").select2({
                                placeholder: "Seleccione una facultad",
                                disabled: true
                            });
                        } else {
                            select.career.load($("#faculty_select").val());
                        }

                        datatable.students.reload();
                    });
                });
            }
        },
        career: {
            init: function () {
                $("#career_select").select2({
                    placeholder: "Seleccione una escuela"
                }).on("change", function () {
                    datatable.students.reload();
                });
            },
            load: function (faculty) {
                $.ajax({
                    url: `/facultadES/${faculty}/carreras/get`.proto().parseURL()
                }).done(function (data) {

                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $("#career_select").empty();
                    $("#career_select").select2({
                        placeholder: "Seleccione una escuela",
                        data: data.items,
                        minimumResultsForSearch: 10,
                        disabled: false
                    });
                });
            }
        },
        init: function () {
            select.faculty.init();
            select.career.init();
            select.admissionType.init();
        }
    };

    $(".nav-link.m-tabs__link").on("shown.bs.tab", function (event) {
        //historic.adjustCellsWidth();
    });

    return {
        init: function () {
            datatable.students.init();
            datatable.historic.init();
            select.init();
        }
    };
}();

$(function () {
    InitApp.init();
});
