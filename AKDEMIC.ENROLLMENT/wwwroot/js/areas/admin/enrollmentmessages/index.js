
var InitApp = function () {
    var modalEditId = "#edit_area_modal";
    var formEditId = "#edit-form";
    var formEditValidate = $(formEditId).validate({
        submitHandler: function (e) {
            edit.begin();
            var formData = new FormData(document.getElementById('edit-form'));
            formData.append(`Id`,$("#Id").val());
            formData.append(`WasAttended`, $(".specialty-checkbox").is(":checked"));
            $.ajax({
                url: $(e).attr("action"),
                type: "POST",
                contentType: false,
                processData: false,
                data: formData,
            })
                .done(function (data) {
                    edit.success();
                })
                .fail(function () {
                    edit.failure();
                })
                .always(function () {
                    edit.complete();
                });
        }
    });

    var edit = {
        load: function (id) {
            mApp.blockPage();
            $.ajax({
                url: `/admin/consultas/${id}/get`.proto().parseURL()
            }).done(function (result) {
                var formElements = $(formEditId)[0].elements;
                formElements["Id"].value = result.id;
                formElements["UserName"].value = result.username;
                formElements["UserName"].disabled = true;
                formElements["Name"].value = result.name;
                formElements["Name"].disabled = true;
                formElements["Email"].value = result.email;
                formElements["Email"].disabled = true;
                formElements["Message"].value = result.message;
                formElements["Message"].disabled = true;
                formElements["PhoneNumber"].value = result.phoneNumber;
                formElements["PhoneNumber"].disabled = true;
                formElements["Date"].value = result.date;
                formElements["Date"].disabled = true;
                //formElements["Fields_UserName"].value = result.username;

                $(".specialty-checkbox").prop("checked", result.wasAttended);

                mApp.unblockPage();
                $(modalEditId).modal("show");
                $(modalEditId).one("hidden.bs.modal",
                    function (e) {
                        formEditValidate.resetForm();
                    });
            });
        },
        reset: function () {
            formEditValidate.resetForm();
            $(".specialty-checkbox").prop("checked", false);
        },
        begin: function () {
            $(modalEditId + " input").attr("disabled", true);
            $("#btnEdit").addLoader();
        },
        complete: function () {
            $(modalEditId + " input").attr("disabled", false);
            $("#btnEdit").removeLoader();
        },
        success: function (e) {
            $(modalEditId).modal("toggle");
            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
            InitApp.datatable.reload();
        },
        failure: function (e) {
            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            if (e.responseText != null) $("#add_form_msg_txt").html(e.responseText);
            else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
            $("#add_form_msg").removeClass("m--hide").show();
        },
    };
    var datatable = {
        messages: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/consultas/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "date",
                        title: "Fecha"
                    },
                    {
                        data: "name",
                        title: "Nombre"
                    },
                    {
                        data: "phoneNumber",
                        title: "Teléfono"
                    },
                    {
                        data: "email",
                        title: "Correo"
                    },
                    {
                        data: "wasAttended",
                        title: "Resuelta",
                        render: function (data) {
                            if (data) {
                                return "Si";
                            }

                            return "No";
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            template +=
                                "<button class='btn btn-info m-btn btn-sm m-btn--icon btn-edit' data-id='" + data.id + "'><span><i class='la la-edit'></i><span>Editar</span></span></button> ";
                            //template +=
                            //    "<button class='btn btn-danger m-btn btn-sm m-btn--icon btn-delete' data-id='" + data.id + "'><span><i class='la la-trash'></i><span>Eliminar</span></span></button>";
                            return template;
                        }
                    }

                ],
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                $("#search").doneTyping(function () {
                    datatable.messages.reload();
                });

                $("#data-table").on("click",
                    ".btn-edit",
                    function () {
                        var dataId = $(this).data("id");
                        edit.load(dataId);
                    });

                //$("#data-table").on("click",
                //    ".btn-delete",
                //    function () {
                //        var dataId = $(this).data("id");
                //        swal({
                //            title: "¿Está seguro?",
                //            text: "La área será eliminada",
                //            type: "warning",
                //            showCancelButton: true,
                //            confirmButtonText: "Sí, eliminarla",
                //            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                //            cancelButtonText: "Cancelar",
                //            showLoaderOnConfirm: true,
                //            allowOutsideClick: () => !swal.isLoading(),
                //            preConfirm: () => {
                //                return new Promise(() => {
                //                    $.ajax({
                //                        url: ("/admin/consultas/eliminar/post").proto().parseURL(),
                //                        type: "POST",
                //                        data: {
                //                            id: dataId
                //                        },
                //                        success: function () {
                //                            datatable.messages.reload();
                //                            swal({
                //                                type: "success",
                //                                title: "Completado",
                //                                text: "La área ha sido eliminada con éxito",
                //                                confirmButtonText: "Excelente"
                //                            });
                //                        },
                //                        error: function (e) {
                //                            swal({
                //                                type: "error",
                //                                title: "Error",
                //                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                //                                confirmButtonText: "Entendido",
                //                                text: "La área tiene información relacionada"
                //                            });
                //                        }
                //                    });
                //                });
                //            }
                //        });
                //    });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    return {
        init: function () {
            datatable.messages.init();
        },
        datatable: {
            reload: function () {
                datatable.messages.reload();
            }
        }
    };
}();


$(function () {
    InitApp.init();
});