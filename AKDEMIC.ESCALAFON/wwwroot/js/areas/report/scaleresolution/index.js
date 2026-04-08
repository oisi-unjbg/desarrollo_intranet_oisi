var InitApp = function () {
    var beforeStartDate = "";
    var beforeEndDate = "";
    var datatable = {
        teachers: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/reporte/resolucion-escalafonario/docentes/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.search = $("#search").val();
                        data.startDate = $("#startSearchDate").val();
                        data.endDate = $("#endSearchDate").val();
                        data.scaleResolutionTypeId = $("#scaleResolutionTypes").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Nombre",
                        data: "name"
                    },
                    {
                        title: "Apellido Paterno",
                        data: "paternalSurname"
                    },
                    {
                        title: "Apellido Materno",
                        data: "maternalSurname"
                    },
                    {
                        title: "Tipo",
                        data: "scaleResolutionType"
                    },
                    {
                        title: "Organismo",
                        data: "issueAgency"
                    },
                    {
                        title: "Fecha de Inicio",
                        data: "beginDate"
                    },
                    {
                        title: "Fecha de Fin",
                        data: "endDate"
                    },
                    {
                        title: "Cargo",
                        data: "laborPosition"
                    },
                    {
                        title: "Dependencia",
                        data: "dependency"
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    'csv', 'excel', 'pdf'
                ]
            },
            load: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            }
        },

        init: function () {
            this.teachers.init();
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.teachers.load();
            });
        }
    };
    var select2 = {
        init: function () {
            this.scaleResolutionTypes.init();
        },
        scaleResolutionTypes: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: "/tipo-resolucion/get".proto().parseURL()
                }).done(function (result) {
                    $("#scaleResolutionTypes").select2({
                        data: result
                    });
                });
            },
            events: function () {
                $("#scaleResolutionTypes").on('change', function () {
                    datatable.teachers.load();
                });
            }
        }
    };
    var datepicker = {
        init: function () {
            $("#startSearchDate").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            }).on("changeDate", function (e) {
                $("#endSearchDate").datepicker("setStartDate", moment(e.date).toDate());
                beforeStartDate = $("#startSearchDate").val();
                datatable.teachers.load();
            });

            $("#endSearchDate").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            }).on("changeDate", function (e) {
                $("#startSearchDate").datepicker("setEndDate", e.date);
                beforeEndDate = $("#endSearchDate").val();
                datatable.teachers.load();
            });

            $("#startSearchDate").datepicker().on("hide", function () {
                var actualDate = $("#startSearchDate").val();

                var testStart = $("#startSearchDate").datepicker('getDate');

                if (testStart == null) {
                    $("#endSearchDate").datepicker("setStartDate", -Infinity);
                }

                if (actualDate != beforeStartDate) {
                    datatable.teachers.load();
                    beforeStartDate = actualDate;
                }

            });

            $("#endSearchDate").datepicker().on("hide", function (e) {
                var actualDate = $("#endSearchDate").val();
                //Si borro mi fecha fin con el keyboard
                var testEnd = $("#endSearchDate").datepicker('getDate');

                if (testEnd == null) {
                    $("#startSearchDate").datepicker("setEndDate", Infinity);
                }


                if (actualDate != beforeEndDate) {
                    datatable.teachers.load();
                    beforeEndDate = actualDate;
                }
            });
        }
    }

    return {
        init: function () {
            datatable.init();
            select2.init();
            datepicker.init();
            search.init();
        }
    }
}();

$(function () {
    InitApp.init();
})