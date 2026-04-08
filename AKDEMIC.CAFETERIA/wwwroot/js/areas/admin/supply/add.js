var InitApp = function () {
    var datepicker = function () {
        $("#LowYear").datepicker();
        $("#HighYear").datepicker();
        $("#Year").datepicker({
            format: "yyyy",
            viewMode: "years",
            minViewMode: "years"
        });
        $("#Year").on('change', function () {
            $(this).valid();
        });

        $("#LowYear").on('change', function () {
            $(this).valid();
        });
        $("#HighYear").on('change', function () {
            $(this).valid();
        });
    };

    var select = function () {
        $.ajax({
            type: 'GET',
            url: `/admin/insumos/obtener-unidades-medida`.proto().parseURL()
        }).done(function (dataServer) {
            $("#UnitMeasurementId").select2({              
                data: dataServer
            });
            });

        $.ajax({
            type: 'GET',
            url: `/admin/insumos/obtener-paquetes`.proto().parseURL()
        }).done(function (dataServer) {
            $("#SupplyPackageId").select2({
                data: dataServer
            });
        });

    };

    var validate = function () {
        $("#add-form").validate({            
            submitHandler: function (form, e) {
                e.preventDefault();
                var formData = new FormData($(form).get(0));
                $("#btnSave").addLoader();
                $(".form-control").attr('disabled',true);
                $.ajax({
                    type: 'POST',
                    contentType: false,
                    processData: false,
                    url: `/admin/insumos/registrar`.proto().parseURL(),
                    data: formData,
                    success: function () {
                        window.location.href = `/admin/insumos`.proto().parseURL();                        
                    },
                    error: function (error) {
                        $(".form-control").attr('disabled', false);
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    },
                    complete: function () {
                        $(".form-control").attr('disabled', false);
                        $("#btnSave").removeLoader();
                    }
                
                });
            }
        });
    };

    return {

        init: function () {
            datepicker();
            select();
            validate();
        }
    };
}();


$(function () {
    InitApp.init();
});