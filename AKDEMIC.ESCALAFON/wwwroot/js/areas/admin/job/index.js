var InitApp = function () {
    var reportExcel = {
        init: function () {
            this.userTemplate.init();
        },
        userTemplate: {
            init: function () {
                this.events();
            },
            events: function () {
                $(".download-report").on("click",function () {
                    var $btn = $(this);
                    $btn.addLoader();
                    $.fileDownload(`/admin/jobs/usuarios/excel-template`.proto().parseURL(), {
                        httpMethod: 'GET',
                        successCallback: function (url) {
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                            $btn.removeLoader();
                        },
                        failCallback: function (responseHtml, url) {
                            toastr.error("No se pudo descargar el archivo", "Error");
                            $btn.removeLoader();
                        }
                    });
                });
            }
        }
    };
    return {
        init: function () {
            reportExcel.init();
        }
    };
}();

$(function () {
    InitApp.init();
})