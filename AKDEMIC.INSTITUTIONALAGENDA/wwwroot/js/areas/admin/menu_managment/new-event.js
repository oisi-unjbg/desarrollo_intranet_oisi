var Form = function () {

    const formCreateId = "#add-event";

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

    //var datetimepickers = {
    //    init: function () {
    //        $(".datepicker-input").datetimepicker({
    //            format: "dd/mm/yyyy HH:ii P",
    //            showMeridian: true,
    //            defineLocale: moment.defineLocale("cs",
    //                {
    //                    months: 'enero_febrero_marzo_abril_mayo_junio_julio_agosto_septiembre_octubre_noviembre_diciembre'.split('_'),
    //                    monthsShort: function (m, format) {
    //                        if (!m) {
    //                            return monthsShortDot;
    //                        } else if (/-MMM-/.test(format)) {
    //                            return monthsShort[m.month()];
    //                        } else {
    //                            return monthsShortDot[m.month()];
    //                        }
    //                    },
    //                    monthsRegex: monthsRegex,
    //                    monthsShortRegex: monthsRegex,
    //                    monthsStrictRegex: /^(enero|febrero|marzo|abril|mayo|junio|julio|agosto|septiembre|octubre|noviembre|diciembre)/i,
    //                    monthsShortStrictRegex: /^(ene\.?|feb\.?|mar\.?|abr\.?|may\.?|jun\.?|jul\.?|ago\.?|sep\.?|oct\.?|nov\.?|dic\.?)/i,
    //                    monthsParse: monthsParse,
    //                    longMonthsParse: monthsParse,
    //                    shortMonthsParse: monthsParse,
    //                    weekdays: 'domingo_lunes_martes_miércoles_jueves_viernes_sábado'.split('_'),
    //                    weekdaysShort: 'dom._lun._mar._mié._jue._vie._sáb.'.split('_'),
    //                    weekdaysMin: 'do_lu_ma_mi_ju_vi_sá'.split('_'),
    //                    weekdaysParseExact: true,
    //                    longDateFormat: {
    //                        LT: 'H:mm',
    //                        LTS: 'H:mm:ss',
    //                        L: 'DD/MM/YYYY',
    //                        LL: 'D [de] MMMM [de] YYYY',
    //                        LLL: 'D [de] MMMM [de] YYYY H:mm',
    //                        LLLL: 'dddd, D [de] MMMM [de] YYYY H:mm'
    //                    },
    //                    calendar: {
    //                        sameDay: function () {
    //                            return '[hoy a la' + ((this.hours() !== 1) ? 's' : '') + '] LT';
    //                        },
    //                        nextDay: function () {
    //                            return '[mañana a la' + ((this.hours() !== 1) ? 's' : '') + '] LT';
    //                        },
    //                        nextWeek: function () {
    //                            return 'dddd [a la' + ((this.hours() !== 1) ? 's' : '') + '] LT';
    //                        },
    //                        lastDay: function () {
    //                            return '[ayer a la' + ((this.hours() !== 1) ? 's' : '') + '] LT';
    //                        },
    //                        lastWeek: function () {
    //                            return '[el] dddd [pasado a la' + ((this.hours() !== 1) ? 's' : '') + '] LT';
    //                        },
    //                        sameElse: 'L'
    //                    },
    //                    relativeTime: {
    //                        future: 'en %s',
    //                        past: 'hace %s',
    //                        s: 'unos segundos',
    //                        ss: '%d segundos',
    //                        m: 'un minuto',
    //                        mm: '%d minutos',
    //                        h: 'una hora',
    //                        hh: '%d horas',
    //                        d: 'un día',
    //                        dd: '%d días',
    //                        M: 'un mes',
    //                        MM: '%d meses',
    //                        y: 'un año',
    //                        yy: '%d años'
    //                    },
    //                    dayOfMonthOrdinalParse: /\d{1,2}º/,
    //                    ordinal: '%dº',
    //                    week: {
    //                        dow: 1, // Monday is the first day of the week.
    //                        doy: 4  // The week that contains Jan 4th is the first week of the year.
    //                    }
    //                }),
    //            locale: moment.locale("cs")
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
            datepicker.init();
            timepicker.init();
/*            datetimepickers.init();*/
            events.init();
        }
    };
}();

$(function () {
    Form.init();
});