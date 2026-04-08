var TeacherTable = function () {
    var datatable;

    var options = {
        ajax: {
            url: "/admin/componentes-por-curso/get",
            type: "GET",
            data: function (data) {
                data.searchValue = $("#search").val();
            }
        },
        columns: [
            {
                data: 'name',
                title: 'Nombre'
            },
            {
                data: 'quantityOfUnits',
                title: 'Cantidad de Unidades'
            },
            {
                data: null,
                title: 'Opciones',
                render: function (row) {
                    return '<button data-id="' + row.id + '" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit" title="Editar"><span><i class="la la-edit"></i><span>Editar</span></span></button> <button data-id="' + row.id + '" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="Eliminar"><span><i class="la la-trash"></i><span>Eliminar</span></span></button>'
                }
            }
        ]
    };

    var events = {
        init: function () {

            $("#search").doneTyping(function () {
                datatable.ajax.reload();
            })

            datatable.on('click', '.btn-edit', function () {
                var aux = $(this);
                var id = aux.data('id');

                $.ajax({
                    url: `/admin/componentes-por-curso/${id}/get`,
                    type: "get"
                })
                    .done((data) => {
                        $("#uId").val(data.id);
                        $("#uName").val(data.name);
                        $("#uQuantityOfUnits").val(data.quantityOfUnits);

                        $("#edit_modal").modal("show");
                    });

            });

            datatable.on('click', '.btn-delete', function () {
                var id = $(this).data('id');
                swal({
                    title: '¿Está seguro?',
                    text: "El componente será eliminado",
                    type: 'warning',
                    showCancelButton: true,
                    confirmButtonText: 'Sí, eliminarlo',
                    confirmButtonClass: 'btn btn-danger m-btn m-btn--custom',
                    cancelButtonText: 'Cancelar',
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: `/admin/componentes-por-curso/${id}/eliminar`,
                                type: "POST",
                                success: function (result) {
                                    datatable.ajax.reload();
                                    swal({
                                        type: 'success',
                                        title: 'Completado',
                                        text: 'El componente ha sido eliminado con éxito',
                                        confirmButtonText: 'Excelente'
                                    });
                                },
                                error: function (e) {
                                    swal({
                                        type: 'error',
                                        title: 'Error',
                                        confirmButtonClass: 'btn btn-danger m-btn m-btn--custom',
                                        confirmButtonText: 'Entendido',
                                        text: e.responseText
                                    });
                                }
                            });
                        })
                    }
                });
            });
        }
    }

    var selects = {
        teacherSelect: {
            init: function () {
                $.ajax({
                    url: "/admin/permisos/profesores/get",
                    type: "get"
                }).done((data) => {
                    var newHtml = "";

                    $.each(data, function (i, v) {
                        newHtml += `<option value="${v.id}">${v.name}</option>`;
                    });

                    $("#cTeacherId").html(newHtml);
                    $("#cTeacherId").select2({
                        dropdownParent: $("#create_modal")
                    });

                });
            }
        },
        facultySelect: {
            init: function () {
                $.ajax({
                    url: "/admin/secretarios-academicos/facultades/get",
                    type: "get"
                }).done((data) => {
                    var newHtml = "";

                    $.each(data, function (i, v) {
                        newHtml += `<option value="${v.id}">${v.name}</option>`;
                    });

                    $("#cFacultyId").html(newHtml);
                    $("#cFacultyId").select2({
                        dropdownParent: $("#create_modal")
                    });
                    $("#uFacultyId").html(newHtml);
                    $("#uFacultyId").select2({
                        dropdownParent: $("#edit_modal")
                    });
                });
            }
        },
        init: function () {
            selects.teacherSelect.init();
            selects.facultySelect.init();
        }
    };

    var forms = {
        create: {
            init: function () {
                $("#create-form").validate({
                    rules: {
                        Name: {
                            required: true
                        },
                        QuantityOfUnits: {
                            required: true,
                            number: true
                        }
                    },
                    submitHandler: function (form, e) {
                        e.preventDefault();
                        mApp.block(form);
                        $(form).ajaxSubmit({
                            success: function (data) {
                                toastr.success(data, _app.constants.toastr.title.success);
                                $("#create_modal").modal("hide");
                                datatable.ajax.reload();
                            },
                            error: function (jqXhr) {
                                toastr.error(jqXhr.responseText, _app.constants.toastr.title.error);
                            },
                            complete: function () {
                                mApp.unblock(form);
                            }
                        });
                    }
                });
            }
        },
        edit: {
            init: function () {
                $("#edit-form").validate({
                    rules: {
                        Name: {
                            required: true
                        },
                        QuantityOfUnits: {
                            required: true,
                            number: true
                        }
                    },
                    submitHandler: function (form, e) {
                        e.preventDefault();
                        mApp.block(form);
                        $(form).ajaxSubmit({
                            success: function (data) {
                                toastr.success(data, _app.constants.toastr.title.success);
                                $("#edit_modal").modal("hide");
                                datatable.ajax.reload();
                            },
                            error: function (jqXhr) {
                                toastr.error(jqXhr.responseText, _app.constants.toastr.title.error);
                            },
                            complete: function () {
                                mApp.unblock(form);
                            }
                        });
                    }
                });
            }
        },
        init: function () {
            forms.create.init();
            forms.edit.init();
        }
    };

    return {
        init: function () {
            datatable = $("#ajax_data").DataTable(options);
            events.init();
            forms.init();
        }
    }
}();

$(function () {
    TeacherTable.init();
});
