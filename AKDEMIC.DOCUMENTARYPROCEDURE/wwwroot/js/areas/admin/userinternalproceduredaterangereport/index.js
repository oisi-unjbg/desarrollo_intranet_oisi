var userInternalProcedure = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        datatable: {
            load: {
                get: function (source) {
                    private.datatable.objects["user-internal-procedure-datatable-get"] = $("#user-internal-procedure-datatable-get").mDatatable({
                        data: {
                            source: source,
                            type: "local"
                        },
                        columns: [
                            {
                                field: "internalProcedure.subject",
                                title: "Asunto del Trámite"
                            },
                            {
                                field: "user.fullName",
                                title: "Nombre del Remitente"
                            },
                            {
                                field: "dependency.name",
                                title: "Dependencia Actual",
                                template: function (row) {
                                    var template = "";

                                    if (row.dependency != null) {
                                        template += row.dependency.name;
                                    } else {
                                        template += "---";
                                    }

                                    return template;
                                }
                            },
                            {
                                field: "status",
                                title: "Estado",
                                template: function (row) {
                                    var template = "";
                                    template += userInternalProcedureStatusValues[row.status];

                                    return template;
                                }
                            },
                            {
                                field: "internalProcedure.code",
                                title: "Código"
                            },
                            {
                                field: "internalProcedure.duration",
                                title: "Duración",
                                template: function (row) {
                                    var template = "";
                                    template += row.duration;
                                    template += row.duration !== 1 ? " días" : " día";

                                    return template;
                                }
                            },
                            {
                                field: "parsedCreatedAt",
                                title: "Fecha de Solicitud"
                            }
                        ]
                    });
                }
            },
            objects: {}
        },
        datepicker: {
            load: {
                startDate: function () {
                    private.datepicker.objects["user-internal-procedure-datepicker-start-date"] = $("#user-internal-procedure-date-range-report-header-form .start-date-datepicker").datepicker()
                        .on("changeDate clearDate", function (e) {
                            var endDateStartDate = e.date;
                            var userInternalProcedureDatatableGet = userInternalProcedure.datatable.getObject("user-internal-procedure-datatable-get");

                            $("#user-internal-procedure-date-range-report-header-form .end-date-datepicker").datepicker("setStartDate", endDateStartDate);
                            userInternalProcedure.other.generateUserProceduresValues();

                            var filteredUserProcedures = userInternalProcedure.other.getFilteredUserProcedures();
                            userInternalProcedureDatatableGet.originalDataSet = filteredUserProcedures;

                            //userInternalProcedureDatatableGet.setOption("data.source", filteredUserProcedures);
                            userInternalProcedureDatatableGet.reload();

                            $("#user-internal-procedure-date-range-report-header-form .user-internal-procedure-total").proto().htmlElement(function (element) {
                                element.value = filteredUserProcedures.length;
                            });

                            internalProcedureDependency.chart.load.get();
                            internalProcedurePriority.chart.load.get();
                            userInternalProcedureStatus.chart.load.get();
                        });
                },
                endDate: function () {
                    private.datepicker.objects["user-internal-procedure-datepicker-start-date"] = $("#user-internal-procedure-date-range-report-header-form .end-date-datepicker").datepicker()
                        .on("changeDate", function (e) {
                            var startDateEndDate = new Date(e.date.valueOf());
                            var userInternalProcedureDatatableGet = userInternalProcedure.datatable.getObject("user-internal-procedure-datatable-get");

                            $("#user-internal-procedure-date-range-report-header-form .start-date-datepicker").datepicker("setEndDate", startDateEndDate);
                            userInternalProcedure.other.generateUserProceduresValues();

                            var filteredUserProcedures = userInternalProcedure.other.getFilteredUserProcedures();
                            userInternalProcedureDatatableGet.originalDataSet = filteredUserProcedures;

                            userInternalProcedureDatatableGet.reload();

                            $("#user-internal-procedure-date-range-report-header-form .user-internal-procedure-total").proto().htmlElement(function (element) {
                                element.value = filteredUserProcedures.length;
                            });

                            internalProcedureDependency.chart.load.get();
                            internalProcedurePriority.chart.load.get();
                            userInternalProcedureStatus.chart.load.get();
                        });
                }
            },
            objects: {}
        },
        other: {
            filteredUserProcedures: null,
            userInternalProcedures: null,
            internalProceduresDependency: null,
            internalProceduresPriority: null,
            userInternalProceduresStatus: null
        }
    };

    return {
        ajax: {
            getObject: function (key) {
                return private.ajax.objects[key];
            },
            load: {
                
                userInternalProcedure: function () {
                    private.ajax.objects["user-internal-procedure-ajax-user-procedure"] = $.ajax({
                        type: "GET",
                        url: "/admin/tramites/internos/usuarios/get".proto().parseURL()
                    })
                        .done(function (data, textStatus, jqXHR) {
                            private.other.userInternalProcedures = data;

                            userInternalProcedure.other.generateUserProceduresValues();

                            var filteredUserProcedures = userInternalProcedure.other.getFilteredUserProcedures();
                            private.datatable.load.get(data);

                            $("#user-internal-procedure-date-range-report-header-form .user-internal-procedure-total").proto().htmlElement(function (element) {
                                element.value = filteredUserProcedures.length;
                            });

                            internalProcedureDependency.chart.load.get();
                            internalProcedurePriority.chart.load.get();
                            userInternalProcedureStatus.chart.load.get();
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                        });
                }
            }
        },
        datatable: {
            getObject: function (key) {
                return private.datatable.objects[key];
            }
        },
        datepicker: {
            getObject: function (key) {
                return private.datepicker.objects[key];
            }
        },
        download: {
            load: {
                excel: function (element, event) {
                    var startDate = null;
                    var endDate = null;

                    mApp.block(".m-portlet__head");
                    $(".start-date-datepicker").proto().htmlElement(function (element) {
                        startDate = element.value;
                    });

                    $(".end-date-datepicker").proto().htmlElement(function (element) {
                        endDate = element.value;
                    });

                    $.fileDownload(`/admin/tramites/internos/usuarios/reportes/fechas/excel/get?startDate=${startDate}&endDate=${endDate}`.proto().parseURL(), {
                        httpMethod: "GET",
                        successCallback: function (url) {
                            mApp.unblock(".m-portlet__head");
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        }
                    });
                },
                pdf: function (element, event) {
                    var startDate = null;
                    var endDate = null;

                    mApp.block(".m-portlet__head");
                    $(".start-date-datepicker").proto().htmlElement(function (element) {
                        startDate = element.value;
                    });

                    $(".end-date-datepicker").proto().htmlElement(function (element) {
                        endDate = element.value;
                    });

                    $.fileDownload(`/admin/tramites/internos/usuarios/reportes/fechas/pdf/get?startdate=${startDate}&enddate=${endDate}`.proto().parseURL(), {
                        httpMethod: "GET",
                        successCallback: function (url) {
                            mApp.unblock(".m-portlet__head");
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        }
                    });
                }
            }
        },
        init: function () {
            private.datepicker.load.startDate();
            private.datepicker.load.endDate();
            userInternalProcedure.ajax.load.userInternalProcedure();
        },
        other: {
            getFilteredUserProcedures: function () {
                return private.other.filteredUserProcedures;
            },
            getUserProcedures: function () {
                return private.other.userInternalProcedures;
            },
            getInternalProceduresDependency: function () {
                return private.other.internalProceduresDependency;
            },
            getInternalProceduresPriority: function () {
                return private.other.internalProceduresPriority;
            },
            getUserInternalProceduresStatus: function () {
                return private.other.userInternalProceduresStatus;
            },
            generateUserProceduresValues: function () {
                private.other.filteredUserProcedures = [];
                private.other.internalProceduresDependency = null;
                private.other.internalProceduresPriority = null;
                private.other.userInternalProceduresStatus = null;

                for (var i = 0; i < private.other.userInternalProcedures.length; i++) {
                    var userInternalProcedure = private.other.userInternalProcedures[i];
                    var parsedCreatedAt = userInternalProcedure.parsedCreatedAt;

                    if (parsedCreatedAt != null) {
                        var startDate = $("#user-internal-procedure-date-range-report-header-form .start-date-datepicker").datepicker("getDate");
                        var endDate = $("#user-internal-procedure-date-range-report-header-form .end-date-datepicker").datepicker("getDate");
                        var startDateMoment = moment(startDate, _app.constants.formats.datetimepickerJsMoment);
                        var endDateMoment = moment(endDate, _app.constants.formats.datetimepickerJsMoment);
                        var parsedCreatedAtMoment = moment(parsedCreatedAt, _app.constants.formats.datepickerJsMoment);

                        if ((!startDateMoment.isValid() || parsedCreatedAtMoment.toDate() >= startDateMoment.toDate()) && (!endDateMoment.isValid() || parsedCreatedAtMoment.toDate() <= endDateMoment.toDate())) {
                            var internalProcedureDependencyId = userInternalProcedure.internalProcedure.dependencyId;
                            var internalProcedurePriority = userInternalProcedure.internalProcedure.priority;
                            var status = userInternalProcedure.status;
                            private.other.userInternalProceduresTotal = ++private.other.userInternalProceduresTotal;

                            private.other.filteredUserProcedures.push(userInternalProcedure);

                            if (internalProcedureDependencyId != null) {
                                if (private.other.internalProceduresDependency == null) {
                                    private.other.internalProceduresDependency = {};
                                }

                                var internalProcedureDependencyName = userInternalProcedure.internalProcedure.dependency.name;

                                if (private.other.internalProceduresDependency[internalProcedureDependencyName] == null) {
                                    private.other.internalProceduresDependency[internalProcedureDependencyName] = {};
                                }

                                var internalProceduresDependencyCount = private.other.internalProceduresDependency[internalProcedureDependencyName].count;

                                private.other.internalProceduresDependency[internalProcedureDependencyName].color = "#" + internalProcedureDependencyName.proto().toRGB();
                                private.other.internalProceduresDependency[internalProcedureDependencyName].count = internalProceduresDependencyCount != null ? ++internalProceduresDependencyCount : 1;
                            }

                            if (internalProcedurePriority != null) {
                                if (private.other.internalProceduresPriority == null) {
                                    private.other.internalProceduresPriority = {};
                                }

                                var internalProcedurePriorityName = internalProcedurePriorityValues[internalProcedurePriority];

                                if (private.other.internalProceduresPriority[internalProcedurePriorityName] == null) {
                                    private.other.internalProceduresPriority[internalProcedurePriorityName] = {};
                                }

                                var internalProceduresPriorityCount = private.other.internalProceduresPriority[internalProcedurePriorityName].count;

                                private.other.internalProceduresPriority[internalProcedurePriorityName].color = "#" + internalProcedurePriorityName.proto().toRGB();
                                private.other.internalProceduresPriority[internalProcedurePriorityName].count = internalProceduresPriorityCount != null ? ++internalProceduresPriorityCount : 1;
                            }

                            if (status != null) {
                                if (private.other.userInternalProceduresStatus == null) {
                                    private.other.userInternalProceduresStatus = {};
                                }

                                var statusName = userInternalProcedureStatusValues[status];

                                if (private.other.userInternalProceduresStatus[statusName] == null) {
                                    private.other.userInternalProceduresStatus[statusName] = {};
                                }

                                var userInternalProceduresStatusCount = private.other.userInternalProceduresStatus[statusName].count;

                                private.other.userInternalProceduresStatus[statusName].color = "#" + statusName.proto().toRGB();
                                private.other.userInternalProceduresStatus[statusName].count = userInternalProceduresStatusCount != null ? ++userInternalProceduresStatusCount : 1;
                            }
                        }
                    }
                }
            }
        }
    };
})();

