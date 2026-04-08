var InitApp = function () {
    var datatable = {
        reports: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/reporte/bachiller-titulado-por-escuela/datatable`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.careerId = $("#careers").val();
                    }
                },
                pageLength: 20,
                orderable: [],
                columns: [
                    {
                        title: "Escuela Profesional",
                        data: "career"
                    },
                    {
                        title: "Cantidad Bachiller",
                        data: "bachelorCount"
                    },
                    {
                        title: "Cantidad Titulado",
                        data: "qualifiedCount"
                    },
                ],
            },
            init: function () {
                datatable.reports.object = $("#data-table").DataTable(datatable.reports.options);
            },
            reload: function () {
                datatable.reports.object.ajax.reload();
            }
        },
        init: function () {
            datatable.reports.init();
        }
    };


    var select = {
        init: function () {
            this.careers.init();
        },
        careers: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: ("/carreras/v2/get").proto().parseURL(),
                    type: "GET"
                }).done(function (data) {
                    $("#careers").select2({
                        data: data.items
                    });
                });
            },
            events: function () {
                $("#careers").on("change", function () {
                    datatable.reports.reload();
                });
            }
        }
    }
    return {
        init: function () {
            datatable.init();
            select.init();
        }
    }
}();

$(function () {
    InitApp.init();
})