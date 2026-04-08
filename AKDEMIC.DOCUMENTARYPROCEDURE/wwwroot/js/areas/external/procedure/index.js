var index = function () {

    var datatable = {
        procedures: {
            object: null,
            options: {
                ajax: {
                    url: `/externo/tramites/get-activos`,
                    type: "GET",
                    data: function (data) {
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "name",
                        title: "Nombre"
                    },
                    {
                        data: "duration",
                        title: "Duración",
                        render: function (row) {
                            return `${row} días`;
                        }
                    },
                    {
                        data: "procedureRequirementsCostSum",
                        title: "Costo",
                        render: function (row) {
                            return `S/. ${row.toFixed(2)}`;
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (row) {
                            var tpm = "";
                            tpm += `<a href="/externo/tramites/${row.id}/detalle" class="btn btn-primary btn-sm m-btn m-btn m-btn--icon"><span><i class="la la-eye"></i><span>Detalles</span></span></a>`;
                            return tpm;
                        }
                    }
                ]
            },
            reload: function () {
                datatable.procedures.object.ajax.reload();
            },
            init: function () {
                datatable.procedures.object = $("#data-table").DataTable(datatable.procedures.options);
            }
        },
        init: function () {
            datatable.procedures.init();
        }
    }

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.procedures.reload();
            })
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
});