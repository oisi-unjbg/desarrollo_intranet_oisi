var InitApp = function () {

    var datatable = {
        schools: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/colegios/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;
                        data.type = $("#type-select").val();
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "modularCode",
                        title: "Código modular"
                    },
                    {
                        data: "localCode",
                        title: "Código local"
                    },
                    {
                        data: "name",
                        title: "Nombre"
                    },
                    {
                        data: "schooled",
                        title: "Forma"
                    },
                    {
                        data: "typeName",
                        title: "Tipo de Gestión"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        width: "150px",
                        render: function (data) {
                            var template = "";
                            var url = `/admin/colegios/editar/${data.id}`.proto().parseURL();

                            template += `<a href="${url}" class="btn btn-primary m-btn btn-sm m-btn--icon"><span><i class="la la-edit"></i><span>Editar</span></span></a> `;
                            template += `<button class="btn btn-danger btn-delete m-btn btn-sm  m-btn--icon-only" data-id="${data.id}"><i class="la la-trash"></i></button>`;

                            return template;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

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
        delete: {
            load: function (id) {
                swal({
                    title: "¿Está seguro?",
                    text: "La escuela seleccionada será eliminada",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si, eliminarla",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            url: "/admin/colegios/eliminar",
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function () {
                                datatable.schools.reload();
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            },
                            error: function () {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                    }
                });
            }
        },
        uploadFormat: {
            object:
                $("#uploadForm").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        mApp.block("#upload_modal .modal-content", {})

                        var formData = new FormData(formElement);

                        $.ajax({
                            url: $(formElement).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        }).done(function (data) {
                            datatable.schools.reload();

                            if (data.hasError) {
                                toastr.warning("Hay observaciones pendientes", "Advertencia");

                                if (data.observations !== null && data.observations !== "") {
                                    $("#upload-alert-text").html(data.observations);
                                    $("#upload-alert").removeClass("m--hide").show();
                                }
                            } else {
                                $(".modal").modal("hide");
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            }
                        }).fail(function (error) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }).always(function () {
                            mApp.unblock("#upload_modal .modal-content", {})
                            $("#fileLabel").html("Buscar archivo...");
                            $("#uploadForm").resetForm();
                        });
                        return false;
                    }
                })
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.schools.reload();
            });
        }
    };

    var select = {
        init: function () {
            this.types.init();
        },
        types: {
            init: function () {
                $("#type-select").select2();

                $("#type-select").on("change", function () {
                    datatable.schools.reload();
                });
            }
        }
    };

    return {
        init: function () {
            datatable.schools.init();
            search.init();
            select.init();
        }
    };
}();

$(function () {
    InitApp.init();
});