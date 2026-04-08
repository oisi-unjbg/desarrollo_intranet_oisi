var InitApp = function () {
    var datatable = {
        psychologytest: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/reporte/examen-psicologico/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Pregunta",
                        data: "question"
                    },
                    {
                        title: "Categoría",
                        data: "category"
                    },
                    {
                        title: "Estado",
                        data: "stateText"
                    },
                    {
                        title: "Sí",
                        data: "yesCount"
                    },
                    {
                        title: "No",
                        data: "noCount"
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'excelHtml5',
                        title: 'Preguntas del Test',
                        exportOptions: {
                            columns: ":visible"
                        }
                    },
                    {
                        extend: 'pdfHtml5',
                        title: 'Preguntas del Test',
                        exportOptions: {
                            columns: ":visible"
                        }
                    }
                ]
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
        },
        init: function () {
            this.psychologytest.init();
        }
    };


    return {
        init: function () {
            datatable.init();
        }
    }
}();

$(function () {
    InitApp.init();
})