var InitApp = function () {
    var datatable = {
        students: {
            object: null,
            options: {
                responsive: true,
                processing: true,
                serverSide: true,
                filter: false,
                lengthChange: false,
                paging: true,
                pageLength: 50,
                ordering: true,
                info: false,
                ajax: {
                    url: "/admin/alumnos-traslado/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.faculty = $("#faculty_select").val();
                        data.career = $("#career_select").val();
                    }
                },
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
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var url = `/admin/convalidaciones/convalidar/${data.id}`.proto().parseURL();
                            return `<a href="${url}" class="btn btn-primary btn-sm m-btn m-btn--icon">Convalidación</a> <button data-id="${data.id}" class="btn btn-sm btn-success finalize">Finalizar</button>`;
                        }
                    }
                ]
            },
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
                    
                    $("#faculty_select").on("change", function () {
                        var facultyId = $("#faculty_select").val();

                        datatable.students.reload();

                        if (facultyId === _app.constants.guid.empty) {
                            $("#career_select").empty();
                            $("#career_select").select2({
                                placeholder: "Seleccione una facultad",
                                disabled: true
                            });
                        } else {
                            select.career.load($("#faculty_select").val());
                        }
                    });
                });
            }
        },
        career: {
            init: function () {
                $("#career_select").select2({
                    placeholder: "Seleccione una facultad"
                }).on("change", function () {
                    datatable.students.reload();
                });
            },
            load: function (faculty) {
                $.ajax({
                    url: `/facultades/${faculty}/carreras/get`.proto().parseURL()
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
        }
    };

    return {
        init: function () {
            datatable.students.init();
            select.init();
        }
    };
}();

$(function () {
    InitApp.init();
});
