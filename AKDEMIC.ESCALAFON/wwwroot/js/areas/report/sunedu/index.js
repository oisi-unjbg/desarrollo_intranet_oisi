var InitApp = function () {
    var select2 = {
        init: function () {
            this.terms.init();
        },
        terms: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: "/periodo-academico/get".proto().parseURL()
                }).done(function (data) {
                    $("#terms").select2({
                        data: data
                    });
                });
            }
        }
    };
    var events = {
        init: function () {
            this.teacher.init();
            this.administrative.init();
            this.c9.init();
            this.s3.init();
        },
        teacher:{
            init: function () {
                $("#btn-teacher-excel").click(function () {
                    var $btn = $(this);
                    $btn.addLoader();
                    $.fileDownload("/reportes/sunedu/docentes/reporte-excel".proto().parseURL(), {
                        httpMethod: "GET",
                        data: {
                            termId: $("#terms").val()
                        },
                        successCallback: function () {
                            $btn.removeLoader();
                            showToastrSuccess();
                        },
                        failCallback: function () {
                            $btn.removeLoader();
                            showToastrFail();
                        }
                    });
                });
            }
        },
        administrative: {
            init: function () {
                $("#btn-administrative-excel").click(function () {
                    var $btn = $(this);
                    $btn.addLoader();
                    $.fileDownload("/reportes/sunedu/administrativos/reporte-excel".proto().parseURL(), {
                        httpMethod: "GET",
                        data: {
                            termId: $("#terms").val()
                        },
                        successCallback: function () {
                            $btn.removeLoader();
                            showToastrSuccess();
                        },
                        failCallback: function () {
                            $btn.removeLoader();
                            showToastrFail();
                        }
                    });
                });
            }
        },
        c9: {
            init: function () {
                $("#btn-teacher-c9-excel").click(function () {
                    var $btn = $(this);
                    $btn.addLoader();
                    $.fileDownload("/reportes/sunedu/c9/docentes/reporte-excel".proto().parseURL(), {
                        httpMethod: "GET",
                        data: {
                            termId : $("#terms").val()
                        },
                        successCallback: function () {
                            $btn.removeLoader();
                            showToastrSuccess();
                        },
                        failCallback: function () {
                            $btn.removeLoader();
                            showToastrFail();
                        }
                    });
                });
            }
        },
        s3: {
            init: function () {
                $("#btn-teacher-s3-excel").click(function () {
                    var $btn = $(this);
                    $btn.addLoader();
                    $.fileDownload("/reportes/sunedu/s3/docentes/reporte-excel".proto().parseURL(), {
                        httpMethod: "GET",
                        data: {
                            termId: $("#terms").val()
                        },
                        successCallback: function () {
                            $btn.removeLoader();
                            showToastrSuccess();
                        },
                        failCallback: function () {
                            $btn.removeLoader();
                            showToastrFail();
                        }
                    });
                });
            }
        },
    };
    return {
        init: function () {
            events.init();
            select2.init();
        }
    };
}();

$(function () {
    InitApp.init();
});