var TeachingLoadType = function () {

    var typesDatatable = null;
    var createForm = null;
    var editForm = null;

    var options = {
        pageLength: 50,
        ajax: {
            url: "/admin/tipos-de-carga/get".proto().parseURL(),
            data: function (d) {
                d.category = $("#category-filter").val();
            }
        },
        columns: [
            { title: "Categoría", data: "category" },
            { title: "Nombre", data: "name" },
            {
                title: "Estado",
                data: "enabled",
                orderable: false,
                render: function (row) {
                    if (row) {
                        return `<span class="m-badge m-badge--primary m-badge--wide">Habilitado</span>`;
                    } else {
                        return `<span class="m-badge m-badge--metal m-badge--wide">Bloqueado</span>`;
                    }
                }

            },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit">`;
                    tmp += `<span><i class="la la-edit"></i><span>Editar</span></span></button> `;
                    tmp += `<button data-id="${row.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete">`;
                    tmp += `<span><i class="la la-trash"></i><span>Eliminar</span></span></button> `;
                    return tmp;
                }
            }
        ]
    };

    var datatable = {
        init: function () {
            if (typesDatatable === null) {
                typesDatatable = $(".types-datatable").DataTable(options);
                this.initEvents();
            }
            else {
                typesDatatable.ajax.reload();
            }
        },
        initEvents: function () {
            typesDatatable.on("click", ".btn-edit", function () {
                let id = $(this).data("id");
                form.edit.load(id);
            });

            typesDatatable.on("click", ".btn-delete", function () {
                let id = $(this).data("id");
                swal({
                    title: "¿Está seguro?",
                    text: "El tipo de carga será eliminado permanentemente",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Sí, eliminarlo",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar",
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: `/admin/tipos-de-carga/eliminar/post`.proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function (result) {
                                    typesDatatable.ajax.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "El tipo de carga ha sido eliminado con éxito",
                                        confirmButtonText: "Excelente"
                                    });
                                },
                                error: function (errormessage) {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: "Ocurrió un error al intentar eliminar el tipo de carga"
                                    });
                                }
                            });
                        });
                    }
                });
            });
        }
    };

    var select2 = {
        init: function () {
            this.categories.init();
        },
        categories: {
            init: function () {
                $(".select2-categories")
                    .select2({
                        minimumResultsForSearch: -1
                    });
                $("#category-filter").on("change", function () {
                    datatable.init();
                }).trigger("change");
            }
        }
    };

    var form = {
        add: {
            submit: function (formElement) {
                var data = $(formElement).serialize();
                $(formElement).find(".btn-submit").addLoader();
                $(formElement).find("input, select, textarea").prop("disabled", true);
                $.ajax({
                    data: data,
                    type: "POST",
                    url: $(formElement).attr("action")
                })
                    .always(function () {
                        $(formElement).find(".btn-submit").removeLoader();
                        $(formElement).find("input, select, textarea").prop("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        typesDatatable.ajax.reload();
                        $("#add-modal").modal("hide");
                    })
                    .fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#createAlertText").html(e.responseText);
                        else $("#createAlertText").html(_app.constants.ajax.message.error);
                        $("#createAlert").removeClass("m--hide").show();
                    });
            },
            reset: function () {
                createForm.resetForm();
                $("#createAlert").addClass("m--hide").hide();
                $("#Add_Category").prop("selectedIndex", 0).trigger("change");
            }
        },
        edit: {
            load: function (id) {
                mApp.blockPage();
                $.ajax({
                    url: `/admin/tipos-de-carga/${id}/get`.proto().parseURL()
                })
                    .always(function () {
                        mApp.unblockPage();
                    })
                    .done(function (result) {
                        console.log(result);
                        var formElements = $("#edit-form").get(0).elements;
                        formElements["Edit_Id"].value = id;
                        formElements["Edit_Name"].value = result.name;
                        $("#Edit_Category").val(result.category).trigger("change");
                        $("#Edit_Enabled").attr("checked", result.enabled);
                        $("#edit-modal").modal("show");
                    })
                    .fail(function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    });
            },
            submit: function (formElement) {
                var data = $(formElement).serialize();
                $(formElement).find(".btn-submit").addLoader();
                $(formElement).find("input, select, textarea").prop("disabled", true);
                $.ajax({
                    data: data,
                    type: "POST",
                    url: $(formElement).attr("action")
                })
                    .always(function () {
                        $(formElement).find(".btn-submit").removeLoader();
                        $(formElement).find("input, select, textarea").prop("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        typesDatatable.ajax.reload();
                        $("#edit-modal").modal("hide");
                    })
                    .fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#editAlertText").html(e.responseText);
                        else $("#editAlertText").html(_app.constants.ajax.message.error);
                        $("#editAlert").removeClass("m--hide").show();
                    });
            },
            reset: function () {
                editForm.resetForm();
                $("#editAlert").addClass("m--hide").hide();
                $("#Edit_Category").prop("selectedIndex", 0).trigger("change");
            }
        }
    };

    var validate = {
        init: function () {
            createForm = $("#add-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.add.submit(formElement);
                }
            });

            editForm = $("#edit-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.edit.submit(formElement);
                }
            });
        }
    };

    var events = {
        init: function () {
            $("#add-modal").on("hidden.bs.modal", function () {
                form.add.reset();
            });
            $("#edit-modal").on("hidden.bs.modal", function () {
                form.edit.reset();
            });
        }
    };

    return {
        init: function () {
            events.init();
            select2.init();
            validate.init();
        }
    };
}();

$(function () {
    TeachingLoadType.init();
});