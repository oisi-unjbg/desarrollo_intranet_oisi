var userProcedure = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        datatable: {
            load: {
                get: function (source) {
                    private.datatable.objects["user-procedure-datatable-get"] = $("#user-procedure-datatable-get").mDatatable({
                        data: {
                            source: source,
                            type: "local"
                        },
                        columns: [
                            {
                                field: "procedure.name",
                                title: "Nombre del Trámite"
                            },
                            {
                                field: "user.fullName",
                                title: "Nombre del Solicitante"
                            },
                            {
                                field: "dependency.name",
                                title: "Dependencia Actual"
                            },
                            {
                                field: "status",
                                title: "Estado",
                                template: function (row) {
                                    var template = "";
                                    template += userProcedureStatusValues[row.status];

                                    return template;
                                }
                            },
                            {
                                field: "term.name",
                                title: "Periodo Académico",
                                template: function (row) {
                                    var template = "";

                                    if (row.term != null) {
                                        template += row.term.name;
                                    } else {
                                        template += "---";
                                    }

                                    return template;
                                }
                            },
                            {
                                field: "payment.status",
                                title: "Pago",
                                template: function (row) {
                                    var template = "";

                                    if (row.payment != null) {
                                        template += paymentStatusValues[row.payment.status];
                                    } else {
                                        template += "---";
                                    }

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
            userProceduresPayment: null,
            userProceduresStatus: null,
            userProceduresTerm: null
        }
    };

    return {
        ajax: {
            getObject: function (key) {
                return private.ajax.objects[key];
            },
            load: {
                userProcedure: function () {
                    private.ajax.objects["user-procedure-ajax-user-procedure"] = $.ajax({
                        type: "GET",
                        url: "/admin/tramites/usuarios/dependencias/".proto().parseURL() + dependencyId + "/get"
                    })
                        .done(function (data, textStatus, jqXHR) {
                            var dataLength = data.length;

                            for (var i = 0; i < dataLength; i++) {
                                var dataRow = data[i];
                                var paymentId = dataRow.paymentId;
                                var status = dataRow.status;
                                var termId = dataRow.termId;

                                if (paymentId != null) {
                                    if (private.other.userProceduresPayment == null) {
                                        private.other.userProceduresPayment = {};
                                    }

                                    var paymentStatus = paymentStatusValues[dataRow.payment.status];

                                    if (private.other.userProceduresPayment[paymentStatus] == null) {
                                        private.other.userProceduresPayment[paymentStatus] = {};
                                    }

                                    var userProceduresPaymentCount = private.other.userProceduresPayment[paymentStatus].count;

                                    private.other.userProceduresPayment[paymentStatus].color = "#" + paymentStatus.proto().toRGB();
                                    private.other.userProceduresPayment[paymentStatus].count = userProceduresPaymentCount != null ? ++userProceduresPaymentCount : 1;
                                }

                                if (status != null) {
                                    if (private.other.userProceduresStatus == null) {
                                        private.other.userProceduresStatus = {};
                                    }

                                    var userProcedureStatusValue = userProcedureStatusValues[status];

                                    if (private.other.userProceduresStatus[userProcedureStatusValue] == null) {
                                        private.other.userProceduresStatus[userProcedureStatusValue] = {};
                                    }

                                    var userProceduresStatusCount = private.other.userProceduresStatus[userProcedureStatusValue].count;

                                    private.other.userProceduresStatus[userProcedureStatusValue].color = "#" + userProcedureStatusValue.proto().toRGB();
                                    private.other.userProceduresStatus[userProcedureStatusValue].count = userProceduresStatusCount != null ? ++userProceduresStatusCount : 1;
                                }

                                if (termId != null) {
                                    if (private.other.userProceduresTerm == null) {
                                        private.other.userProceduresTerm = {};
                                    }

                                    var termName = dataRow.term.name;

                                    if (private.other.userProceduresTerm[termName] == null) {
                                        private.other.userProceduresTerm[termName] = {};
                                    }

                                    var userProceduresTermCount = private.other.userProceduresTerm[termName].count;

                                    private.other.userProceduresTerm[termName].color = "#" + termId.proto().toRGB();
                                    private.other.userProceduresTerm[termName].count = userProceduresTermCount != null ? ++userProceduresTermCount : 1;
                                }
                            }

                            private.datatable.load.get(data);

                            $("#user-procedure-dependency-report-header-form .user-procedure-total").proto().htmlElement(function (element) {
                                element.value = dataLength;
                            });

                            userProcedurePayment.chart.load.get();
                            userProcedureStatus.chart.load.get();
                            userProcedureTerm.chart.load.get();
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
        download: {
            load: {
                excel: function (element, event) {
                    mApp.block(".m-portlet__head");

                    $.fileDownload(`/admin/tramites/usuarios/reportes/dependencias/dependencias/${dependencyId}/excel/get`.proto().parseURL(), {
                        httpMethod: "GET",
                        successCallback: function (url) {
                            mApp.unblock(".m-portlet__head");
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        }
                    });
                },
                pdf: function (element, event) {
                    mApp.block(".m-portlet__head");

                    $.fileDownload(`/admin/tramites/usuarios/reportes/dependencias/dependencias/${dependencyId}/pdf/get`.proto().parseURL(), {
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
            userProcedure.ajax.load.userProcedure();
        },
        other: {
            getUserProceduresPayment: function () {
                return private.other.userProceduresPayment;
            },
            getUserProceduresStatus: function () {
                return private.other.userProceduresStatus;
            },
            getUserProceduresTerm: function () {
                return private.other.userProceduresTerm;
            }
        }
    };
})();

var userProcedurePayment = (function () {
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
                    var userProceduresPayment = userProcedure.other.getUserProceduresPayment();
                    var userProcedurePaymentChartGet = userProcedurePayment.chart.getObject("user-procedure-payment-chart-get");

                    if (userProcedurePaymentChartGet != null) {
                        userProcedurePaymentChartGet.destroy();
                    }

                    if (userProceduresPayment != null) {
                        var color = [];
                        var data = [];
                        var userProceduresPaymentValues = Object.values(userProceduresPayment);
                        labels = Object.keys(userProceduresPayment);

                        for (var i = 0; i < userProceduresPaymentValues.length; i++) {
                            var userProceduresPaymentValue = userProceduresPaymentValues[i];

                            color.push(userProceduresPaymentValue.color);
                            data.push(userProceduresPaymentValue.count);
                        }

                        datasets.push({
                            data: data,
                            backgroundColor: color,
                            borderColor: color
                        });
                    }

                    private.chart.objects["user-procedure-payment-chart-get"] = new Chart(document.getElementById("user-procedure-payment-chart-get"), {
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

var userProcedureStatus = (function () {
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
                    var userProceduresStatus = userProcedure.other.getUserProceduresStatus();
                    var userProcedureStatusChartGet = userProcedureStatus.chart.getObject("user-procedure-status-chart-get");

                    if (userProcedureStatusChartGet != null) {
                        userProcedureStatusChartGet.destroy();
                    }

                    if (userProceduresStatus != null) {
                        var color = [];
                        var data = [];
                        var userProceduresStatusValues = Object.values(userProceduresStatus);
                        labels = Object.keys(userProceduresStatus);

                        for (var i = 0; i < userProceduresStatusValues.length; i++) {
                            var userProceduresStatusValue = userProceduresStatusValues[i];

                            color.push(userProceduresStatusValue.color);
                            data.push(userProceduresStatusValue.count);
                        }

                        datasets.push({
                            data: data,
                            backgroundColor: color,
                            borderColor: color
                        });
                    }

                    private.chart.objects["user-procedure-status-chart-get"] = new Chart(document.getElementById("user-procedure-status-chart-get"), {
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

var userProcedureTerm = (function () {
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
                    var userProceduresTerm = userProcedure.other.getUserProceduresTerm();
                    var userProcedureStatusTermGet = userProcedureTerm.chart.getObject("user-procedure-term-chart-get");

                    if (userProcedureStatusTermGet != null) {
                        userProcedureStatusTermGet.destroy();
                    }

                    if (userProceduresTerm != null) {
                        var color = [];
                        var data = [];
                        var userProceduresTermValues = Object.values(userProceduresTerm);
                        labels = Object.keys(userProceduresTerm);

                        for (var i = 0; i < userProceduresTermValues.length; i++) {
                            var userProceduresTermValue = userProceduresTermValues[i];

                            color.push(userProceduresTermValue.color);
                            data.push(userProceduresTermValue.count);
                        }

                        datasets.push({
                            data: data,
                            backgroundColor: color,
                            borderColor: color
                        });
                    }

                    private.chart.objects["user-procedure-term-chart-get"] = new Chart(document.getElementById("user-procedure-term-chart-get"), {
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
    userProcedure.init();
});
