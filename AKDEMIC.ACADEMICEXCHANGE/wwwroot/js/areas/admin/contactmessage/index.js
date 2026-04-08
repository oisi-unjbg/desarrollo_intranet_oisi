var index = function () {

    var datatable = {
        messages: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/mensajes-contactenos/get-datatable`,
                    data: function (data) {
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "createdAt",
                        title: "Fecha"
                    },
                    {
                        data: "userName",
                        title: "Usuario"
                    },
                    {
                        data: "fullName",
                        title: "Nombre Completo"
                    },
                    {
                        data: "email",
                        title: "Correo Electrónico"
                    },
                    {
                        data: "phoneNumber",
                        title: "Celular"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (data) {
                            var tpm = ``;
                            tpm += `<button type='button' data-object="${data.proto().encode()}" class="btn-details btn btn-primary btn-sm m-btn  m-btn m-btn--icon"><span><i class="la la-eye"></i><span>Ver</span></span></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            events: {
                onView: function () {
                    $("#data_table").on("click", ".btn-details", function () {
                        var data = $(this).data('object').proto().decode();

                        $("#message_view_modal").find("[name='Date']").val(data.createdAt);
                        $("#message_view_modal").find("[name='Email']").val(data.email);
                        $("#message_view_modal").find("[name='PhoneNumber']").val(data.phoneNumber);
                        $("#message_view_modal").find("[name='Description']").val(data.description);

                        $("#message_view_modal").modal("show");
                    })
                },
                init: function () {
                    this.onView();
                }
            },
            reload: function () {
                datatable.messages.object.ajax.reload();
            },
            init: function () {
                datatable.messages.events.init();
                datatable.messages.object = $("#data_table").DataTable(datatable.messages.options);
            }
        },
        init: function () {
            datatable.messages.init();
        }
    }

    var events = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.messages.reload();
            })
        }
    }

    return {
        init: function () {
            events.init();
            datatable.init();
        }
    };
}();

$(() => {
    index.init();
});