var internalProcedureDependency = (function () {
    var private = {
        chart: {
            objects: {}
        }
    };

    return {
        chart: {
            getObject: function (key) {
                return private.chart.objects[key];
            },
            load: {
                get: function () {
                    var datasets = [];
                    var labels = [];
                    var internalProceduresDependency = userInternalProcedure.other.getInternalProceduresDependency();
                    var internalProcedureDependencyChartGet = internalProcedureDependency.chart.getObject("internal-procedure-dependency-chart-get");

                    if (internalProcedureDependencyChartGet != null) {
                        internalProcedureDependencyChartGet.destroy();
                    }

                    if (internalProceduresDependency != null) {
                        var color = [];
                        var data = [];
                        var internalProceduresDependencyValues = Object.values(internalProceduresDependency);
                        labels = Object.keys(internalProceduresDependency);

                        for (var i = 0; i < internalProceduresDependencyValues.length; i++) {
                            var internalProceduresDependencyValue = internalProceduresDependencyValues[i];

                            color.push(internalProceduresDependencyValue.color);
                            data.push(internalProceduresDependencyValue.count);
                        }

                        datasets.push({
                            data: data,
                            backgroundColor: color,
                            borderColor: color
                        });
                    }

                    private.chart.objects["internal-procedure-dependency-chart-get"] = new Chart(document.getElementById("internal-procedure-dependency-chart-get"), {
                        data: {
                            labels: labels,
                            datasets: datasets
                        },
                        options: {
                            elements: {
                                center: {
                                    datasetIndex: 0,
                                    mode: "dataset"
                                }
                            }
                        },
                        type: "doughnut"
                    });
                }
            }
        }
    };
})();

