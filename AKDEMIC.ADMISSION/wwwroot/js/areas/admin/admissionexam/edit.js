var InitApp = function () {

    var select = {
        applicationterm: {
            init: function () {
                $.ajax({
                    url: ("/periodos-admision/get").proto().parseURL()
                }).done(function (data) {
                    $(".aplicationterm-select2").select2({
                        placeholder: "Procesos de admisión",
                        data: data.items
                    });
                    if (applicationTerms !== null) {
                        console.log(applicationTerms);
                        $(".aplicationterm-select2").val(applicationTerms).trigger("change");
                    }
                    //$(".admissiontypes-select2").val(admissionTypesId).trigger("change");

                });
            }
        },

        channels: {
            init: function () {
                $.ajax({
                    url: "/canales/get".proto().parseURL()
                }).done(function (data) {
                    $(".channel-select2").select2({
                        placeholder: "Seleccione un canal",
                        data: data.items,
                        minimumResultsForSearch: -1
                    });
                    if (channels !== null) {
                        $(".channel-select2").val(channels).trigger("change");
                    }
                });
            }
        },
    };
    var datepicker = {
        init: function () {
            $("#Date").datepicker({
                startDate: "0d"
            });
        }
    };

    var form = {
        init: function () {
            $("#admission-exam-update-form").validate({
                submitHandler: function (e) {
                    mApp.block(".m-portlet");
                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    })
                        .done(function (data) {
                            toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                        })
                        .fail(function () {
                            toastr.error(_app.constants.toastr.message.error.create, _app.constants.toastr.title.error);
                        })
                        .always(function () {
                            mApp.unblock(".m-portlet");
                        });
                }
            });
        }
    };

    return {
        init: function () {
            select.applicationterm.init();
            select.channels.init();
            form.init();
            datepicker.init();
        }
    };
}();

$(function () {
    InitApp.init();
});
