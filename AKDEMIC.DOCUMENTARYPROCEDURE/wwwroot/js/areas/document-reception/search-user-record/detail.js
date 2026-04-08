
var files = function () {

    var recordId = $("#Id").val();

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
            url: (`/mesa-partes/seguimiento/expedientes/${recordId}/documentos/listar`).proto().parseURL()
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
                                <a href="${result.documentUrl}" class="btn btn-primary btn-sm m-btn m-btn--icon " title="Descargar" download><i class="la la-download"></i></a>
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

var requirements = function () {

    var private = {
        objects: {}
    };

    var options = {
        serverSide: false,
        processing: false,
        lengthChange: false,
        lengthMenu: [5],
        data: requirements,
        columns: [
            { data: "code" },
            { data: "name" },
            {
                data: null,
                render: function (result) {
                    var template = "S/. ";
                    template += result.cost.toFixed(2);
                    return template;
                }
            },
            {
                data: null,
                render: function (result) {
                    if (result.isChecked) {
                        return "Sí";
                    }
                    return "No";
                }
            }
        ]
    };

    var dataTable = {
        init: function () {
            private.objects["tbl-requirements"] = $("#tbl-requirements").DataTable(options);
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
    requirements.init();
});
