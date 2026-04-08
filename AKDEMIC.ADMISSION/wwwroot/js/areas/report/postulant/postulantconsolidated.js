var index = function () {

    var events = {
        generateExcel: function () {
            $("#btn-generate").on("click", function () {
                var applicationTermId = $("#select_applicationterm").val();
                var admissionType = $("#select_admissiontype").val();

                if (applicationTermId === null || applicationTermId === "" || applicationTermId === _app.constants.guid.empty) {
                    toastr.error("Es necesario seleccionar el periodo de admisión", "Error");
                    return;
                }

                if (admissionType === null || admissionType === "" || admissionType === _app.constants.guid.empty) {
                    toastr.error("Es necesario seleccionar la modalidad de admisión", "Error");
                    return;
                }

                var url = `/reporte/postulantes/exportar-consolidado-excel?applicationTermId=${applicationTermId}&admissionTypeId=${admissionType}`;
                window.open(url, "_blank");

            });
        },
        init: function () {
            this.generateExcel();
        }
    };
    var select2 = {
        init: function () {
            this.applicationterms.init();
            this.modalities.init();
        },
        applicationterms: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: "/periodos-admision/get".proto().parseURL()
                }).done(function (data) {
                    $("#select_applicationterm").select2({
                        data: data.items
                    });

                });
            },
            events: function () {
                $("#select_applicationterm").on("change", function () {
                    var applicationTermId = $(this).val();
                    select2.modalities.load(applicationTermId);
                });
            }
        },
        modalities: {
            init: function () {
                $("#select_admissiontype").select2();
            },
            clear: function () {
                $("#select_admissiontype").empty();
                $("#select_admissiontype").html(`<option value="0" selected disabled>Seleccione una modalidad de admisión</option>`);
            },
            load: function (id) {
                this.clear();
                $.ajax({
                    url: `/periodo-admision/${id}/modalidades/get`,
                    type: "GET"
                })
                .done(function (e) {
                    $("#select_admissiontype").select2({
                        data: e.items
                    });
                })
            }
        }
    };
    return {
        init: function () {
            select2.init();
            events.init();
        }
    }
}();

$(() => {
    index.init();
});