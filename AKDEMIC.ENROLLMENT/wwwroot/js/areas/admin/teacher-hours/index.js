var EquipmentTable = function () {
    var datatable;

    var formRequestValidation = $("#equipment-form").validate();

    var options = {
        ajax: {
            url: ('/admin/horas-pedagogicas/get').proto().parseURL(),
            type: "GET"
        },
        columns: [
            {
                data: 'starttime',
                title: 'Hora de Inicio'
            },
            {
                data: 'endtime',
                title: 'Hora de Fin'
            },
            {
                data: null,
                title: 'Opciones',
                render: function (row) {
                    return '<button data-id="' + row.id + '" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit" title="Editar"><span><i class="la la-pencil"></i><span>Editar</span></span></button> <button data-id="' + row.id + '" class="btn btn-danger btn-sm m-btn m-btn--icon btn-eliminar" title="Eliminar"><span><i class="la la-trash"></i><span>Eliminar</span></span></button>'

                }
            }
        ]
    };

    $("#StartTime, #EndTime").timepicker("setTime", "7:00 AM");

    var events = {
        init: function () {
            datatable.on("click",
                ".btn-edit",
                function () {
                    var id = $(this).data("id");
                    modal.edit(id);
                });

            datatable.on("click",
                ".btn-eliminar",
                function () {
                    var id = $(this).data("id");
                    modal.remove(id);
                });

            $(".btn-add").on("click",
                function () {
                    modal.add();
                });
        }
    };

    var modal = {
        add: function () {
            $("#equipment_modal").modal("toggle");

            $("#equipment-form").find("input").prop("disabled", false);

            $("#equipment_modal").one("hidden.bs.modal",
                function (e) {
                    modal.reset();
                });
        },
        edit: function (id) {
            $("#equipment_modal").modal("toggle");

            $("#equipment_modal").one("shown.bs.modal",
                function (e) {

                    $("#equipment-form").find("input").prop("disabled", true);

                    mApp.block("#equipment_modal .modal-content", { type: "loader", message: "Cargando..." });

                    $.ajax({
                        url: (`/admin/horas-pedagogicas/get/${id}`).proto().parseURL()
                    }).done(function (result) {

                        var formElements = $("#equipment-form").get(0).elements;
                        formElements["Id"].value = id;

                        $("#equipment-form").find("input").prop("disabled", false);

                        formElements["StartTime"].value = result.starttime;
                        formElements["EndTime"].value = result.endtime;

                        mApp.unblock("#equipment_modal .modal-content");
                    });
                });
            $("#equipment_modal").one("hidden.bs.modal",
                function (e) {
                    modal.reset();
                });
        },
        remove: function (id) {
            swal({
                title: "¿Está seguro?",
                text: "El bloque de horas será eliminado",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Si, eliminar",
                cancelButtonText: "Cancelar",
                showLoaderOnConfirm: true,
                allowOutsideClick: () => !swal.isLoading(),
                preConfirm: () => {
                    return new Promise((resolve) => {
                        $.ajax({
                            url: `${location.pathname}/${id}/remove/post`
                                .proto().parseURL(),
                            type: "POST",
                            success: function (result) {
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "El bloque de horas fue eliminado.",
                                    confirmButtonText: "Excelente"
                                });
                                datatable.reload();
                            },
                            error: function (errormessage) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: errormessage.responseText
                                });
                            }
                        });
                    });
                }
            });
        },
        reset: function () {
            $("#equipment_form_msg").addClass("m--hide").hide();
            formRequestValidation.resetForm();
        },
        begin: function () {
            $("#equipment_modal input").attr("disabled", true);
            $("#btnSave").addLoader();
        },
        complete: function () {
            $("#equipment_modal input").attr("disabled", false);
            $("#btnSave").removeLoader();
        },
        success: function (e) {
            $('#equipment_modal').modal("toggle");
            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
            datatable.reload();
        },
        failure: function (e) {
            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            if (e.responseText != null) $("#equipment_form_msg_txt").html(e.responseText);
            else $("#equipment_form_msg_txt").html(_app.constants.ajax.message.error);
            $("#equipment_form_msg").removeClass("m--hide").show();
        }
    };

    return {
        init: function () {
            datatable = $("#ajax_data").DataTable(options);
            events.init();
        },
        submit: {
            begin: function () {
                modal.begin();
            },
            complete: function () {
                modal.complete();
            },
            success: function (e) {
                modal.success(e);
            },
            failure: function (e) {
                modal.failure(e);
            }
        }
    };
}();

$(function () {
    EquipmentTable.init();
});