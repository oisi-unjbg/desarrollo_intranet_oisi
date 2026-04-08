var InitApp = function () {
    var currentProfileId = $("#profileId").val();
    var datatable = {
        reportprofile: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/admin/detalle-perfil-escalafonario/${currentProfileId}/datatable/get`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.searchValue = $("#search").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Nombre",
                        data: "name"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            //Edit
                            template += "<button ";
                            template += "class='btn btn-info ";
                            template += "m-btn btn-sm m-btn--icon btn-edit' ";
                            template += " data-id='" + data.id + "'>";
                            template += "<span><i class='la la-edit'></i><span>Editar</span></span></button> ";
                            //Delete
                            template += "<button ";
                            template += "class='btn btn-danger btn-delete ";
                            template += "m-btn btn-sm  m-btn--icon-only' ";
                            template += " data-id='" + data.id + "'>";
                            template += "<i class='la la-trash'></i></button>";
                            return template;
                        }
                    }
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
                this.events();
            },
            events: function () {
                $("#data-table").on('click', '.btn-edit', function () {
                    var id = $(this).data("id");
                    modal.edit.show(id);
                });

                $("#data-table").on('click', '.btn-delete', function () {
                    var id = $(this).data("id");
                    modal.delete(id);
                });
            }
        },
        init: function () {
            this.reportprofile.init();
        }
    };
    var modal = {
        create: {
            object: $("#add-form").validate({
                submitHandler: function (form, e) {
                    $("#btnSave").addLoader();
                    e.preventDefault();
                    $.ajax({
                        url: $(form).attr("action"),
                        type: "POST",
                        data: $(form).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.reportprofile.reload();
                        modal.create.clear();
                    }).fail(function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                        $("#btnSave").removeLoader();
                    }).always(function () {

                    });
                }
            }),
            show: function () {
                select2.sections.load();
                $("#btnSave").removeLoader();
                $("#addModal").modal("toggle");
            },
            clear: function () {
                $("#add-form select[name = SectionNumber]").val(-1).trigger("change");
                modal.create.object.resetForm();
            },
            events: function () {
                $("#addModal").on("hidden.bs.modal", function () {
                    modal.create.clear();
                });
            }
        },
        edit: {
            object: $("#edit-form").validate({
                submitHandler: function (form, e) {
                    $("#btnEdit").addLoader();
                    e.preventDefault();
                    $.ajax({
                        url: $(form).attr("action"),
                        type: "POST",
                        data: $(form).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.reportprofile.reload();
                        modal.edit.clear();
                    }).fail(function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                        $("#btnEdit").removeLoader();
                    }).always(function () {

                    });
                }
            }),
            load: function (id) {
                $.ajax({
                    url: `/admin/detalle-perfil-escalafonario/${id}/detalle`.proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#edit-form input[name=Id]").val(result.id);
                }).fail(function (error) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                    else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                    $("#add_form_msg").removeClass("m--hide").show();
                }).always(function () {

                });
            },
            show: function (id) {
                select2.sections.load();
                $("#btnEdit").removeLoader();
                modal.edit.load(id);
                $("#editModal").modal("toggle");
            },
            clear: function () {
                modal.edit.object.resetForm();
            },
        },
        delete: function (id) {
            swal({
                title: "¿Está seguro?",
                text: "La sección será eliminada",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí, eliminarla",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar",
                showLoaderOnConfirm: true,
                preConfirm: () => {
                    return new Promise((resolve) => {
                        $.ajax({
                            url: ("/admin/detalle-perfil-escalafonario/eliminar").proto().parseURL(),
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function (result) {
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "La sección ha sido eliminado con exito",
                                    confirmButtonText: "Excelente"
                                }).then(datatable.reportprofile.reload());
                            },
                            error: function (errormessage) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: "Sucedio un error"
                                });
                            }
                        });
                    });
                },
                allowOutsideClick: () => !swal.isLoading()
            });
        },
        init: function () {
            this.create.events();
        }

    };
    var select2 = {
        init: function () {
            this.sections.init();
        },
        sections: {
            init: function () {
                this.load();
            },
            reset: function () { 
                $("#add-form .select-sections").empty();
                $("#edit-form .select-sections").empty();
                $("#add-form .select-sections").html(`<option value="-1" selected disabled>Seleccione una Sección</option>`);
                $("#edit-form .select-sections").html(`<option value="-1" selected disabled>Seleccione una Sección</option>`);
            },
            load: function () {
                this.reset();
                $.ajax({
                    url: `/reporte-escalafonario/secciones/get`.proto().parseURL(),
                    data: {
                        scaleReportProfileId: currentProfileId
                    }
                }).done(function (result) {
                    $("#add-form .select-sections").select2({
                        data: result,
                        dropdownParent: $("#addModal")
                    });
                    $("#edit-form .select-sections").select2({
                        data: result,
                        dropdownParent: $("#editModal")
                    });
                })
            }
        },
        //init: function () {
        //    $(".select-sections").select2();
        //},
    };
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.reportprofile.reload();
            });
        }
    };
    var events = {
        init: function () {
            $("#AddBtn").on('click', function () {
                modal.create.show();
            });
        }
    }
    return {
        init: function () {
            select2.init();
            datatable.init();
            search.init();
            modal.init();
            events.init();
        }
    }
}();

$(function () {
    InitApp.init();
})