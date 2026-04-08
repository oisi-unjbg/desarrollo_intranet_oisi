var InitApp = function () {
    var defaultEconomicActivityDivisionId = null;
    var datatable = {
        economicActivity: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/admin/actividad-economica/datatable/get`.proto().parseURL(),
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
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Nombre",
                        data: "name"
                    },
                    {
                        title: "División",
                        data: "economicActivityDivision"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            //Edit
                            template += `<button  type="button"  `;
                            template += "class='btn btn-info ";
                            template += "m-btn btn-sm m-btn--icon btn-edit' ";
                            template += " data-id='" + data.id + "'>";
                            template += "<span><i class='la la-edit'></i><span>Editar</span></span></button> ";
                            //Delete
                            template += `<button  type="button"  `;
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
            this.economicActivity.init();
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

                        datatable.economicActivity.reload();
                        modal.create.clear();
                    }).fail(function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                        $("#btnSave").removeLoader();
                        //if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                        //else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                        //$("#add_form_msg").removeClass("m--hide").show();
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
                $(`#add-form select[name=EconomicActivitySectionId]`).val(0).trigger("change", [true]);
                select.economicActivityDivision.add.clear();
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

                        datatable.economicActivity.reload();
                        modal.edit.clear();
                    }).fail(function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                        $("#btnEdit").removeLoader();
                        //if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                        //else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                        //$("#add_form_msg").removeClass("m--hide").show();
                    }).always(function () {
                        $("#btnEdit").removeLoader();
                    });
                }
            }),
            load: function (id) {
                $.ajax({
                    url: `/admin/actividad-economica/${id}/detalle`.proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#edit-form input[name=Name]").val(result.name);
                    $("#edit-form input[name=Id]").val(result.id);
                    $("#edit-form input[name=Code]").val(result.code);
                    if (!(result.economicActivitySectionId == null || result.economicActivitySectionId == '')) {
                        $("#edit-form select[name=EconomicActivitySectionId]").val(result.economicActivitySectionId).trigger("change");
                    }
                    if (!(result.economicActivityDivisionId == null || result.economicActivityDivisionId == '')) {
                        defaultEconomicActivityDivisionId = result.economicActivityDivisionId;
                    }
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
                $(`#add-form select[name=EconomicActivitySectionId]`).val(0).trigger("change", [true]);
                select.economicActivityDivision.edit.clear();
                modal.edit.object.resetForm();
            },
        },
        delete: function (id) {
            swal({
                title: "¿Está seguro?",
                text: "La actividad económica será eliminada.",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí, eliminarla",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar",
                showLoaderOnConfirm: true,
                preConfirm: () => {
                    return new Promise((resolve) => {
                        $.ajax({
                            url: ("/admin/actividad-economica/eliminar").proto().parseURL(),
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function (result) {
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "La actividad económica ha sido eliminada con exito",
                                    confirmButtonText: "Excelente"
                                }).then(datatable.economicActivity.reload());
                            },
                            error: function (errormessage) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: "La actividad económica presenta información relacionada"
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
                datatable.economicActivity.reload();
            });
        }
    };
    var select = {
        init: function () {
            this.economicActivitySection.init();
            this.economicActivityDivision.init();
        },
        economicActivitySection: {
            init: function () {
                this.add.init();
                this.edit.init();
            },
            add: {
                init: function () {
                    this.load();
                    this.events();
                },
                load: function () {
                    $.ajax({
                        url: `/actividades-economicas-por-seccion/get`.proto().parseURL(),
                        type: "GET",
                    }).then(function (result) {
                        $(`#add-form select[name=EconomicActivitySectionId]`).select2({
                            data: result,
                            dropdownParent: $('#addModal')
                        });
                    });
                },
                events: function () {
                    $(`#add-form select[name=EconomicActivitySectionId]`).on("change", function (e, state) {
                        //Si estado es True , estamos haciendo el cambio por código
                        if (typeof state != 'undefined' && state) {
                            return false;
                        }
                        //Si estado es falso , cambio por UI
                        let economicActivitySectionId = $(this).val();
                        select.economicActivityDivision.add.load(economicActivitySectionId);
                    });
                }
            },
            edit: {
                init: function () {
                    this.load();
                    this.events();
                },
                load: function () {
                    $.ajax({
                        url: `/actividades-economicas-por-seccion/get`.proto().parseURL(),
                        type: "GET",
                    }).then(function (result) {
                        $(`#edit-form select[name=EconomicActivitySectionId]`).select2({
                            data: result,
                            dropdownParent: $('#editModal')
                        });
                    });
                },
                events: function () {
                    $(`#edit-form select[name=EconomicActivitySectionId]`).on("change", function (e, state) {
                        //Si estado es True , estamos haciendo el cambio por código
                        if (typeof state != 'undefined' && state) {
                            return false;
                        }

                        defaultEconomicActivityDivisionId = null;
                        //Si estado es falso , cambio por UI
                        let economicActivitySectionId = $(this).val();
                        select.economicActivityDivision.edit.load(economicActivitySectionId);
                    });
                }
            }

        },
        economicActivityDivision: {
            init: function () {
                this.add.init();
                this.edit.init();
            },
            add: {
                init: function () {
                    $(`#add-form select[name=EconomicActivityDivisionId]`).select2();
                },
                clear: function () {
                    $(`#add-form select[name=EconomicActivityDivisionId]`).empty();
                    $(`#add-form select[name=EconomicActivityDivisionId]`).html(`<option value="0" selected disabled>Seleccione una actividad económica por división</option>`);
                },
                load: function (id) {
                    this.clear();
                    $.ajax({
                        url: `/actividades-economicas-por-division/get`.proto().parseURL(),
                        type: "GET",
                        data: {
                            economicActivitySectionId: id
                        }
                    }).then(function (result) {
                        $(`#add-form select[name=EconomicActivityDivisionId]`).select2({
                            data: result,
                            dropdownParent: $('#addModal')
                        });
                    });
                }
            },
            edit: {
                init: function () {
                    $(`#edit-form select[name=EconomicActivityDivisionId]`).select2();
                },
                clear: function () {
                    $(`#edit-form select[name=EconomicActivityDivisionId]`).empty();
                    $(`#edit-form select[name=EconomicActivityDivisionId]`).html(`<option value="0" selected disabled>Seleccione una actividad económica por división</option>`);
                },
                load: function (id) {
                    this.clear();
                    $.ajax({
                        url: `/actividades-economicas-por-division/get`.proto().parseURL(),
                        type: "GET",
                        data: {
                            economicActivitySectionId: id
                        }
                    }).then(function (result) {
                        $(`#edit-form select[name=EconomicActivityDivisionId]`).select2({
                            data: result,
                            dropdownParent: $('#editModal')
                        });

                        if (!(defaultEconomicActivityDivisionId == null || defaultEconomicActivityDivisionId == '')) {
                            $(`#edit-form select[name=EconomicActivityDivisionId]`).val(defaultEconomicActivityDivisionId).trigger("change");
                        }
                    });
                }
            }
        }
    };
    return {
        init: function () {
            datatable.init();
            search.init();
            modal.init();
            select.init();
        }
    }
}();

$(function () {
    InitApp.init();
})