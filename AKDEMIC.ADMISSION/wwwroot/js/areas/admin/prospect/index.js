var InitApp = function () {

    var datatable = {
        terms: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: "/admin/prospectos/get".proto().parseURL(),
                data: function (data) {
                    delete data.columns;

                    data.search = $("#search").val();
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        data: "start",
                        title: "Inicio",
                        orderable: false,
                        width: "25%",
                    },
                    {
                        data: "end",
                        title: "Finaliza",
                        orderable: false,
                        width: "25%",
                    },
                    {
                        data: null,
                        title: "Estado",
                        width: "25%",
                        orderable: false,
                        className: "text-center",
                        render: function (data) {
                            var status = {
                                0: { title: "Inactivo", class: " m-badge--danger" },
                                1: { title: "Activo", class: " m-badge--success" },
                            };
                            return `<span class="m-badge ${status[data.status].class} m-badge--wide">${status[data.status].title}</span>`;
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        width: "25%",
                        render: function (data) {
                            var template = "";

                            template += `<button class="btn btn-default m-btn btn-sm m-btn--icon btn-detail" data-object="${data.proto().encode()}"><span><i class="la la-eye"></i><span>Detalle</span></span></button> `;
                            if (data.status != 0) {
                                template += `<button class="btn btn-warning btn-update m-btn btn-sm  m-btn--icon-only" data-id="${data.id}"><i class="la la-times"></i></button>`;
                                template += `<button class="btn btn-danger btn-delete m-btn btn-sm  m-btn--icon-only" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                            }

                            return template;
                        }
                    }
                ]
            }),
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                $("#data-table").on("click", ".btn-detail", function (e) {
                    var object = $(this).data("object");
                    object = object.proto().decode();
                    form.detail.load(object);
                });

                $("#data-table").on("click", ".btn-delete", function (e) {
                    var id = $(this).data("id");
                    form.delete.load(id);
                });
                $("#data-table").on("click", ".btn-update", function (e) {
                    var id = $(this).data("id");
                    form.update.load(id);
                });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var form = {
        create: {
            object: $("#create-form").validate({
                submitHandler: function (e) {
                    mApp.block("#create-modal .modal-content");
                    var formData = new FormData(document.getElementById("create-form"));
                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        //data: $(e).serialize(),
                        data: formData,
                        cache: false,
                        contentType: false,
                        processData: false
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.terms.reload();
                        form.create.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#create-alert-text").html(error.responseText);
                        else $("#create-alert-text").html(_app.constants.ajax.message.error);

                        $("#create-alert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#create-modal .modal-content");
                    });
                }
            }),
            clear: function () {
                this.object.resetForm();
                $("#create-modal").find(".select2-concepts").val(null).trigger("change");
            }
        },
        detail: {
            load: function (object) {
                $("#edit-modal").modal("toggle");

                $("#edit-modal").one("shown.bs.modal",
                    function (e) {
                        mApp.block("#edit-modal .modal-content", { type: "loader", message: "Cargando..." });

                        var formElements = $("#edit-form").get(0).elements;
                        formElements["Id"].value = object.id;

                        formElements["Start"].value = object.start;
                        formElements["ConceptId"].value = object.conceptId;
                        $("#edit-modal").find(".select2-concepts").val(object.conceptId).trigger("change").prop("disabled", true);
                        $("#edit-modal").find(".select2-applicationTerm").val(object.applicationTermId).trigger("change").prop("disabled", true);
                        formElements["End"].value = object.end;
                        formElements["Start"].disabled = true;
                        formElements["End"].disabled = true;
                        formElements["ApplicationTermId"].disabled = true;
                       
                        if (object.file != null && object.file != undefined && object.file != "") {
                            $("#edit-modal .download-file").attr("href", "/imagenes/" + object.file).show();
                        }                      
                        $("#edit-modal .upload-file").hide();
                        
                        mApp.unblock("#edit-modal .modal-content");
                    });
                $("#edit-modal").one("hidden.bs.modal",
                    function (e) {
                        $("#edit-modal").find(".select2-concepts").val(null).trigger("change");
                    });
            },
        },
        delete: {
            load: function (id) {
                swal({
                    title: "¿Está seguro?",
                    text: "El rango será eliminado.",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si, eliminar",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            url: "/admin/prospectos/eliminar/" + id,
                            type: "POST",
                            //data: {
                            //    id: id
                            //},
                            success: function () {
                                datatable.terms.reload();
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            },
                            error: function (e) {
                                if (e.responseText != undefined && e.responseText != null) {
                                    toastr.error(e.responseText, _app.constants.toastr.title.error);
                                } else {
                                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                }
                            }
                        });
                    }
                });
            }
        },
        update: {
            load: function (id) {
                swal({
                    title: "¿Está seguro?",
                    text: "El rango será desactivado.",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si, desactivar",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            url: "/admin/prospectos/desactivar/" + id,
                            type: "POST",
                            //data: {
                            //    id: id
                            //},
                            success: function () {
                                datatable.terms.reload();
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

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.terms.reload();
            });
        }
    };
    var select2s = {
        concepts: function () {
            $.ajax({
                url: ("/admin/tipos-admision/conceptos").proto().parseURL()
            }).done(function (result) {
                $("#edit-modal").find(".select2-concepts").select2({
                    data: result,
                    dropdownParent: $('#edit-modal')
                });

                $("#create-modal").find(".select2-concepts").select2({
                    data: result,
                    dropdownParent: $('#create-modal')
                });
            });
        },
        applicationTerm: function () {
            $.ajax({
                url: ("/procesos-admision/get").proto().parseURL()
            }).done(function (result) {
                $("#edit-modal").find(".select2-applicationTerm").select2({
                    data: result,
                    dropdownParent: $('#edit-modal')
                });

                $("#create-modal").find(".select2-applicationTerm").select2({
                    data: result,
                    dropdownParent: $('#create-modal')
                });
            });
        },
    };
    return {
        init: function () {
            $("#create-modal").one("hidden.bs.modal",
                function (e) {
                    form.create.clear()
                });
            $("#create-modal").one("shown.bs.modal",
                function (e) {
                    $("#create-modal .download-file").hide();
                    $("#create-modal .upload-file").show();
                });
            datatable.terms.init();
            select2s.concepts();
            select2s.applicationTerm();
        }
    };
}();

$(function () {
    InitApp.init();
});