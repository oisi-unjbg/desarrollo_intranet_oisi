var InitApp = function () {

    var datatable = {
        curriculum: {
            object: null,
            options: {
                //serverSide: false,
                ajax: {
                    url: "/admin/plan-estudios/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.search = $("#search").val();
                        data.faculty = $("#faculty_select").val();
                        data.career = $("#career_select").val();
                    }
                },
                columns: [
                    {
                        data: "faculty",
                        title: "Facultad"
                    },
                    {
                        data: "career",
                        title: "Escuela"
                    },
                    //{
                    //    data: "academicProgram",
                    //    title: "Programa Académico"
                    //},
                    {
                        data: "year",
                        title: "Plan"
                    },
                    {
                        data: "creationresolution",
                        title: "Res. Creación",
                        orderable: false
                    },
                    {
                        data: "aproberesolution",
                        title: "Res. Aprobación",
                        orderable: false
                    },
                    {
                        data: null,
                        title: "Estado",
                        width: "70px",
                        orderable: false,
                        render: function (data) {

                            if (data.isNew) return "Nuevo";

                            if (data.isActive) return "Activo";

                            return "Inactivo";
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        width: "180px",
                        orderable: false,
                        render: function (data) {
                            var url;
                            var tpm = ""
                            if (data.isActive) {
                                tpm += `<a href="/admin/plan-estudios/editar/${data.id}" class="btn btn-brand btn-sm m-btn m-btn--icon"><span><i class="la la-edit"></i><span> Gestionar </span></span></a> `;
                                tpm += `<button class="btn btn-primary m-btn btn-sm m-btn--icon m-btn--icon-only btn-evaluation" data-id="${data.id}"><i class="la la-download"></i></button>`;
                            } else {
                                tpm += `<a href="/admin/plan-estudios/detalle/${data.id}" class="btn btn-brand btn-sm m-btn m-btn--icon"><span><i class="la la-eye"></i><span> Detalle </span></span></a> `;
                                tpm += `<button class="btn btn-info m-btn btn-sm m-btn--icon activate" data-id="${data.id}"><span><i class="la la-check"></i> <span>Activar</span></span></button> `;
                                tpm += `<button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only delete" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                            }

                            return tpm;

                            if (data.isActive) url = `/admin/plan-estudios/editar/${data.id}`.proto().parseURL();
                            else url = `/admin/plan-estudios/detalle/${data.id}`.proto().parseURL();

                            if (data.isNew) {
                                if (data.isUnique) {
                                    return `<a href="${url}" class="btn btn-brand btn-sm m-btn m-btn--icon"><span><i class="la la-edit"></i><span> Gestionar </span></span></a> 
                                    <button class="btn btn-info m-btn btn-sm m-btn--icon activate" data-id="${data.id}"><span><i class="la la-trash"></i> <span>Activar</span></span></button>
                                    <button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only delete" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                                }
                                return `<a href="${url}" class="btn btn-brand btn-sm m-btn m-btn--icon"><span><i class="la la-edit"></i><span> Gestionar </span></span></a> <button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only delete" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                            }

                            if (data.isActive) {
                                var tpm = "";
                                if (CanEdit) {
                                    tpm += `<a href="${url}" class="btn btn-brand btn-sm m-btn m-btn--icon"><span><i class="la la-edit"></i><span> Gestionar </span></span></a> `;
                                }
                                tpm += `<button class="btn btn-primary m-btn btn-sm m-btn--icon m-btn--icon-only btn-evaluation" data-id="${data.id}"><i class="la la-download"></i></button> `;

                                return tpm;
                            }

                            return `<a href="${url}" class="btn btn-info btn-sm m-btn m-btn--icon"><span><i class="la la-edit"></i><span> Ver cursos </span></span></a> <button class="btn btn-primary m-btn btn-sm m-btn--icon m-btn--icon-only btn-evaluation" data-id="${data.id}"><i class="la la-download"></i></button>`;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                $("#data-table").on('click', '.btn-evaluation', function () {
                    var sectionId = $(this).data("id");
                    var $btn = $(this)
                    window.open(`/admin/plan-estudios/pdf/${sectionId}`, "_blank");
                });

                $("#data-table").on("click", ".delete", function () {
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
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                    datatable.curriculum.reload();
                                },
                                error: function () {
                                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                }
                            });
                        }
                    });
                });

                $("#data-table").on("click", ".activate", function () {
                    var id = $(this).data("id");

                    swal({
                        title: "Activar plan de estudios",
                        text: "El plan de estudios se activará ¿Desea continuar?",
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
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                    datatable.curriculum.reload();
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
                this.object.ajax.reload();
            }
        }
    };

    var select = {
        career: {
            init: function () {
                $("#career_select").select2({
                    ajax: {
                        delay: 1000,
                        url: (`/carreras/get/v2`).proto().parseURL(),
                    },
                    allowClear: true,
                    disabled: false,
                    minimumInputLength: 0,
                    placeholder: "Seleccione escuela..."
                });

                select.career.events();
            },
            events: function () {
                $("#career_select").on("change", function () {
                    datatable.curriculum.reload();
                });
            }
        },
        init: function () {
            //select.faculty.init();
            select.career.init();
        }
    };

    return {
        init: function () {
            datatable.curriculum.init();
            select.init();
        }
    };
}();

$(function () {
    //DataTable.init();

    InitApp.init();
});