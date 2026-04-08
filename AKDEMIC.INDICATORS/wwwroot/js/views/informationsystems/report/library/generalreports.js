var report = function () {
    var dataTable1 = {
        object: null,
        options: {
            dom: 'rt<"bottom"flp><"clear">',
            responsive: true,
            processing: true,
            serverSide: false,
            filter: false,
            lengthChange: false,
            paging: true,
            pageLength: 5,
            ordering: true,
            orderMulti: false,
            columnDefs: [
                { "orderable": false, "targets": [] }
                //{ "width": "10%", "targets": 3 }
            ],
            language: {
                "processing": "<div class='overlay custom-loader-background'><i class='fa fa-cog fa-spin custom-loader-color'></i></div>",
                "lengthMenu": "",
                "infoEmpty": "",
                "zeroRecords": "No existen registros",
                "info": "",
                "infoFiltered": "_MAX_ / _TOTAL_",
                "paginate": {
                    "next": ">>",
                    "previous": "<<"
                }
            },
        }
    }
    var dataTable2 = {
        object: null,
        options: {
            dom: 'rt<"bottom"flp><"clear">',
            responsive: true,
            processing: true,
            serverSide: false,
            filter: false,
            lengthChange: false,
            paging: true,
            pageLength: 5,
            ordering: true,
            orderMulti: false,
            columnDefs: [
                { "orderable": false, "targets": [] }
                //{ "width": "10%", "targets": 3 }
            ],
            language: {
                "processing": "<div class='overlay custom-loader-background'><i class='fa fa-cog fa-spin custom-loader-color'></i></div>",
                "lengthMenu": "",
                "infoEmpty": "",
                "zeroRecords": "No existen registros",
                "info": "",
                "infoFiltered": "_MAX_ / _TOTAL_",
                "paginate": {
                    "next": ">>",
                    "previous": "<<"
                }
            },
        }
    }

    return {
        init: function () {
            dataTable1.object = $("#datatable_Careers").DataTable(dataTable1.options);
            dataTable2.object = $("#datatable_Library").DataTable(dataTable2.options);
        }
    };
}();


$(function () {
    report.init();
});