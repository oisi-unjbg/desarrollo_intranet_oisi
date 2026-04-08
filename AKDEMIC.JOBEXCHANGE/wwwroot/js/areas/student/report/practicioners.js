var InitApp = function () {
    var excelReport = {
        init: function () {
            this.events();
        },
        events: function () {
            $("#download-template").on("click", function () {
                var $btn = $(this);
                $btn.addLoader();
                $.fileDownload(`/alumno/informes/solicitud-de-convalidacion-de-practicas/reporte-excel`.proto().parseURL(), {
                    httpMethod: 'GET',
                    successCallback: function (url) {
                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                        $btn.removeLoader();
                    },
                    failCallback: function (responseHtml, url) {
                        toastr.error("No se pudo descargar el archivo", "Error");
                        $btn.removeLoader();
                    }
                });
            });
        }
    };

    var private = {
        objects: {}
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
            url: `/alumno/informes/obtener-informe-de-practicas`.proto().parseURL(),
            data: function (values) {
                delete values.columns;
                values.searchValue = $("#search").val();
            }
        },
        columns: [

            { data: "companyName", title: "Empresa" },
            { data: "convalidationType" , title: "Tipo de Convalidación"},
            { data: "startDate", title: "Fecha inicio de convalidación" },
            { data: "endDate", title: "Fecha fin de convalidación" },
            {
                data: null,
                title: "Estado",
                render: function (data, type, row, meta) {
                    if (row.status == 0) {
                        return `<span class="m-badge  m-badge--warning m-badge--wide">Pendiente</span>`;
                    } else if (row.status == 1) {
                        return `<span class="m-badge  m-badge--primary m-badge--wide">En proceso</span>`;
                    } else if (row.status == 2) {
                        return `<span class="m-badge  m-badge--success m-badge--wide">Aprobado</span>`;
                    } else if (row.status == 3) {
                        return `<span class="m-badge  m-badge--danger m-badge--wide">Rechazado</span>`;
                    }
                    
                }
            }
        ]
    };

    var events = {
        datatable_init: function () {
            private.objects["tbl-data"].on("click", ".detail",
                function () {
                    var aid = $(this).data("id");
                    $.ajax({
                        url: `/admin/gestion-de-habilidades/obtener-habilidad/${aid}`.proto().parseURL(),
                        type: "GET",
                        success: function (data) {
                            $("#edit-ability-form input[id='Description']").val(data.description);
                            $("#edit-ability-form input[name='Id']").val(data.id);
                        }
                    });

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
            inputs.init();
            dataTable.init();
            excelReport.init();
        }
    }
}();
$(function () {
    InitApp.init();
});