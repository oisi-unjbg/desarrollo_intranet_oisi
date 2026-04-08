var ReportTeacher = function () {
    var dataTable = {
        object: null,
        options: getSimpleDataTableConfiguration({
            url: `/director-carrera/reporte-asistencia-docentes/getReport`.proto().parseURL(),
            data: function (data) {
                data.initDate = $("#select_initdate").val();
                data.finishDate = $("#select_finishdate").val();
                data.search = $("#search").val();
            },
            pageLength: 10,
            orderable: [],
            columns: [
                {
                    data: 'name',
                    title: 'Nombre',
                },
                {
                    data: 'assistance',
                    title: 'Asistencias',
                },
                {
                    data: 'nonAssistance',
                    title: 'Inasistencias',
                },
                {
                    data: 'firstLate',
                    title: 'Tardanzas Mañana',
                },
                {
                    data: 'secondLate',
                    title: 'Tardanzas Tarde',
                }
            ]
        }),
        reloadTable: function () {
            dataTable.object.ajax.reload();
        },
        searchForm: {
            events: {
                timing: 0,
                name: function() {
                    $("#search").keyup(function () {
                        clearTimeout(dataTable.searchForm.events.timing);
                        dataTable.searchForm.events.timing = setTimeout(function () {
                            var startDate = $("#select_initdate").val();
                            var endDate = $("#select_finishdate").val();
                            if (startDate === "" && endDate === "") {
                                toastr.error("Ingresar fechas.", "Error!");
                                return;
                            }
                            dataTable.reloadTable();
                        }, 500);
                    });
                },
                dates: function(){
                    $("#btn-search").on("click", function () {
                        var startDate = $("#select_initdate").val();
                        var endDate = $("#select_finishdate").val();
                        if (startDate === "" && endDate === "") {
                            toastr.error("Ingresar fechas.","Error!"); 
                            return;
                        }
                        if (dataTable.object === null || dataTable.object === undefined) {
                            dataTable.object = $("#datatable").DataTable(dataTable.options);
                        } else {
                            dataTable.reloadTable();
                        }
                    });
                },
                init: function () {
                    this.name();
                    this.dates();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            this.searchForm.init();
        }
    };

    var datepickers = {
        init: function () {
            $("#select_initdate").datepicker({
                clearBtn: false,
                orientation: "bottom",
                format: _app.constants.formats.datetimepicker
            })
                .on('changeDate', function (selected) {
                    $("#select_finishdate").datepicker('setStartDate', $(this).val());
                });

            $("#select_finishdate").datepicker({
                clearBtn: false,
                orientation: "bottom",
                minDate: 0,
                startDate: '+0d',
                format: _app.constants.formats.datetimepicker
            })
                .on('changeDate', function (selected) {
                    $("#select_initdate").datepicker('setEndDate', $(this).val());
                });
        }
    };

    return {
        init: function () {
            dataTable.init();
            datepickers.init();
        }
    };

}();


$(function () {
    ReportTeacher.init();
});