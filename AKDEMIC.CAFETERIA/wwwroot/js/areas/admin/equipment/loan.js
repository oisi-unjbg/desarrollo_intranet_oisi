var EquipmentTable = function () {
    var datatable;

    var formRequestValidation = $("#equipment-form").validate();

    $("#cTeacherSearch").select2({
        width: "100%",
        dropdownParent: $("#equipment_modal"),
        placeholder: "Buscar un docente",
        ajax: {
            url: "/admin/docentes/select/filter/get",
            dataType: "json",
            data: function (params) {
                return {
                    term: params.term,
                    page: params.page
                };
            },
            processResults: function (data, params) {
                return {
                    results: data.items
                };
            },
            cache: true
        },
        escapeMarkup: function (markup) {
            return markup;
        },
        minimumInputLength: 3
    });

    $("#cEquipmentSearch").select2({
        width: "100%",
        dropdownParent: $("#equipment_modal"),
        placeholder: "Buscar un equipo",
        ajax: {
            url: "/admin/equipos/select/filter/get",
            dataType: "json",
            data: function (params) {
                return {
                    term: params.term,
                    page: params.page
                };
            },
            processResults: function (data, params) {
                return {
                    results: data.items
                };
            },
            cache: true
        },
        escapeMarkup: function (markup) {
            return markup;
        },
        minimumInputLength: 3
    });

    var options = {
        search: {
            input: $('#search')
        },
        data: {
            type: 'remote',
            source: {
                read: {
                    method: 'GET',
                    url: (('/admin/equipos/prestamos/get/')).proto().parseURL(),
                },
            },
            pageSize: 10,
            saveState: {
                cookie: true,
                webstorage: true
            }
        },
        columns: [
            {
                field: 'equipment',
                title: 'Equipo',
                width: 200
            },
            {
                field: 'teacher',
                title: 'Docente',
                width: 100
            },
            {
                field: 'date',
                title: 'Fecha',
                width: 70
            },
            {
                field: 'options',
                title: 'Opciones',
                width: 200,
                sortable: false,
                filterable: false,
                template: function (row) {
                    if (!row.borrowed) {
                        return '<button data-id="' + row.id + '" class="btn btn-error btn-sm m-btn m-btn--icon btn-detail" title="Editar"><span><i class="la la-list-alt"></i><span>Detalle</span></span></button>'
                    }
                    else {
                        return '<button data-id="' + row.id + '" class="btn btn-info btn-sm m-btn m-btn--icon btn-return" title="Devolver"><span><i class="la la-check-square"></i><span>Devolver</span></span></button>'
                    }
                }
            }
        ]
    };

    var events = {
        init: function () {
            datatable.on("click",
                ".btn-detail",
                function () {
                    var id = $(this).data("id");
                    modal.detail(id);
                });

            datatable.on("click",
                ".btn-return",
                function () {
                    var id = $(this).data("id");
                    modal._return(id);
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

            $("#btnSave").show();
            $("#equipment-form").find("input").prop("disabled", false);
            $("#equipment-form").find("select").prop("disabled", false);
            $("#equipment-form").find("textarea").prop("disabled", false);

            $("#equipment_modal").one("hidden.bs.modal",
                function (e) {
                    modal.reset();
                });
        },
        detail: function (id) {
            $("#equipment_modal").modal("toggle");
            $("#btnSave").hide();
            $("#equipment_modal").one("shown.bs.modal",
                function (e) {

                    mApp.block("#equipment_modal .modal-content", { type: "loader", message: "Cargando..." });

                    $("#equipment-form").find("input").prop("disabled", true);
                    $("#equipment-form").find("select").prop("disabled", true);
                    $("#equipment-form").find("textarea").prop("disabled", true);
                    

                    $.ajax({
                        url: (`/admin/equipos/prestamos/${id}/get`).proto().parseURL()
                    }).done(function (result) {

                        var formElements = $("#equipment-form").get(0).elements;

                        var newTeacherOption = new Option(result.teacher, result.teacherId, true, true);
                        $('#cTeacherSearch').append(newTeacherOption).trigger('change');

                        var newEquipmentOption = new Option(result.equipment, result.equipmentId, true, true);
                        $('#cEquipmentSearch').append(newEquipmentOption).trigger('change');

                        formElements["Observation"].value = result.observation;

                        mApp.unblock("#equipment_modal .modal-content");
                    });
                });
            $("#equipment_modal").one("hidden.bs.modal",
                function (e) {
                    modal.reset();
                });
        },
        _return: function (id) {
            swal({
                title: "¿Registrar devolución?",
                text: "Puede ingresar alguna observación",
                input: 'text',
                showCancelButton: true,
                confirmButtonText: "Si, registrar",
                cancelButtonText: "Cancelar",
                showLoaderOnConfirm: true,
                allowOutsideClick: () => !swal.isLoading(),
                preConfirm: (text) => {
                    return new Promise((resolve) => {
                        $.ajax({
                            url: `${location.pathname}/${id}/devolver/post`
                                .proto().parseURL(),
                            type: "POST",
                            data:{
                                comment : text
                            },
                            success: function (result) {
 
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "La devolución se registro correctamente.",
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
            $("#cTeacherSearch").val("").trigger('change');
            $("#cEquipmentSearch").val("").trigger('change');
            formRequestValidation.resetForm();
        },
        begin: function () {
            $("#equipment_modal input").attr("disabled", true);
            $("#equipment_modal select").attr("disabled", true);
            $("#btnSave").addLoader();
        },
        complete: function () {
            $("#equipment_modal input").attr("disabled", false);
            $("#equipment_modal select").attr("disabled", false);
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
            datatable = $(".m-datatable").mDatatable(options);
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