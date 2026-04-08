var InitApp = function () {
    var select2 = {
        init: function () {
            this.faculties.init();
        },
        faculties: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/facultades/v2/get`.proto().parseURL()
                }).then(function (result) {
                    $("#faculties").select2({
                        data: result
                    });
                });
            },
            events: function () {
                $("#faculties").on("change", function () {
                    $("#btn-download").prop("disabled", false);
                })
            }
        }
    }
    var events = {
        init: function () {
            $("#btn-download").prop("disabled", true);
            $("#btn-download").click(function () {
                if ($("#faculties").val() != null) {
                    var $btn = $(this);
                    $btn.addLoader();
                    $.fileDownload("/reportes/concurso-catedra/descargar/reporte".proto().parseURL(), {
                        httpMethod: "GET",
                        data: {
                            facultyId: $("#faculties").val()
                        },
                        successCallback: function () {
                            $btn.removeLoader();
                            showToastrSuccess();
                        },
                        failCallback: function () {
                            showToastrFail();
                        }
                    });
                }
            });
        }
    };
    return {
        init: function () {
            events.init();
            select2.init();
        }
    }
}();

$(function () {
    InitApp.init();
})