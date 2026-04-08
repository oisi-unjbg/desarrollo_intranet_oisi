var InitApp = function () {
    var ummcVal = $("#ummc").val();
    var supplyPackageVal = $("#supplypackage").val();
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
    };

    var select = function () {
        $.ajax({
            type: 'GET',
            url: `/admin/insumos/obtener-unidades-medida`.proto().parseURL()
        }).done(function (dataServer) {
            $("#UnitMeasurementId").select2({
                minimumResultsForSearch: -1,
                data: dataServer
            });
            $("#UnitMeasurementId").val(ummcVal).trigger('change');
        });

        $.ajax({
            type: 'GET',
            url: `/admin/insumos/obtener-paquetes`.proto().parseURL()
        }).done(function (dataServer) {
            $("#SupplyPackageId").select2({
                data: dataServer
            });
            $("#SupplyPackageId").val(supplyPackageVal).trigger('change');
        });

    };

    var validate = function () {
        $("#edit-form").validate({
            submitHandler: function (form, e) {
                e.preventDefault();
                var formData = new FormData($(form).get(0));
                $("#btnSave").addLoader();
                $(".form-control").attr('disabled', true);
                $.ajax({
                    type: 'POST',
                    contentType: false,
                    processData: false,
                    url: `/admin/insumos/editar`.proto().parseURL(),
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
            select();
            datepicker();
            validate();
        }
    };
}();


$(function () {
    InitApp.init();
});