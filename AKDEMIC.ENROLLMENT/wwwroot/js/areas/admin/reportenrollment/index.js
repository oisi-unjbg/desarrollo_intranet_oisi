var Reports = function () {
    var datatable = {
        reports: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/admin/reporte_matriculados/getReport".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.termId = $("#term_select").val();
                        data.campusId = $("#campus_select").val();
                        data.onlyWithStudents = $("#onlyWithStudents").is(":checked");
                    }
                },
                orderable: [],
                columns: [
                    {
                        data: "faculty",
                        title: "Facultad",
                        orderable: false
                    },
                    {
                        data: "career",
                        title: "Escuela Profesional",
                        orderable: false
                    },
                    {
                        data: "total",
                        title: "Total",
                        orderable: false
                    }
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            }
        },
        init: function () {
            this.reports.init();
        }
    };


    var events = {
        getTotalStudents: function() {
            $.ajax({
                url: `/admin/reporte_matriculados/get-total-matriculados?termId=${$("#term_select").val()}&campusId=${$("#campus_select").val()}`,
                type: "GET"
            })
                .done(function (e) {
                    $(".total_enrollment_text").removeClass("d-none");
                    $("#total_enrollment").text(e);
                })
        },
        init: function () {
            $('.btn-detailReport').on('click', function () {
                var $btn = $(this);
                $btn.addLoader();
                $.fileDownload(`/admin/reporte_matriculados/reporteDetallado?termId=${$("#term_select").val()}&campusId=${$("#campus_select").val()}`.proto().parseURL(), {
                    httpMethod: 'GET', successCallback: function (url) {
                        $btn.removeLoader();
                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                    }
                });
            });

            $('.btn-generalReport').on('click', function () {
                var $btn = $(this);
                var withStudents = $("#onlyWithStudents").is(":checked");
                $btn.addLoader();
                $.fileDownload(`/admin/reporte_matriculados/reporteGeneral?onlyWithStudents=${withStudents}&termId=${$("#term_select").val()}&campusId=${$("#campus_select").val()}`.proto().parseURL(), {
                    httpMethod: 'GET', successCallback: function (url) {
                        $btn.removeLoader();
                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                    }
                });
            });

            $("#onlyWithStudents").on("change", function () {
                datatable.reports.reload();
            });

            this.getTotalStudents();

        }
    };

    var select2 = {
        init: function () {
            this.terms.init();
            this.campus.init();
        },
        terms: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/periodos/get`.proto().parseURL()
                }).done(function (result) {
                    $("#term_select").select2({
                        data: result.items
                    });
                    if (result.selected !== null) {
                        $("#term_select").val(result.selected).trigger('change', [true]);
                    }
                });
            },
            events: function () {
                $("#term_select").on('change', function (e, state) {
                    if (typeof state != 'undefined' && state) {
                        return false;
                    }
                    datatable.reports.reload();
                    events.getTotalStudents();
                });
            }
        },
        campus: {
            init: function () {
                $.ajax({
                    url: ("/sedes/get").proto().parseURL()
                }).done(function (data) {
                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $("#campus_select").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    select2.campus.events();
                });
            },
            events: function () {
                $("#campus_select").on("change", function () {
                    datatable.reports.reload();
                    events.getTotalStudents();
                });
            }
        },
    };


    return {
        init: function () {
            select2.init();
            datatable.init();
            events.init();
        }
    };
}();


$(function () {
    Reports.init();
});

