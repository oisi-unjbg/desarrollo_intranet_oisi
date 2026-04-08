var index = function () {

    var events = {
        onSearch: function () {
            $("#btn_search").on("click", function () {

                var termsId = $("#term-select").val();

                if (termsId == null || termsId == "" || termsId.length <= 0) {
                    toastr.info("Debe seleccionar por lo menos un periodo académico", "Información");
                    return;
                }

                $("#btn_search").addLoader();

                mApp.block("#container_table", {
                    message: "Cargando registros..."
                });

                $.ajax({
                    url: `/admin/rendimiento-docente/get-datatable`,
                    type: "GET",
                    dataType: "html",
                    data: {
                        academicDeparmentId: $("#academic-department-select").val(),
                        terms: JSON.stringify(termsId),
                        search: $("#search").val()
                    }
                })
                    .done(function (e) {
                        $("#container_table").html(e);
                    })
                    .always(function (e) {
                        mApp.unblock("#container_table");
                        $("#btn_search").removeLoader   ();
                    });

            })
        },
        onExcel: function () {
            $("#container_table").on("click", ".btn-export-excel", function () {
                var termsId = $("#term-select").val();
                var academicDeparmetnId = $("#academic-department-select").val();
                var url = `/admin/rendimiento-docente/get-excel?academicDeparmentId=${academicDeparmetnId}&terms=${JSON.stringify(termsId)}`
                window.open(url, "_blank");
            })
        },
        init: function () {
            this.onSearch();
            this.onExcel();
        }
    }

    var select = {
        academicDeparment: {
            load: function () {
                $.ajax({
                    url: "/get-departamentos-academicos/v2",
                    type: "GEt"
                })
                    .done(function (e) {
                        $("#academic-department-select").select2({
                            placeholder: "Seleccionar departamento académico",
                            data: e
                        })
                    })
            },
            init: function () {
                select.academicDeparment.load();
            }
        },
        term: {
            load: function () {
                select.term.events.init();

                $.ajax({
                    url: "/get-periodos-evaluacion-rendimiento-docente",
                    type: "GET"
                })
                    .done(function (e) {
                        $(".term-select").select2({
                            placeholder: "Seleccionar periodo",
                            data: e.termsToSelect
                        }).val(null).trigger("change");

                        termsOrdered = e.termToTable;
                    })
            },
            events: {
                onChange: function () {
                    $('#term-select').on('select2:select', function (evt) {
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                select.term.load();
            }
        },
        init: function () {
            select.term.init();
            select.academicDeparment.init();
        }
    }

    return {
        init: function () {
            select.init();
            events.init();
        }
    }
}();

$(() => {
    index.init();
});