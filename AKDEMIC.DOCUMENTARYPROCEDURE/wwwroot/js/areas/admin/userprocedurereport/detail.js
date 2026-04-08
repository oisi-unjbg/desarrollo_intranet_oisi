//var userProcedure = (function () {
//    var private = {
//        ajax: {
//            objects: {}
//        },
//        datatable: {
//            load: {
//                get: function (source) {
//                    private.datatable.objects["user-procedure-datatable-get"] = $("#user-procedure-datatable-get").mDatatable({
//                        data: {
//                            source: source,
//                            type: "local"
//                        },
//                        columns: [
//                            {
//                                field: "procedure.name",
//                                title: "Nombre del Trámite"
//                            },
//                            {
//                                field: "user.fullName",
//                                title: "Nombre del Solicitante"
//                            },
//                            {
//                                field: "dependency.name",
//                                title: "Dependencia Actual"
//                            },
//                            {
//                                field: "status",
//                                title: "Estado",
//                                template: function (row) {
//                                    var template = "";
//                                    template += userProcedureStatusValues[row.status];

//                                    return template;
//                                }
//                            },
//                            {
//                                field: "term.name",
//                                title: "Periodo Académico",
//                                template: function (row) {
//                                    var template = "";

//                                    if (row.term != null) {
//                                        template += row.term.name;
//                                    } else {
//                                        template += "---";
//                                    }

//                                    return template;
//                                }
//                            },
//                            {
//                                field: "payment.status",
//                                title: "Pago",
//                                template: function (row) {
//                                    var template = "";

//                                    if (row.payment != null) {
//                                        template += paymentStatusValues[row.payment.status];
//                                    } else {
//                                        template += "---";
//                                    }

//                                    return template;
//                                }
//                            },
//                            {
//                                field: "parsedCreatedAt",
//                                title: "Fecha de Solicitud"
//                            }
//                        ]
//                    });
//                }
//            },
//            objects: {}
//        },
//        other: {
//            userProceduresPayment: null,
//            userProceduresStatus: null,
//            userProceduresTerm: null
//        }
//    };
//    var events = {
//        init: function () {
//            $('.btn-pdfreport').on('click', function () {
//                var pid = $(this).data("procedureid");
//                var $btn = $(this);
//                $btn.addLoader();
//                $.fileDownload(`/admin/tramites/usuarios/reportes/reporte/${pid}`.proto().parseURL(), {
//                    httpMethod: 'GET', successCallback: function (url) {
//                        $btn.removeLoader();
//                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
//                    }
//                });
//            });

//            $(".btn-excelreport").on("click",
//                function () {
//                    var pid = $(this).data("procedureid");
//                    var $btn = $(this);
//                    $btn.addLoader();
//                    $.fileDownload(`/admin/tramites/usuarios/reportes/reporte-excel/${pid}`.proto().parseURL())
//                        .always(function () {
//                            $btn.removeLoader();
//                        }).done(function () {
//                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
//                        }).fail(function () {
//                            toastr.error("No se pudo descargar el archivo", "Error");
//                        });
//                    return false;
//                })
//        }
//    }

//    return {
//        ajax: {
//            getObject: function (key) {
//                return private.ajax.objects[key];
//            },
//            load: {
//                userProcedure: function () {
//                    private.ajax.objects["user-procedure-ajax-user-procedure"] = $.ajax({
//                        type: "GET",
//                        url: "/admin/tramites/usuarios/tramites/".proto().parseURL() + procedureId + "/get"
//                    })
//                        .done(function (data, textStatus, jqXHR) {
//                            var dataLength = data.length;

//                            for (var i = 0; i < dataLength; i++) {
//                                var dataRow = data[i];
//                                var paymentId = dataRow.paymentId;
//                                var status = dataRow.status;
//                                var termId = dataRow.termId;

//                                if (paymentId != null) {
//                                    if (private.other.userProceduresPayment == null) {
//                                        private.other.userProceduresPayment = {};
//                                    }

//                                    var paymentStatus = paymentStatusValues[dataRow.payment.status];

//                                    if (private.other.userProceduresPayment[paymentStatus] == null) {
//                                        private.other.userProceduresPayment[paymentStatus] = {};
//                                    }

