var InitApp = function () {

    var datatable = {
        careers: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/carreras/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.search = $("#search").val();
                    }
                },
                serverSide: false,
                order: [[ 0, "asc" ]],
                columns: [
                    {
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Nombre",
                        data: "name"
                    },
                    {
                        title: "Facultad",
                        data: "faculty"
                    },
                    {
                        title: "Res. Decanal",
                        orderable: false,
                        data: "decanalResolution"
                    },
                    {
                        title: "Res. Rectoral",
                        orderable: false,
                        data: "rectoralResolution"
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'excelHtml5',
                        title: 'Reporte de Escuelas Profesionales',
                        exportOptions: {
                            columns: [0, 1, 2, 3, 4]
                        }
                    },
                    {
                        extend: 'pdfHtml5',
                        title: 'Reporte de Escuelas Profesionales',
                        exportOptions: {
                            columns: [0, 1, 2, 3, 4]
                        }
                    }

                    
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.careers.reload();
            });
        }
    };

    return {
        init: function () {
            datatable.careers.init();
            search.init();
        }
    };
}();

$(function () {
    InitApp.init();
});