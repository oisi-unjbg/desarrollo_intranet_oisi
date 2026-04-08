var InitApp = function () {

    var select = function () {      
        $.ajax({
            url: `/empresas/estudiante-aceptado`.proto().parseURL()
        }).done(function (data) {
            $("#companyId").select2({                
                data: data,   
                placeholder: "Seleccione una empresa",
                allowClear: true
            });
            $('#companyId').val(null).trigger('change');
            

        });
        $("#companyId").on('change', function (e) {
            var a = $(this);
            if (a.val() === null || a.val()=== undefined) {
                return null;
            } else {
                bossReportList.load();
            }
            
        });            
    };

    var bossReportList = {
        load: function () {
            mApp.block("#surveys");
            $.ajax({
                url: "/alumno/informes/reporte-jefe-directo/lista".proto().parseURL(),
                data: {
                    companyId : $("#companyId").val()
                }
            }).done(function (data) {
                $("#surveys").html(data);
            }).fail(function () {
                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            }).always(function () {
                mApp.unblock("#surveys");
            });
        },
        init: function () {
            bossReportList.load();
        }
    };
    return {
        init: function () {
            select();
            bossReportList.init();
        }
    };
}();

$(function () {
    InitApp.init();
});