var InitApp = function () {
    var beforeStartDate = "";
    var beforeEndDate = "";
    var filteredValues = {
        getFacultyId: function () {
            return $("#faculties").val();
        },
        getCareerId: function () {
            return $("#careers").val();
        },
        getStartDate: function () {
            return $("#startSearchDate").val();
        },
        getEndDate: function () {
            return $("#endSearchDate").val();
        }
    }
    var datatable = {
        teachers: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: `/admin/reportes/asistencias/get`.proto().parseURL(),
                data: function (data) {
                    delete data.columns;
                    data.careerId = filteredValues.getCareerId();
                    data.facultyId = filteredValues.getFacultyId();
                    data.startDate = $("#startSearchDate").val();
                    data.endDate = $("#endSearchDate").val();
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        data: "user.fullName",
                        title: "Profesor",
                    },
                    {
                        data: "user.userName",
                        title: "Código",
                    },
                    {
                        title: "Estado",
                        data: null,
                        render: function (data) {
                            var options = {
                                0: { text: "Asistió", value: 0, },
                                1: { text: "Tardanza", value: 1, },
                                2: { text: "Falta", value: 2, },
                                4: { text: "--", value: 4, },
                            };
                            return options[data.status].text;
                        }
                    }
                ]
            }),
            init: function () {
                datatable.teachers.object = $("#data-table").DataTable(datatable.teachers.options);
            },
            reload: function () {
                datatable.teachers.object.ajax.reload();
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
                datatable.teachers.reload();
            });

            $("#endSearchDate").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            }).on("changeDate", function (e) {
                $("#startSearchDate").datepicker("setEndDate", e.date);
                beforeEndDate = $("#endSearchDate").val();
                datatable.teachers.reload();
            });

            $("#startSearchDate").datepicker().on("hide", function () {
                var actualDate = $("#startSearchDate").val();

                var testStart = $("#startSearchDate").datepicker('getDate');

                if (testStart == null) {
                    $("#endSearchDate").datepicker("setStartDate", -Infinity);
                }

                if (actualDate != beforeStartDate) {
                    datatable.teachers.reload();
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
                    datatable.teachers.reload();
                    beforeEndDate = actualDate;
                }
            });
        }
    }
    var select2 = {
        init: function () {
            this.faculties.init();
            this.careers.init();
        },
        faculties: {
            init: function () {
                select2.faculties.load();
            },
            load: function () {
                $.ajax({
                    url: `/facultades/get`.proto().parseURL()
                }).done(function (result) {
                    select2.faculties.clean();
                    $(".select2-faculties").select2({
                        data: result.items,
                        minimumResultsForSearch: -1
                    });
                });
            },
            clean: function () {
                $('#careers').val(_app.constants.guid.empty);
                $('#courses').val(_app.constants.guid.empty);
                $('#careers').html("<option value='0' disabled selected>Seleccione carrera</option>");
                $('#courses').html("<option value='0' disabled selected>Seleccione curso</option>");
                $('#careers').prop("disabled", true);
                $("#courses").prop("disabled", true);
            }
        },
        careers: {
            init: function () {
                $("#careers").prop("disabled", true);
            },
            load: function () {
                $("#careers").prop("disabled", false);
                $.ajax({
                    url: `/carreras/${filteredValues.getFacultyId()}/get`.proto().parseURL()
                }).done(function (result) {
                    $('#careers').html("<option value='0' disabled selected>Seleccione carrera</option>");
                    $(".select2-careers").select2({
                        data: result.items,
                        minimumResultsForSearch: -1
                    });
                });
            }
        },

    };
    var events = {
        init: function () {
            $("#faculties").on("change", function () {
                select2.faculties.clean();
                select2.careers.load();
                datatable.teachers.reload();
            });
            $("#careers").on("change", function () {
                datatable.teachers.reload();
            });
        }
    }


    var other = {
        init: function () {
            $(".download-report").click(function () {
                var that = $(this);
                //that.attr("disabled", "disabled");
                var url = "/admin/reportes/asistencias/reporte?";


                if (filteredValues.getFacultyId() !== null) {
                    url += `facultyId=${filteredValues.getFacultyId()}&`;
                }

                if (filteredValues.getCareerId() !== null) {
                    url += `careerId=${filteredValues.getCareerId()}&`;
                }

                if (filteredValues.getStartDate() !== null) {
                    url += `date=${filteredValues.getStartDate()}`;
                }

                window.open(url, "_blank");
            });
        }
    };


    return {
        init: function () {
            select2.init();
            datepicker.init();
            datatable.teachers.init();
            events.init();
            other.init();
        }
    };
}();
$(function () {
    InitApp.init();
});

