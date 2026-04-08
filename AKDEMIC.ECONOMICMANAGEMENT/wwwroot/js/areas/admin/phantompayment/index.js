var InitApp = function () {
    var datatable = {
        payments: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/pagos-por-asociar/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;
                        data.searchValue = $("#search").val();
                    }
                },
                columns: [
                    {
                        title: "Cód. operación",
                        data: "code",
                    },
                    {
                        title: "Tipo",
                        data: "type",
                    },
                    {
                        title: "Descripción",
                        data: "description"
                    },
                    {
                        title: "Fecha pago",
                        data: "paymentDate"
                    },
                    {
                        title: "Monto",
                        data: "totalAmount",
                        render: function (data) {
                            return `S/. ${data.toFixed(2)}`
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (data) {
                            return `<button type="button"  data-id="${data.id}" class="btn btn-sm btn-primary btn-open-modal">Asignar a usuario</button>`;
                        }
                    }
                ],
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
        }
    };
    var ModalAddChat = {
        object: $("#modal_add"),
        formObject: $("#form_new_user"),
        validate: function () {
            $("#form_new_user").validate({
                rules: {
                    UserId: {
                        required: true,
                    },
                },
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    $.ajax({
                        url: `/admin/pagos-por-asociar/editar-pago/${$("#paymentId").val()}/${$("#users-select").val()}`,
                        type: "post",
                        contentType: false,
                        processData: false
                    })
                        .done(function (data) {
                            datatable.payments.object.ajax.reload();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        })
                        .fail(function (e) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        })
                        .always(function () {
                            ModalAddChat.object.modal("hide");
                        });
                }
            });

            $('#users-select').on("change", function (e) {
                $(this).valid()
            });
        },
        onShow: function () {
            ModalAddChat.object.on('shown.bs.modal', function (e) {
                ModalAddChat.validate();
            });
        }
    };
    var select2 = {
        init: function () {
            $("#users-select").select2({
                allowClear: false,
                placeholder: "Buscar..",
                ajax: {
                    type: 'GET',
                    url: ("/admin/pagos-por-asociar/users/get").proto().parseURL(),
                    delay: 1000,
                    data: function (params) {
                        return {
                            searchValue: params.term,
                        };
                    },
                    processResults: function (data) {
                        return {
                            results: data.results
                        };
                    },
                    escapeMarkup: function (markup) {
                        return markup;
                    },
                    minimumInputLength: 3
                },
                dropdownParent: ModalAddChat.object,
            });
        }
    };
    var events = {
        buttonClick: function () {
            $("#data-table").on("click", ".btn-open-modal", function (e) {
                var id = $(this).data("id");
                $("#paymentId").val(id);
                ModalAddChat.object.modal("show");
            });
        },

        init: function () {
            $("#search").doneTyping(function () {
                datatable.payments.object.ajax.reload();
            });
            select2.init();
            this.buttonClick();
            ModalAddChat.validate();
        }
    };

    return {
        init: function () {
            datatable.payments.init();
            events.init();
        }
    };
}();

$(function () {
    InitApp.init();
});