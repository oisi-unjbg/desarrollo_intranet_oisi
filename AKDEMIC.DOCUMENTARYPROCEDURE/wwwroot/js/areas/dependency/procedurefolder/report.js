var report = function () {

    var ProcedureFolderId = $("#ProcedureFolderId").val();

    var datatable = {
        report: {
            object: null,
            options: {
                ajax: {
                    url: `/dependencia/archivadores/${ProcedureFolderId}/tramites-asignados-datatable/get`,
                    type: "GET",
                    data: function (data) {
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "parsedCreatedAt",
                        title : "Fec. Creación"
                    },
                    {
                        data: "internalProcedure.code",
                        title : "Código"
                    },
                    {
                        data: "dependency.name",
                        title : "Dependencia"
                    }
                ]
            },
            init: function () {
                datatable.object = $("#report-folder-datatable").DataTable(datatable.report.options);
            }
        },
        init: function () {
            datatable.report.init();
        }
    }

    return {
        init: function () {
            datatable.init();
        }
    }
}();

$(() => {
    report.init();
});

