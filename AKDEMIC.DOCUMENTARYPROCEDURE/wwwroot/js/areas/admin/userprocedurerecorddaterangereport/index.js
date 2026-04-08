var userProcedureRecord = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        datatable: {
            object : null,
            options: {
                ajax: {
                    url: `/mesa-partes/expedientes/listar`
                },
                columns: [
                    {
                        data: "userProcedure.procedure.name",
                        title: "Nombre del Trámite"
                    },
                    {
                        data: "userProcedure.user.fullName",
                        title: "Nombre del Solicitante"
                    },
                    {
                        data: "fullRecordNumber",
                        title: "Número de Expediente"
                    },
                    {
                        field: "pages",
                        data: "Folios"
                    },
                    {
                        data: "userProcedure.term.name",
                        title: "Periodo Académico",
                        render: function (row) {
                            var template = "";

                            if (row.userProcedure != null && row.userProcedure.term != null) {
                                template += row.userProcedure.term.name;
                            } else {
                                template += "---";
                            }

                            return template;
                        }
                    },
                    {
                        field: "parsedCreatedAt",
                        title: "Fecha de Creación"
                    }
                ]
            },
            init: function () {
                private.datatable.object = $("#user-procedure-record-datatable-get").DataTable(private.datatable.options);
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
                    private.datepicker.objects["user-procedure-record-datepicker-start-date"] = $("#user-procedure-record-date-range-report-header-form .start-date-datepicker").datepicker()
                        .on("changeDate clearDate", function (e) {
                            var endDateStartDate = e.date;
                            var userProcedureRecordDatatableGet = userProcedureRecord.datatable.getObject("user-procedure-record-datatable-get");

                            $("#user-procedure-record-date-range-report-header-form .end-date-datepicker").datepicker("setStartDate", endDateStartDate);
                            userProcedureRecord.other.generateUserProcedureRecordsValues();

                            var filteredUserProcedureRecords = userProcedureRecord.other.getFilteredUserProcedureRecords();
                            userProcedureRecordDatatableGet.originalDataSet = filteredUserProcedureRecords;

                            //userProcedureRecordDatatableGet.setOption("data.source", filteredUserProcedureRecords);
                            userProcedureRecordDatatableGet.reload();

                            $("#user-procedure-record-date-range-report-header-form .user-procedure-record-total").proto().htmlElement(function (element) {
                                element.value = filteredUserProcedureRecords.length;
                            });

                            userProcedureRecordDocumentaryRecordType.chart.load.get();
                            userProcedureRecordDocumentType.chart.load.get();
                            userProcedureRecordSubjectType.chart.load.get();
                        });
                },
                endDate: function () {
                    private.datepicker.objects["user-procedure-record-datepicker-start-date"] = $("#user-procedure-record-date-range-report-header-form .end-date-datepicker").datepicker()
                        .on("changeDate", function (e) {
                            var startDateEndDate = new Date(e.date.valueOf());
                            var userProcedureRecordDatatableGet = userProcedureRecord.datatable.getObject("user-procedure-record-datatable-get");

                            $("#user-procedure-record-date-range-report-header-form .start-date-datepicker").datepicker("setEndDate", startDateEndDate);
                            userProcedureRecord.other.generateUserProcedureRecordsValues();

                            var filteredUserProcedureRecords = userProcedureRecord.other.getFilteredUserProcedureRecords();
                            userProcedureRecordDatatableGet.originalDataSet = filteredUserProcedureRecords;

                            userProcedureRecordDatatableGet.reload();

                            $("#user-procedure-record-date-range-report-header-form .user-procedure-record-total").proto().htmlElement(function (element) {
                                element.value = filteredUserProcedureRecords.length;
                            });

                            userProcedureRecordDocumentaryRecordType.chart.load.get();
                            userProcedureRecordDocumentType.chart.load.get();
                            userProcedureRecordSubjectType.chart.load.get();
                        });
                }
            },
            objects: {}
        },
        other: {
            filteredUserProcedureRecords: null,
            userProcedureRecords: null,
            userProcedureRecordsDocumentaryRecordType: null,
            userProcedureRecordsDocumentType: null,
            userProcedureRecordsSubjectType: null
        }
    };

    return {
        ajax: {
            getObject: function (key) {
                return private.ajax.objects[key];
            },
            load: {
                
                userProcedureRecord: function () {
                    private.ajax.objects["user-procedure-record-ajax-user-procedure-record"] = $.ajax({
                        type: "GET",
                        url: "/mesa-partes/expedientes/get".proto().parseURL()
                    })
                        .done(function (data, textStatus, jqXHR) {
                            private.other.userProcedureRecords = data;

                            userProcedureRecord.other.generateUserProcedureRecordsValues();

                            var filteredUserProcedureRecords = userProcedureRecord.other.getFilteredUserProcedureRecords();
                            private.datatable.load.get(data);

                            $("#user-procedure-record-date-range-report-header-form .user-procedure-record-total").proto().htmlElement(function (element) {
                                element.value = filteredUserProcedureRecords.length;
                            });

                            userProcedureRecordDocumentaryRecordType.chart.load.get();
                            userProcedureRecordDocumentType.chart.load.get();
                            userProcedureRecordSubjectType.chart.load.get();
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

                    $.fileDownload(`/admin/tramites/usuarios/expedientes/reportes/fechas/excel/get?startDate=${startDate}&endDate=${endDate}`.proto().parseURL(), {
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

                    $.fileDownload(`/admin/tramites/usuarios/expedientes/reportes/fechas/pdf/get?startdate=${startDate}&enddate=${endDate}`.proto().parseURL(), {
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
            private.datatable.init();
            userProcedureRecord.ajax.load.userProcedureRecord();
        },
        other: {
            getFilteredUserProcedureRecords: function () {
                return private.other.filteredUserProcedureRecords;
            },
            getUserProcedureRecords: function () {
                return private.other.userProcedureRecords;
            },
            getUserProcedureRecordsDocumentaryRecordType: function () {
                return private.other.userProcedureRecordsDocumentaryRecordType;
            },
            getUserProcedureRecordsDocumentType: function () {
                return private.other.userProcedureRecordsDocumentType;
            },
            getUserProcedureRecordsSubjectType: function () {
                return private.other.userProcedureRecordsSubjectType;
            },
            generateUserProcedureRecordsValues: function () {
                private.other.filteredUserProcedureRecords = [];
                private.other.userProcedureRecordsDocumentaryRecordType = null;
                private.other.userProcedureRecordsDocumentType = null;
                private.other.userProcedureRecordsSubjectType = null;

                for (var i = 0; i < private.other.userProcedureRecords.length; i++) {
                    var userProcedureRecord = private.other.userProcedureRecords[i];
                    var parsedCreatedAt = userProcedureRecord.parsedCreatedAt;

                    if (parsedCreatedAt != null) {
                        var startDate = $("#user-procedure-record-date-range-report-header-form .start-date-datepicker").datepicker("getDate");
                        var endDate = $("#user-procedure-record-date-range-report-header-form .end-date-datepicker").datepicker("getDate");
                        var startDateMoment = moment(startDate, _app.constants.formats.datetimepickerJsMoment);
                        var endDateMoment = moment(endDate, _app.constants.formats.datetimepickerJsMoment);
                        var parsedCreatedAtMoment = moment(parsedCreatedAt, _app.constants.formats.datepickerJsMoment);

                        if ((!startDateMoment.isValid() || parsedCreatedAtMoment.toDate() >= startDateMoment.toDate()) && (!endDateMoment.isValid() || parsedCreatedAtMoment.toDate() <= endDateMoment.toDate())) {
                            var documentaryRecordTypeId = userProcedureRecord.documentaryRecordTypeId;
                            var documentTypeId = userProcedureRecord.documentTypeId;
                            var recordSubjectTypeId = userProcedureRecord.recordSubjectTypeId;
                            private.other.userProcedureRecordsTotal = ++private.other.userProcedureRecordsTotal;

                            private.other.filteredUserProcedureRecords.push(userProcedureRecord);

                            if (documentaryRecordTypeId != null) {
                                if (private.other.userProcedureRecordsDocumentaryRecordType == null) {
                                    private.other.userProcedureRecordsDocumentaryRecordType = {};
                                }

                                var documentaryRecordTypeName = userProcedureRecord.documentaryRecordType.name;

                                if (private.other.userProcedureRecordsDocumentaryRecordType[documentaryRecordTypeName] == null) {
                                    private.other.userProcedureRecordsDocumentaryRecordType[documentaryRecordTypeName] = {};
                                }

                                var userProcedureRecordsDocumentaryRecordTypeCount = private.other.userProcedureRecordsDocumentaryRecordType[documentaryRecordTypeName].count;

                                private.other.userProcedureRecordsDocumentaryRecordType[documentaryRecordTypeName].color = "#" + documentaryRecordTypeName.proto().toRGB();
                                private.other.userProcedureRecordsDocumentaryRecordType[documentaryRecordTypeName].count = userProcedureRecordsDocumentaryRecordTypeCount != null ? ++userProcedureRecordsDocumentaryRecordTypeCount : 1;
                            }

                            if (documentTypeId != null) {
                                if (private.other.userProcedureRecordsDocumentType == null) {
                                    private.other.userProcedureRecordsDocumentType = {};
                                }

                                var documentTypeName = userProcedureRecord.documentType.name;

                                if (private.other.userProcedureRecordsDocumentType[documentTypeName] == null) {
                                    private.other.userProcedureRecordsDocumentType[documentTypeName] = {};
                                }

                                var userProcedureRecordsDocumentTypeCount = private.other.userProcedureRecordsDocumentType[documentTypeName].count;

                                private.other.userProcedureRecordsDocumentType[documentTypeName].color = "#" + documentTypeName.proto().toRGB();
                                private.other.userProcedureRecordsDocumentType[documentTypeName].count = userProcedureRecordsDocumentTypeCount != null ? ++userProcedureRecordsDocumentTypeCount : 1;
                            }

                            if (recordSubjectTypeId != null) {
                                if (private.other.userProcedureRecordsSubjectType == null) {
                                    private.other.userProcedureRecordsSubjectType = {};
                                }

                                var recordSubjectTypeName = userProcedureRecord.recordSubjectType.name;

                                if (private.other.userProcedureRecordsSubjectType[recordSubjectTypeName] == null) {
                                    private.other.userProcedureRecordsSubjectType[recordSubjectTypeName] = {};
                                }

                                var userProcedureRecordsSubjectTypeCount = private.other.userProcedureRecordsSubjectType[recordSubjectTypeName].count;

                                private.other.userProcedureRecordsSubjectType[recordSubjectTypeName].color = "#" + recordSubjectTypeName.proto().toRGB();
                                private.other.userProcedureRecordsSubjectType[recordSubjectTypeName].count = userProcedureRecordsSubjectTypeCount != null ? ++userProcedureRecordsSubjectTypeCount : 1;
                            }
                        }
                    }
                }
            }
        }
    };
})();

var userProcedureRecordDocumentaryRecordType = (function () {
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
                    var userProcedureRecordsDocumentaryRecordType = userProcedureRecord.other.getUserProcedureRecordsDocumentaryRecordType();
                    var userProcedureRecordDocumentaryRecordTypeChartGet = userProcedureRecordDocumentaryRecordType.chart.getObject("user-procedure-record-documentary-record-type-chart-get");

                    if (userProcedureRecordDocumentaryRecordTypeChartGet != null) {
                        userProcedureRecordDocumentaryRecordTypeChartGet.destroy();
                    }

                    if (userProcedureRecordsDocumentaryRecordType != null) {
                        var color = [];
                        var data = [];
                        var userProcedureRecordsDocumentaryRecordTypeValues = Object.values(userProcedureRecordsDocumentaryRecordType);
                        labels = Object.keys(userProcedureRecordsDocumentaryRecordType);

                        for (var i = 0; i < userProcedureRecordsDocumentaryRecordTypeValues.length; i++) {
                            var userProcedureRecordsDocumentaryRecordTypeValue = userProcedureRecordsDocumentaryRecordTypeValues[i];

                            color.push(userProcedureRecordsDocumentaryRecordTypeValue.color);
                            data.push(userProcedureRecordsDocumentaryRecordTypeValue.count);
                        }

                        datasets.push({
                            data: data,
                            backgroundColor: color,
                            borderColor: color
                        });
                    }

                    private.chart.objects["user-procedure-record-documentary-record-type-chart-get"] = new Chart(document.getElementById("user-procedure-record-documentary-record-type-chart-get"), {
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

var userProcedureRecordDocumentType = (function () {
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
                    var userProcedureRecordsDocumentType = userProcedureRecord.other.getUserProcedureRecordsDocumentType();
                    var userProcedureRecordDocumentTypeChartGet = userProcedureRecordDocumentType.chart.getObject("user-procedure-record-document-type-chart-get");

                    if (userProcedureRecordDocumentTypeChartGet != null) {
                        userProcedureRecordDocumentTypeChartGet.destroy();
                    }

                    if (userProcedureRecordsDocumentType != null) {
                        var color = [];
                        var data = [];
                        var userProcedureRecordsDocumentTypeValues = Object.values(userProcedureRecordsDocumentType);
                        labels = Object.keys(userProcedureRecordsDocumentType);

                        for (var i = 0; i < userProcedureRecordsDocumentTypeValues.length; i++) {
                            var userProcedureRecordsDocumentTypeValue = userProcedureRecordsDocumentTypeValues[i];

                            color.push(userProcedureRecordsDocumentTypeValue.color);
                            data.push(userProcedureRecordsDocumentTypeValue.count);
                        }

                        datasets.push({
                            data: data,
                            backgroundColor: color,
                            borderColor: color
                        });
                    }

                    private.chart.objects["user-procedure-record-document-type-chart-get"] = new Chart(document.getElementById("user-procedure-record-document-type-chart-get"), {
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

var userProcedureRecordSubjectType = (function () {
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
                    var userProcedureRecordsSubjectType = userProcedureRecord.other.getUserProcedureRecordsSubjectType();
                    var userProcedureRecordSubjectTypeChartGet = userProcedureRecordSubjectType.chart.getObject("user-procedure-record-subject-type-chart-get");

                    if (userProcedureRecordSubjectTypeChartGet != null) {
                        userProcedureRecordSubjectTypeChartGet.destroy();
                    }

                    if (userProcedureRecordsSubjectType != null) {
                        var color = [];
                        var data = [];
                        var userProcedureRecordsSubjectTypeValues = Object.values(userProcedureRecordsSubjectType);
                        labels = Object.keys(userProcedureRecordsSubjectType);

                        for (var i = 0; i < userProcedureRecordsSubjectTypeValues.length; i++) {
                            var userProcedureRecordsSubjectTypeValue = userProcedureRecordsSubjectTypeValues[i];

                            color.push(userProcedureRecordsSubjectTypeValue.color);
                            data.push(userProcedureRecordsSubjectTypeValue.count);
                        }

                        datasets.push({
                            data: data,
                            backgroundColor: color,
                            borderColor: color
                        });
                    }

                    private.chart.objects["user-procedure-record-subject-type-chart-get"] = new Chart(document.getElementById("user-procedure-record-subject-type-chart-get"), {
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
    userProcedureRecord.init();
});
