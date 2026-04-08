// ----------
// Datatable
// ----------

$.fn.dataTable.ext.errMode = function (settings, helpPage, message) {
    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
};

function getOldDataTableConfiguration(configuration) {
    return {
        search: {
            input: configuration.input
        },
        data: {
            type: "remote",
            source: {
                read: {
                    method: "GET",
                    url: (configuration.url).proto().parseURL(),
                    params: configuration.params,
                    map: function (raw) {
                        // sample data mapping

                        var dataSet = raw;
                        if (typeof raw.data !== 'undefined') {
                            console.log(raw.data);
                            dataSet = raw.data;
                        }
                        return dataSet;
                    }
                }
            },
            serverPaging: true,
            serverFiltering: true,
            serverSorting: true
        },
        pagination: true,
        toolbar: {
            items: {
                pagination: {
                    pageSizeSelect: [10, 15, 20, 25, 30]
                },
                info: true
            }
        },
        columns: configuration.columns
    }
}

function getDataTableConfiguration(configuration) {
    return {
        dom: '<"top"i>rt<"bottom"flp><"clear">',
        responsive: true,
        processing: true,
        serverSide: true,
        filter: false,
        lengthChange: true,
        ordering: true,
        orderMulti: false,
        pagingType: "full_numbers",
        columnDefs: [
            { "orderable": false, "targets": configuration.orderable }
        ],
        language: {
            "processing": "<div class='overlay custom-loader-background'><i class='fa fa-cog fa-spin custom-loader-color'></i></div>",
            "lengthMenu": _app.sharedLocalizer.dataTable.tableLengthMenu,
            "infoEmpty": _app.sharedLocalizer.dataTable.tableInfoEmpty,
            "zeroRecords": _app.sharedLocalizer.dataTable.tableInfoEmpty,
            "info": _app.sharedLocalizer.dataTable.tableInfo,
            "infoFiltered": "_MAX_ / _TOTAL_",
            "paginate": {
                "next": _app.sharedLocalizer.dataTable.next,
                "previous": _app.sharedLocalizer.dataTable.previous,
                "first": _app.sharedLocalizer.dataTable.first,
                "last": _app.sharedLocalizer.dataTable.last
            }
        },
        ajax: {
            url: (configuration.url).proto().parseURL(),
            type: "GET",
            dataType: "JSON",
            data: configuration.data
        },
        columns: configuration.columns
    };
}

function getSimpleDataTableConfiguration(configuration) {
    return {
        dom: 'rt<"bottom"flp><"clear">',
        responsive: true,
        pagination: true,
        processing: configuration.processing !== undefined ? configuration.processing : true,
        serverSide: configuration.serverSide !== undefined ? configuration.serverSide : true,
        filter: false,
        lengthChange: false,
        pageLength: configuration.pageLength !== undefined ? configuration.pageLength : 5,
        ordering: configuration.ordering !== undefined ? configuration.ordering : true,
        orderMulti: false,
        columnDefs: [
            { "orderable": false, "targets": configuration.orderable }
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
        ajax: {
            url: configuration.url,
            type: "GET",
            dataType: "JSON",
            data: configuration.data
        },
        columns: configuration.columns,
        rowCallback: configuration.rowCallback
    };
}

function getStaticDataTableConfiguration(configuration) {
    return {
        dom: 'rt<"bottom"flp><"clear">',
        responsive: true,
        processing: false,
        serverSide: false,
        filter: false,
        lengthChange: false,
        pageLength: 5,
        ordering: true,
        orderMulti: false,
        columnDefs: [
            { "orderable": false, "targets": configuration.orderable }
        ],
        language: {
            "processing": "",
            "lengthMenu": "",
            "infoEmpty": "",
            "zeroRecords": _app.sharedLocalizer.dataTable.tableInfoEmpty,
            "info": "",
            "infoFiltered": "_MAX_ / _TOTAL_",
            "paginate": {
                "next": _app.sharedLocalizer.dataTable.next,
                "previous": _app.sharedLocalizer.dataTable.previous
            }
        }
    };
}