var asdasdasd = function () {
    var userId = $("#UserId").val();
    var datatable = {
        object: null,
        options: {
            ajax: {
                type: "GET",
                url: `/admin/docentes/${userId}/capacitaciones/listar`
            },
            columns: [
                { data: "institution" },
                { data: "startDate" },
                { data: "endDate" },
                { data: "type" },
                { data: "totalHours" },
            ]
        },
       init: function () {
            datatable.object = $("#tbl-trainings").DataTable(datatable.options);
        }
    }

    return {
        init: function () {
            datatable.init();
        }
    }
}();

$(function () {
    asdasdasd.init();
});
