var ReportApp = function () {

    var datatables = {
        tableId: "#approvedstudents-datatable",
        currentObject: null,
        allTerms: {
            options: {
                destroy: true,
                ajax: {
                    url: `${location.href}/todos-los-periodos`,
                    type: "GET"
                },
                columns: [
                    {
                        data: "termName",
                        name: "termName",
                        title: "Periodo",
                        orderable: false
                    },
                    {
                        data: "approvedStudents",
                        name: "approvedStudents",
                        title: "Estudiantes Aprobados",
                        orderable: false
                    },
                    {
                        data: "disapprovedStudents",
                        name: "disapprovedStudents",
                        title: "Estudiantes Desaprobados",
                        orderable: false
                    }
                ],
                drawCallback: function () {
                    datatables.updating.fired = false;
                }
            },
            initialize: function () {
                datatables.currentObject = $(datatables.tableId).DataTable(this.options);
            }
        },
        byTerm: {
            options: {
                destroy: true,
                ajax: {
                    data: function (data, settings) {
                        data["termId"] = $(".select2-terms").val();
                    },
                    url: `${location.href}/por-periodo`,
                    type: "GET"
                },
                columns: [
                    {
                        data: "termName",
                        name: "termName",
                        title: "Periodo",
                        orderable: false
                    },
                    {
                        data: "facultyName",
                        name: "facultyName",
                        title: "Facultad",
                        orderable: false
                    },
                    {
                        data: "approvedStudents",
                        name: "approvedStudents",
                        title: "Estudiantes Aprobados",
                        orderable: false
                    },
                    {
                        data: "disapprovedStudents",
                        name: "disapprovedStudents",
                        title: "Estudiantes Desaprobados",
                        orderable: false
                    }
                ],
                drawCallback: function () {
                    datatables.updating.fired = false;
                }
            },
            initialize: function () {
                datatables.currentObject = $(datatables.tableId).DataTable(this.options);
            }
        },
        byTermAndFaculty: {
            options: {
                destroy: true,
                ajax: {
                    data: function (data, settings) {
                        data["termId"] = $(".select2-terms").val();
                        data["facultyId"] = $(".select2-faculties").val();
                    },
                    url: `${location.href}/por-periodo-y-facultad`,
                    type: "GET"
                },
                columns: [
                    {
                        data: "termName",
                        name: "termName",
                        title: "Periodo",
                        orderable: false
                    },
                    {
                        data: "facultyName",
                        name: "facultyName",
                        title: "Facultad",
                        orderable: false
                    },
                    {
                        data: "careerName",
                        name: "careerName",
                        title: "Escuela Profesional",
                        orderable: false
                    },
                    {
                        data: "approvedStudents",
                        name: "approvedStudents",
                        title: "Estudiantes Aprobados",
                        orderable: false
                    },
                    {
                        data: "disapprovedStudents",
                        name: "disapprovedStudents",
                        title: "Estudiantes Desaprobados",
                        orderable: false
                    }
                ],
                drawCallback: function () {
                    datatables.updating.fired = false;
                }
            },
            initialize: function () {
                datatables.currentObject = $(datatables.tableId).DataTable(this.options);
            }
        },
        destroy: function () {
            if (this.currentObject !== null) {
                this.currentObject.destroy();
                $("#table-container").html(`<table class="table table-hover table-striped table-bordered" id="approvedstudents-datatable"></table>`);
                datatables.currentObject = null;
            }
        },
        updating: {
            fired: false,
            run: function () {
                if (datatables.updating.fired) {
                    return;
                }

                datatables.updating.fired = true;
                datatables.destroy();
                if (select2.terms.currentValue === _app.constants.guid.empty) {
                    datatables.allTerms.initialize();
                } else if (select2.terms.currentValue !== _app.constants.guid.empty && select2.faculties.currentValue === _app.constants.guid.empty) {
                    datatables.byTerm.initialize();
                } else if (select2.terms.currentValue !== _app.constants.guid.empty && select2.faculties.currentValue !== _app.constants.guid.empty) {
                    datatables.byTermAndFaculty.initialize();
                }
            }
        }
    };

    var select2 = {
        faculties: {
            currentValue: _app.constants.guid.empty,
            enabled: function () {
                $(".select2-faculties").prop("disabled", false);
            },
            disabled: function () {
                $(".select2-faculties").prop("disabled", true);
            },
            selectFirst: function () {
                $(".select2-faculties").val(_app.constants.guid.empty).trigger("change");
            },
            events: function () {
                $(".select2-faculties").change(function () {
                    select2.faculties.currentValue = $(this).val();
                    datatables.updating.run();
                });
            },
            initialize: function () {
                $(".select2-faculties").select2();
            },
            run: function () {
                this.initialize();
                this.events();
            }
        },
        terms: {
            currentValue: _app.constants.guid.empty,
            events: function () {
                $(".select2-terms").change(function () {
                    select2.terms.currentValue = $(this).val();
                    datatables.updating.run();
                    select2.faculties.selectFirst();

                    if (select2.terms.currentValue === _app.constants.guid.empty) {
                        select2.faculties.disabled();
                    } else {
                        select2.faculties.enabled();
                    }
                });
            },
            initialize: function () {
                $(".select2-terms").select2();
            },
            run: function () {
                this.initialize();
                this.events();
            }
        },
        run: function () {
            this.terms.run();
            this.faculties.run();
        }
    };

    var reportManagement = {
        downloadReport: function () {
            if (select2.terms.currentValue === _app.constants.guid.empty) {
                window.location.href = `${location.href}/todos-los-periodos/download-pdf`;
            } else if (select2.terms.currentValue !== _app.constants.guid.empty && select2.faculties.currentValue === _app.constants.guid.empty) {
                window.location.href = `${location.href}/por-periodo/download-pdf?termId=${$(".select2-terms").val()}`;
            } else if (select2.terms.currentValue !== _app.constants.guid.empty && select2.faculties.currentValue !== _app.constants.guid.empty) {
                window.location.href = `${location.href}/por-periodo-y-facultad/download-pdf?termId=${$(".select2-terms").val()}&facultyId=${$(".select2-faculties").val()}`;
            }
        },
        run: function () {
            $(".btn-download-report").click(function () {
                reportManagement.downloadReport();
            });
        }
    };

    return {
        run: function () {
            select2.run();
            datatables.updating.run();
            reportManagement.run();
        }
    };
}();

$(function () {
    ReportApp.run();
});