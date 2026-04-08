var InitApp = function () {

    var form = {
        object: $("#school-form").validate({
            submitHandler: function (e) {
                mApp.block("#school-form");

                $.ajax({
                    url: $(e).attr("action"),
                    type: "POST",
                    data: $(e).serialize()
                }).done(function () {
                    $(".m-alert").addClass("m--hide");

                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    window.location.href = `/admin/colegios`.proto().parseURL();
                }).fail(function (error) {
                    if (error.responseText !== null && error.responseText !== "") $("#alert-text").html(error.responseText);
                    else $("#alert-text").html(_app.constants.ajax.message.error);

                    $("#alert").removeClass("m--hide").show();
                    mApp.unblock("#school-form");
                }).always(function () {
                });
            }
        })
    };

    var select = {
        init: function () {
            this.districts.init();
            this.provinces.init();
            this.departments.init();

            $("#IsSchooled").select2();
            $("#Type").select2();
        },
        departments: {
            init: function () {
                $.ajax({
                    url: ("/departamentos/get").proto().parseURL()
                }).done(function (result) {
                    $("#department-select").select2({
                        data: result.items,
                        minimumResultsForSearch: 10
                    });

                    $("#department-select").val($("#departmentId").val());
                    $("#department-select").trigger("change");
                    select.provinces.init($("#departmentId").val());

                    $("#department-select").on("change", function () {
                        var departmentId = $("#department-select").val();
                        select.provinces.load(departmentId);
                    });
                });
            }
        },
        provinces: {
            init: function (departmentId) {
                $.ajax({
                    url: `/departamentos/${departmentId}/provincias/get`.proto().parseURL()
                }).done(function (data) {
                    $("#province-select").select2({
                        placeholder: "Seleccione una provincia",
                        data: data.items,
                        minimumResultsForSearch: 10,
                        disabled: false
                    });

                    $("#province-select").val($("#provinceId").val());
                    $("#province-select").trigger("change");
                    select.districts.init($("#departmentId").val(), $("#provinceId").val());

                    $("#province-select").on("change", function () {
                        var departmentId = $("#department-select").val();
                        var provinceId = $("#province-select").val();
                        select.districts.load(departmentId, provinceId);
                    });
                });
            },
            load: function (departmentId) {
                $.ajax({
                    url: `/departamentos/${departmentId}/provincias/get`.proto().parseURL()
                }).done(function (data) {
                    $("#province-select").empty();
                    $("#province-select").select2({
                        placeholder: "Seleccione una provincia",
                        data: data.items,
                        minimumResultsForSearch: 10,
                        disabled: false
                    });
                    $("#province-select").trigger("change");
                });
            }
        },
        districts: {
            init: function (departmentId, provinceId) {
                $.ajax({
                    url: `/departamentos/${departmentId}/provincias/${provinceId}/distritos/get`.proto().parseURL()
                }).done(function (data) {
                    $("#district-select").select2({
                        placeholder: "Seleccione un distrito",
                        data: data.items,
                        minimumResultsForSearch: 10,
                        disabled: false
                    });

                    $("#district-select").val($("#districtId").val());
                    $("#district-select").trigger("change");
                });
            },
            load: function (departmentId, provinceId) {
                $.ajax({
                    url: `/departamentos/${departmentId}/provincias/${provinceId}/distritos/get`.proto().parseURL()
                }).done(function (data) {
                    $("#district-select").empty();
                    $("#district-select").select2({
                        placeholder: "Seleccione un distrito",
                        data: data.items,
                        minimumResultsForSearch: 10,
                        disabled: false
                    });
                });
            }
        }
    };

    return {
        init: function () {
            select.init();
        }
    };
}();

$(function () {
    InitApp.init();
});