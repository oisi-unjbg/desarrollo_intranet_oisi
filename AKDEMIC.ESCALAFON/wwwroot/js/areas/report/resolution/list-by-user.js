
var resolutionUsers = function () {
    
    var baseUrl = "/reportes/resoluciones";

    var private = {
        objects: {}
    };

    var options = getDataTableConfiguration({
        url: `${baseUrl}/usuarios`,
        data: function (data) {
            data.search = $("#search-resolution-users").val();
            data.dedicationId = $("#Dedication").val();
            data.conditionId = $("#LaborCondition").val();
        },
        orderable: [5],
        columns: [
            { data: "userName" },
            { data: "paternalSurname" },
            { data: "maternalSurname" },
            { data: "name" },
            { data: "dni" },
            { data: "roles" },
            { data: "quantity" }
        ]
    });

    var inputs = {
        init: function () {
            $("#search-resolution-users").doneTyping(function () {
                private.objects["tbl-resolution-users"].draw();
            });
        }
    };

    var events = {
        init: function() {
            $("#btn-download-resolution-users").click(function () {
                var $btn = $(this);
                $btn.addLoader();
                $.fileDownload("/reportes/resoluciones/usuarios/reporte".proto().parseURL(), {
                    httpMethod: "GET",
                    data: {
                        search: $("#search-resolution-users").val()
                    },
                    successCallback: function() {
                        $btn.removeLoader();
                        showToastrSuccess();
                    },
                    failCallback: function() {
                        showToastrFail();
                    }
                });
            });
        }
    };
    
    var datatable = {
        init: function () {
            private.objects["tbl-resolution-users"] = $("#tbl-resolution-users").DataTable(options);
        }
    };

    var select2 = {
        init: function () {
            this.dedication.init();
            this.condition.init();
        },
        dedication: {
            init: function () {
                $("#Dedication").select2();
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/dedicacion/get`.proto().parseURL()
                }).then(function (data) {
                    $("#Dedication").select2({
                        data: data
                    });
                });
            },
            events: function () {
                $("#Dedication").on("change", function () {
                    private.objects["tbl-resolution-users"].draw();
                });
            }
        },
        condition: {
            init: function () {
                $("#LaborCondition").select2();
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/condiciones-laborales/get`.proto().parseURL()
                }).then(function (data) {
                    $("#LaborCondition").select2({
                        data: data
                    });
                });
            },
            events: function () {
                $("#LaborCondition").on("change", function () {
                    private.objects["tbl-resolution-users"].draw();
                });
            }
        }
    }

    return {
        init: function () {
            select2.init();
            datatable.init();
            events.init();
            inputs.init();
        }
    };

}();

$(function () {
    resolutionUsers.init();
});
