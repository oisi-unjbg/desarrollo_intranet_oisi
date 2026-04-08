var report = function(){
    var select2 = {
        users: {
            load: function () {
                $("#users_select2").select2({
                    ajax: {
                        url: "/usuarios/get",
                        dataType: 'json',
                        delay: 250
                    },
                    placeholder: 'Buscar usuario...'
                });
            },
            init: function () {
                this.load();
            }
        },
        init: function () {
            this.users.init();
        }
    };

    var form = {
        object: $("#report"),
        validate: function () {
            form.object.validate();
        },
        init: function () {
            form.validate();
        }
    };

    var events = {
        filterByUser: function() {
            $("#filter_by_user").on("change", function () {
                if ($(this).prop("checked")) {
                    $("#users_select2").attr("disabled", false);
                } else {
                    $("#users_select2").val(null).trigger("change");
                    $("#users_select2").attr("disabled", true);
                }
            });
        },
        init: function () {
            this.filterByUser();
        }
    };

    var datetime = {
        init: function () {
            $(".input-datepicker").datepicker({
                endDate: '+0d',
                clearBtn: false,
                orientation: "bottom",
                format: _app.constants.formats.datetimepicker
            });
        }
    };

    return {
        init: function () {
            select2.init();
            events.init();
            form.init();
            datetime.init();
        }
    };
}();

$(() => {
    report.init();
});