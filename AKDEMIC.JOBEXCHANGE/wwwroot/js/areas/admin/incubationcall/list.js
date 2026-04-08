var IncubationCallManagement = function () {
    var private = {
        objects: {}
    };

    var select2 = {
        init: function () {

            $.ajax({
                type: 'GET',
                url: `/admin/documentos-de-convocatoria-de-incubacion/obtener-roles`.proto().parseURL()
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
            url: `/admin/documentos-de-convocatoria-de-incubacion/obtener-documentos-de-evaluacion`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
                values.rolId = $("#rolSelect2").val();
            }
        },
        columns: [

            { data: "user" },
            { data: "description" },
            { data: "date" },
            {
                data: null,
                render: function (data, type, row, meta) {
                    var t = '';
                    if (data.isAccepted) {
                        t += `<button data-id="${data.id}" class="btn btn-success btn-sm download"> <i class='fa fa-download'></i> </button>  <button data-id="${data.id}" class="btn btn-success btn-sm" disabled> Aprobado </button>`;
                    } else {
                        t += `<button data-id="${data.id}" class="btn btn-success btn-sm download"> <i class='fa fa-download'></i></button>   <button data-id="${data.id}" class="btn btn-info btn-sm approve"> Aprobar </button>`;
                    }
                    return t;

                }
            }
        ]
    };

    var events = {
        datatable_init: function () {
            private.objects["tbl-data"].on("click", ".approve",
                function () {
                    var aid = $(this).data("id");
                    swal({
                        title: "¿Está seguro?",
                        text: "El documento pasará a estado de revisado",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            $.ajax({
                                url: `/admin/documentos-de-convocatoria-de-incubacion/cambiar-estado`.proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: aid
                                },
                                success: function () {
                                    private.objects["tbl-data"].draw();
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                },
                                error: function () {
                                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                }
                            });
                        }
                    });

                });

            private.objects["tbl-data"].on("click", ".download",
                function (e) {
                    //e.preventDefault();
                    //var aid = $(this).data("id");
                    //$.fileDownload(`/admin/documentos-de-convocatoria-de-incubacion/descargar-documento/${aid}`.proto().parseURL(), {
                    //    httpMethod: 'GET', successCallback: function (url) {
                    //        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                    //    }
                    //});

                    var $btn = $(this);
                    var id = $btn.data('id');
                    window.open(`/admin/documentos-de-convocatoria-de-incubacion/descargar-documento/${id}`.proto().parseURL(), '_blank');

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