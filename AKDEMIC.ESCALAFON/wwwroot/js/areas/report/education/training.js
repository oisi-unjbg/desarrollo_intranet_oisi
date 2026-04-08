var index = function () {
    var currentUserId = null;

    var datatable = {
        report: {
            object: null,
            options: {
                ajax: {
                    url: `/reportes/educacion/capacitaciones/usuarios/get`,
                    type: "GET",
                    data: function (data) {
                        data.searchValue = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "userName",
                        title: "Usuario"
                    },
                    {
                        data: "dni",
                        title: "DNI"
                    },
                    {
                        data: "fullName",
                        title: "Nombre Completo"
                    },
                    {
                        data: "roles",
                        title: "ROLES"
                    },
                    {
                        data: "condition",
                        title: "Condición"
                    },
                    {
                        data: "quantity",
                        title: "Cant. Capacitaciones"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (row) {
                            return `<button data-id="${row.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail" title="Detalles de Capacitaciones"><i class="la la-eye"></i></button>`;
                        }
                    }
                ]
            },
            reload: function () {
                datatable.report.object.ajax.reload();
            },
            events: {
                onDetails: function () {
                    $("#data-table").on("click", ".btn-detail", function () {
                        var userId = $(this).data("id");
                        modal.details.show(userId);
                    });
                },
                init: function () {
                    this.onDetails();
                }
            },
            init: function () {
                this.object = $("#data-table").DataTable(datatable.report.options);
                this.events.init();
            }
        },
        details: {
            object: null,
            options: {
                ajax: {
                    url: `/reportes/educacion/capacitaciones/detalles/get`,
                    type: "GET",
                    data: function (data) {
                        data.userId = currentUserId
                    }
                },
                columns: [
                    {
                        title: "Institución",
                        data: "institution"
                    },
                    {
                        title: "Fec. Inicio",
                        data: "startDate"
                    },
                    {
                        title: "Fec. Fin",
                        data: "endDate"
                    },
                    {
                        title: "Tipo",
                        data: "type"
                    },
                    {
                        title: "Total Horas",
                        data: "totalHours"
                    }
                ]
            },
            reload: function () {
                datatable.details.object.ajax.reload();
            },
            init: function () {
                this.object = $("#detail_user").DataTable(datatable.details.options);
            }
        },
        init: function () {
            datatable.report.init();
            datatable.details.init();
        }
    }

    var modal = {
        details: {
            object: $("#modal_detail"),
            show: function (userId) {
                currentUserId = userId;
                datatable.details.reload();
                modal.details.object.modal("show");
            }
        }
    }

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.report.reload();
            });
        },
        init: function () {
            this.onSearch();
        }
    }

    return {
        init: function () {
            datatable.init();
            events.init();
        }
    }
}();

$(() => {
    index.init();
})