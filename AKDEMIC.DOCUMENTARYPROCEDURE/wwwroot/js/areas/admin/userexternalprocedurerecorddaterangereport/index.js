var userExternalProcedureRecord = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        datatable: {
            object : null,
            options: {
                ajax: {
                    url: `/mesa-partes/expedientes-externos/get-datatable`,
                    type : "GET"
                },
                columns: [
                    {
                        data: "userExternalProcedure.externalProcedure.name",
                        title: "Nombre del Trámite"
                    },
                    {
                        data: "userExternalProcedure.externalUser.fullName",
                        title: "Nombre del Solicitante"
                    },
                    {
                        data: "fullRecordNumber",
                        title: "Número de Expediente"
                    },
                    {
                        data: "pages",
                        title: "Folios"
                    },
                    {
                        data: null,
                        title: "Periodo Académico",
                        render: function (row) {
                            var template = "";

                            if (row.userExternalProcedure.term != null) {
                                template += row.userExternalProcedure.term.name;
                            } else {
                                template += "---";
                            }

                            return template;
                        }
                    },
                    {
                        data: "parsedCreatedAt",
                        title: "Fecha de Creación"
                    }
                ]
            },
            init: function () {
                private.datatable.object = $("#user-external-procedure-record-datatable-get").DataTable(private.datatable.options);
            },
            load: {
                get: function (source) {

                }
            },
            objects: {}
        },
        datepicker: {
            load: {
                startDate: function () {
                    private.datepicker.objects["user-external-procedure-record-datepicker-start-date"] = $("#user-external-procedure-record-date-range-report-header-form .start-date-datepicker").datepicker()
                        .on("changeDate clearDate", function (e) {
                            var endDateStartDate = e.date;
                            var userExternalProcedureRecordDatatableGet = userExternalProcedureRecord.datatable.getObject("user-external-procedure-record-datatable-get");

                            $("#user-external-procedure-record-date-range-report-header-form .end-date-datepicker").datepicker("setStartDate", endDateStartDate);
                            userExternalProcedureRecord.other.generateUserExternalProcedureRecordsValues();

                            var filteredUserExternalProcedureRecords = userExternalProcedureRecord.other.getFilteredUserExternalProcedureRecords();
                            userExternalProcedureRecordDatatableGet.originalDataSet = filteredUserExternalProcedureRecords;

                            //userExternalProcedureRecordDatatableGet.setOption("data.source", filteredUserExternalProcedureRecords);
                            userExternalProcedureRecordDatatableGet.reload();

                            $("#user-external-procedure-record-date-range-report-header-form .user-external-procedure-record-total").proto().htmlElement(function (element) {
                                element.value = filteredUserExternalProcedureRecords.length;
                            });

                            userExternalProcedureRecordUserExternalProcedureExternalProcedure.chart.load.get();
                            userExternalProcedureRecordDocumentType.chart.load.get();
                            userExternalProcedureRecordSubjectType.chart.load.get();
                        });
                },
                endDate: function () {
                    private.datepicker.objects["user-external-procedure-record-datepicker-start-date"] = $("#user-external-procedure-record-date-range-report-header-form .end-date-datepicker").datepicker()
                        .on("changeDate", function (e) {
                            var startDateEndDate = new Date(e.date.valueOf());
                            var userExternalProcedureRecordDatatableGet = userExternalProcedureRecord.datatable.getObject("user-external-procedure-record-datatable-get");

                            $("#user-external-procedure-record-date-range-report-header-form .start-date-datepicker").datepicker("setEndDate", startDateEndDate);
                            userExternalProcedureRecord.other.generateUserExternalProcedureRecordsValues();

                            var filteredUserExternalProcedureRecords = userExternalProcedureRecord.other.getFilteredUserExternalProcedureRecords();
                            userExternalProcedureRecordDatatableGet.originalDataSet = filteredUserExternalProcedureRecords;

                            userExternalProcedureRecordDatatableGet.reload();

                            $("#user-external-procedure-record-date-range-report-header-form .user-external-procedure-record-total").proto().htmlElement(function (element) {
                                element.value = filteredUserExternalProcedureRecords.length;
                            });

                            userExternalProcedureRecordUserExternalProcedureExternalProcedure.chart.load.get();
                            userExternalProcedureRecordDocumentType.chart.load.get();
                            userExternalProcedureRecordSubjectType.chart.load.get();
                        });
                }
            },
            objects: {}
        },
        other: {
            filteredUserExternalProcedureRecords: null,
            userExternalProcedureRecords: null,
            userExternalProcedureRecordsUserExternalProcedureExternalProcedure: null,
            userExternalProcedureRecordsDocumentType: null,
            userExternalProcedureRecordsSubjectType: null
        }
    };

    return {
        ajax: {
            getObject: function (key) {
                return private.ajax.objects[key];
            },
            load: {
                userExternalProcedureRecord: function () {
                    private.ajax.objects["user-external-procedure-record-ajax-user-external-procedure-record"] = $.ajax({
                        type: "GET",
                        url: "/mesa-partes/expedientes-externos/get".proto().parseURL()
                    })
                        .done(function (data, textStatus, jqXHR) {
                            private.other.userExternalProcedureRecords = data;

                            userExternalProcedureRecord.other.generateUserExternalProcedureRecordsValues();

                            var filteredUserExternalProcedureRecords = userExternalProcedureRecord.other.getFilteredUserExternalProcedureRecords();
                            private.datatable.load.get(data);

                            $("#user-external-procedure-record-date-range-report-header-form .user-external-procedure-record-total").proto().htmlElement(function (element) {
                                element.value = filteredUserExternalProcedureRecords.length;
                            });

                            userExternalProcedureRecordUserExternalProcedureExternalProcedure.chart.load.get();
                            userExternalProcedureRecordDocumentType.chart.load.get();
                            userExternalProcedureRecordSubjectType.chart.load.get();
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

                    $.fileDownload(`/admin/tramites/externos/usuarios/expedientes/reportes/fechas/excel/get?startDate=${startDate}&endDate=${endDate}`.proto().parseURL(), {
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

                    $.fileDownload(`/admin/tramites/externos/usuarios/expedientes/reportes/fechas/pdf/get?startdate=${startDate}&enddate=${endDate}`.proto().parseURL(), {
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
            userExternalProcedureRecord.ajax.load.userExternalProcedureRecord();
            private.datatable.init();
        },
        other: {
            getFilteredUserExternalProcedureRecords: function () {
                return private.other.filteredUserExternalProcedureRecords;
            },
            getUserExternalProcedureRecords: function () {
                return private.other.userExternalProcedureRecords;
            },
            getUserExternalProcedureRecordsUserExternalProcedureExternalProcedure: function () {
                return private.other.userExternalProcedureRecordsUserExternalProcedureExternalProcedure;
            },
            getUserExternalProcedureRecordsDocumentType: function () {
                return private.other.userExternalProcedureRecordsDocumentType;
            },
            getUserExternalProcedureRecordsSubjectType: function () {
                return private.other.userExternalProcedureRecordsSubjectType;
            },
            generateUserExternalProcedureRecordsValues: function () {
                private.other.filteredUserExternalProcedureRecords = [];
                private.other.userExternalProcedureRecordsUserExternalProcedureExternalProcedure = null;
                private.other.userExternalProcedureRecordsDocumentType = null;
                private.other.userExternalProcedureRecordsSubjectType = null;

                for (var i = 0; i < private.other.userExternalProcedureRecords.length; i++) {
                    var userExternalProcedureRecord = private.other.userExternalProcedureRecords[i];
                    var parsedCreatedAt = userExternalProcedureRecord.parsedCreatedAt;

                    if (parsedCreatedAt != null) {
                        var startDate = $("#user-external-procedure-record-date-range-report-header-form .start-date-datepicker").datepicker("getDate");
                        var endDate = $("#user-external-procedure-record-date-range-report-header-form .end-date-datepicker").datepicker("getDate");
                        var startDateMoment = moment(startDate, _app.constants.formats.datetimepickerJsMoment);
                        var endDateMoment = moment(endDate, _app.constants.formats.datetimepickerJsMoment);
                        var parsedCreatedAtMoment = moment(parsedCreatedAt, _app.constants.formats.datepickerJsMoment);

                        if ((!startDateMoment.isValid() || parsedCreatedAtMoment.toDate() >= startDateMoment.toDate()) && (!endDateMoment.isValid() || parsedCreatedAtMoment.toDate() <= endDateMoment.toDate())) {
                            var userExternalProcedureExternalProcedureId = userExternalProcedureRecord.userExternalProcedure.externalProcedureId;
                            var documentTypeId = userExternalProcedureRecord.documentTypeId;
                            var recordSubjectTypeId = userExternalProcedureRecord.recordSubjectTypeId;
                            private.other.userExternalProcedureRecordsTotal = ++private.other.userExternalProcedureRecordsTotal;

                            private.other.filteredUserExternalProcedureRecords.push(userExternalProcedureRecord);

                            if (userExternalProcedureExternalProcedureId != null) {
                                if (private.other.userExternalProcedureRecordsUserExternalProcedureExternalProcedure == null) {
                                    private.other.userExternalProcedureRecordsUserExternalProcedureExternalProcedure = {};
                                }

                                var userExternalProcedureExternalProcedureName = userExternalProcedureRecord.userExternalProcedure.externalProcedure.name;

                                if (private.other.userExternalProcedureRecordsUserExternalProcedureExternalProcedure[userExternalProcedureExternalProcedureName] == null) {
                                    private.other.userExternalProcedureRecordsUserExternalProcedureExternalProcedure[userExternalProcedureExternalProcedureName] = {};
                                }

                                var userExternalProcedureRecordsUserExternalProcedureExternalProcedureCount = private.other.userExternalProcedureRecordsUserExternalProcedureExternalProcedure[userExternalProcedureExternalProcedureName].count;

                                private.other.userExternalProcedureRecordsUserExternalProcedureExternalProcedure[userExternalProcedureExternalProcedureName].color = "#" + userExternalProcedureExternalProcedureName.proto().toRGB();
                                private.other.userExternalProcedureRecordsUserExternalProcedureExternalProcedure[userExternalProcedureExternalProcedureName].count = userExternalProcedureRecordsUserExternalProcedureExternalProcedureCount != null ? ++userExternalProcedureRecordsUserExternalProcedureExternalProcedureCount : 1;
                            }

                            if (documentTypeId != null) {
                                if (private.other.userExternalProcedureRecordsDocumentType == null) {
                                    private.other.userExternalProcedureRecordsDocumentType = {};
                                }

                                var documentTypeName = userExternalProcedureRecord.documentType.name;

                                if (private.other.userExternalProcedureRecordsDocumentType[documentTypeName] == null) {
                                    private.other.userExternalProcedureRecordsDocumentType[documentTypeName] = {};
                                }

                                var userExternalProcedureRecordsDocumentTypeCount = private.other.userExternalProcedureRecordsDocumentType[documentTypeName].count;

                                private.other.userExternalProcedureRecordsDocumentType[documentTypeName].color = "#" + documentTypeName.proto().toRGB();
                                private.other.userExternalProcedureRecordsDocumentType[documentTypeName].count = userExternalProcedureRecordsDocumentTypeCount != null ? ++userExternalProcedureRecordsDocumentTypeCount : 1;
                            }

                            if (recordSubjectTypeId != null) {
                                if (private.other.userExternalProcedureRecordsSubjectType == null) {
                                    private.other.userExternalProcedureRecordsSubjectType = {};
                                }

                                var recordSubjectTypeName = userExternalProcedureRecord.recordSubjectType.name;

                                if (private.other.userExternalProcedureRecordsSubjectType[recordSubjectTypeName] == null) {
                                    private.other.userExternalProcedureRecordsSubjectType[recordSubjectTypeName] = {};
                                }

                                var userExternalProcedureRecordsSubjectTypeCount = private.other.userExternalProcedureRecordsSubjectType[recordSubjectTypeName].count;

                                private.other.userExternalProcedureRecordsSubjectType[recordSubjectTypeName].color = "#" + recordSubjectTypeName.proto().toRGB();
                                private.other.userExternalProcedureRecordsSubjectType[recordSubjectTypeName].count = userExternalProcedureRecordsSubjectTypeCount != null ? ++userExternalProcedureRecordsSubjectTypeCount : 1;
                            }
                        }
                    }
                }
            }
        }
    };
})();

var userExternalProcedureRecordUserExternalProcedureExternalProcedure = (function () {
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
                    var userExternalProcedureRecordsUserExternalProcedureExternalProcedure = userExternalProcedureRecord.other.getUserExternalProcedureRecordsUserExternalProcedureExternalProcedure();
                    var userExternalProcedureRecordUserExternalProcedureExternalProcedureChartGet = userExternalProcedureRecordUserExternalProcedureExternalProcedure.chart.getObject("user-external-procedure-record-documentary-record-type-chart-get");

                    if (userExternalProcedureRecordUserExternalProcedureExternalProcedureChartGet != null) {
                        userExternalProcedureRecordUserExternalProcedureExternalProcedureChartGet.destroy();
                    }

                    if (userExternalProcedureRecordsUserExternalProcedureExternalProcedure != null) {
                        var color = [];
                        var data = [];
                        var userExternalProcedureRecordsUserExternalProcedureExternalProcedureValues = Object.values(userExternalProcedureRecordsUserExternalProcedureExternalProcedure);
                        labels = Object.keys(userExternalProcedureRecordsUserExternalProcedureExternalProcedure);

                        for (var i = 0; i < userExternalProcedureRecordsUserExternalProcedureExternalProcedureValues.length; i++) {
                            var userExternalProcedureRecordsUserExternalProcedureExternalProcedureValue = userExternalProcedureRecordsUserExternalProcedureExternalProcedureValues[i];

                            color.push(userExternalProcedureRecordsUserExternalProcedureExternalProcedureValue.color);
                            data.push(userExternalProcedureRecordsUserExternalProcedureExternalProcedureValue.count);
                        }

                        datasets.push({
                            data: data,
                            backgroundColor: color,
                            borderColor: color
                        });
                    }

                    private.chart.objects["user-external-procedure-record-documentary-record-type-chart-get"] = new Chart(document.getElementById("user-external-procedure-record-documentary-record-type-chart-get"), {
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

var userExternalProcedureRecordDocumentType = (function () {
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
                    var userExternalProcedureRecordsDocumentType = userExternalProcedureRecord.other.getUserExternalProcedureRecordsDocumentType();
                    var userExternalProcedureRecordDocumentTypeChartGet = userExternalProcedureRecordDocumentType.chart.getObject("user-external-procedure-record-document-type-chart-get");

                    if (userExternalProcedureRecordDocumentTypeChartGet != null) {
                        userExternalProcedureRecordDocumentTypeChartGet.destroy();
                    }

                    if (userExternalProcedureRecordsDocumentType != null) {
                        var color = [];
                        var data = [];
                        var userExternalProcedureRecordsDocumentTypeValues = Object.values(userExternalProcedureRecordsDocumentType);
                        labels = Object.keys(userExternalProcedureRecordsDocumentType);

                        for (var i = 0; i < userExternalProcedureRecordsDocumentTypeValues.length; i++) {
                            var userExternalProcedureRecordsDocumentTypeValue = userExternalProcedureRecordsDocumentTypeValues[i];

                            color.push(userExternalProcedureRecordsDocumentTypeValue.color);
                            data.push(userExternalProcedureRecordsDocumentTypeValue.count);
                        }

                        datasets.push({
                            data: data,
                            backgroundColor: color,
                            borderColor: color
                        });
                    }

                    private.chart.objects["user-external-procedure-record-document-type-chart-get"] = new Chart(document.getElementById("user-external-procedure-record-document-type-chart-get"), {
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

var userExternalProcedureRecordSubjectType = (function () {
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
                    var userExternalProcedureRecordsSubjectType = userExternalProcedureRecord.other.getUserExternalProcedureRecordsSubjectType();
                    var userExternalProcedureRecordSubjectTypeChartGet = userExternalProcedureRecordSubjectType.chart.getObject("user-external-procedure-record-subject-type-chart-get");

                    if (userExternalProcedureRecordSubjectTypeChartGet != null) {
                        userExternalProcedureRecordSubjectTypeChartGet.destroy();
                    }

                    if (userExternalProcedureRecordsSubjectType != null) {
                        var color = [];
                        var data = [];
                        var userExternalProcedureRecordsSubjectTypeValues = Object.values(userExternalProcedureRecordsSubjectType);
                        labels = Object.keys(userExternalProcedureRecordsSubjectType);

                        for (var i = 0; i < userExternalProcedureRecordsSubjectTypeValues.length; i++) {
                            var userExternalProcedureRecordsSubjectTypeValue = userExternalProcedureRecordsSubjectTypeValues[i];

                            color.push(userExternalProcedureRecordsSubjectTypeValue.color);
                            data.push(userExternalProcedureRecordsSubjectTypeValue.count);
                        }

                        datasets.push({
                            data: data,
                            backgroundColor: color,
                            borderColor: color
                        });
                    }

                    private.chart.objects["user-external-procedure-record-subject-type-chart-get"] = new Chart(document.getElementById("user-external-procedure-record-subject-type-chart-get"), {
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
    userExternalProcedureRecord.init();
});
