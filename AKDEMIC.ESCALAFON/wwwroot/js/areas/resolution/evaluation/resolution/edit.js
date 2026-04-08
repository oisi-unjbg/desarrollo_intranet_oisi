
var resolution = function () {
    
    var datepicker = {
        init: function () {
            this.dates.init();
            this.documentType.init();
        },
        dates: {
            init: function () {
                $("#ExpeditionDate").datepicker({
                    clearBtn: true,
                    orientation: "bottom",
                    format: _app.constants.formats.datepicker
                });

                $("#BeginDate").datepicker({
                    clearBtn: true,
                    orientation: "bottom",
                    format: _app.constants.formats.datepicker
                }).on("changeDate", function (e) {
                    $("#EndDate").datepicker("setStartDate", e.date);
                });

                $("#EndDate").datepicker({
                    clearBtn: true,
                    orientation: "bottom",
                    format: _app.constants.formats.datepicker
                }).on("changeDate", function (e) {
                    $("#BeginDate").datepicker("setEndDate", e.date);
                });

                $("#EndDate, #BeginDate, #ExpeditionDate").datepicker("setEndDate", moment().toDate());
            }
        },
        documentType: {
            init: function () {
                $("#DocumentType").select2({
                    allowClear: true,
                    placeholder: _app.sharedLocalizer.general.selectPlaceholder
                });
            }
        }
    };

    var form = {
        submit: function (formElement) {
            showPageLoaderForSaving();
            var formData = new FormData($(formElement).get(0));
            $("#edit-form input, select, .btn-submit").attr("disabled", true);

            $.ajax({
                type: formElement.method,
                url: formElement.action,
                data: formData,
                contentType: false,
                processData: false
            })
            .done(function (result) {
                location.href = `/resolucion/usuarios/${result.userId}/evaluacion-laboral/tipos/${result.resolutionTypeId}/resoluciones/${result.resolutionId}/detalle`.proto().parseURL();
            })
            .fail(function (e) {
                $("#edit-form input, select, .btn-submit").attr("disabled", false);
                hidePageLoader();
                showToastrFail(e.responseText);
            });
        }
    };

    var validate = {
        init: function () {
            $("#edit-form").validate({
                //rules: {
                //    BeginDate: {
                //        dates: [
                //            "<",
                //            {
                //                target: {
                //                    date: "#edit-form input[name=\"EndDate\"]"
                //                }
                //            },
                //            {
                //                base: _app.constants.formats.datepickerJsMoment,
                //                target: _app.constants.formats.datepickerJsMoment
                //            },
                //            [
                //                "#add-form input[name=\"EndDate\"]"
                //            ]
                //        ]
                //    },
                //    EndDate: {
                //        dates: [
                //            ">",
                //            {
                //                target: {
                //                    date: "#edit-form input[name=\"BeginDate\"]"
                //                }
                //            },
                //            {
                //                base: _app.constants.formats.datepickerJsMoment,
                //                target: _app.constants.formats.datepickerJsMoment
                //            }
                //        ]
                //    },
                //    BaseScore: {
                //        required: false,
                //        min: 0
                //    },
                //    Qualification: {
                //        required: false,
                //        min: 0
                //    }
                //},
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit(formElement);
                }
            });
        }
    };

    return {
        init: function () {
            datepicker.init();
            validate.init();
        }
    };

}();

$(function () {
    resolution.init();
});
