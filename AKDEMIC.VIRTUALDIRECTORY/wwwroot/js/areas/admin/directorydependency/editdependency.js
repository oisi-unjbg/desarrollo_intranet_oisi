var InitApp = function(){
    var dependencyId = $("#Id").val();
    var datatable = {
        usersincharge:{
            object: null,
            options: getSimpleDataTableConfiguration({
                url: `/admin/directorio-area/${dependencyId}/trabajadores/get`.proto().parseURL(),
                data: function (data) {
                    data.search = $("#search").val();
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Nombre",
                        data: "name"
                    },
                    {
                        title: "Correo",
                        data: "email"
                    },
                    {
                        title: "Teléfono",
                        data: "phoneNumber"
                    },
                    {
                        title: "Anexo",
                        data: "annex"
                    },
                    {
                        title: "Cargo",
                        data: "charge"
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
                                //Detail
                                template += "<button ";
                                template += "class='btn btn-brand ";
                                template += "m-btn btn-sm m-btn--icon btn-detail' ";
                                template += " data-id='" + data.id + "'>";
                                template += "<span><i class='la la-eye'></i><span>Ver Detalle</span></span></button> ";
                                //Delete
                                template += "<button ";
                                template += "class='btn btn-danger btn-delete ";
                                template += "m-btn btn-sm  m-btn--icon-only' ";
                                template += " data-id='" + data.id + "'>";
                                template += "<i class='la la-trash'></i></button>";
                            return template;
                        } 
                    }
                ]

            }),
            init: function () {
                datatable.usersincharge.object = $("#data-table").DataTable(datatable.usersincharge.options);
                $('#data-table').on('click', '.btn-edit', function (e) {
                    var id = $(this).data('id');
                    formUserInCharge.edit.show(id);
                });

                $('#data-table').on('click', '.btn-delete', function (e) {
                    var id = $(this).data("id");
                    formUserInCharge.delete(id);
                });
                $('#data-table').on('click', '.btn-detail', function (e) {
                    var id = $(this).data("id");
                    formUserInCharge.detail.show(id);
                });
            },
            reload: function () {
                datatable.usersincharge.object.ajax.reload();
            }
        }
    };
    var formUserInCharge = {
        create: {
            object: $("#add-form").validate({
                submitHandler: function(e){
                    mApp.block("#add_user_modal");
                    var formElements = $("#add-form").get(0).elements;
                    var formData = new FormData();
                    formData.append('Fields.Name', formElements["Add_Name"].value);
                    formData.append('Fields.PhoneNumber', formElements["Add_PhoneNumber"].value);
                    formData.append('Fields.Email', formElements["Add_Email"].value);
                    formData.append('Fields.Annex', formElements["Add_Annex"].value);
                    formData.append('Fields.ChargeId', formElements["Add_ChargeId"].value);
                    formData.append('Id', dependencyId);
                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        cache: false,
                        contentType: false,
                        processData: false,
                        data: formData
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.usersincharge.reload();
                        formUserInCharge.create.clear();
                    }).fail(function (error) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                        else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                        $("#add_form_msg").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#add_user_modal");
                    });
                }
            }),
            show: function () {
                $("#add_user_modal").modal("toggle");
                $("#add_user_modal").one("hidden.bs.modal",
                    function (e) {
                        formUserInCharge.create.clear();
                    });
            },
            clear: function () {
                formUserInCharge.create.object.resetForm();
            },
        },
        edit: {
            object: $("#edit-form").validate({
                submitHandler: function (e) {
                    mApp.block("#edit_user_modal");
                    var formElements = $("#edit-form").get(0).elements;
                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: {
                            name: formElements["Fields_Name"].value,
                            phoneNumber: formElements["Fields_PhoneNumber"].value,
                            email: formElements["Fields_Email"].value,
                            annex: formElements["Fields_Annex"].value,
                            chargeId: $("#edit-form select[id='Fields_ChargeId']").val(),
                            id: formElements["Fields_Id"].value
                        }
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.usersincharge.reload();
                        formUserInCharge.create.clear();
                    }).fail(function (error) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (error.responseText !== null && error.responseText !== "") $("#edit_form_msg_txt").html(error.responseText);
                        else $("#edit_form_msg_txt").html(_app.constants.ajax.message.error);
                        $("#edit_form_msg").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#edit_user_modal");
                    });
                }
            }),
            load: function(id){
                $(".select2-charges").prop("disabled", false);
                $(".m-input").prop("disabled", false);

                mApp.block("#edit_user_modal .modal-content", { type: "loader", message: "Cargando..." });
                $.ajax({
                    url: `/admin/directorio-area/trabajador/${id}/get`.proto().parseURL()
                }).done(function (result) {
                    var formElements = $("#edit-form").get(0).elements;
                    formElements["Fields_Name"].value = result.name;
                    formElements["Fields_Email"].value = result.email;
                    formElements["Fields_PhoneNumber"].value = result.phoneNumber;
                    formElements["Fields_Annex"].value = result.annex;
                    $("#edit-form select[id='Fields_ChargeId']").val(result.chargeId).trigger("change");
                    mApp.unblock("#edit_user_modal .modal-content");
                });
            },
            show: function (id) {
                $("#edit_user_modal").modal("toggle");
                $("#edit_user_modal").one("shown.bs.modal",
                    function (e) {
                        $("#edit-form input[id='Fields_Id']").val(id);
                        formUserInCharge.edit.load(id);
                    });
                $("#edit_user_modal").one("hidden.bs.modal",
                    function (e) {
                        formUserInCharge.edit.clear();
                    });
            },
            clear: function () {
                formUserInCharge.edit.object.resetForm();
            }
        },
        detail: {
            load: function (id) {
                $(".select2-charges").prop("disabled", true);
                $(".m-input").prop("disabled", true);

                mApp.block("#detail_user_modal .modal-content", { type: "loader", message: "Cargando..." });
                $.ajax({
                    url: `/admin/directorio-area/trabajador/${id}/get`.proto().parseURL()
                }).done(function (result) {
                    var formElements = $("#detail-form").get(0).elements;
                    formElements["Fields_Name"].value = result.name;
                    formElements["Fields_Email"].value = result.email;
                    formElements["Fields_PhoneNumber"].value = result.phoneNumber;
                    formElements["Fields_Annex"].value = result.annex;
                    $("#detail-form select[id='Fields_ChargeId']").val(result.chargeId).trigger("change");
                    mApp.unblock("#detail_user_modal .modal-content");
                });
            },
            show: function (id) {
                $("#detail_user_modal").modal("toggle");
                $("#detail_user_modal").one("shown.bs.modal",
                    function (e) {
                        formUserInCharge.detail.load(id);
                    });
            }
        },
        delete: function (id) {
            swal({
                title: "¿Está seguro?",
                text: "El registro de directorio para este trabajador será eliminada.",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí, eliminarlo",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar",
                showLoaderOnConfirm: true,
                preConfirm: () => {
                    return new Promise((resolve) => {
                        $.ajax({
                            url: ("/admin/directorio-area/eliminar").proto().parseURL(),
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function (result) {
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "El registro de directorio para este trabajador ha sido eliminada con exito",
                                    confirmButtonText: "Excelente"
                                }).then(datatable.usersincharge.reload());
                            },
                            error: function (errormessage) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: "El registro de directorio para este trabajador presenta información relacionada"
                                });
                            }
                        });
                    });
                },
                allowOutsideClick: () => !swal.isLoading()
            });
        },
        events: function () {
            $(".btn-add").on("click",
                function() {
                    $("#add-form select[id='Add_ChargeId']").val("").trigger("change");
                    formUserInCharge.create.show();
                });
        },
        init :function(){
            formUserInCharge.events();
        }
    };
    var formDependency = {
        edit: {
            object: $("#edit-dependency").validate({
                submitHandler: function (form, e) {
                    e.preventDefault();
                    var formElements = $("#edit-dependency").get(0).elements;
                    $("#edit-dependency input").attr("disabled", true);
                    $("#edit-dependency select").attr("disabled", true);
                    $("#btnSave").addLoader();
                    $.ajax({
                        url: $(form).attr("action"),
                        type: "POST",
                        data: {
                            name: formElements["Name"].value,
                            phoneNumber: formElements["PhoneNumber"].value,
                            email: formElements["Email"].value,
                            annex: formElements["Annex"].value,
                            id: formElements["Id"].value
                        }
                    }).done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    }).fail(function (error) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#edit-dependency_msg_txt").html(e.responseText);
                        else $("#edit-dependency_msg_txt").html(_app.constants.ajax.message.error);
                        $("#edit-dependency_msg").removeClass("m--hide").show();
                    }).always(function () {
                        $("#edit-dependency input").attr("disabled", false);
                        $("#edit-dependency select").attr("disabled", false);
                        $("#btnSave").removeLoader();
                    });
                }
            })
        }
    };
    var search = {
        init: function () {
            $("#search").donetyping(function () {
                datatable.usersincharge.object.ajax.reload();
            });
        }
    };
    var select2 = {
        init: function () {
            this.charges.init();
        },
        charges: {
            init: function () {
                $.ajax({
                    url: ("/directorycharges/get").proto().parseURL()
                }).done(function (result) {
                    $(".select2-charges").select2({
                        data: result.items,
                        minimumResultsForSearch: -1
                    });
                });
            }
        }
    };
    return {
        init: function () {
            datatable.usersincharge.init();
            search.init();
            formUserInCharge.init();
            select2.init();
        }
    };
}();

$(function () {
    InitApp.init();
});