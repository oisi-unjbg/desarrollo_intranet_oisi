var InitApp = function () {
    var computerId = $("#Id").val();
    var datatable = {
        softwares: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/admin/computadoras/${computerId}/software/datatable/get`.proto().parseURL(),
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
                        title: "Version",
                        data: "version"
                    },
                    {
                        title: "Serie",
                        data: "serie"
                    },
                    {
                        title: "Tipo",
                        data: "type"
                    },
                    {
                        title: "Sub Tipo",
                        data: "subType"
                    },
                    {
                        title: "Año",
                        data: "year"
                    },
                    {
                        title: "Características",
                        data: "features"
                    },                 
                    {
                        title: "Opciones",
                        data: null,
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
            this.softwares.init();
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

                        datatable.softwares.reload();
                        modal.create.clear();
                    }).fail(function (error) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                        else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                        $("#add_form_msg").removeClass("m--hide").show();
                    }).always(function () {

                    });
                }
            }),
            show: function () {
                $("#btnSave").removeLoader();
                $("#addModal").modal("toggle");
            },
            clear: function () {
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

                        datatable.softwares.reload();
                        modal.edit.clear();
                    }).fail(function (error) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                        else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                        $("#add_form_msg").removeClass("m--hide").show();
                    }).always(function () {

                    });
                }
            }),
            load: function (id) {
                $.ajax({
                    url: `/admin/computadoras/software/${id}/get`.proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#edit-form input[name=SoftwareId]").val(result.softwareId);
                    $("#edit-form input[name=Name]").val(result.name);
                    $("#edit-form input[name=Version]").val(result.version);
                    $("#edit-form input[name=Year]").val(result.year);
                    $("#edit-form input[name=Features]").val(result.features);
                    $("#edit-form input[name=Serie]").val(result.serie);
                    $("#edit-form input[name=TypeLicense]").val(result.typeLicense);
                    $("#edit-form select[name=TypeId]").val(result.typeId).trigger('change');
                    $("#edit-form select[name=SubTypeId]").val(result.subTypeId).trigger('change');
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
                modal.edit.object.resetForm();
            },
        },
        delete: function(id){
            swal({
                title: "¿Está seguro?",
                text: "El software del equipo será eliminado.",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí, eliminarlo",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar",
                showLoaderOnConfirm: true,
                preConfirm: () => {
                    return new Promise((resolve) => {
                        $.ajax({
                            url: ("/admin/computadoras/software/delete").proto().parseURL(),
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function (result) {
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "El software ha sido eliminada con exito",
                                    confirmButtonText: "Excelente"
                                }).then(datatable.softwares.reload());
                            },
                            error: function (errormessage) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: "El software presenta información relacionada"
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
            this.types.init();
        },
        types: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: `/tipos-software/get`.proto().parseURL()
                }).done(function (result) {
                    $("#addSoftwareType").select2({
                        data: result,
                        dropdownParent: $("#addModal")
                    }).on("change", function () {
                        var type = $(this).val();
                        $.ajax({
                            url: `/subtipos-software/${type}/get`.proto().parseURL()
                        }).done(function (result) {
                            $("#addSoftwareSubType").empty().attr("disabled", false);
                            $("#addSoftwareSubType").select2({
                                data: result,
                                dropdownParent: $("#addModal")
                            });
                        })
                    });
                    $("#editSoftwareType").select2({
                        data: result,
                        dropdownParent: $("#editModal")
                    }).on("change", function ()
                    {
                        var type = $(this).val();
                        $.ajax({
                            url: `/subtipos-software/${type}/get`.proto().parseURL()
                        }).done(function (result) {
                            $("#editSoftwareSubType").empty().attr("disabled", false);
                            $("#editSoftwareSubType").select2({
                                data: result,
                                dropdownParent: $("#editModal")
                            });
                        })

                        var softwareId = $("#SoftwareId").val();
                        $.ajax({
                            url: `/admin/computadoras/software/${softwareId}/get`.proto().parseURL(),
                            type: "GET"
                        }).done(function (result) {
                            $("#edit-form select[name=SubTypeId]").val(result.subTypeId).trigger('change');
                        })
                    });
                });
            }
        },
    };
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.softwares.reload();
            });
        }
    };
    var events = {
        init: function () {
            $("#addSoftware").on('click', function () {
                modal.create.show();
            });
        }
    };
    return {
        init: function () {
            datatable.init();
            search.init();
            events.init();
            select2.init();
        }
    }
}();

$(function () {
    InitApp.init();
})