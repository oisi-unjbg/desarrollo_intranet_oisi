var Form = function () {
    const formCreateId = "#edit-event";

    var form = {
        submit: function (formElements) {
            var data = $(formElements).serialize();
            var formData = new FormData($(formElements)[0]);
            $(`${formCreateId} input, ${formCreateId} select, ${formCreateId} textarea, ${formCreateId} button`).attr("disabled", true);
            var target = $("#target").val();
            $.ajax({
                url: $(formElements).attr("action"),
                type: "POST",
                data: formData,
                contentType: false,
                processData: false
            }).done(function (e) {
                swal({
                    type: "success",
                    title: "Completado",
                    text: e,
                    confirmButtonText: "Excelente"
                }).then(function (isConfirm) {
                    if (isConfirm) {
                        location.href = `/admin/gestion-de-menu/${target}`;
                    }
                });
            }).fail(function (e) {
                $(`${formCreateId} input, ${formCreateId} select, ${formCreateId} textarea, ${formCreateId} button`).attr("disabled", false);
                swal({
                    type: "error",
                    title: "Error",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    confirmButtonText: "Entendido",
                    text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                });
            });
        }
    };

    var datepicker = {
        init: function () {
            var date = new Date();
            date.setDate(date.getDate());
            $(".datepicker").datepicker({
            });
        }
    }

    var timepicker = {
        init: function () {
            $(".timepicker").timepicker().on("changeTime.timepicker", function (e) {
                var h = e.time.hours;
                var m = e.time.minutes;
                var mer = e.time.meridian;
                m += h * 60;
                if (mer === "AM") {
                    if (m === 360 || m === 405)
                        $(this).timepicker("setTime", "12:00 AM");
                    else if (m === 735 || m === 60)
                        $(this).timepicker("setTime", "7:00 AM");
                    else if (m > 180 && m < 420)
                        $(this).timepicker("setTime", "7:00 AM");
                    else if (m > 720 || m <= 180)
                        $(this).timepicker("setTime", "12:00 AM");
                }
            });
        }
    }

    //var datetimepickers = {
    //    init: function () {
    //        $(".datepicker-input").datetimepicker({
    //            format: "dd/mm/yyyy HH:ii P",
    //            showMeridian: true,
    //            locale: moment.locale()
    //        }).on("dp.change", function (e) {
    //            $(this).valid();
    //        });

    //        $("#StartDate").on("change", function (e) {
    //            if ($("#EndDate").datetimepicker('getDate') < $("#StartDate").datetimepicker('getDate'))
    //                $("#EndDate").datetimepicker('setDate', $("#StartDate").datetimepicker('getDate'));
    //        });
    //        $("#EndDate").on("change", function (e) {
    //            if ($("#EndDate").datetimepicker('getDate') < $("#StartDate").datetimepicker('getDate'))
    //                $("#EndDate").datetimepicker('setDate', $("#StartDate").datetimepicker('getDate'));
    //        });

    //        $("#InscriptionStartDate").on("change", function (e) {
    //            if ($("#InscriptionEndDate").datetimepicker('getDate') < $("#InscriptionStartDate").datetimepicker('getDate'))
    //                $("#InscriptionEndDate").datetimepicker('setDate', $("#InscriptionStartDate").datetimepicker('getDate'));
    //        });
    //        $("#InscriptionEndDate").on("change", function (e) {
    //            if ($("#InscriptionEndDate").datetimepicker('getDate') < $("#InscriptionStartDate").datetimepicker('getDate'))
    //                $("#InscriptionEndDate").datetimepicker('setDate', $("#InscriptionStartDate").datetimepicker('getDate'));
    //        });
    //    }
    //};

    var events = {
        init: function () {
            $("#btn-back").click(function () {
                var target = $("#target").val();
                location.href = `/admin/gestion-de-menu/${target}`;
            });

            $("#IsFree").on("click", function () {
                if (this.checked === true) {
                    $(".not-free").hide();
                    $("#Cost").attr("required", false);
                }
                else {
                    $(".not-free").show();
                    $("#Cost").attr("required", true);
                }
            });

            $('input[type=radio][name=Type]').change(function () {
                if (this.value == 0) {
                    $(".event").hide();
                    $("#Place").attr("required", false);
                    $("#Cost").attr("required", false);
                    $("#Exhibitor").attr("required", false);
                    $("#Organizer").attr("required", false);
                    $("#DirectedTo").attr("required", false);
                    $("#InfoContact").attr("required", false);
                    $("#Requiremetes").attr("required", false);
                    $("#InscriptionEndDate").attr("required", false);
                    $("#InscriptionStartDate").attr("required", false);
                }
                else {
                    $(".event").show();
                    $("#Place").attr("required", true);
                    $("#Cost").attr("required", true);
                    $("#Exhibitor").attr("required", true);
                    $("#Organizer").attr("required", true);
                    $("#DirectedTo").attr("required", true);
                    $("#InfoContact").attr("required", true);
                    $("#Requiremetes").attr("required", true);
                    $("#InscriptionEndDate").attr("required", true);
                    $("#InscriptionStartDate").attr("required", true);
                }
            });
        }
    };

    var validateRules = {
        Name: {
            required: true,
            maxlength: 100
        },
        Description: {
            maxlength: 500
        },
        StartDate: {
            required: true
        },
        EndDate: {
            required: true
        },
        Place: {
            maxlength: 500
        },
        DirectedTo: {
            maxlength: 100
        },
        Exhibitor: {
            maxlength: 100
        },
        Requiremetes: {
            maxlength: 100
        },
        Organizer: {
            maxlength: 100
        },
        Cost: {
            maxlength: 100
        },
        InfoContact: {
            maxlength: 100
        }
    };

    var validate = {
        init: function () {
            formCreateValidate = $(formCreateId).validate({
                rules: validateRules,
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit(formElement);
                }
            });
        }
    };

    return {
        init: function () {
            validate.init();
            events.init();
            datepicker.init();
            timepicker.init();
        }
    };
}();

$(function () {
    Form.init();
});