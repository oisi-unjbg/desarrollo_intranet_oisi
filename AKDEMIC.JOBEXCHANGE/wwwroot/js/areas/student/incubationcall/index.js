var IncubationCallManagement = function () {
    var private = {
        objects: {}
    };
    var select2 = {
        init: function () {

            $.ajax({
                type: 'GET',
                url: `/alumno/documentos-de-convocatoria-de-incubacion/obtener-roles`.proto().parseURL()
            }).done(function (data) {
                $("#rolSelect2").select2({
                    data: data,
                    minimumResultsForSearch: -1
                })
            });

        },
        events: function () {
            $("#rolSelect2").on('change', function () {
                private.objects["tbl-data"].draw();

            });
        }
    };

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
            url: `/alumno/documentos-de-convocatoria-de-incubacion/obtener-documentos`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
                values.rolId = $("#rolSelect2").val();
            }
        },
        columns: [

            { data: "user" },
            {
                data: null,
                render: function (data, type, row, meta) {
                    return `<button data-id="${data.id}" class="btn btn-success btn-sm download"> <i class="fa fa-download"></i> </button>`;
                }
            }
        ]
    };


    var events = {
        datatable_init: function () {
            private.objects["tbl-data"].on("click", ".download",
                function () {
                    //var aid = $(this).data("id");
                    //$.fileDownload(`/alumno/documentos-de-convocatoria-de-incubacion/descargar/${aid}`.proto().parseURL(), {
                    //    httpMethod: 'GET', successCallback: function (url) {

                    //        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                    //    }
                    //});

                    var $btn = $(this);
                    var id = $btn.data('id');
                    window.open(`/alumno/documentos-de-convocatoria-de-incubacion/descargar/${id}`.proto().parseURL(), '_blank');

                });
        }

    };
    var dataTable = {
        init: function () {
            private.objects["tbl-data"] = $("#tbl-data").DataTable(options);
            events.datatable_init();
        }
    };

    return {
        init: function () {
            dataTable.init();
            inputs.init();
            select2.init();
            select2.events();
        }
    };
}();

$(function () {
    IncubationCallManagement.init();
});