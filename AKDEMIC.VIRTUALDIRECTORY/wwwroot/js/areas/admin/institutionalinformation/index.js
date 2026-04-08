var InstitutionalInformationTable = function () {
    var datatable = null;
    var formCreateValidation = $("#add-form").validate({            
            submitHandler: function () {
            saveData();
        }
    });
    var formEditValidation = $("#edit-form").validate({
            submitHandler: function (){
            saveEditData();
        }
    });

    var options = getSimpleDataTableConfiguration({
        url: "/admin/informacion-institucional/get".proto().parseURL(),
        data: function (data) {
            data.itid = $("#informationtype-filter").val();
            data.areaid = $("#area-filter").val();
            data.date = $("#date-filter").val();
            data.search = $("#search").val();
        },
        pageLength: 50,
        orderable: [],
        columns: [
            {
                data: "dependency",
                title: "Area",
            },
            {
                data: "name",
                title: "Nombre",
            },
            {
                data : "description",
                title: "Descripción",
            },
            {
                data: "type",
                title: "Tipo",
            },
            {
                data: "publishDate",
                title: "Fecha de Publicación",
            },
            {
                data: null,
                title: "Opciones",
                render: function (row) {
                    var template = "";
                    //Edit
                    template += "<button ";
                    template += "class='btn btn-info ";
                    template += "m-btn btn-sm m-btn--icon btn-edit' ";
                    template += " data-id='" + row.id + "'>";
                    template += "<span><i class='la la-edit'></i><span>Editar</span></span></button> ";
                    //Detail
                    template += "<button ";
                    template += "class='btn btn-default ";
                    template += "m-btn btn-sm m-btn--icon btn-detail' ";
                    template += " data-id='" + row.id + "'>";
                    template += "<span><i class='la la-eye'></i><span>Ver Detalle</span></span></button> ";
                    //Delete
                    template += "<button ";
                    template += "class='btn btn-danger btn-delete ";
                    template += "m-btn btn-sm  m-btn--icon-only' ";
                    template += " data-id='" + row.id + "'>";
                    template += "<i class='la la-trash'></i></button>";
                    return template;
                }
            }
        ]
    });
   
    var filters = {
        init: function () {
            $("#informationtype-filter").on("change",
                function (e) {
                    loadDatatable();
                });

            $("#date-filter").datepicker();

            $("#date-filter").on("change", function () {
                loadDatatable();
            });

            $("#area-filter").on("change", function () {
                loadDatatable();
            })

            $("#search").doneTyping(function () {
                loadDatatable();
            })
		}
	};
    var loadDatatable = function () {
        if (datatable === null) {
            datatable = $("#ajax_data").DataTable(options);
        } else {
            datatable.ajax.reload();
        }
	};

    var events = {
        init: function() {
            $(".btn-add").on("click",
                function() {
                    $("#DependencyId").val("").trigger("change");
                    $("#TypeId").val("").trigger("change");
                    $(".select2-dependencies").prop("disabled", false);
                    $(".select2-types").prop("disabled", false);
                    create.show();
                });

            datatable.on("click",
                ".btn-delete",
                function() {
                    var id = $(this).data("id");
                    swal({
                        title: "¿Está seguro?",
                        text: "La información institucional publicada será eliminada.",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí, eliminarlo",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar",
                        showLoaderOnConfirm: true,
                        preConfirm: () => {
                            return new Promise((resolve) => {
                                $.ajax({
                                    url: ("/admin/informacion-institucional/eliminar").proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        id: id
                                    },
                                    success: function(result) {
                                        datatable.ajax.reload();
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "La información institucional ha sido eliminada con exito",
                                            confirmButtonText: "Excelente"
                                        });
                                    },
                                    error: function(errormessage) {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: "La información institucional presenta información relacionada"
                                        });
                                    }
                                });
                            });
                        },
                        allowOutsideClick: () => !swal.isLoading()
                    });
                });

            datatable.on("click",
                ".btn-edit",
                function() {
                    var id = $(this).data("id");
                    edit.show(id);
                });

            datatable.on("click",
                ".btn-detail",
                function() {
                    var id = $(this).data("id");
                    detail.show(id);
                });
        }
    };
    var select2 = {
        init: function() {
            this.dependencies.init();
            this.types.init();
        },
        dependencies: {
            init: function() {
                $.ajax({
                    url: ("/dependencies/get").proto().parseURL()
                }).done(function(result) {
                    $(".select2-dependencies").select2({
                        data: result.items,
                        minimumResultsForSearch: -1
                    });

                    $("#area-filter").select2({
                        data: result.items
                    });
                });
            }
        },
        types: {
            init: function() {
                $.ajax({
                    url: ("/informationtype/get").proto().parseURL()
                }).done(function(result) {
                    $(".select2-types").select2({
                        data: result.items,
                        minimumResultsForSearch: -1
                    });
                });
            }
        }
    };
    var saveData = function () {
        var formData = new FormData(document.getElementById('add-form'));
        $.ajax({
            url: "/admin/informacion-institucional/registrar/post".proto().parseURL(),
            type: "POST",
            cache: false,
            contentType: false,
            processData: false,
            data: formData,
            beforeSend: function () {
                mApp.block("#add-form");
                $("#btnCreate").addLoader();
            },
            complete: function () {
                $("#btnCreate").removeLoader();
                mApp.unblock("#add-form");
                datatable.ajax.reload();
            },
            success: function (result) {
                $("#add_information_modal").modal("toggle");
                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
            },
            error: function (e) {
                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                if (e.responseText != null) $("#add_form_msg_txt").html(e.responseText);
                else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                $("#add_form_msg").removeClass("m--hide").show();
            }
        });
    };
    var saveEditData = function (){
        var formData = new FormData(document.getElementById('edit-form'));
        $.ajax({
            url: "/admin/informacion-institucional/editar/post".proto().parseURL(),
            type: "POST",
            cache: false,
            contentType: false,
            processData: false,
            data: formData,
            beforeSend: function () {
                mApp.block("#edit-form");
                $("#btnSave").addLoader();
            },
            complete: function () {
                $("#btnSave").removeLoader();
                mApp.unblock("#edit-form");
                datatable.ajax.reload();
            },
            success: function (result) {
                $("#edit_information_modal").modal("toggle");
                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
            },
            error: function (e) {
                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                if (e.responseText != null) $("#edit_form_msg_txt").html(e.responseText);
                else $("#edit_form_msg_txt").html(_app.constants.ajax.message.error);
                $("#edit_form_msg").removeClass("m--hide").show();
            }
        });
    };  
    var detail = {
        show: function(id) {
            $("#detail_information_modal").modal("toggle");

            $("#detail_information_modal").one("shown.bs.modal",
                function(e) {
                    $(".select2-dependencies").prop("disabled", true);
                    $(".select2-types").prop("disabled", true);
                    $(".m-input").prop("disabled", true);

                    mApp.block("#detail_information_modal .modal-content", { type: "loader", message: "Cargando..." });
                    $.ajax({
                        url: `/admin/informacion-institucional/detail/${id}/get`.proto().parseURL()
                    }).done(function(result) {
                        var formElements = $("#detail-form").get(0).elements;
                        formElements["Id"].value = result.id;
                        $("#Fields_DependencyId").val(result.dependencyId).trigger("change");
                        formElements["Fields_Name"].value = result.name;
                        formElements["Fields_Description"].value = result.description;
                        formElements["Fields_PublishDate"].value = result.publishDate;
                        $("#Fields_InformationFileUrlLinkDetail").attr("href", `informacion-institucional/descargar/${result.id}`);
                        $("#Fields_TypeId").val(result.typeId).trigger("change");
                        mApp.unblock("#detail_information_modal .modal-content");
                    });
                });
            $("#detail_information_modal").one("hidden.bs.modal",
                function(e) {
                    edit.reset();
                    $(".select2-dependencies").prop("disabled", false);
                    $(".select2-types").prop("disabled", false);
                    $(".m-input").prop("disabled", false);
                });
        },
        reset: function() {
            $("#detail_form_msg").addClass("m--hide").hide();
            formEditValidation.resetForm();
        },
        begin: function() {
            $("#detail_form_modal input").attr("disabled", true);
            $("#detail_form_modal select").attr("disabled", true);
        },
        complete: function() {
            $("#detail_information_modal input").attr("disabled", false);
            $("#detail_information_modal select").attr("disabled", false);
        },
        success: function(e) {
            $("#detail_information_modal").modal("toggle");
            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
            datatable.ajax.reload();
        },
        failure: function(e) {
            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            if (e.responseText != null) $("#detail_form_msg_txt").html(e.responseText);
            else $("#detail_form_msg_txt").html(_app.constants.ajax.message.error);
            $("#detail_form_msg").removeClass("m--hide").show();
        }
    };

    var create = {
        show: function () {
            $("#add_information_modal").modal("toggle");
            $("#add_information_modal").one("hidden.bs.modal",
                function(e) {
                    create.reset();
                });
        },
        reset: function () {
            $("#add_information_modal").find(".custom-file-label").text("Seleccione un archivo");
            $("#add_form_msg").addClass("m--hide").hide();
            formCreateValidation.resetForm();
        },
        begin: function() {
            $("#add_information_modal input").attr("disabled", true);
            $("#add_information_modal select").attr("disabled", true);
            $("#btnCreate").addLoader();
        },
        complete: function() {
            $("#add_information_modal input").attr("disabled", false);
            $("#add_information_modal select").attr("disabled", false);
            $("#btnCreate").removeLoader();
        },
        success: function(e) {
            $("#add_information_modal").modal("toggle");
            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
            datatable.ajax.reload();
        },
        failure: function(e) {
            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            if (e.responseText != null) $("#add_form_msg_txt").html(e.responseText);
            else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
            $("#add_form_msg").removeClass("m--hide").show();
        }
    };

    var edit = {
        show: function(id) {
            $("#edit_information_modal").modal("toggle");

            $("#edit_information_modal").one("shown.bs.modal",
                function(e) {
                    $(".select2-dependencies").prop("disabled", false);
                    $(".select2-types").prop("disabled", false);
                    $(".m-input").prop("disabled", false);

                    mApp.block("#edit_information_modal .modal-content", { type: "loader", message: "Cargando..." });
                    $.ajax({
                        url: (`/admin/informacion-institucional/edit/${id}/get`).proto().parseURL()
                    }).done(function(result) {
                        var formElements = $("#edit-form").get(0).elements;
                        formElements["Id"].value = result.id;
                        $("#edit-form select[id='Fields_DependencyId']").val(result.dependencyId).trigger("change");
                        formElements["Fields_Name"].value = result.name;
                        formElements["Fields_Description"].value = result.description;
                        $("#Fields_InformationFileUrl").val(result.informationFileUrl);
                        $("#Fields_InformationFileUrlLinkEdit").attr("href", `informacion-institucional/descargar/${result.id}`);
                        $("#edit-form select[id='Fields_TypeId']").val(result.typeId).trigger("change");

                        mApp.unblock("#edit_information_modal .modal-content");
                    });
                });
            $("#edit_information_modal").one("hidden.bs.modal",
                function(e) {
                    edit.reset();
                });
        },
        reset: function () {
            $("#edit_information_modal").find(".custom-file-label").text("Seleccione un archivo");
            $(".select2-dependencies").prop("disabled", false);
            $(".select2-types").prop("disabled", false);
            $("#edit_form_msg").addClass("m--hide").hide();
            formEditValidation.resetForm();
        },
        begin: function() {
            $("#edit_form_modal input").attr("disabled", true);
            $("#edit_form_modal select").attr("disabled", true);
            $("#btnSave").addLoader();
        },
        complete: function() {
            $("#edit_information_modal input").attr("disabled", false);
            $("#edit_information_modal select").attr("disabled", false);
            $("#btnSave").removeLoader();
        },
        success: function(e) {
            $('#edit_information_modal').modal("toggle");
            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
            datatable.ajax.reload();
        },
        failure: function(e) {
            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            if (e.responseText != null) $("#edit_form_msg_txt").html(e.responseText);
            else $("#edit_form_msg_txt").html(_app.constants.ajax.message.error);
            $("#edit_form_msg").removeClass("m--hide").show();
        }
    };

    return {
        init: function () {
            datatable = $("#ajax_data").DataTable(options);
            events.init();
            select2.init();
            filters.init();
        },
        Create: {
            begin: function() {
                create.begin();
            },
            complete: function() {
                create.complete();
            },
            success: function(e) {
                create.success(e);
            },
            failure: function(e) {
                create.failure(e);
            }
        }, 
        Edit: {
            begin: function() {
                edit.begin();
            },
            complete: function() {
                edit.complete();
            },
            success: function(e) {
                edit.success(e);
            },
            failure: function(e) {
                edit.failure(e);
            }
        },   
        Detail: {
            begin: function() {
                detail.begin();
            },
            complete: function() {
                detail.complete();
            },
            success: function(e) {
                detail.success(e);
            },
            failure: function(e) {
                detail.failure(e);
            }
        },    
        reloadTable: function () {
            datatable.ajax.reload();
        }
    }
}();

$(document).ready(function () {
    InstitutionalInformationTable.init();
});