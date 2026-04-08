var InitApp = function () {
    var page = {
        load: function (id) {
            $.ajax({
                url: ("/reporte/indicador-postulantes-contratados/get-data").proto().parseURL(),
                type: "GET",
                data: {
                    companyId: id
                },
                success: function (result) {
                    console.log(id);
                    if (id == undefined) {
                        $("#general").text("General: " + result + "%");
                        $("progress").val(result);
                    } else {
                        $("#company label").text($("#companies option:selected").text() + ": " + result + "%");
                        $("#company progress").val(result);
                        $("#company").show();
                    }
                },
                error: function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                },
            });
        },
        init: function () {
            this.load();
        }
    };

    var select = {
        init: function () {
            this.companies.init();
        },
        companies: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: "/empresas/get".proto().parseURL()
                }).then(function (data) {
                    $("#companies").select2({
                        allowClear: true,
                        placeholder: "Seleccione una empresa",
                        data: data.items,
                        minimumResultsForSearch: -1
                    });
                });
            },
            events: function () {
                $("#companies").on("change", function (e) {
                    var id = $(this).val();
                    page.load(id);
                });
            }
        }

    };
    return {
        init: function () {
            page.init();
            select.init();
        }
    }
}();

$(function () {
    InitApp.init();
})

