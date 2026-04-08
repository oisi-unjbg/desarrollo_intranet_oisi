var InitApp = function () {
    var datatable = {
        reports: {
            object: null,
            options: {
                serverSide: false,
                ajax: {
                    url: `/admin/reporte_matriculados/plan-de-estudio/get`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.careerId = $("#career_select").val();
                        data.termId = $("#term_select").val();
                        data.curriculums = JSON.stringify($("#curriculum_select").val());
                    }
                },
                columns: [
                    {
                        title: "Plan de Estudio",
                        data: "curriculum"
                    },
                    {
                        title: "01",
                        data: "one"
                    },
                    {
                        title: "02",
                        data: "two"
                    },
                    {
                        title: "03",
                        data: "three"
                    },
                    {
                        title: "04",
                        data: "four"
                    },
                    {
                        title: "05",
                        data: "five"
                    },
                    {
                        title: "06",
                        data: "six"
                    },
                    {
                        title: "07",
                        data: "seven"
                    },
                    {
                        title: "08",
                        data: "eight"
                    },
                    {
                        title: "09",
                        data: "nine"
                    },
                    {
                        title: "10",
                        data: "ten"
                    },
                    {
                        title: "11",
                        data: "eleven"
                    },
                    {
                        title: "12",
                        data: "twelve"
                    },
                    {
                        title: "13",
                        data: "thirteen"
                    },
                    {
                        title: "14",
                        data: "fourteen"
                    },
                    {
                        title: "15",
                        data: "fifteen"
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    'excel',
                    {
                        text: 'Pdf',
                        action: function () {
                            $.fileDownload(`/admin/reporte_matriculados/plan-de-estudio/reporte-pdf`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        termId: $("#term_select").val(),
                                        curriculums: JSON.stringify($("#curriculum_select").val())
                                    },
                                    successCallback: function () {
                                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                    }
                                }
                            ).done(function () {
                                console.log("entro");
                            })
                                .fail(function () { alert('Ocurrió un problema con la descarga'); })
                                .always(function () {
                                    console.log("always");
                                });
                        }
                    }
                ]
            },
            reload: function () {
                datatable.reports.object.ajax.reload();
            },
            init: function () {
                if (datatable.reports.object == null) {
                    datatable.reports.object = $("#data-table").DataTable(datatable.reports.options);
                } else {
                    datatable.reports.reload();
                }
            }
        },
        init: function () {
            datatable.reports.init();
        }
    };
    var select2 = {
        init: function () {
            this.terms.init();
            this.curriculums.init();
            this.careers.init();
        },
        terms: {
            init: function () {
                select2.terms.events();
                select2.terms.load();
            },
            load: function () {
                $.ajax({
                    url: `/periodos/get`.proto().parseURL()
                }).done(function (result) {
                    console.log(result);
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
                });
            }
        },
        careers: {
            init: function () {
                select2.careers.events();
                select2.careers.load();
            },
            load: function () {
                $.ajax({
                    url: `/carreras/get`.proto().parseURL()
                }).done(function (result) {
                    $("#career_select").select2({
                        data: result.items
                    });
                });
            },
            events: function () {
                $("#career_select").on('change', function (e, state) {
                    if (typeof state != 'undefined' && state) {
                        return false;
                    }
                    $("#curriculum_select").prop('disabled', false);
                    select2.curriculums.load();
                });
            }
        },
        curriculums: {
            init: function () {
                select2.curriculums.load();
                $("#curriculum_select").empty();
            },
            load: function () {
                $("#curriculum_select").empty();
                $.ajax({
                    url: `/carreras/${$("#career_select").val()}/planes-estudio/get`.proto().parseURL()
                }).done(function (result) {
                    $("#curriculum_select").select2({
                        data: result.items
                    });
                });
            }
        },

    };
    var events = {
        init: function () {
            $("#btn-apply").on('click', function () {
                var termId = $("#term_select").val();
                var careerId = $("#career_select").val();
                var curriculums = $("#curriculum_select").val();
                if (termId == null || careerId == null || curriculums.length <= 0) {
                    toastr.error("Todos los campos son obligatorios", _app.constants.toastr.title.error);
                    return;
                } else {
                    datatable.init();
                }
            });
        }
    };
    return {
        init: function () {
            events.init();
            select2.init();
        }
    }
}();

$(function () {
    InitApp.init();
})