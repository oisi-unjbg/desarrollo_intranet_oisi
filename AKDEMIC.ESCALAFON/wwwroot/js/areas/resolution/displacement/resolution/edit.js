
var resolution = function () {

    var select2 = {
        init: function () {
            this.dependencies.init();
            this.documentType.init();
        },
        dependencies: {
            init: function () {
                $("#OriginDependency, #DestinationDependency").select2({
                    placeholder: _app.sharedLocalizer.general.selectPlaceholder
                });

                $("#OriginDependency, #DestinationDependency").prop("disabled", true);

                $.ajax({
                    type: "GET",
                    url: ("/dependencias/get").proto().parseURL()
                }).done(function (result) {
                    $("#OriginDependency").select2({
                        allowClear: true,
                        placeholder: _app.sharedLocalizer.general.selectPlaceholder,
                        data: result
                    });
                    if ($("#OriginDependencyDefault").val() !== "") {
                        $("#OriginDependency").val($("#OriginDependencyDefault").val()).trigger("change");
                    }

                    $("#DestinationDependency").select2({
                        allowClear: true,
                        placeholder: _app.sharedLocalizer.general.selectPlaceholder,
                        data: result
                    });
                    if ($("#DestinationDependencyDefault").val() !== "") {
                        $("#DestinationDependency").val($("#DestinationDependencyDefault").val()).trigger("change");
                    }

                    $("#OriginDependency, #DestinationDependency").prop("disabled", false);
                });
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

    var datepicker = {
        init: function () {
            this.dates.init();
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
                    location.href = `/resolucion/usuarios/${result.userId}/desplazamientos/tipos/${result.resolutionTypeId}/resoluciones/${result.resolutionId}/detalle`.proto().parseURL();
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
                //    DisplacementTimeYears: {
                //        required: false,
                //        min: 0
                //    },
                //    DisplacementTimeMonths: {
                //        required: false,
                //        min: 0
                //    },
                //    DisplacementTimeDays: {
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
            select2.init();
            datepicker.init();
            validate.init();
        }
    };

}();

$(function () {
    resolution.init();
});
