var ServiceTerm = function () {
    var private = {
        objects: {}
    };
    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                private.objects["tbl-data"].draw();
            });
        }
    };
    var options = {
        columnDefs: [
            { "orderable": false, "targets": [1] }
        ],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: `/estudiante/solicitudes-beca/get`.proto().parseURL(),
            data: function (values) {
                delete values.columns;
                values.searchValue = $("#search").val();
            }
        },
        columns: [
            //{ data: "year" },
            { data: "description" },
            { data: "dateBegin" },
            { data: "dateEnd" },
            {
                data: null,
                orderable: false,
                render: function (data) {
                    var template = "";

                    if (!data.isPostulated) {
                        template += `<span class="m-badge m-badge--primary m-badge--wide">No Postulado</span>`
                    } else {
                        if (data.postulationStatus == 1) {
                            template += `<span class="m-badge m-badge--primary m-badge--wide">${data.postulationStatusText}</span>`
                        } else if (data.postulationStatus == 2) {
                            template += `<span class="m-badge m-badge--success m-badge--wide">${data.postulationStatusText}</span>`
                        } else if (data.postulationStatus == 3) {
                            template += `<span class="m-badge m-badge--danger m-badge--wide">${data.postulationStatusText}</span>`
                        }
                    }

                    return template;
                }
            },
            {
                data: null,
                render: function (data, type, row, meta) {
                    if (!data.isPostulated) {
                        return `<button type="buttom" data-id="${data.id}" class="btn btn-info btn-sm postulate"> <i class="fa fa-edit"></i> Postular</button>`;
                    }
                    else {
                        return ``;
                    }
                }
            }
        ]
    };

    var events = {
        datatable_init: function () {
            private.objects["tbl-data"].on("click", ".postulate",
                function () {
                    var aid = $(this).data("id");
                    swal({
                        title: "¿Desea continuar?",
                        text: "Se está postulando al trámite de beca comedor del periodo",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            $.ajax({
                                url: `/estudiante/solicitudes-beca/add/post/${aid}`.proto().parseURL(),
                                type: "POST",
                                success: function () {
                                    private.objects["tbl-data"].draw();
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                },
                                error: function () {
                                    toastr.error("El registro presenta problemas", _app.constants.toastr.title.error);
                                }
                            });
                        }
                    });

                });
        }

    };

    var dataTable = {
        init: function () {
            private.objects["tbl-data"] = $("#tbl-data").DataTable(options);
            events.datatable_init();
        }
    };

    return {
        init: function () {
            dataTable.init();
            inputs.init();
        }
    };
}();

$(function () {
    ServiceTerm.init();
});



//var EquipmentTable = function () {
//    var datatable;

//    var formRequestValidation = $("#equipment-form").validate();

//    var options = {
//        search: {
//            input: $('#search')
//        },
//        data: {
//            type: 'remote',
//            source: {
//                read: {
//                    method: 'GET',
//                    url: (('/estudiante/service-term/get/')).proto().parseURL(),
//                },
//            },
//            pageSize: 10,
//            saveState: {
//                cookie: true,
//                webstorage: true
//            }
//        },
//        columns: [
//            {
//                field: 'year',
//                title: 'Año',
//                width: 120
//            },
//            {
//                field: 'description',
//                title: 'Descripción',
//                width: 200
//            },
//            {
//                field: 'dateBegin',
//                title: 'Fecha de Inicio',
//                width: 70
//            },
//            {
//                field: 'dateEnd',
//                title: 'Fecha de Fin',
//                width: 70
//            },
//            {
//                field: 'options',
//                title: 'Opciones',
//                width: 200,
//                sortable: false,
//                filterable: false,
//                template: function (row) {
//                    return '<button data-id="' + row.id + '" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit" title="Editar"><span><i class="la la-pencil"></i><span>Editar</span></span></button> <button data-id="' + row.id + '" class="btn btn-danger btn-sm m-btn m-btn--icon btn-eliminar" title="Eliminar"><span><i class="la la-trash"></i><span>Eliminar</span></span></button>'

//                }
//            }
//        ]
//    };

//    var events = {
//        init: function () {
//            datatable.on("click",
//                ".btn-edit",
//                function () {
//                    var id = $(this).data("id");
//                    modal.edit(id);
//                });

