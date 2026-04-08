var DataTable = function () {
    var datatable;
    var options = {
        data: {
            source: {
                read: {
                    method: "GET",
                    url: null
                }
            }
        },
        columns: [
            {
                field: "faculty",
                title: "Facultad"
            },
            {
                field: "career",
                title: "Escuela"
            },
            {
                field: "year",
                title: "Plan"
            },
            {
                field: "creationresolution",
                title: "Resolución de Creación"
            },
            {
                field: "aproberesolution",
                title: "Resolución de Aprobación"
            },
            {
                field: "isActive",
                title: "Estado",
                template: function (row) {

                    if (row.isNew) return "Nuevo";

                    if (row.isActive) return "Activo";
                    return "Inactivo";
                }
            },
            {
                field: "options",
                title: "Opciones",
                sortable: false,
                filterable: false,
                template: function (row) {
                    var url;

                    if (row.isNew || row.isActive) url = `/admin/plan-estudios/editar/${row.id}`.proto().parseURL();
                    else url = `/admin/plan-estudios/detalle/${row.id}`.proto().parseURL();

                    //pdf = `/admin/plan-estudios/pdf/${row.id}`.proto().parseURL();

                    if (row.isNew) {
                        if (row.isUnique) {
                            return `<a href="${url}" class="btn btn-brand btn-sm m-btn m-btn--icon"><span><i class="la la-edit"></i><span> Gestionar </span></span></a> 
                                    <button class="btn btn-info m-btn btn-sm m-btn--icon activate" data-id="${row.id}"><span><i class="la la-trash"></i> <span>Activar</span></span></button>
                                    <button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only delete" data-id="${row.id}"><i class="la la-trash"></i></button>`;
                        }
                        return `<a href="${url}" class="btn btn-brand btn-sm m-btn m-btn--icon"><span><i class="la la-edit"></i><span> Gestionar </span></span></a> <button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only delete" data-id="${row.id}"><i class="la la-trash"></i></button>`;
                    }

                    if (row.isActive) {
                        return `<a href="${url}" class="btn btn-brand btn-sm m-btn m-btn--icon"><span><i class="la la-edit"></i><span> Gestionar </span></span></a> <button class="btn btn-primary m-btn btn-sm m-btn--icon m-btn--icon-only btn-evaluation" data-id="${row.id}"><i class="la la-download"></i></button>`;
                    }

                    return `<a href="${url}" class="btn btn-info btn-sm m-btn m-btn--icon"><span><i class="la la-edit"></i><span> Ver cursos </span></span></a> <button class="btn btn-primary m-btn btn-sm m-btn--icon m-btn--icon-only btn-evaluation" data-id="${row.id}"><i class="la la-download"></i></button>`;
                }
            }
        ]
    };

    var table = {
        init: function () {
            load(null, null);
        },
        load: function (faculty, career) {
            if (faculty != null && career != null)
                options.data.source.read.url = (`/admin/plan-estudios/get/${faculty}/${career}`).proto().parseURL();
            else if (faculty != null)
                options.data.source.read.url = (`/admin/plan-estudios/get/${faculty}`).proto().parseURL();
            else options.data.source.read.url = ("/admin/plan-estudios/get").proto().parseURL();

            if (datatable !== undefined) datatable.destroy();

            datatable = $(".m-datatable").mDatatable(options);
            $('.m-datatable').on('click', '.btn-evaluation', function () {
                var sectionId = $(this).data("id");
                var $btn = $(this);
                window.location.href = `/admin/plan-estudios/pdf/${sectionId}`.proto().parseURL();
                //$btn.addLoader();
                //$.fileDownload(`/admin/plan-estudios/pdf/${sectionId}`.proto().parseURL(), {
                //    httpMethod: 'GET', successCallback: function (url) {
                //        $btn.removeLoader();
                //        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                //    }
                //});
            });

            $(".m-datatable").on("click", ".delete", function () {
                var id = $(this).data("id");

                swal({
                    title: "¿Está seguro?",
                    text: "El plan de estudios será eliminado permanentemente",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si, eliminarlo",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {



                        $.ajax({
                            url: "/admin/plan-estudios/eliminar",
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function () {
                                //datatable.reload();
                                var facultyId = $("#faculty_select").val() !== _app.constants.guid.empty
                                    ? $("#faculty_select").val()
                                    : null;

                                var careerId = $("#career_select").val() !== _app.constants.guid.empty
                                    ? $("#career_select").val()
                                    : null;

                                table.load(facultyId, careerId);
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            },
                            error: function () {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                    }
                });
            });

            $(".m-datatable").on("click", ".activate", function () {
                var id = $(this).data("id");

                swal({
                    title: "Activar plan de estudios",
                    text: "El plan de estudios se activará y no podrá editar la curricula. ¿Desea continuar?",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si, activarlo",
                    //confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            url: "/admin/plan-estudios/activar",
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function () {
                                //datatable.reload();
                                var facultyId = $("#faculty_select").val() !== _app.constants.guid.empty
                                    ? $("#faculty_select").val()
                                    : null;

                                var careerId = $("#career_select").val() !== _app.constants.guid.empty
                                    ? $("#career_select").val()
                                    : null;

                                table.load(facultyId, careerId);
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            },
                            error: function () {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                    }
                });
            });
        }
    }

    var select = {
        faculty: {
            init: function () {
                $.ajax({
                    url: ("/facultades/v2/get").proto().parseURL()
                }).done(function (data) {
                    $("#faculty_select").select2({
                        data: data.items,
                        minimumResultsForSearch: -1
                    });

                    select.career.init();

                    select.career.events();
                    select.faculty.events();

                    table.load(null, null);
                });
            },
            events: function () {
                $("#faculty_select").on("change", function () {
                    var facultyId = $("#faculty_select").val();

                    if (facultyId === _app.constants.guid.empty) {
                        table.load(null, null);

                        $("#career_select").empty();
                        $("#career_select").select2({
                            placeholder: "Seleccione una Escuela",
                            disabled: true
                        });
                    } else {
                        table.load(facultyId, null);
                        select.career.load($("#faculty_select").val());
                    }
                });
            }
        },
        career: {
            init: function () {
                $("#career_select").select2({
                    placeholder: "Seleccione una facultad"
                });
            },
            load: function (faculty) {
                $.ajax({
                    url: (`/facultades/${faculty}/carreras/v2/get`).proto().parseURL()
                }).done(function (data) {
                    $("#career_select").empty();
                    $("#career_select").select2({
                        placeholder: "Seleccione una Escuela",
                        data: data.items,
                        //minimumResultsForSearch: -1,
                        disabled: false
                    });
                });
            },
            events: function () {
                $("#career_select").on("change", function () {
                    var facultyId = $("#faculty_select").val();
                    var careerId = $("#career_select").val();

                    if (careerId === _app.constants.guid.empty) table.load(facultyId, null);
                    else table.load(facultyId, careerId);
                });


            }
        }
    }


    return {
        init: function () {

            select.faculty.init();

        },
        loadTable: function (id) {


            if (datatable !== undefined) datatable.destroy();

            datatable = $(".m-datatable").mDatatable(options);

            $(".m-datatable")
                .on("click", ".create", function () {
                    createSubmit($(this).data("term"), $(this).data("career"));
                })
                .on("click", ".load-import", function () {
                    loadImport($(this).data("term"), $(this).data("career"));
                });


        }
    }
}();

var ImportForm = function () {
    var form;
    var loadEvents = function () {
        $("#import_modal").on("hidden.bs.modal",
            function () {
                $("#import-alert").addClass("m--hide");
                ImportForm.reset();
            });


    };

    return {
        init: function () {
            form = $("#import-form").validate();

            loadEvents();
        },
        reset: function () {
            form.resetForm();
        }
    }
}();

$(function () {
    DataTable.init();
})