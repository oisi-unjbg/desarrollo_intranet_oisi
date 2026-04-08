var InitApp = function () {
    var datatable = {
        equipments: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/admin/otros-equipos/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.searchValue = $("#search").val();
                        data.dependencyId = $("#select_dependency").val();
                    }
                },
                dom: 'Bfrtip',
                buttons: [
                    'csv', 'excel', 'pdf'
                ],
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Código",
                        data: "name"
                    },
                    {
                        title: "Marca",
                        data: "brand"
                    },
                    {
                        title: "Modelo",
                        data: "model"
                    },
                    {
                        title: "Año del Modelo",
                        data: "yearModel"
                    },
                    {
                        title: "Fecha de Compra",
                        data: "purchaseDate"
                    },
                    {
                        title: "Estado",
                        data: "state"
                    },
                    {
                        title: "Dependencia",
                        data: "dependency"
                    },
                    {
                        title: "Tipo de Equipo",
                        data: "equipmentType"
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
            this.equipments.init();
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

                        datatable.equipments.reload();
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

                        datatable.equipments.reload();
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
                    url: `/admin/otros-equipos/${id}/detalle`.proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    console.log(result);
                    $("#edit-form input[name=Id]").val(result.id);
                    $("#edit-form input[name=Name]").val(result.name);
                    $("#edit-form input[name=Brand]").val(result.brand);
                    $("#edit-form input[name=Model]").val(result.model);
                    $("#edit-form input[name=YearModel]").val(result.yearModel)
                    $("#edit-form input[name=PurchaseDate]").datepicker("setDate", result.purchaseDate);
                    $("#edit-form select[name=StateId]").val(result.stateId).trigger('change');
                    $("#edit-form select[name=PersonalId]").val(result.personalId).trigger('change');
                    $("#edit-form select[name=DependencyId]").val(result.dependencyId).trigger('change');
                    $("#edit-form select[name=EquipmentTypeId]").val(result.equipmentTypeId).trigger('change');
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
        delete: function (id) {
            swal({
                title: "¿Está seguro?",
                text: "El tipo de equipo será eliminada.",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí, eliminarlo",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar",
                showLoaderOnConfirm: true,
                preConfirm: () => {
                    return new Promise((resolve) => {
                        $.ajax({
                            url: ("/admin/otros-equipos/eliminar").proto().parseURL(),
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function (result) {
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "El equipo ha sido eliminada con exito",
                                    confirmButtonText: "Excelente"
                                }).then(datatable.equipments.reload());
                            },
                            error: function (errormessage) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: "El equipo presenta información relacionada"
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
            this.dependencies.init();
            this.states.init();
            this.computerPersonal.init();
            this.types.init();
        },
        dependencies: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: `/dependencias/get`.proto().parseURL()
                }).done(function (result) {
                    $("#addDependency").select2({
                        data: result,
                        dropdownParent: $("#addModal")
                    });
                    $("#editDependency").select2({
                        data: result,
                        dropdownParent: $("#editModal")
                    });
                    $("#select_dependency").select2({
                        data: result,
                        allowClear: true,
                        placeholder: "Seleccionar dependencia"
                    }).on("change", function () {
                        datatable.equipments.reload();
                    });
                });
            }
        },
        states: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: `/estados-computadoras/get`.proto().parseURL()
                }).done(function (result) {
                    $("#addEquipmentState").select2({
                        data: result,
                        dropdownParent: $("#addModal")
                    });
                    $("#editEquipmentState").select2({
                        data: result,
                        dropdownParent: $("#editModal")
                    });
                })
            }
        },
        computerPersonal: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: `/personal-worker/get`.proto().parseURL()
                }).done(function (result) {
                    $("#addEquipmentPersonal").select2({
                        data: result,
                        dropdownParent: $("#addModal")
                    });
                    $("#editEquipmentPersonal").select2({
                        data: result,
                        dropdownParent: $("#editModal")
                    });
                })
            }
        },
        types: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: `/equipos/tipos/get`.proto().parseURL()
                }).done(function (result) {
                    $("#addEquipmentType").select2({
                        data: result,
                        dropdownParent: $("#addModal")
                    });
                    $("#editEquipmentType").select2({
                        data: result,
                        dropdownParent: $("#editModal")
                    });
                })
            }
        }

    };
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.equipments.reload();
            });
        }
    };
    var events = {
        init: function () {
            $("#addEquipment").on('click', function () {
                modal.create.show();
            });
        }
    };
    var datepicker = {
        init: function () {
            $("#PurchaseDate").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            });
        }
    };
    return {
        init: function () {
            datatable.init();
            search.init();
            modal.init();
            events.init();
            select2.init();
            datepicker.init();
        }
    }
}();

$(function () {
    InitApp.init();
})