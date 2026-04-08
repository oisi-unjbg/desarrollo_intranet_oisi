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
                                    var createdAtDate = new Date(row.finishAt);
                                    var date = new Date().proto().toDate();
                                    var template = "";
                                    if (createdAtDate < date) {
                                        template += "<span class='m--font-danger'>";
                                    } else {
                                        template += "<span>";
                                    }
                                    template += row.duration;
                                    template += row.duration !== 1 ? " días" : " día";
                                    template += "</span>";
                                    template += "  ";
                                    template += `<button onclick="userInternalProcedure.ajax.load.detailDate(this, event, '${row.proto().encode()}')" class="btn btn-primary m-btn m-btn--icon m-btn--icon-only"><i class="la la-eye"></i></button>`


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
        other: {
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
                    private.ajax.objects["user-internal-procedure-ajax-user-internal-procedure"] = $.ajax({
                        type: "GET",
                        url: "/admin/tramites/internos/usuarios/dependencias/".proto().parseURL() + dependencyId + "/get?status=" + $("#status").val()
                    })
                        .done(function (data, textStatus, jqXHR) {
                            var dataLength = data.length;

                            for (var i = 0; i < dataLength; i++) {
                                var dataRow = data[i];
                                var internalProcedureDependencyId = dataRow.internalProcedure.dependencyId;
                                var internalProcedurePriority2 = dataRow.internalProcedure.priority;
                                var status = dataRow.status;

                                if (internalProcedureDependencyId != null) {
                                    if (private.other.internalProceduresDependency == null) {
                                        private.other.internalProceduresDependency = {};
                                    }

                                    var internalProcedureDependencyName = dataRow.internalProcedure.dependency.name;

                                    if (private.other.internalProceduresDependency[internalProcedureDependencyName] == null) {
                                        private.other.internalProceduresDependency[internalProcedureDependencyName] = {};
                                    }

                                    var internalProceduresDependencyCount = private.other.internalProceduresDependency[internalProcedureDependencyName].count;

                                    private.other.internalProceduresDependency[internalProcedureDependencyName].color = "#" + internalProcedureDependencyName.proto().toRGB();
                                    private.other.internalProceduresDependency[internalProcedureDependencyName].count = internalProceduresDependencyCount != null ? ++internalProceduresDependencyCount : 1;
                                }

                                if (internalProcedurePriority2 != null) {
                                    if (private.other.internalProceduresPriority == null) {
                                        private.other.internalProceduresPriority = {};
                                    }

                                    var internalProcedurePriority2Name = internalProcedurePriorityValues[internalProcedurePriority2];

                                    if (private.other.internalProceduresPriority[internalProcedurePriority2Name] == null) {
                                        private.other.internalProceduresPriority[internalProcedurePriority2Name] = {};
                                    }

                                    var internalProceduresPriorityCount = private.other.internalProceduresPriority[internalProcedurePriority2Name].count;

                                    private.other.internalProceduresPriority[internalProcedurePriority2Name].color = "#" + internalProcedurePriority2Name.proto().toRGB();
                                    private.other.internalProceduresPriority[internalProcedurePriority2Name].count = internalProceduresPriorityCount != null ? ++internalProceduresPriorityCount : 1;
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

                            private.datatable.load.get(data);

                            $("#user-internal-procedure-dependency-report-header-form .user-internal-procedure-total").proto().htmlElement(function (element) {
                                element.value = dataLength;
                            });

                            internalProcedureDependency.chart.load.get();
                            internalProcedurePriority.chart.load.get();
                            userInternalProcedureStatus.chart.load.get();
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                        });
                },
                detailDate: function (element, event, data) {

                    $("#parsedCreatedAt").val("");
                    $("#updateAt").val("");
                    $("#duration").val("");
                    $("#finishAt").val("");
                    $("#observation").val("");
                    $("#passDay").text("");

                    data = data.proto().decode();
                    $("#internal-procedure-modal-detailDate").modal("show");

                    $("#parsedCreatedAt").val(data.parsedCreatedAt);
                    $("#updateAt").val(data.parsedUpdatedAt);
                    $("#duration").val(data.duration);
                    var datehour = new Date(data.parsedUpdatedAt);
                    var ampm = datehour.getHours() >= 12 ? 'PM' : 'AM';

                    $("#finishAt").val(data.parsedFinishAt);
                    $("#observation").val(data.observation);

                    var createdAtDate = new Date(data.finishAt);
                    var date = new Date().proto().toDate();

                    if (createdAtDate < date) {
                        $("#finishAt").css("color", "red");
                    }

                    //------------------------calcul dias pasados
                    //var update2 = row.finishAt.split("-");

                    //var curr_date = update2[0];
                    //var curr_month = update2[1]; //Months are zero based
                    //var curr_year = update2[2].split("T");
                    //var datetimte2 = curr_year[0] + "-" + curr_month + "-" + curr_date;
                    var createdAtDate2 = new Date(data.finishAt);

                    var date2 = new Date();
                    var rest = date2.getTime() - createdAtDate2.getTime();

                    template2 = Math.round(rest / (1000 * 60 * 60 * 24));
                    if (template2 > 0) {
                        if (template2 <= 1) {
                            template2 = "Venció hace " + template2 + " día";
                        }
                        else {
                            template2 = "Venció hace " + template2 + " días";
                        }
                    }
                    else if (template2 == 0) {
                        template2 = "Vence hoy";
                    }
                    else {
                        template2 = template2 * (-1);
                        if (template2 <= 1) {
                            template2 = "Vence en " + template2 + " día";
                        }
                        else {
                            template2 = "Vence en " + template2 + " días";
                        }
                    }

                    //-----------------------------
                    $("#passDay").text(template2);


                }
            },
        },
        datatable: {
            getObject: function (key) {
                return private.datatable.objects[key];
            }
        },
        download: {
            load: {
                excel: function (element, event) {
                    mApp.block(".m-portlet__head");

                    $.fileDownload(`/admin/tramites/internos/usuarios/reportes/dependencias/dependencias/${dependencyId}/excel/get`.proto().parseURL(), {
                        httpMethod: "GET",
                        successCallback: function (url) {
                            mApp.unblock(".m-portlet__head");
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        }
                    });
                },
                pdf: function (element, event) {
                    mApp.block(".m-portlet__head");

                    $.fileDownload(`/admin/tramites/internos/usuarios/reportes/dependencias/dependencias/${dependencyId}/pdf/get`.proto().parseURL(), {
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
            userInternalProcedure.ajax.load.userInternalProcedure();
        },
        other: {
            getInternalProceduresDependency: function () {
                return private.other.internalProceduresDependency;
            },
            getInternalProceduresPriority: function () {
                return private.other.internalProceduresPriority;
            },
            getUserInternalProceduresStatus: function () {
                return private.other.userInternalProceduresStatus;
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
        },
        select: {
            init: function () {
                $("#status").select2({});

                $("#status").on("change", function () {
                    userInternalProcedure.datatable.getObject("user-internal-procedure-datatable-get").destroy();
                    userInternalProcedure.ajax.load.userInternalProcedure();
                })
            }
        },
        init: function () {
            userInternalProcedureStatus.select.init();
        }
    };
})();

$(function () {
    userInternalProcedure.init();
    userInternalProcedureStatus.init();
});
