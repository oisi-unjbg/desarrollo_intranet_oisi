var equipmenttable = function () {
    var datatable;

    $("#sDateStart").datepicker({
        minDate: moment()
    });

    $("#sDateEnd").datepicker({
        minDate: moment()
    });

    var table = {
        load: function () {
            var options = {
                search: {
                    input: $('#search')
                },
                data: {
                    type: 'remote',
                    source: {
                        read: {
                            method: 'GET',
                            url: (`/admin/reportes/inventory/get`).proto().parseURL(),
                        },
                    },
                    pageSize: 10,
                    saveState: {
                        cookie: true,
                        webstorage: true
                    }
                },
                columns: [
                    {
                        field: 'dependency',
                        title: 'Dependencia',
                    },
                    {
                        field: 'total',
                        title: 'Computadoras',
                    },
                    {
                        field: 'totalNew',
                        title: 'Nuevos',
                    },
                    {
                        field: 'totalOld',
                        title: 'Antiguos',
                    },
                    {
                        field: 'totalDamaged',
                        title: 'Malogrados',
                    },
                    {
                        field: 'totalLost',
                        title: 'Perdidos',
                    },
                ]
            };
            datatable = $(".m-datatable").mDatatable(options)
            $("#btnFormat").show();
        }
    }

    var events = {
        init: function () {
            $("#btnFormat").on("click", function (e) {
                window.open(`/admin/reportes/inventory/pdf`.proto().parseURL(), "_blank");
            });
        }
    };

    return {
        init: function () {
            table.load();
            events.init();
        }
    };
}();

$(function () {
    equipmenttable.init();
});