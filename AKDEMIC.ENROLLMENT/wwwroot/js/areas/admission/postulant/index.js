var InitApp = function () {

    var datatable = {
        postulants: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: "/admision/postulantes/get".proto().parseURL(),
                data: function (data) {
                    data.search = $("#search").val();
                    data.term = $("#select_term").val();
                    data.faculty = $("#faculty_select").val();
                    data.career = $("#career_select").val();
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        data: "dni",
                        title: "DNI",
                        width: "70px"
                    },
                    {
                        data: "name",
                        title: "Nombre"
                    },
                    {
                        data: "career",
                        title: "Escuela Profesional"
                    },
                    {
                        data: "admissionType",
                        title: "Tipo de Admisión"
                    },
                    {
                        data: null,
                        title: "Aceptado",
                        orderable: false,
                        width: "80px",
                        className: "text-center",
                        render: function (data) {
                            return (data.accepted) ? "Sí" : "No";
                        }
                    },
                    {
                        data: null,
                        title: "Pagado",
                        orderable: false,
                        width: "80px",
                        className: "text-center",
                        render: function (data) {
                            return (data.paidadmission) ? "Sí" : "No";
                        }
                    },
                    {
                        data: null,
                        title: "Foto",
                        orderable: false,
                        width: "80px",
                        className: "text-center",
                        render: function (data) {
                            return (data.photo) ? "Sí" : "No";
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        width: "200px",
                        render: function (data) {
                            var carneUrl = `/admision/postulantes/generar-carne/${data.id}`.proto().parseURL();
                            var editUrl = `/admision/postulantes/${data.id}/editar`;
                            return `<a href='${editUrl}' class='btn btn-info btn-sm m-btn m-btn--icon btn-edit'><span><i class='la la-edit'></i><span>Editar</span></span></a> `
                                + `<a href='${carneUrl}' class='btn btn-brand btn-sm m-btn m-btn--icon' target="_blank"><span><i class='la la-user'></i><span>Carné</span></span></a> `
                                + `<button data-obj='${data.proto().encode()}' class='btn btn-danger btn-sm m-btn btn-sm m-btn--icon m-btn--icon-only btn-delete'><i class="la la-trash"></i></button>`;
                        }
                    }
                ]
            }),
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                //$('#data-table').on('click', '.btn-edit', function (e) {
                //    var object = $(this).data("object");
                //    object = object.proto().decode();
                //    form.edit.load(object);
                //});

                //$('#data-table').on('click', '.info', function (e) {
                //    var object = $(this).data("object");
                //    object = object.proto().decode();
                //    form.info.load(object);
                //});

                $('#data-table').on('click', '.btn-delete', function (e) {
                    var obj = $(this).data("obj");
                    obj = obj.proto().decode();
                    var fullName = `${obj.name}`;
                    swal({
                        title: "¿Está seguro?",
                        text: `El postulante ${fullName} será eliminado`,
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí, eliminarlo",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar",
                        showLoaderOnConfirm: true,
                        allowOutsideClick: () => !swal.isLoading(),
                        preConfirm: () => {
                            return new Promise(() => {
                                $.ajax({
                                    url: ("/admision/postulantes/eliminar/post").proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        id: obj.id
                                    },
                                    success: function () {
                                        datatable.postulants.reload();

                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "El postulante ha sido eliminado con éxito",
                                            confirmButtonText: "Excelente"
                                        });
                                    },
                                    error: function () {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: "Al parecer el postulante tiene información relacionada"
                                        });
                                    }
                                });
                            });
                        }
                    });
                });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var select = {
        term: {
            init: function () {
                $.ajax({
                    url: "/periodos-admision/get"
                }).done(function (result) {
                    $("#select_term").select2({
                        minimumResultsForSearch: 10,
                        data: result.items
                    });

                    if (result.selected) {
                        $("#select_term").val(result.selected).trigger("change");                   
                    }

                    $("#report-btn").attr("href", `/admision/postulantes/consolidado/${$("#select_term").val()}`.proto().parseURL());

                    datatable.postulants.init();

                    $("#select_term").on("change", function () {
                        datatable.postulants.reload();

                        $("#report-btn").attr("href", `/admision/postulantes/consolidado/${$("#select_term").val()}`.proto().parseURL());
                    });
                });
            }
        },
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
                        select.career.load(facultyId);
                    }

                    datatable.postulants.reload();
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
            },
            events: function () {
                $("#career_select").on("change", function () {
                    datatable.postulants.reload();
                });
            }
        },
        init: function () {
            this.term.init();
            this.faculty.init();
            this.career.init();
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.postulants.reload();
            });
        }
    };

    return {
        init: function () {
            select.init();
            search.init();
        }
    };
}();

$(function () {
    InitApp.init();
});