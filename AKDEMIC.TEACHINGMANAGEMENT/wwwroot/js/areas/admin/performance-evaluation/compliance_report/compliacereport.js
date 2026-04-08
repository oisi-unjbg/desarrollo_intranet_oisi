var index = function () {

    var datatable = {
        performanceEvaluation: {
            object: null,
            options: {
                ajax: {
                    data: function (data, settings) {
                        data["searchValue"] = $("#search").val();
                    },
                    url: `/admin/evaluacion-desempenio/get`.proto().parseURL(),
                    type: "GET"
                },
                columns: [
                    {
                        data: "term",
                        title: "Periodo Académico"
                    },
                    {
                        data: "code",
                        title: "Código"
                    },
                    {
                        data: "name",
                        title: "Nombre"
                    },
                    {
                        data: "startDate",
                        title: "Fecha inicio"
                    },
                    {
                        data: "endDate",
                        title: "Fecha fin"
                    },
                    {
                        data: "status",
                        title: "Estado",
                        className: "text-center",
                        orderable: false,
                        render: function (data, type, row) {
                            if (row.status === 0)
                                return "No disponible";
                            else if (row.status === 1)
                                return "En proceso";
                            else
                                return "Calificado";
                        }
                    },
                    {
                        data: "options",
                        title: "Opciones",
                        className: "text-center",
                        orderable: false,
                        render: function (data, type, row) {
                            var template = "";
                            template += `<a href="/admin/evaluacion-desempenio/reporte-cumplimiento/${row.id}/estudiantes" class="btn btn-primary btn-sm m-btn m-btn m-btn--icon"><span><i class="la la-bar-chart"></i><span>Estudiantes</span></span></a>`;
                            template += `<a href="/admin/evaluacion-desempenio/reporte-cumplimiento/autoridades/${row.id}" class="ml-1 btn btn-secondary btn-sm m-btn m-btn m-btn--icon"><span><i class="la la-bar-chart"></i><span>Autoridades</span></span></a>`;
                            return template;
                        }
                    }
                ]
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object =  $("#performance-evaluation-datatable").DataTable(this.options);
            }
        },
        init: function () {
            this.performanceEvaluation.init();
        }
    };

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.performanceEvaluation.reload();
            });
        },
        init: function () {
            this.onSearch();
        }
    };

    return {
        init: function () {
            datatable.init();
            events.init();
        }
    };
}();

$(() => {
    index.init();
});