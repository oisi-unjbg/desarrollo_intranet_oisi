var TermTable = function () {
    var datatable;
    var formCreate;
    var formEdit;
    var options = {
        ajax: {
            url: "/admin/reportes/asistencia-docente/get".proto().parseURL(),
            type: "GET",
            data: function (data) {
                delete data.columns;
                data.teacherId = $("#teachers-select").val();
                data.startDate = $("#startSearchDate").val();
                data.search = $("#search").val();
            },
        },
        columns: [
            {
                data: "fullName",
                title: "Docente",
            },
            {
                data: "userName",
                title: "Código",
            },
            {
                data: null,
                title: "Hora de Entrada",
                render: function (row) {
                    if (row.startDate === null)
                        return "-";
                    else
                        return row.endDate;
                }
            },
            {
                data: null,
                title: "Hora de Salida",
                render: function (row) {
                    if (row.endDate === null)
                        return "-";
                    else
                        return row.endDate;
                }
            },
            {
                data: null,
                title: "Estado",
                render: function (row) {
                    if (row.startDate === null) {
                        return "-";
                    } else if (row.isAbsent) {
                        return "Ausente";
                    } else if (row.isLate) {
                        return "Tardanza";
                    } else {
                        return "Asistió";
                    }
                }
            },
        ]
    };

    var select2 = {
        init: function () {
            this.teachers.init();
        },
        teachers: {
            init: function () {
                $.ajax({
                    url: `/profesores/get`.proto().parseURL()
                }).done(function (result) {
                    $("#teachers-select").select2({
                        placeholder: "Todos",
                        data: result.items,
                        allowClear: true
                    });
                    select2.teachers.events();
                });
            },
            events: function () {
                $("#teachers-select").on("change", function () {
                    datatable.ajax.reload();
                });
            }
        },
    };
    var exportExcel = function () {
        $("#startSearchDate").datepicker({
            clearBtn: true,
            orientation: "bottom",
            format: _app.constants.formats.datepicker
        }).on("changeDate", function (e) {
            datatable.ajax.reload();
        });
        $(".btn-excel").on('click', function (e) {
            e.preventDefault();
            var $btn = $(this);
            $btn.addLoader();
            $.fileDownload(`/admin/reportes/asistencia-docente/exportar-excel?teacherId=${$("#teachers-select").val()}&startDate=${$("#startSearchDate").val()}&search=${$("#search").val()}`.proto().parseURL(), {
                httpMethod: 'GET', successCallback: function (url) {
                    $btn.removeLoader();
                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                },
                failCallback: function (responseHtml, url) {
                    $btn.removeLoader();
                    toastr.error("", "Error");
                }
            });
        });
        $(".btn-pdf").on('click', function (e) {
            e.preventDefault();
            var $btn = $(this);
            $btn.addLoader();
            $.fileDownload(`/admin/reportes/asistencia-docente/exportar-pdf?teacherId=${$("#teachers-select").val()}&startDate=${$("#startSearchDate").val()}&search=${$("#search").val()}`.proto().parseURL(),
                {
                    httpMethod: 'GET',
                    successCallback: function (url) {
                        $btn.removeLoader();
                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                    },
                    failCallback: function (responseHtml, url) {
                        $btn.removeLoader();
                        toastr.error("", "Error");
                    }
                });
        });
    };


    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.ajax.reload();
            });
        },
        init: function () {
            this.onSearch();
        }
    };

    return {
        init: function () {
            datatable = $("#data-table").DataTable(options);
            exportExcel();
            events.init();
            select2.init();
        },
        reloadTable: function () {
            datatable.ajax.reload();
        }
    };
}();


jQuery(document).ready(function () {
    TermTable.init();
});