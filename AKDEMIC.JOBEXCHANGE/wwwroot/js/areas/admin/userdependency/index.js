var userdependencyTable = function () {
    var id = "#userdependency-datatable";
    var datatable;
    var options = {
        search: {
            input: $("#search")
        },
        data: {
            type: "remote",
            source: {
                read: {
                    method: "GET",
                    url: "/admin/usuariosdependencias/get".proto().parseURL()
                }
            }
        },
        columns: [
            {
                field: "userName",
                title: "Usuario",
                width: 120
            },
            {
                field: "name",
                title: "Nombres",
                width: 100
            },
            {
                field: "paternalSurname",
                title: "Apellido Paterno",
                width: 100
            },
            {
                field: "maternalSurname",
                title: "Apellido Materno",
                width: 100
            },
            {
                field: "dni",
                title: "DNI",
                textAlign: "center",
                width: 100
            },
            {
                field: "roles",
                title: "Rol(es)",
                width: 100
            },
            {
                field: "options",
                title: "Opciones",
                width: 250,
                sortable: false, // disable sort for this column
                filterable: false, // disable or enable filtering
                template: function (row) {
                    return `<button data-toggle='modal' data-target='#edit_userdependency_modal' data-id="${
                        row.id
                    }" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit" title="Editar"><span><i class="la la-edit"></i><span>Asignar Dependencias</span></span></button>`;
                }
            }
        ]
    }
 
    var events = {
        init: function () {
            $(".btn-edit").on("click",
            function () {
                var dataId = $(this).data("id");
                $("#Id").val(dataId);
                Form.Edit.show(dataId);
                select2.dependencies.load(dataId);
            });
     
        }
    }
    var loadDatatable = function () {
        if (datatable !== undefined)
            datatable.destroy();
        options.data.source.read.url = ("/admin/usuariosdependencias/get").proto().parseURL();
        datatable = $(id).mDatatable(options);
        $(datatable).on("m-datatable--on-layout-updated", function () {
            events.init();
        });
    };
    return {
        init: function () {
            loadDatatable();
        },
        reload: function () {
            datatable.reload();
        }
    }
}();
var select2 = {
    dependencies: {
        init: function () {
            $.ajax({
                url: ("/dependencias/get").proto().parseURL()
            }).done(function (data) {
                $(".select2-dependencies").select2({
                    placeholder: "Dependencias",
                    minimumInputLength: 0,
                    data: data.items
                });
            });
        },
        load: function (id) {
            mApp.block(".m-content", { type: "loader", message: "Cargando..." });
            $.ajax({
                url: ("/admin/usuariosdependencias/" + id + "/dependencias/get").proto().parseURL()
            }).done(function (data) {
                var selectedValues = [];
                data.items.forEach(function (item) {
                    selectedValues.push(item.id);
                });
                $(".select2-dependencies").val(selectedValues).trigger("change");
            }).always(function (result) {
                mApp.unblock(".m-content");
            });
        }
    }
}
var Form = function () {
    var modalCreateId = "#add_userdependency_modal";
    var formCreateId = "#add-userdependency-form";
    var formCreateValidate;

    var modalEditId = "#edit_userdependency_modal";
    var formEditId = "#edit-userdependency-form";
    var formEditValidate;
    var events = {
        init: function () {
            $(".btn-add").on("click",
                function () {

                    $(modalCreateId).one("hidden.bs.modal", function () {
                        form.reset.create();
                    });
                });
        }
    }
    var form = {
        submit: {
            create: function (formElements) {
                var data = $(formElements).serialize();
                $(`${modalCreateId} input, ${modalCreateId} select`).attr("disabled", true);
                $("#btnCreate").addLoader();
                $.ajax({
                    url: $(formElements).attr("action"),
                    type: "POST",
                    data: data
                }).always(function () {
                    $(`${modalCreateId} input, ${modalCreateId} select`).attr("disabled", false);
                    $("#btnCreate").removeLoader();
                }).done(function () {
                    $(modalCreateId).modal("toggle");
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    userdependencyTable.reload();
                }).fail(function (e) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    if (e.responseText != null) $("#add_form_msg_txt").html(e.responseText);
                    else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                    $("#add_form_msg").removeClass("m--hide").show();
                });
            },
            edit: function (formElements) {
                var data = $(formElements).serialize();

                $(`${modalEditId} input, ${modalEditId} select`).attr("disabled", true);
                $("#btnEdit").addLoader();
                $.ajax({
                    url: $(formElements).attr("action"),
                    type: "POST",
                    data: data
                }).always(function () {
                    $(`${modalEditId} input, ${modalEditId} select`).attr("disabled", false);
                    $("#btnEdit").removeLoader();
                }).done(function () {
                    $(modalEditId).modal("toggle");
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    userdependencyTable.reload();
                }).fail(function (e) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    if (e.responseText != null) $("#edit_form_msg_txt").html(e.responseText);
                    else $("#edit_form_msg_txt").html(_app.constants.ajax.message.error);
                    $("#edit_form_msg").removeClass("m--hide").show();
                });
            }
        },
        reset: {
            create: function () {
                $("#add_form_msg").addClass("m--hide").hide();
                formCreateValidate.resetForm();
            },
            edit: function () {
                $("#edit_form_msg").addClass("m--hide").hide();
                formEditValidate.resetForm();
            }
        },
        show: {
            edit: function (id) {
                //mApp.blockPage();
                //$.ajax({
                //    url: `/admin/categoria/${id}/get`.proto().parseURL()
                //}).done(function (result) {
                //    var formElements = $(formEditId).get(0).elements;
                //    formElements["Edit_Id"].value = result.id;
                //    formElements["Edit_Name"].value = result.name;

                //    mApp.unblockPage();
                //    $(modalEditId).one("hidden.bs.modal", function () {
                //        form.reset.edit();
                //    });
                //}).fail(function (error) {
                //    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                //});
            }
        }
    }


    var validate = {
        init: function () {
            this.create.init();
            this.edit.init();
        },
        create: {
            init: function () {
                formCreateValidate = $(formCreateId).validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        form.submit.create(formElement);
                    }
                });
            }
        },
        edit: {
            init: function () {
                formEditValidate = $(formEditId).validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        form.submit.edit(formElement);
                    }
                });
            }
        }
    }
    return {
        init: function () {
            validate.init();
            events.init();
        },
        Edit: {
            show: function (id) {
                form.show.edit(id);
            }
        }
    }
}();
$(function () {
    userdependencyTable.init();
    Form.init();
    select2.dependencies.init();
});