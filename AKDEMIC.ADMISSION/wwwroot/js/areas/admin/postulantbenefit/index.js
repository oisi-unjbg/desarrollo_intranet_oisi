var InitApp = function () {

    var datatable = {
        postulants: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/beneficios-postulantes/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "document",
                        title: "Documento"
                    },
                    {
                        data: "fullname",
                        title: "Nombre"
                    },
                    {
                        data: "parentUser",
                        title: "Usuario Familiar"
                    },
                    {
                        data: "applicationTerm",
                        title: "Proceso de Admisión",
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        width: "300px",
                        render: function (data) {
                            var template = "";
                            template += `<button class="btn btn-info m-btn btn-sm m-btn--icon btn-edit" data-object="${data.proto().encode()}"><span><i class="la la-edit"></i><span>Editar</span></span></button> `;
                            template += `<button class="btn btn-danger btn-delete m-btn btn-sm  m-btn--icon-only" data-id="${data.id}"><i class="la la-trash"></i></button>`;

                            return template;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                $("#data-table").on("click", ".btn-edit", function (e) {
                    var object = $(this).data("object");
                    object = object.proto().decode();
                    form.edit.load(object);
                });

                $("#data-table").on("click", ".btn-delete", function (e) {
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
            object: $("#create-form").validate({
                submitHandler: function (e) {
                    mApp.block("#create-modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.postulants.reload();
                        form.create.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#create-alert-txt").html(error.responseText);
                        else $("#create-alert-txt").html(_app.constants.ajax.message.error);

                        $("#create-alert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#create-modal .modal-content");
                    });
                }
            }),
            clear: function () {
                this.object.resetForm();
                $("#cParentUserId").val(null).trigger("change");
                $("#cApplicationTermId").val(null).trigger("change");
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

                        datatable.postulants.reload();
                        form.edit.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#edit-alert-txt").html(error.responseText);
                        else $("#edit-alert-txt").html(_app.constants.ajax.message.error);

                        $("#edit-alert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#edit-modal .modal-content");
                    });
                }
            }),
            load: function (object) {
                var formElements = $("#edit-form").get(0).elements;

                formElements["Id"].value = object.id;
                $("#eDocument").val(object.document);
                $("#eName").val(object.name);
                $("#ePaternalSurname").val(object.paternalSurname);
                $("#eMaternalSurname").val(object.maternalSurname);
                $("#eApplicationTermId").val(object.applicationTermId).trigger('change');

                var $newOption = $("<option selected='selected'></option>").val(object.parentUserId).text(object.parentName);
                $("#eParentUserId").append($newOption).trigger('change');

                $("#edit-modal").modal("toggle");

                $("#edit-modal").one("hidden.bs.modal", function (e) {
                    form.edit.clear();
                });
            },
            clear: function () {
                this.object.resetForm();
                $("#eParentUserId").val(null).trigger("change");
                $("#eApplicationTermId").val(null).trigger("change");
            }
        },
        delete: {
            load: function (id) {
                swal({
                    title: "¿Está seguro?",
                    text: "El registro seleccionado será eliminado.",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si, eliminarlo",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            url: "/admin/beneficios-postulantes/eliminar",
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function () {
                                datatable.postulants.reload();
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
                datatable.postulants.reload();
            });
        }
    };

    var select = {
        init: function () {
            this.applicationTerms.init();
            this.users.init();
        },
        applicationTerms: {
            init: function () {
                $.ajax({
                    url: ("/periodos-admision/get").proto().parseURL()
                }).done(function (result) {
                    $("#create-form .select2-applicationterms").select2({
                        data: result.items,
                        dropdownParent: $('#create-modal'),
                        minimumResultsForSearch: 10
                    });

                    $("#edit-form .select2-applicationterms").select2({
                        data: result.items,
                        dropdownParent: $('#edit-modal'),
                        minimumResultsForSearch: 10
                    });
                });
            }
        },
        users: {
            init: function () {
                $("#create-form .select2-users").select2({
                    ajax: {
                        delay: 1000,
                        url: (`/personal/get`).proto().parseURL()
                    },
                    //data: result.items,
                    placeholder: "Seleccione un trabajador",
                    dropdownParent: $('#create-modal'),
                    minimumInputLength: 0,
                });

                $("#edit-form .select2-users").select2({
                    ajax: {
                        delay: 1000,
                        url: (`/personal/get`).proto().parseURL()
                    },
                    //data: result.items,
                    placeholder: "Seleccione un trabajador",
                    dropdownParent: $('#edit-modal'),
                    minimumInputLength: 0,
                });

                //$.ajax({
                //    url: ("/personal/get").proto().parseURL()
                //}).done(function (result) {
                //    $("#create-form .select2-users").select2({
                //        data: result.items,
                //        placeholder: "Seleccione un personal",
                //        dropdownParent: $('#create-modal'),
                //        minimumResultsForSearch: 10,
                //    });

                //    $("#edit-form .select2-users").select2({
                //        data: result.items,
                //        dropdownParent: $('#edit-modal'),
                //        minimumResultsForSearch: 10
                //    });
                //});
            }
        }
    };

    return {
        init: function () {
            datatable.postulants.init();
            search.init();
            select.init();
        }
    };
}();

$(function () {
    InitApp.init();
});