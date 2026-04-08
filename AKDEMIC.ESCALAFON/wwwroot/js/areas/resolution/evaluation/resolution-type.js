
var resolutionTypes = function () {

    var userId = $("#UserId").val();

    var datatable2 = {
        record: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/resolucion/usuarios/${userId}/evaluacion-laboral/datatable/get`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.searchValue = $("#search").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Número de Resolución",
                        data: "resolutionNumber"
                    },
                    {
                        title: "Tipo de Resolución",
                        data: "scaleResolutionType"
                    },
                    {
                        title: "Desde",
                        data: "beginDate"
                    },
                    {
                        title: "Hasta",
                        data: "endDate"
                    },
                    {
                        title: "Tipo de Evaluación",
                        data: "evaluationType"
                    },
                    {
                        title: "Puntaje Máximo",
                        data: "baseScore"
                    },
                    {
                        title: "Calificación",
                        data: "qualification"
                    },
                    {
                        title: "Observaciones",
                        data: "observations"
                    }
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
                this.events();
            },
            events: function () {
                $("#data-table").on('click', '.btn-edit', function () {
                    var id = $(this).data("id");
                    modal.edit.show(id);
                });

                $("#data-table").on('click', '.btn-delete', function () {
                    var id = $(this).data("id");
                    modal.delete(id);
                });
            }
        },
        init: function () {
            this.record.init();
        }
    };

    var baseUrl = `/resolucion/usuarios/${userId}`;

    var private = {
        objects: {}
    };

    var events = {
        init: function() {
            private.objects["tbl-resolutions"].on("click",
                ".btn-detail",
                function() {
                    var id = $(this).data("id");
                    location.href = `${baseUrl}/evaluacion-laboral/tipos/${id}/detalle`.proto().parseURL();
                });
        }
    };

    var datatable = {
        init: function() {
            private.objects["tbl-resolutions"] = $("#tbl-resolutions").DataTable(getStaticDataTableConfiguration({
                orderable: [2]
            }));
            events.init();
        }
    };

    return {
        init: function () {
            datatable2.init();
            datatable.init();
        }
    };

}();

$(function () {
    resolutionTypes.init();
});
