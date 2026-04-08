var InitApp = function () {
    var datatable = {
        usersReport: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/welfare/reporte-usuarios-tipo-diagnostico/detalle".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.searchValue = $("#search").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        data: 'name',
                        title: 'Diagnóstico psicológico',
                    },
                    {
                        data: 'count',
                        title: 'N° de usuarios',
                    },
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'excelHtml5',
                        title: 'Cantidad de Usuarios por Diagnóstico',
                        exportOptions: {
                            columns: ':visible'
                        }
                    },
                    {
                        extend: 'pdfHtml5',
                        title: 'Cantidad de Usuarios por Diagnóstico',
                        exportOptions: {
                            columns: ':visible'
                        }
                    }
                ]
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table-usersReport").DataTable(this.options);
            }
        },
        usersDetail: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/welfare/reporte-usuarios-tipo-diagnostico/usuarios-por-diagnostico".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.searchValue = $("#search2").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        data: 'userName',
                        title: 'Código',
                    },
                    {
                        data: 'fullName',
                        title: 'Nombres Completos',
                    },
                    {
                        data: 'email',
                        title: 'Email',
                    },
                    {
                        data: 'description',
                        title: 'Diagnóstico',
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'excelHtml5',
                        title: 'Lista de usuarios por diagnóstico',
                        exportOptions: {
                            columns: ':visible'
                        }
                    },
                    {
                        extend: 'pdfHtml5',
                        title: 'Lista de usuarios por diagnóstico',
                        exportOptions: {
                            columns: ':visible'
                        }
                    }
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table-usersDetail").DataTable(this.options);
            }
        },
        init: function () {
            this.usersReport.init();
            this.usersDetail.init();
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.usersReport.reload();
            });

            $("#search2").doneTyping(function () {
                datatable.usersDetail.reload();
            });
        }
    };

    return {
        init: function () {
            datatable.init();
            search.init();
        }
    }
}();

$(function () {
    InitApp.init();
})