//            datatable.on("click",
//                ".btn-eliminar",
//                function () {
//                    var id = $(this).data("id");
//                    modal.remove(id);
//                });

//            $(".btn-add").on("click",
//                function () {
//                    modal.add();
//                });
//        }
//    };

//    var modal = {
//        add: function () {
//            $("#equipment_modal").modal("toggle");

//            $("#equipment-form").find("input").prop("disabled", false);
//            $("#equipment-form").find("select").prop("disabled", false);

//            $("#equipment_modal").one("hidden.bs.modal",
//                function (e) {
//                    modal.reset();
//                });
//        },
//        edit: function (id) {
//            $("#equipment_modal").modal("toggle");

//            $("#equipment_modal").one("shown.bs.modal",
//                function (e) {

//                    $("#equipment-form").find("input").prop("disabled", true);
//                    $("#equipment-form").find("select").prop("disabled", true);

//                    mApp.block("#equipment_modal .modal-content", { type: "loader", message: "Cargando..." });

//                    $.ajax({
//                        url: (`/estudiante/equipos/get/${id}`).proto().parseURL()
//                    }).done(function (result) {

//                        var formElements = $("#equipment-form").get(0).elements;
//                        formElements["Id"].value = id;

//                        $("#equipment-form").find("input").prop("disabled", false);

//                        formElements["Name"].value = result.name;
//                        formElements["Brand"].value = result.brand;
//                        formElements["Serie"].value = result.serie;
//                        formElements["HeritageCode"].value = result.heritage;

//                        mApp.unblock("#equipment_modal .modal-content");
//                    });
//                });
//            $("#equipment_modal").one("hidden.bs.modal",
//                function (e) {
//                    modal.reset();
//                });
//        },
//        remove: function (id) {
//            swal({
//                title: "¿Está seguro?",
//                text: "El equipo será eliminado",
//                type: "warning",
//                showCancelButton: true,
//                confirmButtonText: "Si, eliminar",
//                cancelButtonText: "Cancelar",
//                showLoaderOnConfirm: true,
//                allowOutsideClick: () => !swal.isLoading(),
//                preConfirm: () => {
//                    return new Promise((resolve) => {
//                        $.ajax({
//                            url: `${location.pathname}/${id}/remove/post`
//                                .proto().parseURL(),
//                            type: "POST",
//                            success: function (result) {
//                                swal({
//                                    type: "success",
//                                    title: "Completado",
//                                    text: "El equipo fue eliminado.",
//                                    confirmButtonText: "Excelente"
//                                });
//                                datatable.reload();
//                            },
//                            error: function (errormessage) {
//                                swal({
//                                    type: "error",
//                                    title: "Error",
//                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
//                                    confirmButtonText: "Entendido",
//                                    text: errormessage.responseText
//                                });
//                            }
//                        });
//                    });
//                }
//            });
//        },
//        reset: function () {
//            $("#equipment_form_msg").addClass("m--hide").hide();
//            formRequestValidation.resetForm();
//        },
//        begin: function () {
//            $("#equipment_modal input").attr("disabled", true);
//            $("#equipment_modal select").attr("disabled", true);
//            $("#btnSave").addLoader();
//        },
//        complete: function () {
//            $("#equipment_modal input").attr("disabled", false);
//            $("#equipment_modal select").attr("disabled", false);
//            $("#btnSave").removeLoader();
//        },
//        success: function (e) {
//            $('#equipment_modal').modal("toggle");
//            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
//            datatable.reload();
//        },
//        failure: function (e) {
//            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
//            if (e.responseText != null) $("#equipment_form_msg_txt").html(e.responseText);
//            else $("#equipment_form_msg_txt").html(_app.constants.ajax.message.error);
//            $("#equipment_form_msg").removeClass("m--hide").show();
//        }
//    };

//    return {
//        init: function () {
//            datatable = $(".m-datatable").mDatatable(options);
//            events.init();
//        },
//        submit: {
//            begin: function () {
//                modal.begin();
//            },
//            complete: function () {
//                modal.complete();
//            },
//            success: function (e) {
//                modal.success(e);
//            },
//            failure: function (e) {
//                modal.failure(e);
//            }
//        }
//    };
//}();

//$(function () {
//    EquipmentTable.init();
//});

