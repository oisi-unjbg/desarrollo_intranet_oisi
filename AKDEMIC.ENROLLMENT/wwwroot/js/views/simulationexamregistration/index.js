var simulationExamRegistration = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        datepicker: {
            load: {
                birthDate: function () {
                    $("#simulation-exam-registration-create-form .birth-date-datepicker").datepicker({
                        endDate: "0d"
                    });
                }
            },
            objects: {}
        },
        other: {
            districts: null,
            provinces: null
        },
        select2: {
            load: {
                department: function () {
                    $("#simulation-exam-registration-create-form .department-select2").on("select2:select", function (event) {
                        var data = $(this).select2('data')[0];
                        var tmpProvinces = [];
                        var provinces = private.other.provinces;

                        for (var key in provinces) {
                            var province = provinces[key];

                            if (province.departmentId == data.id) {
                                tmpProvinces.push(province);
                            }
                        }

                        $("#simulation-exam-registration-create-form .province-select2").proto().htmlElement(function (element) {
                            var jQueryElement = $(element);

                            if (jQueryElement.hasClass("select2-hidden-accessible")) {
                                jQueryElement.select2("destroy");
                                jQueryElement.html("");
                            }

                            _app.modules.select.fill({
                                data: tmpProvinces,
                                element: element,
                                nullable: false
                            });

                            jQueryElement.select2();
                            jQueryElement.trigger("select2:select");
                        });
                    });
                },
                educationLevel: function () {
                    $(".education-level-select2").proto().htmlElement(function (element) {
                        var jQueryElement = $(element);

                        _app.modules.select.fill({
                            data: educationLevels,
                            element: element,
                            selectedValue: null
                        });

                        jQueryElement.select2({
                            placeholder: "Nivel de educación"
                        });
                    });
                },
                province: function () {
                    $("#simulation-exam-registration-create-form .province-select2").on("select2:select", function (event) {
                        var data = $(this).select2('data')[0];
                        var tmpDistricts = [];
                        var districts = private.other.districts;

                        for (var key in districts) {
                            var district = districts[key];

                            if (district.provinceId == data.id) {
                                tmpDistricts.push(district);
                            }
                        }

                        $("#simulation-exam-registration-create-form .district-select2").proto().htmlElement(function (element) {
                            var jQueryElement = $(element);

                            if (jQueryElement.hasClass("select2-hidden-accessible")) {
                                jQueryElement.select2("destroy");
                                jQueryElement.html("");
                            }

                            _app.modules.select.fill({
                                data: tmpDistricts,
                                element: element,
                                selectedValue: null
                            });

                            jQueryElement.select2();
                        });
                    });
                },
                sex: function () {
                    $(".sex-select2").proto().htmlElement(function (element) {
                        var jQueryElement = $(element);

                        _app.modules.select.fill({
                            data: sexes,
                            element: element,
                            nullable: false
                        });

                        jQueryElement.select2({
                            placeholder: "Sexo"
                        });
                    });
                }
            },
            objects: {}
        },
        validate: {
            load: {
                create: function () {
                    private.validate.objects["simulation-exam-registration-create-form"] = $("#simulation-exam-registration-create-form").validate();
                }
            },
            objects: {}
        }
    };

    return {
        ajax: {
            load: {
                career: function () {
                    private.ajax.objects["simulation-exam-registration-ajax-career"] = $.ajax({
                        type: "GET",
                        url: "/carreras/2/get".proto().parseURL()
                    })
                        .done(function (data, textStatus, jqXHR) {
                            $("#simulation-exam-registration-create-form .career-select2").proto().htmlElement(function (element) {
                                var jQueryElement = $(element);
                                var jQueryElementVal = jQueryElement.val();

                                if (jQueryElement.hasClass("select2-hidden-accessible")) {
                                    jQueryElement.select2("destroy");
                                    jQueryElement.html("");
                                }

                                _app.modules.select.fill({
                                    data: data,
                                    element: element,
                                    nullable: false,
                                    selectedValue: jQueryElementVal
                                });

                                jQueryElement.select2();
                            });
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                        });
                },
                department: function () {
                    private.ajax.objects["simulation-exam-registration-ajax-department"] = $.ajax({
                        type: "GET",
                        url: "/departamentos/2/get".proto().parseURL()
                    })
                        .always(function (data, textStatus, jqXHR) {
                            simulationExamRegistration.ajax.load.province();
                        })
                        .done(function (data, textStatus, jqXHR) {
                            $("#simulation-exam-registration-create-form .department-select2").proto().htmlElement(function (element) {
                                var jQueryElement = $(element);
                                var jQueryElementVal = jQueryElement.val();

                                if (jQueryElement.hasClass("select2-hidden-accessible")) {
                                    jQueryElement.select2("destroy");
                                    jQueryElement.html("");
                                }

                                _app.modules.select.fill({
                                    data: data,
                                    element: element,
                                    nullable: false,
                                    selectedValue: jQueryElementVal
                                });

                                jQueryElement.select2();
                            });
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                        });
                },
                district: function () {
                    private.ajax.objects["simulation-exam-registration-ajax-district"] = $.ajax({
                        type: "GET",
                        url: "/distritos/get".proto().parseURL()
                    })
                        .done(function (data, textStatus, jqXHR) {
                            private.other.districts = data;

                            $("#simulation-exam-registration-create-form .province-select2").proto().htmlElement(function (element) {
                                var jQueryElement = $(element);

                                jQueryElement.trigger("select2:select");
                            });
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                        });
                },
                province: function () {
                    private.ajax.objects["simulation-exam-registration-ajax-province"] = $.ajax({
                        type: "GET",
                        url: "/provincias/get".proto().parseURL()
                    })
                        .always(function (data, textStatus, jqXHR) {
                            simulationExamRegistration.ajax.load.district();
                        })
                        .done(function (data, textStatus, jqXHR) {
                            private.other.provinces = data;

                            $("#simulation-exam-registration-create-form .department-select2").proto().htmlElement(function (element) {
                                var jQueryElement = $(element);

                                jQueryElement.trigger("select2:select");
                            });
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                        });
                }
            },
            getObject: function (key) {
                return private.ajax.objects[key];
            }
        },
        datepicker: {
            getObject: function (key) {
                return private.datepicker.objects[key];
            }
        },
        init: function () {
            private.datepicker.load.birthDate();
            private.select2.load.department();
            private.select2.load.educationLevel();
            private.select2.load.province();
            private.select2.load.sex();
            private.validate.load.create();
            simulationExamRegistration.ajax.load.career();
            simulationExamRegistration.ajax.load.department();
        },
        other: {
            getDistricts: function () {
                return private.other.districts;
            },
            getProvinces: function () {
                return private.other.provinces;
            }
        },
        validate: {
            getObject: function (key) {
                return private.validate.objects[key];
            }
        }
    };
}());

$(function () {
    simulationExamRegistration.init();
});
