
var files = function () {

    var recordId = $("#UserExternalProcedureRecordId").val();

    var private = {
        objects: {}
    };

    var options = {
        columnDefs: [
            { "orderable": false, "targets": [2] }
        ],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: (`/mesa-partes/expedientes-externos/${recordId}/documentos/listar`).proto().parseURL()
        },
        columns: [
            { data: "name" },
            {
                data: null,
                render: function (result) {
                    var bytes = result.documentBytesSize;
                    return _app.modules.file.getFormattedFileSize(bytes);
                }
            },
            {
                data: null,
                render: function (result) {
                    return `<div class="table-options-section">
                                <a href="/pdf/${result.documentUrl}" class="btn btn-primary btn-sm m-btn m-btn--icon " title="Descargar" download><i class="la la-download"></i></a>
                            </div>`;
                }
            }
        ]
    };

    var dataTable = {
        init: function () {
            private.objects["tbl-files"] = $("#tbl-files").DataTable(options);
        }
    };

    return {
        init: function () {
            dataTable.init();
        }
    };

}();

$(function () {
    files.init();
});