var internalProcedurePriority = (function () {
    var private = {
        chart: {
            objects: {}
        }
    };

    return {
        chart: {
            getObject: function (key) {
                return private.chart.objects[key];
            },
            load: {
                get: function () {
                    var datasets = [];
                    var labels = [];
                    var internalProceduresPriority = userInternalProcedure.other.getInternalProceduresPriority();
                    var internalProcedurePriorityChartGet = internalProcedurePriority.chart.getObject("internal-procedure-priority-chart-get");

                    if (internalProcedurePriorityChartGet != null) {
                        internalProcedurePriorityChartGet.destroy();
                    }

                    if (internalProceduresPriority != null) {
                        var color = [];
                        var data = [];
                        var internalProceduresPriorityValues = Object.values(internalProceduresPriority);
                        labels = Object.keys(internalProceduresPriority);

                        for (var i = 0; i < internalProceduresPriorityValues.length; i++) {
                            var internalProceduresPriorityValue = internalProceduresPriorityValues[i];

                            color.push(internalProceduresPriorityValue.color);
                            data.push(internalProceduresPriorityValue.count);
                        }

                        datasets.push({
                            data: data,
                            backgroundColor: color,
                            borderColor: color
                        });
                    }

                    private.chart.objects["internal-procedure-priority-chart-get"] = new Chart(document.getElementById("internal-procedure-priority-chart-get"), {
                        data: {
                            labels: labels,
                            datasets: datasets
                        },
                        options: {
                            elements: {
                                center: {
                                    datasetIndex: 0,
                                    mode: "dataset"
                                }
                            }
                        },
                        type: "doughnut"
                    });
                }
            }
        }
    };
})();

