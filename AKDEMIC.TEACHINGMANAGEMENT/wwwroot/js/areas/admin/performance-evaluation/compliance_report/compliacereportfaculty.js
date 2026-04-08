var report = function () {

    var evaluationId = $("#EvaluationId").val();

    var datatable = {
        faculty: {
            object: null,
            options: {
                ajax: {
                    data: function (data, settings) {
                        data["searchValue"] = $("#search").val();
                    },
                    url: `/admin/evaluacion-desempenio/facultades-get`.proto().parseURL(),
                    type: "GET"
                },
                columns: [
                    {
                        title: "Cod",
                        data : "code"
                    },
                    {
                        title: "Facultad",
                        data : "name"
                    },
                    {
                        data: "options",
                        title: "Opciones",
                        className: "text-center",
                        orderable: false,
                        render: function (data, type, row) {
                            var template = "";
                            template += `<a href='/admin/evaluacion-desempenio/reporte-cumplimiento/autoridades/${row.id}/${evaluationId}' class='btn btn-primary btn-sm m-btn--icon'><i class='la la-bar-chart'></i></a>`;
                            return template;
                        }
                    }
                ]
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#faculty-datatable").DataTable(this.options);
            }
        },
        init: function () {
            this.faculty.init();
        }
    };

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.faculty.reload();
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
    }
}();

$(() => {
    report.init();
});