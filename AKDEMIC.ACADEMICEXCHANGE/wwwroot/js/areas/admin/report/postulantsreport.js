var postulantReport = function () {

    var datatable = {
        object: null,
        options: {
            ajax: {
                url: `/admin/reportes/get-reporte-postulantes`.proto().parseURL(),
                data: function (data) {
                    data.academicAgreementId = $("#academicAgreement").val();
                    data.search = $("#search").val();
                }
            },
            columns: [
                {
                    orderable: false,
                    data: null,
                    title: "Código",
                    render: function (row) {
                        var result = "";
                        result = row.user.userName ?? "-";
                        return result;
                    }
                },
                {
                    orderable: false,
                    data: null,
                    title: "Nombre Postulante",
                    render: function (row) {
                        var result = "";
                        if (row.user.id === null) {
                            result = row.postulationInformation.fullName;
                        } else {
                            result = row.user.fullName;
                        }
                        return result;
                    }
                },
                {
                    orderable: false,
                    data: null,
                    title: "Email",
                    render: function (row) {
                        var result = "";
                        if (row.user.id === null) {
                            result = row.postulationInformation.email;
                        } else {
                            result = row.user.email;
                        }
                        return result;
                    }
                },
                {
                    orderable: false,
                    data: null,
                    title: "DNI",
                    render: function (row) {
                        var result = "";
                        if (row.user.id === null) {
                            result = row.postulationInformation.dni;
                        } else {
                            result = row.user.document;
                        }
                        return result;
                    }
                },
                {
                    orderable: false,
                    data: null,
                    title: "Teléfono",
                    render: function (row) {
                        var result = "";

                        result = row.user.phoneNumber ?? "-";
                        return result;
                    }
                },
                {
                    orderable: false,
                    data: "questionnaire.scholarship.name",
                    title: "Beca"
                },
                {
                    data: null,
                    title: "Opciones",
                    render: function (row) {
                        console.log(row);
                        var tmp = "";
                        //if (row.user.id !== null) {
                        //    tmp += "<button title='Detalle del Alumno' data-userid='" + row.user.id + "' class='ml-1 btn btn-secondary btn-sm m-btn--icon btn-user-detail'><i class='la la-user'></i></button>";
                        //}
                        tmp += "<button data-id='" + row.id + "'  title='Ficha de Postulación' class='ml-1 btn btn-secondary btn-sm m-btn--icon btn-answers'><i class='la la-eye'></i></button>";

                        return tmp;
                    }
                }
            ],
            searching: false,
            dom: 'Bfrtip',
            buttons: [
                'excel', 'pdf'
            ]
        },
        reload: function () {
            datatable.object.ajax.reload();
        },
        events: {
            onSearch: function () {
                $("#search").doneTyping(function () {
                    datatable.reload();
                });
            },
            onUserDetail: function () {
                $("#report_datatable").on("click", ".btn-user-detail", function () {
                    var userId = $(this).data("userid");
                    modals.userDetail.events.onShow(userId);
                });
            },
            onAnswers: function () {
                $("#report_datatable").on("click", '.btn-answers', function () {
                    var id = $(this).data("id");
                    window.open(`/admin/postulaciones/detalles/${id}`.proto().parseURL(), "_blank");
                });
            },
            init: function () {
                this.onSearch();
                this.onUserDetail();
                this.onAnswers();
            }
        },
        init: function () {
            datatable.object = $("#report_datatable").DataTable(datatable.options);
            datatable.events.init();
        }
    };
    var chart = {
            init:function(){
                mApp.block("#projects-status-container", { type: "loader", message: "Cargando..." });
                $.ajax({
                    url: ("/admin/reportes/get-postulantes-chart").proto().parseURL(),
                    type: "GET",
                    success: function (result) {
                        Highcharts.chart('student-report', {
                            chart: {
                                events: {
                                    exportData: function () {
                                        var total = $("body").find(".highcharts-data-table");
                                        var current = $(".m-portlet").find(".highcharts-data-table");
                                        var currentLength = current.length;
                                        for (currentLength; currentLength < total.length; currentLength++) {
                                            $(total[currentLength]).remove();
                                        }
                                    }
                                }
                            },
                            title: {
                                text: 'Cantidad de postulantes por beca'
                            },
                            subtitle: {
                                text: ''
                            },
                            credits:{
                                text: 'Fuente: AKDEMIC',
                                href: ''
                            },
                            xAxis: {
                                categories: result.categories,
                                title: {
                                    text: 'Nombre'
                                }
                            },
                            yAxis: {
                                min: 0,
                                title: {
                                    text: 'Cant. de postulantes'
                                }
                            },
                            series: [{
                                type: 'column',
                                name: 'Cant. de postulantes',
                                colorByPoint: true,
                                data: result.data,
                                showInLegend: false
                            }],
                            exporting: {
                                showTable: true,
                                buttons: {
                                    contextButton: {
                                        menuItems: ["viewFullscreen", "printChart", "separator", "downloadPNG", "downloadJPEG", "downloadPDF", "downloadSVG", "separator", "downloadCSV", "downloadXLS"]
                                    }
                                }
                            },
                        });
                    },
                    error: function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                    },
                    complete: function () {
                        mApp.unblock("#student-report-container", { type: "loader", message: "Cargando..." });
                    }
                });
            }
        };
    var modals = {
        userDetail: {
            object: $("#modal_user_detail"),
            form: $("#form_user_detail"),
            events: {
                onShow: function (userId) {
                    modals.userDetail.events.blockInputs();
                    $("#modal_user_detail").modal("show");
                    $.ajax({
                        url: "/admin/reportes/get-detalles-alumno?userId=" + userId,
                        type: "GET"
                    })
                        .done(function (data) {
                            modals.userDetail.form.find("[name='FullName']").val(data.fullName);
                            modals.userDetail.form.find("[name='Email']").val(data.email);
                            modals.userDetail.form.find("[name='PhoneNumber']").val(data.phoneNumber);
                            modals.userDetail.form.find("[name='UserName']").val(data.userName);
                            modals.userDetail.form.find("[name='Dni']").val(data.dni);
                            modals.userDetail.form.find("[name='Faculty']").val(data.faculty);
                            modals.userDetail.form.find("[name='Career']").val(data.career);
                            modals.userDetail.events.unBlockInputs();
                        })
                        .fail(function (e) {
                            toastr.error("No se pudo obtener los detalles del alumno", "Error!");
                        });
                },
                onHidden: function () {
                    modals.userDetail.object.on('hidden.bs.modal', function (e) {
                        modals.userDetail.form.trigger("reset");
                    });
                },
                blockInputs: function () {
                    modals.userDetail.form.find("[name='FullName']").attr("disabled", true);
                    modals.userDetail.form.find("[name='Email']").attr("disabled", true);
                    modals.userDetail.form.find("[name='PhoneNumber']").attr("disabled", true);
                    modals.userDetail.form.find("[name='UserName']").attr("disabled", true);
                    modals.userDetail.form.find("[name='Dni']").attr("disabled", true);
                    modals.userDetail.form.find("[name='Faculty']").attr("disabled", true);
                    modals.userDetail.form.find("[name='Career']").attr("disabled", true);
                },
                unBlockInputs: function () {
                    modals.userDetail.form.find("[name='FullName']").attr("disabled", false);
                    modals.userDetail.form.find("[name='Email']").attr("disabled", false);
                    modals.userDetail.form.find("[name='PhoneNumber']").attr("disabled", false);
                    modals.userDetail.form.find("[name='UserName']").attr("disabled", false);
                    modals.userDetail.form.find("[name='Dni']").attr("disabled", false);
                    modals.userDetail.form.find("[name='Faculty']").attr("disabled", false);
                    modals.userDetail.form.find("[name='Career']").attr("disabled", false);
                },
                init: function () {
                    this.onHidden();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            this.userDetail.init();
        }
    };

    var select2 = {
        academicAgreement: {
            events: {
                onChange: function () {
                    $("#academicAgreement").on("change", function () {
                        datatable.reload();
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                $.ajax({
                    url: (`/get/becas`).proto().parseURL()
                }).done(function (data) {
                    $("#academicAgreement").select2({
                        data: data.items,
                        placeholder: "Seleccionar beca"
                    });
                });

                this.events.init();
            }
        },
        init: function () {
            this.academicAgreement.init();
        }
    };

    return {
        init: function () {
            datatable.init();
            select2.init();
            modals.init();
            chart.init();
        }
    };
}();

$(function () {
    postulantReport.init();
})