var userInternalProcedureStatus = (function () {
    var private = {
        chart: {
            objects: {}
        }
    };

    return {
        chart: {
            getObject: function (key) {
                return private.chart.objects[key];
            },
            load: {
                get: function () {
                    var datasets = [];
                    var labels = [];
                    var userInternalProceduresStatus = userInternalProcedure.other.getUserInternalProceduresStatus();
                    var userInternalProcedureStatusChartGet = userInternalProcedureStatus.chart.getObject("user-internal-procedure-status-chart-get");

                    if (userInternalProcedureStatusChartGet != null) {
                        userInternalProcedureStatusChartGet.destroy();
                    }

                    if (userInternalProceduresStatus != null) {
                        var color = [];
                        var data = [];
                        var userInternalProceduresStatusValues = Object.values(userInternalProceduresStatus);
                        labels = Object.keys(userInternalProceduresStatus);

                        for (var i = 0; i < userInternalProceduresStatusValues.length; i++) {
                            var userInternalProceduresStatusValue = userInternalProceduresStatusValues[i];

                            color.push(userInternalProceduresStatusValue.color);
                            data.push(userInternalProceduresStatusValue.count);
                        }

                        datasets.push({
                            data: data,
                            backgroundColor: color,
                            borderColor: color
                        });
                    }

                    private.chart.objects["user-internal-procedure-status-chart-get"] = new Chart(document.getElementById("user-internal-procedure-status-chart-get"), {
                        data: {
                            labels: labels,
                            datasets: datasets
                        },
                        options: {
                            elements: {
                                center: {
                                    mode: "all"
                                }
                            }
                        },
                        type: "doughnut"
                    });
                }
            }
        }
    };
})();

$(function () {
    userInternalProcedure.init();
});
