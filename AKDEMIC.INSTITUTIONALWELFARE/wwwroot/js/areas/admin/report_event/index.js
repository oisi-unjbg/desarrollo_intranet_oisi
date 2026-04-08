var InitApp = function () {
    var datatable = {
        reportEvent: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/admin/reporte_evento/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        data: 'name',
                        title: 'Nombre'
                    },
                    {
                        data: 'description',
                        title: 'Descripción'
                    },
                    {
                        data: 'eventtype',
                        title: 'Tipo de Evento'
                    },
                    {
                        data: 'organizer',
                        title: 'Organizador'
                    },
                    {
                        data: 'place',
                        title: 'Lugar'
                    },
                    {
                        data: 'eventdate',
                        title: 'Fecha del Evento'
                    },
                    {
                        data: 'registrationStartDate',
                        title: 'Inicio de Inscripciones'
                    },
                    {
                        data: 'registrationEndDate',
                        title: 'Fin de Inscripciones'
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            var detailUrl = `/admin/reporte_evento/detalle/${data.id}`.proto().parseURL();
                            //Detail
                            template += `<a href="${detailUrl}"  `;
                            template += "class='btn btn-brand ";
                            template += "m-btn btn-sm m-btn--icon btn-detail' ";
                            template += " data-id='" + data.id + "'>";
                            template += "<span><i class='la la-eye'></i><span>Ver</span></span></a> ";
                            return template;
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'excelHtml5',
                        title: 'Lista de eventos',
                        exportOptions: {
                            columns: [0, 1, 2, 3, 4, 5, 6, 7]
                        }
                    },
                    {
                        extend: 'pdfHtml5',
                        title: 'Lista de eventos',
                        exportOptions: {
                            columns: [0, 1, 2, 3, 4, 5, 6, 7]
                        }
                    }
                ]
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            }
        },
        init: function () {
            this.reportEvent.init();
        }
    };

    return {
        init: function () {
            datatable.init();
        }
    }
}();

$(function () {
    InitApp.init();
})


