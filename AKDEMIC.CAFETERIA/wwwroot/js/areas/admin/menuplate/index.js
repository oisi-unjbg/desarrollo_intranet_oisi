var InitApp = function () {
    var MenuTable = {
        datatable: null,
        dataTableId: "#menu-datatable",
        options: getSimpleDataTableConfiguration({
            url: `/admin/menu/listar`.proto().parseURL(),
            data: function (data) {
                data.search = $("#search").val();
            },
            pageLength: 10,
            orderable: [],
            objects: {},
            columns: [
                {
                    data: "name",
                    title: "Nombre",
                },
                {
                    data: null,
                    title: "Opciones",
                    sortable: false,
                    filterable: false,
                    render: function (row) {
                        return `<button data-id="${row.id}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit" title="Editar"><span><i class="la la-edit"></i><span>Editar</span></span></button>`;
                    }
                },
            ]
        }),
        reload: function () {
            MenuTable.datatable.ajax.reload();
        },
        loadTable: function () {
            MenuTable.datatable = $(MenuTable.dataTableId).DataTable(MenuTable.options);
        },
        events: {
            onEdit: function () {
                $(MenuTable.dataTableId).on("click", '.btn-edit', function () {
                    var id = $(this).data("id");
                    window.location.href = `/admin/menu/insumos/${id}`.proto().parseURL();
                });
            },
            init: function () {
                this.onEdit();
            }
        },
        init: function () {
            this.loadTable();
            this.events.init();
            $("#search").doneTyping(function () {
                MenuTable.reload();
            });
        }
    };
    var modal = {
        add: {
            object: $("#add_menu_modal"),
            events: {
                validate: function () {
                    $("#add_menu_form").validate({
                        rules: {
                            Name: {
                                required: true,
                            },
                        },
                        submitHandler: function (formElement, e) {
                            modal.add.events.submit(formElement);
                        }
                    });
                },
                submit: function (formElement) {
                    var formData = new FormData($(formElement)[0]);
                    modal.add.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                    $.ajax({
                        url: "/admin/menu/agregarMenu",
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (data) {
                            window.location.href = `/admin/menu/insumos/${data.id}`.proto().parseURL();
                        })
                        .fail(function (e) {
                            swal({
                                type: "error",
                                title: "Error",
                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                confirmButtonText: "Aceptar",
                                text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                            })
                                .always(function () {
                                    $('#add_menu_modal').modal('toggle');
                                    modal.add.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                                });
                        });
                },
                onHide: function () {
                    $('#add_menu_modal').on('hidden.bs.modal', function (e) {
                        $("#add_menu_form").trigger("reset");
                    })
                },
                init: function () {
                    this.validate();
                    this.onHide();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            this.add.init();
        }
    };
    return {
        init: function () {
            MenuTable.init();
            modal.init();
        }
    }
}();


$(function () {
    InitApp.init();
});