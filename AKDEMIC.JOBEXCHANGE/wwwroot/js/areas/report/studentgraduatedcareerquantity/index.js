var InitApp = function () {
    var datatable = {
        reports: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/reporte/egresados-por-escuela/datatable`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.careerId = $("#careers").val();
                        data.searchStartYear = $("#searchStartYear").val();
                        data.searchEndYear = $("#searchEndYear").val();
                    }
                },
                pageLength: 20,
                orderable: [],
                columns: [
                    {
                        title: "Escuela Profesional",
                        data: "career"
                    },
                    {
                        title: "Cantidad",
                        data: "graduatedCount"
                    },
                ],
            },
            init: function () {
                datatable.reports.object = $("#data-table").DataTable(datatable.reports.options);
            },
            reload: function () {
                datatable.reports.object.ajax.reload();
            }
        },
        init: function () {
            datatable.reports.init();
        }
    };

    var datePickers = {
        init: function () {
            $("#searchStartYear").datepicker({
                format: "yyyy",
                viewMode: "years",
                minViewMode: "years"
            });
            $("#searchEndYear").datepicker({
                format: "yyyy",
                viewMode: "years",
                minViewMode: "years"
            });
        }
    };

    var events = {
        init: function () {
            $("#btn-search").on("click", function () {
                datatable.reports.reload();
            });
        }
    }

    var select = {
        init: function () {
            this.careers.init();
        },
        careers: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: ("/carreras/v2/get").proto().parseURL(),
                    type: "GET"
                }).done(function (data) {
                    $("#careers").select2({
                        data: data.items
                    });
                });
            },
            events: function () {
                $("#careers").on("change", function () {
                    datatable.reports.reload();
                });
            }
        }
    }
    return {
        init: function () {
            datatable.init();
            select.init();
            datePickers.init();
            events.init();
        }
    }
}();

$(function () {
    InitApp.init();
})