//                                    var userProceduresPaymentCount = private.other.userProceduresPayment[paymentStatus].count;

//                                    private.other.userProceduresPayment[paymentStatus].color = "#" + paymentStatus.proto().toRGB();
//                                    private.other.userProceduresPayment[paymentStatus].count = userProceduresPaymentCount != null ? ++userProceduresPaymentCount : 1;
//                                }

//                                if (status != null) {
//                                    if (private.other.userProceduresStatus == null) {
//                                        private.other.userProceduresStatus = {};
//                                    }

//                                    var userProceduresStatusValue = userProcedureStatusValues[status];

//                                    if (private.other.userProceduresStatus[userProceduresStatusValue] == null) {
//                                        private.other.userProceduresStatus[userProceduresStatusValue] = {};
//                                    }

//                                    var userProceduresStatusCount = private.other.userProceduresStatus[userProceduresStatusValue].count;

//                                    private.other.userProceduresStatus[userProceduresStatusValue].color = "#" + userProceduresStatusValue.proto().toRGB();
//                                    private.other.userProceduresStatus[userProceduresStatusValue].count = userProceduresStatusCount != null ? ++userProceduresStatusCount : 1;
//                                }

//                                if (termId != null) {
//                                    if (private.other.userProceduresTerm == null) {
//                                        private.other.userProceduresTerm = {};
//                                    }

//                                    var termName = dataRow.term.name;

//                                    if (private.other.userProceduresTerm[termName] == null) {
//                                        private.other.userProceduresTerm[termName] = {};
//                                    }

//                                    var userProceduresTermCount = private.other.userProceduresTerm[termName].count;
//                                    private.other.userProceduresTerm[termName].color = "#" + termId.proto().toRGB();
//                                    private.other.userProceduresTerm[termName].count = userProceduresTermCount != null ? ++userProceduresTermCount : 1;
//                                }
//                            }

//                            private.datatable.load.get(data);

//                            $("#user-procedure-report-header-form .user-procedure-total").proto().htmlElement(function (element) {
//                                element.value = dataLength;
//                            });

//                            userProcedurePayment.chart.load.get();
//                            userProcedureStatus.chart.load.get();
//                            userProcedureTerm.chart.load.get();
//                        })
//                        .fail(function (jqXHR, textStatus, errorThrown) {
//                            toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
//                        });
//                }
//            }
//        },
//        download: {
//            load: {
//                excel: function (element, event) {
//                    mApp.block(".m-portlet__head");

//                    $.fileDownload(`/admin/tramites/usuarios/reportes/tramites/${procedureId}/excel/get`.proto().parseURL(), {
//                        httpMethod: "GET",
//                        successCallback: function (url) {
//                            mApp.unblock(".m-portlet__head");
//                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
//                        }
//                    });
//                },
//                pdf: function (element, event) {
//                    mApp.block(".m-portlet__head");

//                    $.fileDownload(`/admin/tramites/usuarios/reportes/tramites/${procedureId}/pdf/get`.proto().parseURL(), {
//                        httpMethod: "GET",
//                        successCallback: function (url) {
//                            mApp.unblock(".m-portlet__head");
//                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
//                        }
//                    });
//                }
//            }
//        },
//        init: function () {
//            userProcedure.ajax.load.userProcedure();
//            events.init();
//        },
//        other: {
//            getUserProceduresPayment: function () {
//                return private.other.userProceduresPayment;
//            },
//            getUserProceduresStatus: function () {
//                return private.other.userProceduresStatus;
//            },
//            getUserProceduresTerm: function () {
//                return private.other.userProceduresTerm;
//            }
//        }
//    };
//})();

//var userProcedurePayment = (function () {
//    var private = {
//        chart: {
//            objects: {}
//        }
//    };

//    return {
//        chart: {
//            getObject: function (key) {
//                return private.chart.objects[key];
//            },
//            load: {
//                get: function () {
//                    var datasets = [];
//                    var labels = [];
//                    var userProceduresPayment = userProcedure.other.getUserProceduresPayment();
//                    var userProcedurePaymentChartGet = userProcedurePayment.chart.getObject("user-procedure-payment-chart-get");

