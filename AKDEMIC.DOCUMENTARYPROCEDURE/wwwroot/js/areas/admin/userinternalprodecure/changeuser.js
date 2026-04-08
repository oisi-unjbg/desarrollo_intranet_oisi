var changeuser = function () {

    var datatable = {
        userInternalProcedure: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/tramites/internos/usuarios/cambiar-usuario-asignado/get-datatable",
                    data: function (data) {
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "dependency",
                        title: "Dependencia"
                    },
                    {
                        data: "user",
                        title: "Usuario"
                    },
                    {
                        data: "code",
                        title: "Código"
                    },
                    {
                        data: "subject",
                        title: "Asunto"
                    },
                    {
                        data: "createdAt",
                        title: "Fec. Creación"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (row) {
                            var tpm = "";
                            tpm += `<button data-id="${row.id}" data-subject="${row.subject}" type="button" class="btn-edit btn btn-primary btn-sm m-btn  m-btn m-btn--icon"><span><i class="la la-edit"></i><span>Cambiar</span></span></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            events: {
                onChange: function () {
                    $("#ajax_data").on("click", ".btn-edit", function () {
                        var id = $(this).data("id");
                        var subject = $(this).data("subject");

                        modal.changeUser.show(id, subject);
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            reload: function () {
                datatable.userInternalProcedure.object.ajax.reload();
            },
            init: function () {
                datatable.userInternalProcedure.object = $("#ajax_data").DataTable(datatable.userInternalProcedure.options);
                datatable.userInternalProcedure.events.init();
            }
        },
        init: function () {
            datatable.userInternalProcedure.init();
        }
    }

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.userInternalProcedure.reload();
            })
        },
        init: function () {
            this.onSearch();
        }
    }

    var modal = {
        changeUser: {
            object: $("#change_user_modal"),
            form: {
                object: $("#change_user_form").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        $("#btnForm").addLoader();
                        var formData = new FormData(formElement);

                        $.ajax({
                            url: "/admin/tramites/internos/usuarios/cambiar-usuario-asignado/cambiar",
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (data) {
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                datatable.userInternalProcedure.reload();
                                modal.changeUser.object.modal("hide");
                            })
                            .fail(function (e) {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            })
                            .always(function () {
                                $("#btnForm").removeLoader();
                            });
                    }
                })
            },
            show: function (id, title) {
                modal.changeUser.object.find(".modal-title").text(title);
                modal.changeUser.object.find("[name='Id']").val(id);
                modal.changeUser.object.modal("show");
            },
            onHidden: function () {
                modal.changeUser.object.on('hidden.bs.modal', function (e) {
                    $("#new_dependency").val(null).trigger("change");
                })
            }
        },
        init: function () {

        }
    }

    var select = {
        init: function () {
            $("#new_dependency").select2({
                ajax: {
                    delay: 1000,
                    url: (`/admin/dependencias/select2/get`).proto().parseURL(),
                    data: function (params) {
                        var query = {
                            searchValue: params.term,
                            page: params.page || 1
                        };
                        return query;
                    }
                },
                allowClear: true,
                minimumInputLength: 0,
                placeholder: "Seleccionar dependencia"
            });
        }
    }

    return {
        init: function () {
            datatable.init();
            events.init();
            select.init();
        }
    }
}();

$(() => {
    changeuser.init();
});