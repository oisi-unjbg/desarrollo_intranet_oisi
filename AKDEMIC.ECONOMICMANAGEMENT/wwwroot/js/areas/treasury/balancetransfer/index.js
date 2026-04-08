jQuery.validator.addMethod("notEqual2", function (value, element, param) {

    console.log(param);
    var target = $(param);
    if (this.settings.onfocusout) {
        target.off(".validate-equalTo").on("blur.validate-equalTo", function () {
            $(element).valid();
        });
    }
    return value !== target.val();

    //return this.optional(element) || value != param;
}, "Por favor seleccione dos centros diferentes");

$("select").on("select2:close", function (e) {
    $(this).valid();
});

var InitApp = function () {

    var datatable = {
        transfers: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: "/tesoreria/transferencias/get".proto().parseURL(),
                data: function (data) {
                    data.search = "";
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Centro Origen",
                        data: "from"
                    },
                    {
                        title: "Centro Destino",
                        data: "to"
                    },
                    {
                        title: "Monto",
                        data: "amount",
                        textAlign: "right",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Fecha",
                        data: "date"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (data) {
                            return `<button type="button" data-object="${data.proto().encode()}" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit" title=""><i class="la la-edit"></i> Editar</button> ` +
                                `<button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only btn-delete" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                        }
                    }
                ]
            }),
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                $('#data-table').on('click', '.btn-edit', function (e) {
                    var object = $(this).data("object");

                    object = object.proto().decode();

                    if (object.isCut) form.editCut.load(object);
                    else form.edit.load(object);
                });

                $('#data-table').on('click', '.btn-delete', function (e) {
                    var id = $(this).data("id");
                    form.delete.load(id);
                });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var form = {
        create: {
            object: $("#createForm").validate({
                rules: {
                    ToId: { notEqual2: "#FromId" },
                    Amount: { required: true }
                },
                submitHandler: function (e) {
                    mApp.block("#createForm");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $("#create-modal-alert").addClass("m--hide");

                        datatable.transfers.reload();
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        form.create.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#create-modal-alert-txt").html(error.responseText);
                        else $("#create-modal-alert-txt").html(_app.constants.ajax.message.error);

                        $("#create-modal-alert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#createForm");
                    });
                }
            }),
            clear: function () {
                form.create.object.resetForm();
                $("#typeSelect").val(1).trigger("change");

                $("#internal-form-container").collapse("show");
                $("#cut-form-container").collapse("hide");

                $("#ToId").rules('add', { notEqual2: "#FromId" });
                //$("#Amount").rules("add", { required: true });

                $("#ReferenceDocument").rules("remove", "required");
                $("#Order").rules("remove", "required");
                $("#Concept").rules("remove", "required");
                //$("#cutAmount").rules("remove", "required");
                $("#cutDate").rules("remove", "required");

                $("#ReferenceDocument").valid();
                $("#Order").valid();
                $("#Concept").valid();
                $("#cutDate").valid();
            }
        },
        edit: {
            object: $("#edit-form").validate({
                submitHandler: function (e) {
                    mApp.block("#edit-modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.transfers.reload();
                        form.edit.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#edit-form-alert-txt").html(error.responseText);
                        else $("#edit-form-alert-txt").html(_app.constants.ajax.message.error);

                        $("#edit-form-alert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#edit-modal .modal-content");
                    });
                }
            }),
            load: function (object) {
                $("#edit-modal").modal("toggle");
                $("#eId").val(object.id);
                $("#eAmount").val(object.amount);
                $("#eFromId").val(object.fromId).trigger("change");
                $("#eToId").val(object.toId).trigger("change");
            },
            clear: function () {
                form.edit.object.resetForm();
            }
        },
        editCut: {
            object: $("#edit-cut-form").validate({
                submitHandler: function (e) {
                    mApp.block("#edit-cut-modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        datatable.transfers.reload();
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        form.editCut.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#edit-cut-form-alert-txt").html(error.responseText);
                        else $("#edit-cut-form-alert-txt").html(_app.constants.ajax.message.error);

                        $("#edit-cut-form-alert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#edit-cut-modal .modal-content");
                    });
                }
            }),
            load: function (object) {
                $("#edit-cut-modal").modal("toggle");
                $("#ecutId").val(object.id);
                $("#ecutAmount").val(object.amount);
                $("#ecutReferenceDocument").val(object.document);
                $("#ecutOrder").val(object.order);
                $("#ecutConcept").val(object.concept);
                $("#ecutDate").val(object.date);

                if (object.cutType == 1) {
                    $("#eCutType1").prop("checked", true);
                } else {

                    $("#eCutType2").prop("checked", true);
                }
            },
            clear: function () {
                form.editCut.object.resetForm();
            }
        },
        delete: {
            load: function (id) {
                swal({
                    title: "¿Está seguro?",
                    text: "Se eliminará el registro de transferencia permanentemente",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si, eliminarla",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            url: "/tesoreria/transferencias/eliminar",
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function () {
                                datatable.transfers.reload();
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            },
                            error: function () {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                    }
                });
            }
        }
    };

    var select = {
        dependencies: {
            init: function () {
                $.ajax({
                    url: "/centros-costo/get".proto().parseURL()
                }).done(function (data) {
                    $("#FromId").select2({
                        data: data.items,
                        dropdownParent: $("#createModal")
                    });

                    $("#ToId").select2({
                        data: data.items,
                        dropdownParent: $("#createModal")
                    });

                    $("#eFromId").select2({
                        data: data.items,
                        dropdownParent: $("#edit-modal")
                    });

                    $("#eToId").select2({
                        data: data.items,
                        dropdownParent: $("#edit-modal")
                    });
                });
            }
        },
        type: {
            init: function () {
                $("#typeSelect").select2({
                    minimumResultsForSearch: -1
                });

                $("#typeSelect").on("select2:select", function (e) {
                    if (this.value == 2) {
                        $("#cut-form-container").collapse("show");
                        $("#internal-form-container").collapse("hide");

                        $("#ToId").rules("remove", "notEqual2");
                        //$("#Amount").rules("remove", "required");
                        $("#ToId").valid();

                        $("#ReferenceDocument").rules("add", { required: true });
                        $("#Order").rules("add", { required: true });
                        $("#Concept").rules("add", { required: true });
                        //$("#cutAmount").rules("add", { required: true });
                        $("#cutDate").rules("add", { required: true });
                    }
                    else {
                        $("#internal-form-container").collapse("show");
                        $("#cut-form-container").collapse("hide");

                        $("#ToId").rules('add', { notEqual2: "#FromId" });
                        //$("#Amount").rules("add", { required: true });

                        $("#ReferenceDocument").rules("remove", "required");
                        $("#Order").rules("remove", "required");
                        $("#Concept").rules("remove", "required");
                        //$("#cutAmount").rules("remove", "required");
                        $("#cutDate").rules("remove", "required");

                        $("#ReferenceDocument").valid();
                        $("#Order").valid();
                        $("#Concept").valid();
                        $("#cutDate").valid();
                    }
                });

                //$("#typeSelect").on("select2:selecting", function (e) {
                //    console.log($(this).val());
                //});
            }
        },
        init: function () {
            this.dependencies.init();
            this.type.init();
        }
    };

    var events = {
        init: function () {
            $("input[type=radio][name=Type]").change(function () {
                if (this.value == 2) {
                    $("#cut-form-container").collapse("show");
                    $("#internal-form-container").collapse("hide");

                    $("#ToId").rules("remove", "notEqual2");
                    //$("#Amount").rules("remove", "required");
                    $("#ToId").valid(); 

                    $("#ReferenceDocument").rules("add", { required: true });
                    $("#Order").rules("add", { required: true });
                    $("#Concept").rules("add", { required: true });
                    //$("#cutAmount").rules("add", { required: true });
                    $("#cutDate").rules("add", { required: true });
                }
                else {
                    $("#internal-form-container").collapse("show");
                    $("#cut-form-container").collapse("hide");

                    $("#ToId").rules('add', { notEqual2: "#FromId" });
                    //$("#Amount").rules("add", { required: true });

                    $("#ReferenceDocument").rules("remove", "required");
                    $("#Order").rules("remove", "required");
                    $("#Concept").rules("remove", "required");
                    //$("#cutAmount").rules("remove", "required");
                    $("#cutDate").rules("remove", "required");

                    $("#ReferenceDocument").valid(); 
                    $("#Order").valid(); 
                    $("#Concept").valid(); 
                    $("#cutDate").valid(); 
                }
            });           
        }
    }

    var datepicker = {
        init: function () {
            $("#cDate").datepicker().datepicker('setDate', new Date());

            $("#ecutDate").datepicker();
        }
    };

    return {
        init: function () {
            datatable.transfers.init();
            select.init();
            events.init();
            datepicker.init();
        }
    };
}();

$(function () {
    InitApp.init();
});