//                    if (userProcedurePaymentChartGet != null) {
//                        userProcedurePaymentChartGet.destroy();
//                    }

//                    if (userProceduresPayment != null) {
//                        var color = [];
//                        var data = [];
//                        var userProceduresPaymentValues = Object.values(userProceduresPayment);
//                        labels = Object.keys(userProceduresPayment);

//                        for (var i = 0; i < userProceduresPaymentValues.length; i++) {
//                            var userProceduresPaymentValue = userProceduresPaymentValues[i];

//                            color.push(userProceduresPaymentValue.color);
//                            data.push(userProceduresPaymentValue.count);
//                        }

//                        datasets.push({
//                            data: data,
//                            backgroundColor: color,
//                            borderColor: color
//                        });
//                    }

//                    private.chart.objects["user-procedure-payment-chart-get"] = new Chart(document.getElementById("user-procedure-payment-chart-get"), {
//                        data: {
//                            labels: labels,
//                            datasets: datasets
//                        },
//                        options: {
//                            elements: {
//                                center: {
//                                    datasetIndex: 0,
//                                    mode: "dataset"
//                                }
//                            }
//                        },
//                        type: "doughnut"
//                    });
//                }
//            }
//        }
//    };
//})();

//var userProcedureStatus = (function () {
//    var private = {
//        chart: {
//            objects: {}
//        }
//    };

//    return {
//        chart: {
//            getObject: function (key) {
//                return private.chart.objects[key];
//            },
//            load: {
//                get: function () {
//                    var datasets = [];
//                    var labels = [];
//                    var userProceduresStatus = userProcedure.other.getUserProceduresStatus();
//                    var userProcedureStatusChartGet = userProcedureStatus.chart.getObject("user-procedure-status-chart-get");

//                    if (userProcedureStatusChartGet != null) {
//                        userProcedureStatusChartGet.destroy();
//                    }

//                    if (userProceduresStatus != null) {
//                        var color = [];
//                        var data = [];
//                        var userProceduresStatusValues = Object.values(userProceduresStatus);
//                        labels = Object.keys(userProceduresStatus);

//                        for (var i = 0; i < userProceduresStatusValues.length; i++) {
//                            var userProceduresStatusValue = userProceduresStatusValues[i];

//                            color.push(userProceduresStatusValue.color);
//                            data.push(userProceduresStatusValue.count);
//                        }

//                        datasets.push({
//                            data: data,
//                            backgroundColor: color,
//                            borderColor: color
//                        });
//                    }

//                    private.chart.objects["user-procedure-status-chart-get"] = new Chart(document.getElementById("user-procedure-status-chart-get"), {
//                        data: {
//                            labels: labels,
//                            datasets: datasets
//                        },
//                        options: {
//                            elements: {
//                                center: {
//                                    datasetIndex: 0,
//                                    mode: "dataset"
//                                }
//                            }
//                        },
//                        type: "doughnut"
//                    });
//                }
//            }
//        }
//    };
//})();

//var userProcedureTerm = (function () {
//    var private = {
//        chart: {
//            objects: {}
//        }
//    };

//    return {
//        chart: {
//            getObject: function (key) {
//                return private.chart.objects[key];
//            },
//            load: {
//                get: function () {
//                    var datasets = [];
//                    var labels = [];
//                    var userProceduresTerm = userProcedure.other.getUserProceduresTerm();
//                    var userProcedureStatusTermGet = userProcedureTerm.chart.getObject("user-procedure-term-chart-get");

//                    if (userProcedureStatusTermGet != null) {
//                        userProcedureStatusTermGet.destroy();
//                    }

//                    if (userProceduresTerm != null) {
//                        var color = [];
//                        var data = [];
//                        var userProceduresTermValues = Object.values(userProceduresTerm);
//                        labels = Object.keys(userProceduresTerm);

//                        for (var i = 0; i < userProceduresTermValues.length; i++) {
//                            var userProceduresTermValue = userProceduresTermValues[i];

//                            color.push(userProceduresTermValue.color);
//                            data.push(userProceduresTermValue.count);
//                        }

//                        datasets.push({
//                            data: data,
//                            backgroundColor: color,
//                            borderColor: color
//                        });
//                    }

