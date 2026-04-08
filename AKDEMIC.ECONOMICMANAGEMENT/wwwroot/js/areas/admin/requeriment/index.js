var RequirementManagement = function () {
    var private = {
        objects: {}
    };
    var model = function () {
        $("#btn-add").on('click', function () {
            window.location.href = `/listado-de-requerimientos/creacion-de-requerimiento`.proto().parseURL();
        });
        $(document).on('change', '.custom-file-input', function (event) {
            $("#Document").valid();
            $(this).next('.custom-file-label').html(event.target.files[0].name);
        });
    }   


    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                private.objects["tbl-data"].draw();
            });
        }
    };
    var options = {
        columnDefs: [
            { "orderable": false, "targets": [1] }
        ],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: `/listado-de-requerimientos/obtener-requerimientos`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
            }
        },
        columns: [

            { data: "code" },         
            { data: "subject"},
            { data: "folio" },
            { data: "status"},
            {
                data: null,
                render: function (data, type, row, meta) {                    
                    return `<button type="button" class="btn btn-secondary btn-sm details" data-id="${data.id}" > <i class="flaticon-eye"></i> </button>`;
                }
            }
        ]
    };
    


    var events = function () {
        private.objects["tbl-data"].on("click", ".details", function () {
            var aid = $(this).data("id");
            window.location.href = `/listado-de-requerimientos/detalle-del-requerimiento/${aid}`.proto().parseURL();

        });


    };

    var dataTable = {
        init: function () {
            private.objects["tbl-data"] = $("#datatable").DataTable(options);
            events();
        }
    };

    return {
        init: function () {
            model();
            dataTable.init();
            inputs.init();  
        }
    };
}();

$(function () {
    RequirementManagement.init();
});