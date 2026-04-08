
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
                    url: `/reportes/contratos/usuario/${userId}/contratos/datatable`.proto().parseURL(),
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
                        title: "Número",
                        data: "resolutionNumber"
                    },
                    {
                        title: "Fecha de Expedición",
                        data: "expeditionDate"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            //Descargar
                            template += `<a data-id="${data.id}" class="btn btn-sm m-btn m-btn--icon btn-download" title="Descargar"><img src="/images/demo/pdf.svg" class="custom--document-image" /></a>`;
                            return template;
                        }
                    }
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
                            columns: [0, 1]
                        }
                    },
                ]
            },
            events: function () {
                $("#tbl-resolutions").on('click', '.btn-download', function () {
                    var id = $(this).data("id");
                    $.fileDownload(`/reportes/contratos/usuario/resolucion/${id}/pdf`.proto().parseURL())
                        .done(function () {
                            showToastrSuccess();
                        })
                        .fail(function (e) {
                            showToastrFail(e.responseText);
                        });
                });
            },
            load: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#tbl-resolutions").DataTable(this.options);
                this.events();
            }
        },
        init: function () {
            this.report.init();
        }
    };
    return {
        init: function() {
            datatable.init();
        }
    };

}();

$(function () {
    resolutionTypes.init();
});
