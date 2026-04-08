var InitApp = function () {
    var datatable = {
        reports: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: `/admin/indicadores/get`.proto().parseURL(),
                pageLength: 100,
                orderable: [],
                columns: [
                    {
                        orderable: false,
                        title: "Reporte",
                        data: "reportName"
                    },
                    {
                        orderable: false,
                        title: "Ver",
                        data: null,
                        render: function (data) {
                            var linkreport = `/admin/indicadores/${data.reportUrl}`.proto().parseURL();
                            var template = "";
                                //Ver
                                template += `<a href="${linkreport}"  `;
                                template += "class='btn btn-brand ";
                                template += "m-btn btn-sm m-btn--icon btn-detail' >";
                                template += "<span><i class='la la-eye'></i><span>Ver</span></span></a> ";
                            return template;
                        }
                    },
                ]
            }),
            init: function () {
                datatable.reports.object = $("#data-table").DataTable(datatable.reports.options);
            }
        },
        init: function () {
            datatable.reports.init();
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
});