var InitApp = function () {

    var form = {
        text: {
            object: $("#edit-form").validate({
                ignore: ":hidden",
                submitHandler: function (e) {
                    mApp.block("#create-form");
                    e.submit();
                }
            }),
            reset: function () {
                form.text.object.resetForm();

                $("#user-identifier-alert").addClass("m--hide");
                $("#user-identifier-1").prop("checked", true);

                $("#separated_1").prop("checked", true);
                $("#total-input-container").removeClass("m--hide");
                $("#integer-input-container").addClass("m--hide");
                $("#decimal-input-container").addClass("m--hide");
            }
        },
        excel: {
            object: $("#edit-form2").validate({
                ignore: ":hidden",
                submitHandler: function (e) {
                    mApp.block("#create-form2");
                    e.submit();
                }
            }),
            reset: function () {
                form.excel.object.resetForm();

                $("#user-identifier-alert-2").addClass("m--hide");
                $("#user-identifier-4").prop("checked", true);

                $("#separated_3").prop("checked", true);
                $("#total-input-container-2").removeClass("m--hide");
                $("#integer-input-container-2").addClass("m--hide");
                $("#decimal-input-container-2").addClass("m--hide");
            }
        },
    };

    var events = {
        init: function () {
            $("input[name='IsAmountSeparated']").on('change', function () {
                var isSeparated = $(this).val();
                var elementId = $(this).attr('id');
                console.log(elementId);

                if (elementId == 'separated_3' || elementId == 'separated_4') {
                    if (isSeparated == "true") {
                        $("#total-input-container-2").addClass("m--hide");
                        $("#integer-input-container-2").removeClass("m--hide");
                        $("#decimal-input-container-2").removeClass("m--hide");
                    }
                    else {
                        $("#total-input-container-2").removeClass("m--hide");
                        $("#integer-input-container-2").addClass("m--hide");
                        $("#decimal-input-container-2").addClass("m--hide");
                    }
                }
                else {
                    if (isSeparated == "true") {
                        $("#total-input-container").addClass("m--hide");
                        $("#integer-input-container").removeClass("m--hide");
                        $("#decimal-input-container").removeClass("m--hide");
                    }
                    else {
                        $("#total-input-container").removeClass("m--hide");
                        $("#integer-input-container").addClass("m--hide");
                        $("#decimal-input-container").addClass("m--hide");
                    }
                }
               
            });

            $('input[type=radio][name=UserIdentifier]').change(function () {
                console.log(this.value);
                if (this.value == 3) {
                    $("#user-identifier-alert").removeClass("m--hide");
                    $("#user-identifier-alert-2").removeClass("m--hide");
                }
                else {
                    $("#user-identifier-alert").addClass("m--hide");
                    $("#user-identifier-alert-2").addClass("m--hide");
                }
            });

            $("#btn-excel").click(function () {
                console.log("excel");
                $("#edit-form").addClass("m--hide");
                $("#edit-form2").removeClass("m--hide");

                form.text.reset();
                form.excel.reset();
            });

            $("#btn-txt").click(function () {
                $("#edit-form2").addClass("m--hide");
                $("#edit-form").removeClass("m--hide");

                form.text.reset();
                form.excel.reset();
            });
        }
    };

    var select = {
        concept: {
            init: function () {
                $.ajax({
                    url: ("/conceptos/json/get").proto().parseURL()
                }).done(function (data) {
                    $("#transactionFeeConceptSelect1").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#transactionFeeConceptSelect1").val($("#transactionFeeConceptId").val()).trigger("change");

                    $("#transactionFeeConceptSelect2").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#transactionFeeConceptSelect2").val($("#transactionFeeConceptId").val()).trigger("change");
                });
            }
        },
        init: function () {
            this.concept.init();
        }
    };

    return {
        init: function () {
            events.init();
            select.init();
        }
    }
}();

$(function () {
    InitApp.init();
});