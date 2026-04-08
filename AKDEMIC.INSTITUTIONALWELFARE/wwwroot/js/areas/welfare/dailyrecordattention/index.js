var InitApp = function () {
    var beforeStartDate = "";
    var beforeEndDate = "";
    var datatable = {
        medicalAppointments: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/welfare/registro-diario-de-atenciones/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.searchValue = $("#search").val();
                        data.userType = $("#userType").val();
                        data.facultyId = $("#facultyId").val();
                        data.careerId = $("#careerId").val();
                        data.academicDepartmentId = $("#academicDepartmentId").val();
                        data.startSearchDate = $("#startSearchDate").val();
                        data.endSearchDate = $("#endSearchDate").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Fecha",
                        data: "date"
                    },
                    {
                        title: "Horario",
                        data: "hour"
                    },
                    {
                        title: "Tipo de Usuario",
                        data: "userType"
                    },
                    {
                        title: "Paciente",
                        data: "fullName"
                    },
                    {
                        title: "Edad",
                        data: "age"
                    },
                    {
                        title: "Responsable",
                        data: "doctor"
                    },
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
        },
        init: function () {
            this.medicalAppointments.init();
        }
    };

    var report = {
        excel: {
            init: function () {
                $("#btn-reporte-excel").click(function () {
                    var $btn = $(this);
                    $btn.addLoader();
                    $.fileDownload("/welfare/registro-diario-de-atenciones/reporte-excel/get".proto().parseURL(), {
                        httpMethod: "GET",
                        data: {
                            searchValue: $("#search").val(),
                            userType: $("#userType").val(),
                            facultyId: $("#facultyId").val(),
                            careerId: $("#careerId").val(),
                            academicDepartmentId: $("#academicDepartmentId").val(),
                            startSearchDate: $("#startSearchDate").val(),
                            endSearchDate: $("#endSearchDate").val()
                        },
                        successCallback: function () {
                            $btn.removeLoader();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        failCallback: function () {
                            $btn.removeLoader();
                            toastr.success(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }
                    });
                });
            }
        },
        init: function () {
            this.excel.init();
        }
    }

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.medicalAppointments.reload();
            });
        }
    };
    var select = {
        init: function () {
            this.userType.init();
            this.faculty.init();
            this.career.init();
            this.academicDepartment.init();
        },
        userType: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: ("/tiposdeusuario/get").proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#userType").select2({
                        data: result,
                    });
                });
            },
            events: function () {
                $("#userType").on("change", function () {
                    let id = $(this).val();
                    datatable.medicalAppointments.reload();
                    //Si es estudiante
                    if (id == 1) {
                        $(".isStudent").css("display", "block");
                        $(".isTeacher").css("display", "none");
                    } else if (id == 2) { //Si es docente
                        $(".isStudent").css("display", "none");
                        $(".isTeacher").css("display", "block");
                    } else {
                        $(".isStudent").css("display", "none");
                        $(".isTeacher").css("display", "none");
                    }
                });
            }
        },
        faculty: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: ("/facultades/get").proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#facultyId").select2({
                        data: result.items,
                    });
                });
            },
            events: function () {
                $("#facultyId").on("change", function () {
                    let id = $(this).val();
                    if (id != 0) {
                        select.career.load(id);
                    } else {
                        select.career.clear();
                    }
                    datatable.medicalAppointments.reload();
                });
            }
        },
        career: {
            init: function () {
                $("#careerId").select2();
                this.events();
            },
            clear: function () {
                $("#careerId").empty();
                $("#careerId").html(`<option value="0" selected>Todos</option>`);
            },
            load: function (facultyId) {
                this.clear();
                $.ajax({
                    url: (`/carrerasporfacultad/${facultyId}/get`).proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#careerId").select2({
                        data: result.items,
                    });
                });
            },
            events: function () {
                $("#careerId").on("change", function () {
                    datatable.medicalAppointments.reload();
                });
            }
        },
        academicDepartment: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: ("/departamentos-academicos/get").proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#academicDepartmentId").select2({
                        data: result,
                    });
                });
            },
            events: function () {
                $("#academicDepartmentId").on("change", function () {
                    datatable.medicalAppointments.reload();
                });
            }
        }
    };
    var datePickers = {
        init: function () {
            $("#startSearchDate").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            }).on("changeDate", function (e) {
                $("#endSearchDate").datepicker("setStartDate", moment(e.date).toDate());
                beforeStartDate = $("#startSearchDate").val();
                datatable.medicalAppointments.reload();
            });

            $("#endSearchDate").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            }).on("changeDate", function (e) {
                $("#startSearchDate").datepicker("setEndDate", e.date);
                beforeEndDate = $("#endSearchDate").val();
                datatable.medicalAppointments.reload();
            });

            $("#startSearchDate").datepicker().on("hide", function () {
                var actualDate = $("#startSearchDate").val();

                var testStart = $("#startSearchDate").datepicker('getDate');

                if (testStart == null) {
                    $("#endSearchDate").datepicker("setStartDate", -Infinity);
                }


                if (actualDate != beforeStartDate) {
                    datatable.medicalAppointments.reload();
                    beforeStartDate = actualDate;
                }

            });

            $("#endSearchDate").datepicker().on("hide", function (e) {
                var actualDate = $("#endSearchDate").val();
                var testEnd = $("#endSearchDate").datepicker('getDate');

                if (testEnd == null) {
                    $("#startSearchDate").datepicker("setEndDate", Infinity);
                }

                if (actualDate != beforeEndDate) {
                    datatable.medicalAppointments.reload();
                    beforeEndDate = actualDate;
                }
            });
        }
    };
    return {
        init: function () {
            report.init();
            datatable.init();
            search.init();
            select.init();
            datePickers.init();
        }
    }
}();

$(function () {
    InitApp.init();
})