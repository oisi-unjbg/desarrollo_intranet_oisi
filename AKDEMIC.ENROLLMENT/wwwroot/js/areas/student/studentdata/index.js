var student_information = (function () {

    var getDeparmentsOrigin = function () {
        $.ajax({
            type: 'GET',
            url: ('/departamentos/get').proto().parseURL()
        }).done(function (data) {
            $("#originDepartmentId").select2({
                data: data.items
            });
            if (originDepartmentId !== null) {
                $("#originDepartmentId").val(originDepartmentId).trigger('change');
                originDepartmentId = null;
            }
        });

    };
    var getProvincesOrigin = function () {
        $("#originDepartmentId").on('change', function () {
            
            var Id = $(this).val();
            $.ajax({
                type: 'GET',
                url: ('/departamentos/' + Id + '/provincias/get').proto().parseURL()
            }).done(function (data) {
                $("#originProvinceId").empty();
                $("#originProvinceId").select2({
                    data: data.items
                });
                if (originProvinceId !== null) {
                    $("#originProvinceId").val(originProvinceId).trigger('change');
                    originProvinceId = null;
                } else {
                    $("#originProvinceId").val($("#originProvinceId").val()).trigger('change');
                }
                $('#m_form').valid(); 
                });
            
        });
    };
    var getDistrictsOrigin = function () {
        $("#originProvinceId").on('change', function () {
            
            var Id = $(this).val();
            var IdDepartamentOrigin = $("#originDepartmentId").val();
            $.ajax({
                type: 'GET',
                url: ('/departamentos/' + IdDepartamentOrigin + '/provincias/' + Id + '/distritos/get').proto().parseURL()
            }).done(function (data) {
                $("#originDistrictId").empty();
                $("#originDistrictId").select2({
                    data: data.items
                });
                if (originDistrictId !== null) {
                    $("#originDistrictId").val(originDistrictId).trigger('change');
                    originDistrictId = null;
                }
                $('#m_form').valid(); 
            });            
        });
    };

    var getDeparmentsCurrent = function () {
        $.ajax({
            type: 'GET',
            url: ('/departamentos/get').proto().parseURL()
        }).done(function (data) {
            $("#currentDepartmentId").select2({
                data: data.items
            });
            if (currentDepartmentId !== null) {
                $("#currentDepartmentId").val(currentDepartmentId).trigger('change');
                currentDepartmentId = null;
            }
        });

    };
    var getProvincesCurrent = function () {
        $("#currentDepartmentId").on('change', function () {
            
            var Id = $(this).val();
            $.ajax({
                type: 'GET',
                url: ('/departamentos/' + Id + '/provincias/get').proto().parseURL()
            }).done(function (data) {
                $("#currentProvinceId").empty();
                $("#currentProvinceId").select2({
                    data: data.items
                });
                if (currentProvinceId !== null) {
                    $("#currentProvinceId").val(currentProvinceId).trigger('change');
                    currentProvinceId = null;
                }
                else {
                    $("#currentProvinceId").val($("#currentProvinceId").val()).trigger('change');
                }
                $('#m_form').valid(); 
             });            
        });
    };
    var getDistrictsCurrent = function () {
        $("#currentProvinceId").on('change', function () {
            
            var Id = $(this).val();
            var IdDepartamentoCurrent = $("#currentDepartmentId").val();
            $.ajax({
                type: 'GET',
                url: ('/departamentos/' + IdDepartamentoCurrent + '/provincias/' + Id + '/distritos/get').proto().parseURL()
            }).done(function (data) {
                $("#currentDistrictId").empty();
                $("#currentDistrictId").select2({
                    data: data.items
                });
                if (currentDistrictId !== null) {
                    $("#currentDistrictId").val(currentDistrictId).trigger('change');
                    currentDistrictId = null;
                }
                $('#m_form').valid(); 
            });
            
        });
    };


    var getPlaceOriginDeparments = function () {
        $.ajax({
            type: 'GET',
            url: ('/departamentos/get').proto().parseURL()
        }).done(function (data) {
            $("#placeOriginDepartmentId").select2({
                data: data.items
            });
            if (placeOriginDepartmentId !== null) {
                $("#placeOriginDepartmentId").val(placeOriginDepartmentId).trigger('change');
                placeOriginDepartmentId = null;
            }
        });

    };
    var getPlaceOriginProvinces = function () {
        $("#placeOriginDepartmentId").on('change', function () {

            var Id = $(this).val();
            $.ajax({
                type: 'GET',
                url: ('/departamentos/' + Id + '/provincias/get').proto().parseURL()
            }).done(function (data) {
                $("#placeOriginProvinceId").empty();
                $("#placeOriginProvinceId").select2({
                    data: data.items
                });
                if (placeOriginProvinceId !== null) {
                    $("#placeOriginProvinceId").val(placeOriginProvinceId).trigger('change');
                    placeOriginProvinceId = null;
                }
                else {
                    $("#placeOriginProvinceId").val($("#placeOriginProvinceId").val()).trigger('change');
                }
                $('#m_form').valid();
            });
        });
    };
    var getPlaceOriginDistricts= function () {
        $("#placeOriginProvinceId").on('change', function () {

            var Id = $(this).val();
            var placeOriginDepartmentId = $("#placeOriginDepartmentId").val();
            $.ajax({
                type: 'GET',
                url: ('/departamentos/' + placeOriginDepartmentId + '/provincias/' + Id + '/distritos/get').proto().parseURL()
            }).done(function (data) {
                $("#placeOriginDistrictId").empty();
                $("#placeOriginDistrictId").select2({
                    data: data.items
                });
                if (placeOriginDistrictId !== null) {
                    $("#placeOriginDistrictId").val(placeOriginDistrictId).trigger('change');
                    placeOriginDistrictId = null;
                }
                $('#m_form').valid();
            });

        });
    };

    var InitSelect2Origin = function () {
        $.when(getDeparmentsOrigin()).done(function () {
            getProvincesOrigin();
            getDistrictsOrigin();
        });
    };

    var InitSelect2Current = function () {
        $.when(getDeparmentsCurrent()).done(function () {
            getProvincesCurrent();
            getDistrictsCurrent();
        });
    };

    var InitSelect2PlaceOrigin = function () {
        $.when(getPlaceOriginDeparments()).done(function () {
            getPlaceOriginProvinces();
            getPlaceOriginDistricts();
        });
    };

    var datepicker = function myfunction() {
        $(".Birthday").datepicker({
            format: _app.constants.formats.datepicker
        });
    };

    var extensions = function () {
        $("#form_datos_personales input[name='PhoneNumber']").keypress(function (event) {
            if (event.which === 46 || (event.which < 48 || event.which > 57)) {
                event.preventDefault();
            }
        }).on('paste', function (event) {
            event.preventDefault();
        });
        $("#form_datos_personales input[name='PhoneNumber']").attr("maxlength", "9");

        $("#Birthdate").datepicker().on("change", function () {
            var currentDate = new Date().getUTCFullYear();
            var birthday = $("#Birthdate").val();
            var birthdayYear = parseInt(birthday.substr(birthday.length - 4), 10);
            if (!isNaN(currentDate - birthdayYear)) {
                $("#Age").val((currentDate - birthdayYear).toString());
            } else {
                $("#Age").val("");
            }
        });

        $("#Birthdate").doneTyping(function () {
            var currentDate = new Date().getUTCFullYear();
            var birthday = $("#Birthdate").val();
            var birthdayYear = parseInt(birthday.substr(birthday.length - 4), 10);
            if (!isNaN(currentDate - birthdayYear))  {
                $("#Age").val((currentDate - birthdayYear).toString());
            } else {
                $("#Age").val("");
            }
            
        });

    };

    return {
        init: function () {
            InitSelect2Origin();
            InitSelect2Current();    
            InitSelect2PlaceOrigin();
            datepicker();
            extensions();            
        }
    };
})();

$(function () {
    student_information.init();
});