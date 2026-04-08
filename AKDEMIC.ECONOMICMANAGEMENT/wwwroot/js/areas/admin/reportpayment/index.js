var Report = function () {
    var date = $("#Date").val();
    var datatable = { 
        payments: {
            object: null,
            options: {
                data: {
                    source: {
                        read: {
                            method: "GET",
                            url: null
                        }
                    }
                },
                columns: [
                    {
                        field: "receipt",
                        title: "Recibo"
                    },
                    {
                        field: "date",
                        title: "Fecha"
                    },
                    {
                        field: "faculty",
                        title: "Facultad"
                    },
                    {
                        field: "student",
                        title: "Alumno"
                    },
                    {
                        field: "account",
                        title: "Cuenta"
                    },
                    {
                        field: "amount",
                        title: "Monto"
                    } 
                ]
            },
            load: function () { 
                date = $("#Date").val();
                datatable.payments.options.data.source.read.url = `/admin/reporte-cuenta/get?date=${date}`.proto().parseURL();

                datatable.payments.object = $(".m-datatable").mDatatable(datatable.payments.options);
            },
            destroy: function () {
                if (datatable.payments.object !== undefined) datatable.payments.object.destroy();
            }
        },
        init: function () {
            datatable.payments.load();

            $("#PaymentStatus").change(function () {
                datatable.payments.load();
            });
        }
    };

    var initDatepicker = function () { 
        $(".datepicker-input").datepicker({
            format: _app.constants.formats.datepicker
        }); 

        $("#Date").on("changeDate",
            function (e) {
                datatable.payments.destroy();
                datatable.payments.load();
            });
    };


    var events = {
        init: function () {
            $('.btn-report').on('click', function () {
                var $btn = $(this);
                $btn.addLoader(); 
                date = $("#Date").val();
                $.fileDownload(`/admin/reporte-cuenta/reporte?date=${date}`.proto().parseURL(), {
                    httpMethod: 'GET', successCallback: function (url) {
                        $btn.removeLoader();
                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                    }
                });
            });
        }
    };

    return {
        init: function () {
            datatable.init();
            events.init();
            initDatepicker();
        }
    };
}();

$(function () {
    Report.init();
});
