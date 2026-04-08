var userExternalProcedure = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        datatable: {
            load: {
                get: function (source) {
                    private.datatable.objects["user-external-procedure-datatable-get"] = $("#user-external-procedure-datatable-get").mDatatable({
                        data: {
                            source: source,
                            type: "local"
                        },
                        columns: [
                            {
                                field: "externalProcedure.name",
                                title: "Nombre del Trámite"
                            },
                            {
                                field: "externalUser.fullName",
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
                                    template += userExternalProcedureStatusValues[row.status];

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
                            //{
                            //    field: "payment.status",
                            //    title: "Pago",
                            //    template: function (row) {
                            //        var template = "";

                            //        if (row.payment != null) {
                            //            template += paymentStatusValues[row.payment.status];
                            //        } else {
                            //            template += "---";
                            //        }

                            //        return template;
                            //    }
                            //},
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
            userExternalProceduresPayment: null,
            userExternalProceduresStatus: null,
            userExternalProceduresTerm: null
        }
    };

    return {
        ajax: {
            getObject: function (key) {
                return private.ajax.objects[key];
            },
            load: {
                userExternalProcedure: function () {
                    private.ajax.objects["user-external-procedure-ajax-user-procedure"] = $.ajax({
                        type: "GET",
                        url: "/admin/tramites/externos/usuarios/dependencias/".proto().parseURL() + dependencyId + "/get"
                    })
                        .done(function (data, textStatus, jqXHR) {
                            var dataLength = data.length;

                            for (var i = 0; i < dataLength; i++) {
                                var dataRow = data[i];
                                var paymentId = dataRow.paymentId;
                                var status = dataRow.status;
                                var termId = dataRow.termId;

                                if (paymentId != null) {
                                    if (private.other.userExternalProceduresPayment == null) {
                                        private.other.userExternalProceduresPayment = {};
                                    }

                                    var paymentStatusValue = paymentStatusValues[dataRow.payment.status];

                                    if (private.other.userExternalProceduresPayment[paymentStatusValue] == null) {
                                        private.other.userExternalProceduresPayment[paymentStatusValue] = {};
                                    }

                                    var userExternalProceduresPaymentCount = private.other.userExternalProceduresPayment[paymentStatusValue].count;

                                    private.other.userExternalProceduresPayment[paymentStatusValue].color = "#" + paymentStatusValue.proto().toRGB();
                                    private.other.userExternalProceduresPayment[paymentStatusValue].count = userExternalProceduresPaymentCount != null ? ++userExternalProceduresPaymentCount : 1;
                                }

                                if (status != null) {
                                    if (private.other.userExternalProceduresStatus == null) {
                                        private.other.userExternalProceduresStatus = {};
                                    }

                                    var userExternalProcedureStatusValue = userExternalProcedureStatusValues[status];

                                    if (private.other.userExternalProceduresStatus[userExternalProcedureStatusValue] == null) {
                                        private.other.userExternalProceduresStatus[userExternalProcedureStatusValue] = {};
                                    }

                                    var userExternalProceduresStatusCount = private.other.userExternalProceduresStatus[userExternalProcedureStatusValue].count;

                                    private.other.userExternalProceduresStatus[userExternalProcedureStatusValue].color = "#" + userExternalProcedureStatusValue.proto().toRGB();
                                    private.other.userExternalProceduresStatus[userExternalProcedureStatusValue].count = userExternalProceduresStatusCount != null ? ++userExternalProceduresStatusCount : 1;
                                }

                                if (termId != null) {
                                    if (private.other.userExternalProceduresTerm == null) {
                                        private.other.userExternalProceduresTerm = {};
                                    }

                                    var termName = dataRow.term.name;

                                    if (private.other.userExternalProceduresTerm[termName] == null) {
                                        private.other.userExternalProceduresTerm[termName] = {};
                                    }

                                    var userExternalProceduresTermCount = private.other.userExternalProceduresTerm[termName].count;

                                    private.other.userExternalProceduresTerm[termName].color = "#" + termId.proto().toRGB();
                                    private.other.userExternalProceduresTerm[termName].count = userExternalProceduresTermCount != null ? ++userExternalProceduresTermCount : 1;
                                }
                            }

                            private.datatable.load.get(data);

                            $("#user-external-procedure-dependency-report-header-form .user-external-procedure-total").proto().htmlElement(function (element) {
                                element.value = dataLength;
                            });

                            userExternalProcedurePayment.chart.load.get();
                            userExternalProcedureStatus.chart.load.get();
                            userExternalProcedureTerm.chart.load.get();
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

                    $.fileDownload(`/admin/tramites/externos/usuarios/reportes/dependencias/dependencias/${dependencyId}/excel/get`.proto().parseURL(), {
                        httpMethod: "GET",
                        successCallback: function (url) {
                            mApp.unblock(".m-portlet__head");
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        }
                    });
                },
                pdf: function (element, event) {
                    mApp.block(".m-portlet__head");

                    $.fileDownload(`/admin/tramites/externos/usuarios/reportes/dependencias/dependencias/${dependencyId}/pdf/get`.proto().parseURL(), {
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
            userExternalProcedure.ajax.load.userExternalProcedure();
        },
        other: {
            getuserExternalProceduresPayment: function () {
                return private.other.userExternalProceduresPayment;
            },
            getUserExternalProceduresStatus: function () {
                return private.other.userExternalProceduresStatus;
            },
            getuserExternalProceduresTerm: function () {
                return private.other.userExternalProceduresTerm;
            }
        }
    };
})();

var userExternalProcedurePayment = (function () {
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
                    var userExternalProceduresPayment = userExternalProcedure.other.getuserExternalProceduresPayment();
                    var userExternalProcedurePaymentChartGet = userExternalProcedurePayment.chart.getObject("user-external-procedure-payment-chart-get");

                    if (userExternalProcedurePaymentChartGet != null) {
                        userExternalProcedurePaymentChartGet.destroy();
                    }

                    if (userExternalProceduresPayment != null) {
                        var color = [];
                        var data = [];
                        var userExternalProceduresPaymentValues = Object.values(userExternalProceduresPayment);
                        labels = Object.keys(userExternalProceduresPayment);

                        for (var i = 0; i < userExternalProceduresPaymentValues.length; i++) {
                            var userExternalProceduresPaymentValue = userExternalProceduresPaymentValues[i];

                            color.push(userExternalProceduresPaymentValue.color);
                            data.push(userExternalProceduresPaymentValue.count);
                        }

                        datasets.push({
                            data: data,
                            backgroundColor: color,
                            borderColor: color
                        });
                    }

                    private.chart.objects["user-external-procedure-payment-chart-get"] = new Chart(document.getElementById("user-external-procedure-payment-chart-get"), {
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

var userExternalProcedureStatus = (function () {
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
                    var userExternalProceduresStatus = userExternalProcedure.other.getUserExternalProceduresStatus();
                    var userExternalProcedureStatusChartGet = userExternalProcedureStatus.chart.getObject("user-external-procedure-status-chart-get");

                    if (userExternalProcedureStatusChartGet != null) {
                        userExternalProcedureStatusChartGet.destroy();
                    }

                    if (userExternalProceduresStatus != null) {
                        var color = [];
                        var data = [];
                        var userExternalProceduresStatusValues = Object.values(userExternalProceduresStatus);
                        labels = Object.keys(userExternalProceduresStatus);

                        for (var i = 0; i < userExternalProceduresStatusValues.length; i++) {
                            var userExternalProceduresStatusValue = userExternalProceduresStatusValues[i];

                            color.push(userExternalProceduresStatusValue.color);
                            data.push(userExternalProceduresStatusValue.count);
                        }

                        datasets.push({
                            data: data,
                            backgroundColor: color,
                            borderColor: color
                        });
                    }

                    private.chart.objects["user-external-procedure-status-chart-get"] = new Chart(document.getElementById("user-external-procedure-status-chart-get"), {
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

var userExternalProcedureTerm = (function () {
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
                    var userExternalProceduresTerm = userExternalProcedure.other.getuserExternalProceduresTerm();
                    var userExternalProcedureStatusTermGet = userExternalProcedureTerm.chart.getObject("user-external-procedure-term-chart-get");

                    if (userExternalProcedureStatusTermGet != null) {
                        userExternalProcedureStatusTermGet.destroy();
                    }

                    if (userExternalProceduresTerm != null) {
                        var color = [];
                        var data = [];
                        var userExternalProceduresTermValues = Object.values(userExternalProceduresTerm);
                        labels = Object.keys(userExternalProceduresTerm);

                        for (var i = 0; i < userExternalProceduresTermValues.length; i++) {
                            var userExternalProceduresTermValue = userExternalProceduresTermValues[i];

                            color.push(userExternalProceduresTermValue.color);
                            data.push(userExternalProceduresTermValue.count);
                        }

                        datasets.push({
                            data: data,
                            backgroundColor: color,
                            borderColor: color
                        });
                    }

                    private.chart.objects["user-external-procedure-term-chart-get"] = new Chart(document.getElementById("user-external-procedure-term-chart-get"), {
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
    userExternalProcedure.init();
});
