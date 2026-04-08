var admissionReports = (function () {
    var private = {
        other: {
            acceptedvsnotacceptedchart: null,
            quantityofpostulantsperadmissionchart: null,
            quantityofpostulantsperdepartmentchart: null,
            quantityofpostulantsperprovincechart: null,
            dafultIndex: 0
        }
    };

    var charts = {
        accepetdvsnot: {
            reload: function (labels, datasets) {
                var admissionReportsStatusTermGet = private.other.acceptedvsnotacceptedchart;
                
                if (admissionReportsStatusTermGet != null) {
                    admissionReportsStatusTermGet.destroy();
                }
                
                private.other.acceptedvsnotacceptedchart = new Chart(document.getElementById("accepted-vs-notaccepted-chart-get"), {

                    data: {
                        labels: labels,
                        datasets: datasets.map(function (x, i) {
                            if (i === 0) {
                                return {
                                    data: x.data,
                                    label: x.label,
                                    backgroundColor: 'rgba(54, 162, 235, 0.5)',
                                    borderColor: 'rgba(1, 162, 235)'
                                }
                            } else {
                                return {
                                    data: x.data,
                                    label: x.label,
                                    backgroundColor: 'rgba(255, 99, 132, 0.5)',
                                    borderColor: 'rgba(255, 99, 132)'
                                }
                            }
                        })
                    },
                    options: {
                        elements: {
                            center: {
                                datasetIndex: 0,
                                mode: "dataset"
                            }
                        }
                    },
                    type: "bar"
                });
            },
            init: function () {
                $.ajax({
                    type: "GET",
                    url: "/admin/reporte_admision/resultado-postulantes/get".proto().parseURL()
                })
                    .done(function (data, textStatus, jqXHR) {
                        charts.accepetdvsnot.reload(data.labels, data.datasets);

                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });

                charts.accepetdvsnot.filters();
            },
            filters: function () {
                $("#select-faculties-report1, #select-applicationterms-report1").change(function () {
                    var facultyId = $("#select-faculties-report1").val(); 
                    var applicationtermsId = $("#select-applicationterms-report1").val();
                    $.ajax({
                        type: "GET",
                        url: `/admin/reporte_admision/resultado-postulantes/get?facultyId=${facultyId}&applicationtermId=${applicationtermsId}`.proto().parseURL()
                    })
                    .done(function (data, textStatus, jqXHR) {
                        charts.accepetdvsnot.reload(data.labels, data.datasets);
                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });
                }); 
             
            }
        },
        quantityPostulantsPerAdmission: {
            reload: function (labels, datasets) {
                var admissionReportsStatusTermGet = private.other.quantityofpostulantsperadmissionchart;

                if (admissionReportsStatusTermGet != null) {
                    admissionReportsStatusTermGet.destroy();
                }

                private.other.quantityofpostulantsperadmissionchart = new Chart(document.getElementById("quantity-postulants-chart-get"), {
                    data: {
                        labels: labels,
                        datasets: datasets.map(function (x) {
                            x.backgroundColor = [];
                            for (var i = 0; i < x.data.length; i++) {
                                x.backgroundColor.push(`#${labels[i].proto().toRGB()}`);
                            }
                            return x;
                        })
                    },
                    options: {
                        elements: {
                            center: {
                                datasetIndex: 0,
                                mode: "dataset"
                            }
                        },
                        onClick: function (x) {
                            var activePoints = private.other.quantityofpostulantsperadmissionchart.getElementsAtEvent(x);
                            //activePoints[0]["_index"]
                        }
                    },
                    type: "doughnut"
                });
            },
            init: function () {
                $.ajax({
                    type: "GET",
                    url: "/admin/reporte_admision/postulantes-por-tipoadmision/get".proto().parseURL()
                })
                    .done(function (data, textStatus, jqXHR) {
                        charts.quantityPostulantsPerAdmission.reload(data.labels, data.datasets);

                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });

                charts.quantityPostulantsPerAdmission.filters();
            },
            filters: function () {
                $("#select-faculties-report3, #select-careers-report3, #select-applicationterms-report3").change(function () {
                    var facultyId = $("#select-faculties-report3").val();
                    var careerId = $("#select-careers-report3").val();
                    var applicationTermId = $("#select-applicationterms-report3").val();
                    $.ajax({
                        type: "GET",
                        url: `/admin/reporte_admision/postulantes-por-tipoadmision/get?facultyId=${facultyId}&careerId=${careerId}&applicationTermId=${applicationTermId}`.proto().parseURL()
                    })
                        .done(function (data, textStatus, jqXHR) {
                            charts.quantityPostulantsPerAdmission.reload(data.labels, data.datasets);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                        });
                });

                $("#select-faculties-report3").change(function () {
                    $("#select-careers-report3").html("<option value=''> Todo </option>");
                    var facultyId = $(this).val();
                    $.ajax({
                        url: `/admin/reporte_admision/facultad/${facultyId}/carreras/get`,
                        type: "get"
                    }).done((data) => {
                        var newHtml = "";
                        $.each(data, function (i, v) {
                            newHtml += `<option value="${v.value}">${v.text}</option>`;
                        });
                        $("#select-careers-report3").html(newHtml);
                    });
                });
            }
        },
        quantityPostulantsByDepartment: {
            reload: function (labels, datasets) {
                var admissionReportsStatusTermGet = private.other.quantityofpostulantsperdepartmentchart;

                if (admissionReportsStatusTermGet != null) {
                    admissionReportsStatusTermGet.destroy();
                }

                private.other.quantityofpostulantsperdepartmentchart = new Chart(document.getElementById("quantity-postulants-bydep-chart-get"), {
                    data: {
                        labels: labels,
                        datasets: datasets.map(function (x) {
                            x.backgroundColor = [];
                            for (var i = 0; i < x.data.length; i++) {
                                x.backgroundColor.push(`#${labels[i].proto().toRGB()}`);
                            }
                            return x;
                        })
                    },
                    options: {
                        legend: {
                            display: false
                        },
                        elements: {
                            center: {
                                datasetIndex: 0,
                                mode: "dataset"
                            }
                        },
                        onClick: function (x) {
                            var activePoints = private.other.quantityofpostulantsperdepartmentchart.getElementsAtEvent(x);

                            if (activePoints[0] !== undefined) {

                                private.other.dafultIndex = activePoints[0]["_index"];

                                var facultyId = $("#select-faculties-report4").val();
                                var careerId = $("#select-careers-report4").val();

                                $.ajax({
                                    type: "GET",
                                    url: `/admin/reporte_admision/postulantes-por-departamento/${private.other.dafultIndex}/provincia?facultyId=${facultyId}&careerId=${careerId}`.proto().parseURL()
                                })
                                    .done(function (data, textStatus, jqXHR) {
                                        charts.quantityPostulantsByProvince.reload(data.labels, data.datasets);
                                    })
                                    .fail(function (jqXHR, textStatus, errorThrown) {
                                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                                    });
                            }
                        }
                    },
                    type: "doughnut"
                });
            },
            init: function () {
                $.ajax({
                    type: "GET",
                    url: "/admin/reporte_admision/postulantes-por-departamento".proto().parseURL()
                })
                    .done(function (data, textStatus, jqXHR) {
                        charts.quantityPostulantsByDepartment.reload(data.labels, data.datasets);

                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });

                charts.quantityPostulantsByDepartment.filters();
            },
            filters: function () {
                $("#select-faculties-report4, #select-careers-report4, #select-applicationterms-report4").change(function () {
                    var facultyId = $("#select-faculties-report4").val();
                    var careerId = $("#select-careers-report4").val();
                    var applicationTermId = $("#select-applicationterms-report4").val();
                    $.ajax({
                        type: "GET",
                        url: `/admin/reporte_admision/postulantes-por-departamento?facultyId=${facultyId}&careerId=${careerId}&applicationTermId=${applicationTermId}`.proto().parseURL()
                    })
                        .done(function (data, textStatus, jqXHR) {
                            charts.quantityPostulantsByDepartment.reload(data.labels, data.datasets);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                        });
                });

                $("#select-faculties-report4").change(function () {
                    $("#select-careers-report4").html("<option value=''>Todo</option>");
                    var facultyId = $(this).val();
                    $.ajax({
                        url: `/admin/reporte_admision/facultad/${facultyId}/carreras/get`,
                        type: "get"
                    }).done((data) => {
                        var newHtml = "";
                        $.each(data, function (i, v) {
                            newHtml += `<option value="${v.value}">${v.text}</option>`;
                        });
                        $("#select-careers-report4").html(newHtml);
                    });
                });
            }
        },
        quantityPostulantsByProvince: {
            reload: function (labels, datasets) {
                var admissionReportsStatusTermGet = private.other.quantityofpostulantsperprovincechart;

                if (admissionReportsStatusTermGet != null) {
                    admissionReportsStatusTermGet.destroy();
                }

                private.other.quantityofpostulantsperprovincechart = new Chart(document.getElementById("quantity-postulants-byprov-chart-get"), {
                    data: {
                        labels: labels,
                        datasets: datasets.map(function (x) {
                            x.backgroundColor = [];
                            for (var i = 0; i < x.data.length; i++) {
                                x.backgroundColor.push(`#${labels[i].proto().toRGB()}`);
                            }
                            return x;
                        })
                    },
                    options: {
                        legend: {
                            display: false
                        },
                        elements: {
                            center: {
                                datasetIndex: 0,
                                mode: "dataset"
                            }
                        }
                    },
                    type: "doughnut"
                });
            },
            init: function () {
                $.ajax({
                    type: "GET",
                    url: `/admin/reporte_admision/postulantes-por-departamento/${private.other.dafultIndex}/provincia`.proto().parseURL()
                })
                    .done(function (data, textStatus, jqXHR) {
                        charts.quantityPostulantsByProvince.reload(data.labels, data.datasets);

                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });

                charts.quantityPostulantsByProvince.filters();
            },
            filters: function () {
                $("#select-faculties-report4, #select-careers-report4").change(function () {
                    var facultyId = $("#select-faculties-report4").val();
                    var careerId = $("#select-careers-report4").val();
                    var termId = $("#select-applicationterms-report4").val();

                    $.ajax({
                        type: "GET",
                        url: `/admin/reporte_admision/postulantes-por-departamento/${private.other.dafultIndex}/provincia?facultyId=${facultyId}&careerId=${careerId}&termId=${termId}`.proto().parseURL()
                    })
                        .done(function (data, textStatus, jqXHR) {
                            charts.quantityPostulantsByProvince.reload(data.labels, data.datasets);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                        });
                });
            }
        },
        init: function () {
            charts.accepetdvsnot.init();
            charts.quantityPostulantsPerAdmission.init();
            charts.quantityPostulantsByDepartment.init();
            charts.quantityPostulantsByProvince.init();
        }
    };

    var datatable = {
        topscores: {
            object: null,
            options: {
                data: {
                    source: {
                        read: {
                            url: "/admin/reporte_admision/top-por-carrera/get".proto().parseURL(),
                            method: "get"
                        }
                    }
                },
                columns: [
                    {
                        field: "faculty",
                        title: "Facultad",
                    },
                    {
                        field: "career",
                        title: "Escuela Profesional"
                    },
                    {
                        field: "admissionType",
                        title: "TIPO DE ADMISIÓN"
                    },
                    {
                        field: "dni",
                        title: "DNI"
                    },
                    {
                        field: "fullname",
                        title: "NOMBRE"
                    },
                    {
                        field: "score",
                        title: "NOTA"
                    }
                ]
            },
            init: function () {
                datatable.topscores.object = $("#topscores_report2_table").mDatatable(datatable.topscores.options);
                datatable.topscores.filters();
            },
            filters: function () {
                $("#select-faculties-report2, #select-careers-report2, #select-admissionType-report2,#select-applicationterms-report2").change(function () {
                    datatable.topscores.reload();
                });

                $("#select-faculties-report2").change(function () {
                    $("#select-careers-report2").html("<option value=''> Todo </option>");
                    var facultyId = $(this).val();
                    $.ajax({
                        url: `/admin/reporte_admision/facultad/${facultyId}/carreras/get`,
                        type: "get"
                    }).done((data) => {
                        var newHtml = "";
                        $.each(data, function (i, v) {
                            newHtml += `<option value="${v.value}">${v.text}</option>`;
                        });
                        $("#select-careers-report2").html(newHtml);
                    });
                });
            },
            reload: function () {
                var facultyId = $("#select-faculties-report2").val();
                var careerId = $("#select-careers-report2").val();
                var admissionType = $("#select-admissionType-report2").val();
                var applicationTermId = $("#select-applicationterms-report2").val();

                if (datatable.topscores.object !== undefined) datatable.topscores.object.destroy();
                datatable.topscores.options.data.source.read.url = `/admin/reporte_admision/top-por-carrera/get?facultyId=${facultyId}&careerId=${careerId}&admissionTypeId=${admissionType}&applicationTermId=${applicationTermId}`.proto().parseURL();
                datatable.topscores.object = $("#topscores_report2_table").mDatatable(datatable.topscores.options);
            }
        },
        init: function () {
            datatable.topscores.init();
        }
    }

    return {
        init: function () {
            charts.init();
            datatable.init();
        }
    };
})();


$(function () {
    admissionReports.init();
});
