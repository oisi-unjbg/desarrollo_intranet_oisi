var PastProcedure = function () {

    var pastProcedureDatatable = null;

    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        bFilter: false,
        order: [[0, 'asc']],
        ajax: {
            url: "/admin/tramites-pasados/get".proto().parseURL(),
            data: function (d) {
                delete d.columns;
                d.search = $("#search").val().toUpperCase();
            }
        },
        columns: [
            { title: "Dependencia", data: "depencendy" },
            { title: "Código", data: "code" },
            { title: "Estado", data: "status" },
            { title: "Fecha de Derivación", data: "parsedCreatedAt" },
            {
                title: "Fecha de Recepción",
                data: "parsedUpdatedAt"
                
            },
            {
                title: "Días Pasados",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    if (row.parsedUpdatedAt == null)
                        template = "-";
                    else {

                        var update = row.parsedUpdatedAt.split("/");

                        var curr_date = update[0];
                        var curr_month = update[1]; //Months are zero based
                        var curr_year = update[2];
                        var datetimte = curr_year + "-" + curr_month + "-" + curr_date;
                        var createdAtDate = new Date(datetimte);

                        var date = new Date();
                        var template = "";
                        var rest = date.getTime() - createdAtDate.getTime();

                        template = Math.round(rest / (1000 * 60 * 60 * 24));
                    }

                    return template;
                }
            }
        ],
        dom: 'Bfrtip',
        buttons: [
            'excel', 'pdf'
        ]
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.init();
            });
        }
    };
    var datatable = {
        init: function () {
            if (pastProcedureDatatable === null) {
                pastProcedureDatatable = $(".tramites-pasados-datatable").DataTable(options);
                this.initEvents();
            }
            else {
                pastProcedureDatatable.ajax.reload();
            }
        },
        initEvents: function () {

            //$("#exportAsExcel").on('click', function () {
            //    var url = `/admin/reportes/get-excel?time=${$("#time-filter").val()}?search=${$("#search").val().toUpperCase()}?career=${$("#career-filter").val()}?academicyear=${$("#academicyear-filter").val()}`;

            //    window.open((url).proto().parseURL(), "_blank");
            //});

            //$("#exportAsPdf").on('click', function () {
            //    var url = `/admin/reportes/get-pdf?time=${$("#time-filter").val()}?search=${$("#search").val().toUpperCase()}?career=${$("#career-filter").val()}?academicyear=${$("#academicyear-filter").val()}`;

            //    window.open((url).proto().parseURL(), "_blank");
            //});
        }
    };

    return {
        init: function () {
            search.init();
            datatable.init();
        }
    }
}();

$(function () {
    PastProcedure.init();
});