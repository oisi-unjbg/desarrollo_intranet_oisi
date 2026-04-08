var InitApp = function () {
    var datatable = {
        dedication: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/admin/dedicacion-docente/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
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
                        title: "Max Horas Lectivas",
                        data: "maxLessonHours"
                    },
                    {
                        title: "Min Horas Lectivas",
                        data: "minLessonHours"
                    },
                    {
                        title: "Max Horas No Lectivas",
                        data: "maxNoLessonHours"
                    },
                    {
                        title: "Min Horas No Lectivas",
                        data: "minNoLessonHours"
                    },
                    {
                        title: "Régimen Laboral",
                        data: "workerLaborRegime"
                    },
                    {
                        title: "Estado",
                        data: "status"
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
            this.dedication.init();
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

                        datatable.dedication.reload();
                        modal.create.clear();
                    }).fail(function (error) {
                        console.log(error.responseText);
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                        else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                        $("#add_form_msg").removeClass("m--hide").show();
                    }).always(function () {
                        $("#btnSave").removeLoader();
                    });
                }
            }),
            show: function () {
                $("#btnSave").removeLoader();
                $("#addModal").modal("toggle");
            },
            clear: function () {
                $("#add-form .m-alert").addClass("m--hide");
                $("#add-form .status-select").val(-1).trigger("change");
                $("#add-form .regimen-select").val(0).trigger("change");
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

                        datatable.dedication.reload();
                        modal.edit.clear();
                    }).fail(function (error) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (error.responseText !== null && error.responseText !== "") $("#edit_form_msg_txt").html(error.responseText);
                        else $("#edit_form_msg_txt").html(_app.constants.ajax.message.error);
                        $("#edit_form_msg").removeClass("m--hide").show();
                    }).always(function () {
                        $("#btnEdit").removeLoader();
                    });
                }
            }),
            load: function (id) {
                $.ajax({
                    url: `/admin/dedicacion-docente/${id}/detalle`.proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#edit-form input[name=Name]").val(result.name);
                    $("#edit-form input[name=Id]").val(result.id);
                    $("#edit-form input[name=MaxLessonHours]").val(result.maxLessonHours);
                    $("#edit-form input[name=MinLessonHours]").val(result.minLessonHours);
                    $("#edit-form input[name=MaxNoLessonHours]").val(result.maxNoLessonHours);
                    $("#edit-form input[name=MinNoLessonHours]").val(result.minNoLessonHours);
                    $("#edit-form .status-select").val(result.status).trigger("change");
                    $("#edit-form .regimen-select").val(result.workerLaborRegimeId).trigger("change");
                }).fail(function (error) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                    else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                    $("#add_form_msg").removeClass("m--hide").show();
                }).always(function () {

                });
            },
            show: function (id) {
                $("#btnEdit").removeLoader();
                modal.edit.load(id);
                $("#editModal").modal("toggle");
            },
            clear: function () {
                $("#edit-form .m-alert").addClass("m--hide");
                $("#edit-form .status-select").val(-1).trigger("change");
                $("#edit-form .regimen-select").val(0).trigger("change");
                modal.edit.object.resetForm();
            },
        },
        delete: function (id) {
            swal({
                title: "¿Está seguro?",
                text: "La dedicación será eliminada.",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí, eliminarlo",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar",
                showLoaderOnConfirm: true,
                preConfirm: () => {
                    return new Promise((resolve) => {
                        $.ajax({
                            url: ("/admin/dedicacion-docente/eliminar").proto().parseURL(),
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function (result) {
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "La dedicación ha sido eliminada con exito",
                                    confirmButtonText: "Excelente"
                                }).then(datatable.dedication.reload());
                            },
                            error: function (errormessage) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: "La dedicación presenta información relacionada"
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
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.dedication.reload();
            });
        }
    };
    var select2 = {
        init: function () {
            this.regimen.init();
            this.status.init();
        },
        status: {
            init : function(){
                this.load();
            },
            load: function(){
                $.ajax({
                    url: `/status-generic/get`.proto().parseURL()
                }).done(function (result) {
                    $("#add-form .status-select").select2({
                        data: result,
                        dropdownParent: $("#addModal")
                    });
                    $("#edit-form .status-select").select2({
                        data: result,
                        dropdownParent: $("#editModal")
                    });
                })
            }
        },
        regimen: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: `/regimen/get`.proto().parseURL()
                }).done(function (result) {
                    $("#add-form .regimen-select").select2({
                        data: result,
                        dropdownParent: $("#addModal")
                    });
                    $("#edit-form .regimen-select").select2({
                        data: result,
                        dropdownParent: $("#editModal")
                    });
                })
            }
        }
    }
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