
var record = function () {

    var private = {
        objects: {}
    };

    var options = {
        columnDefs: [
            { "orderable": false, "targets": [4] }
        ],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: ("/mesa-partes/seguimiento/expedientes/listar").proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search-record").val();
            }
        },
        columns: [
            { data: "userProcedure.user.fullName" },
            { data: "userProcedure.user.dni" },
            { data: "fullRecordNumber" },
            { data: "formattedEntryDate" },
            {
                data: null,
                render: function (result) {
                    return `<div class="table-options-section">
                                <button data-id="${result.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail" title="Detalle"><i class="la la-eye"></i></button>
                            </div>`;
                }
            }
        ]
    };

    var inputs = {
        init: function () {
            $("#search-record").doneTyping(function () {
                private.objects["tbl-record"].draw();
            });
        }
    };
    
    var events = {
        init: function () {
            private.objects["tbl-record"].on("click", ".btn-detail", function () {
                var id = $(this).data("id");
                location.href = `/mesa-partes/seguimiento/expedientes/${id}/detalle`.proto().parseURL();
            });
        }
    };

    var dataTable = {
        init: function () {
            private.objects["tbl-record"] = $("#tbl-record").DataTable(options);
            events.init();
        }
    };

    return {
        init: function () {
            dataTable.init();
            inputs.init();
        }
    };

}();

$(function () {
    record.init();
});
