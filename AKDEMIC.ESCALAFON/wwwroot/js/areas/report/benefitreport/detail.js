
var resolutionTypes = function () {

    var userId = $("#UserId").val();

    var datatable = {
        report: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/reportes/beneficios/usuario/${userId}/beneficios/datatable`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                    }
                },
                pageLength: 20,
                orderable: [],
                columns: [
                    {
                        title: "N° Resolución",
                        data: "resolutionNumber"
                    },
                    {
                        title: "Tipo de Beneficio",
                        data: "name"
                    },
                    {
                        title: "Organismo que expide",
                        data: "issueAgency"
                    },
                    {
                        title: "Fecha de Expedición",
                        data: "expeditionDate"
                    },
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'excelHtml5',
                        exportOptions: {
                            columns: ':visible'
                        }
                    },
                    {
                        extend: 'pdfHtml5',
                        exportOptions: {
                            columns: [0, 1 ,2 , 3]
                        }
                    },
                ]
            },
            load: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            }
        },
        init: function () {
            this.report.init();
        }
    };
    return {
        init: function () {
            datatable.init();
        }
    };

}();

$(function () {
    resolutionTypes.init();
});