//                    private.chart.objects["user-procedure-term-chart-get"] = new Chart(document.getElementById("user-procedure-term-chart-get"), {
//                        data: {
//                            labels: labels,
//                            datasets: datasets
//                        },
//                        options: {
//                            elements: {
//                                center: {
//                                    mode: "all"
//                                }
//                            }
//                        },
//                        type: "doughnut"
//                    });
//                }
//            }
//        }
//    };
//})();

//$(function () {
//    userProcedure.init();
//});

var detail = (function () {

    const ProcedureId = $("#ProcedureId").val();

    var datatable = {
        userProcedures: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/tramites/usuarios/reportes/${ProcedureId}/get-tramites-datatable`,
                    type: "GET",
                    data: function (data) {
                        data.termId = $("#term_select").val();
                        data.search = $("#search").val();
                    }
                },
                pageLength : '25',
                columns: [
                    {
                        title: 'Solicitante',
                        data: "user.fullName",
                        orderable: false
                    },
                    {
                        title: 'Dependencial Actual',
                        data: 'dependency.name',
                        orderable: false
                    },
                    {
                        title: 'Estado',
                        data: null,
                        orderable: false,
                        render: function (row) {
                            return userProcedureStatusValues[row.status];
                        }
                    },
                    {
                        title: 'Periodo Académico',
                        data: 'term.name',
                        orderable: false,
                    },
                    {
                        title: 'Pago',
                        orderable: false,
                        data: null,
                        render: function (row) {
                            var template = "";

                            if (row.payment != null) {
                                template += paymentStatusValues[row.payment.status];
                            } else {
                                template += "-";
                            }

                            return template;
                        }
                    },
                    {
                        title: "Fecha de Solicitud",
                        orderable: false,
                        data: 'parsedCreatedAt'
                    }
                ]
            },
            reload: function () {
                if (datatable.userProcedures.object == null) {
                    datatable.userProcedures.object = $("#ajax_data").DataTable(datatable.userProcedures.options)
                } else {
                    datatable.userProcedures.object.ajax.reload();
                }
            },
            init: function () {
            }
        },
        init: function () {
            datatable.userProcedures.init();
        }
    }

    var select = {
        term: {
            init: function () {

                $("#term_select").on("change", function () {
                    datatable.userProcedures.reload();
                })

                $.ajax({
                    url: "/periodos/get",
                    type: "GET"
                })
                    .done(function (e) {
                        $("#term_select").select2({
                            data: e.items,
                            placeholder: "Seleccionar periodo academico"
                        });

                        if (e.selected != null) {
                            $("#term_select").val(e.selected).trigger("change");
                        }
                    })
            }
        },
        init: function () {
            select.term.init();
        }
    }

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.userProcedures.reload();
            })
        },
        onDownloadExcel: function () {
            $("#btn_download_exel").on("click", function () {
                var termId = $("#term_select").val();

                if (termId == null || termId == '' || termId == undefined) {
                    toastr.error("Seleccionar periodo académico", _app.constants.toastr.title.error);
                }

                mApp.block(".m-portlet__head");

                $.fileDownload(`/admin/tramites/usuarios/reportes/tramites/${procedureId}/excel/get?termId=${termId}`.proto().parseURL(), {
                    httpMethod: "GET",
                    successCallback: function (url) {
                        mApp.unblock(".m-portlet__head");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    }
                });
            })
        },
        onDownloadPdf: function () {
            $("#btn_download_pdf").on("click", function () {
                var termId = $("#term_select").val();

                if (termId == null || termId == '' || termId == undefined) {
                    toastr.error("Seleccionar periodo académico", _app.constants.toastr.title.error);
                }

                mApp.block(".m-portlet__head");

                $.fileDownload(`/admin/tramites/usuarios/reportes/tramites/${procedureId}/pdf/get?termId=${termId}`.proto().parseURL(), {
                    httpMethod: "GET",
                    successCallback: function (url) {
                        mApp.unblock(".m-portlet__head");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    }
                });
            })
        },
        init: function () {
            this.onSearch();
            this.onDownloadExcel();
            this.onDownloadPdf()
        }
    }

    return {
        init: function () {
            events.init();
            datatable.init();
            select.init();
        }
    }
})();

$(function () {
    detail.init();
});