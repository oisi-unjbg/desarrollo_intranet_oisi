var InitApp = function () {
    var courseId = $("#courseId").val();
    var datatable = {
        report: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/reporte/matricula-alumnos/curso/${courseId}/matriculados/datatable`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.searchValue = $("#search").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Nº",
                        data: null,
                        orderable: false,
                        render: function (a,b,c,d) {
                            
                            return d.row + 1;
                        }
                    },
                    {
                        title: "Codigo",
                        data: "username",
                        orderable: false,
                    },
                    {
                        title: "Estudiante",
                        data: "fullname",
                        orderable: false,
                    },
                    {
                        title: "Ciclo",
                        data: "cycle",
                        orderable: false,
                    },
                    {
                        title: "Sección",
                        data: "section",
                        orderable: false,
                    },
                    {
                        title: "Modalidad",
                        data: "modality",
                        orderable: false,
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
            this.report.init();
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.report.reload();
            });
        }
    };
    return {
        init: function () {
            search.init();
            datatable.init();
        }
    };
}();

$(function () {
    InitApp.init();
});



