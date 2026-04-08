var InitApp = function () {
    var datatable = {
        agreementFormat: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/admin/formato-convenio/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.searchValue = $("#search").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Título",
                        data: "title"
                    },
                    {
                        title: "Solicitado Por",
                        data: "company"
                    },
                    {
                        title: "Fecha de Solicitud",
                        data: "createdAt"
                    },
                    {
                        title: "Fecha de Aprobación",
                        data: "approvedAt"
                    },                    
                    {
                        title: "Archivo",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            template += `<a `;
                            template += `href='/documentos/${data.filePath}' `;
                            template += `class='btn btn-info btn-download `;
                            template += `m-btn btn-sm  m-btn--icon-only' download>`;
                            template += `<i class='la la-download'></i></a>`;
                            return template;
                        }
                    }                    
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            }
        },
        init: function () {
            this.agreementFormat.init();
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.agreementFormat.reload();
            });
        }
    };

    return {
        init: function () {
            datatable.init();
            search.init();
        }
    };
}();


$(function () {
    InitApp.init();
});