var InitApp = function () {

    var datatable = {
        careers: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/carreras/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.search = $("#search").val();
                    }
                },
                serverSide: false,
                order: [[ 0, "asc" ]],
                columns: [
                    {
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Nombre",
                        data: "name"
                    },
                    {
                        title: "Facultad",
                        data: "faculty"
                    },
                    {
                        title: "Res. Decanal",
                        orderable: false,
                        data: "decanalResolution"
                    },
                    {
                        title: "Res. Rectoral",
                        orderable: false,
                        data: "rectoralResolution"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        width: "200px",
                        orderable: false,
                        render: function (data) {
                            return `<button type="button" data-object="${data.proto().encode()}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit" title=""><i class="la la-edit"></i> Editar</button> ` +
                                `<button type="button" data-object="${data.proto().encode()}" class="btn btn-info btn-sm m-btn m-btn--icon info" title=""><i class="la la-list-alt"></i> Info</button> ` +
                                `<button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only btn-delete" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'excelHtml5',
                        title: 'Reporte de Escuelas Profesionales',
                        exportOptions: {
                            columns: [0, 1, 2, 3, 4]
                        }
                    },
                    {
                        extend: 'pdfHtml5',
                        title: 'Reporte de Escuelas Profesionales',
                        exportOptions: {
                            columns: [0, 1, 2, 3, 4]
                        }
                    }

                    
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                $('#data-table').on('click', '.btn-edit', function (e) {
                    var object = $(this).data("object");
                    object = object.proto().decode();
                    form.edit.load(object);
                });

                $('#data-table').on('click', '.info', function (e) {
                    var object = $(this).data("object");
                    object = object.proto().decode();
                    form.info.load(object);
                });

                $('#data-table').on('click', '.btn-delete', function (e) {
                    var id = $(this).data("id");
                    form.delete.load(id);
                });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var form = {
        create: {
            object: $("#career-modal-create-form").validate({
                submitHandler: function (e) {
                    mApp.block("#career-modal-create .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.careers.reload();
                        form.create.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#createAlertText").html(error.responseText);
                        else $("#createAlertText").html(_app.constants.ajax.message.error);

                        $("#createAlert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#career-modal-create .modal-content");
                    });
                }
            }),
            clear: function () {
                this.object.resetForm();
                $("#cFacultyId").val(null).trigger("change");
            }
        },
        edit: {
            object: $("#career-modal-update-form").validate({
                submitHandler: function (e) {
                    mApp.block("#career-modal-update .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.careers.reload();
                        form.edit.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#editAlertText").html(error.responseText);
                        else $("#editAlertText").html(_app.constants.ajax.message.error);

                        $("#editAlert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#career-modal-update .modal-content");
                    });
                }
            }),
            load: function (object) {
                $("#career-modal-update").modal("toggle");
                $("#eId").val(object.id);
                $("#eCode").val(object.code);
                $("#eName").val(object.name);
                $("#eFacultyId").val(object.facultyId).trigger("change");
                $("#eDecanalResolution").val(object.decanalResolution);
                $("#eRectoralResolution").val(object.rectoralResolution);
            },
            clear: function () {
                this.object.resetForm();
                $("#eFacultyId").val(null).trigger("change");
            }
        },
        info: {
            object: $("#career-modal-info-form").validate({
                submitHandler: function (e) {
                    mApp.block("#career-modal-info .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.careers.reload();
                        form.info.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#editAlertText").html(error.responseText);
                        else $("#editAlertText").html(_app.constants.ajax.message.error);

                        $("#editAlert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#career-modal-info .modal-content");
                    });
                }
            }),
            load: function (object) {
                $("#career-modal-info").modal("toggle");

                $("#iId").val(object.id);
                $("#iName").val(object.name);

                $("#GraduateProfile").val(object.graduateProfile);
                $("#GeneralInformation").val(object.generalInformation);
                $("#Comments").val(object.comments);
            },
            clear: function () {
                this.object.resetForm();
            }
        },
        delete: {
            load: function (id) {
                swal({
                    title: "¿Está seguro?",
                    text: "La escuela seleccionada será eliminada. **No es posible eliminar una carrera con estudiantes o información adicional.",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si, eliminarlo",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            url: "/admin/carreras/eliminar/post",
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function () {
                                datatable.careers.reload();
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            },
                            error: function () {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                    }
                });
            }
        }
    };

    var select = {
        faculty: {
            init: function () {
                $.ajax({
                    url: `/facultades/get`.proto().parseURL()
                }).done(function (data) {
                    $(".faculty-select").select2({
                        placeholder: "Seleccione una facultad",
                        data: data.items,
                        minimumResultsForSearch: 10,
                        disabled: false
                    });

                    $(".faculty-select").on("change", function (e) {
                        $(this).valid();
                    });
                });
            }
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.careers.reload();
            });
        }
    };

    return {
        init: function () {
            datatable.careers.init();
            select.faculty.init();
            search.init();
        }
    };
}();

$(function () {
    InitApp.init();
});