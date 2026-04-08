var InitApp = function () {
    var datatable = {
        reports: {
            object: null,
            options: {
                dom: "<'top'i>rt<'bottom'lp><'clear'>",
                language: {
                    "sProcessing": "<div class='m-blockui' style='display: inline; background: none; box-shadow: none;'><span>Cargando...</span><span><div class='m-loader  m-loader--brand m-loader--lg'></div></span></div>",
                    "sLengthMenu": "Mostrar _MENU_ registros",
                    "sZeroRecords": "No se encontraron resultados",
                    "sEmptyTable": "Ningún dato disponible en esta tabla",
                    "sInfo": "Mostrando _START_ - _END_ de _TOTAL_ registros",
                    "sInfoEmpty": "Mostrando 0 - 0 de 0 registros",
                    "sInfoFiltered": "(filtrado de _MAX_ registros)",
                    "sInfoPostFix": "",
                    "sSearch": "Buscar:",
                    "sUrl": "",
                    "sInfoThousands": ",",
                    "sLoadingRecords": "Cargando...",
                    "oPaginate": {
                        "sFirst": "<i class='la la-angle-double-left'></i>",
                        "sLast": "<i class='la la-angle-double-right'></i>",
                        "sNext": "<i class='la la-angle-right'></i>",
                        "sPrevious": "<i class='la la-angle-left'></i>"
                    },
                    "oAria": {
                        "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                        "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                    }
                },
                lengthMenu: [10, 25, 50],
                lengthChange: false,
                orderMulti: false,
                pagingType: "full_numbers",
                processing: true,
                responsive: true,
                serverSide: false,
                info: false,
                order: [],
                searching: false,
                ordering: false,
                filter: false,
                pageLength: 20,
                paging: true,
                //drawCallback: function (settings) {
                //    var api = this.api();
                //    var rows = api.rows({ page: 'current' }).nodes();
                //    var last = null;

                //    api.column(1, { page: 'current' }).data().each(function (group, i) {
                //        if (last !== group) {
                //            $(rows).eq(i).before(
                //                '<tr class="group"><td colspan="12" style="text-align:left">' + group + '</td></tr>'
                //            );

                //            last = group;
                //        }
                //    });
                //},
                //columnDefs: [
                //    {
                //        visible: false,
                //        targets: 1
                //    }
                //],
            },
            init: function () {
                $("#btn-apply").addLoader();
                $.ajax({
                    url: `/admin/reporte_matriculados/grupos/get`.proto().parseURL(),
                    data: {
                        careerId: $("#career_select").val(),
                        termId: $("#term_select").val(),
                        curriculums: JSON.stringify($("#curriculum_select").val())
                    }
                }).done(function (result) {
                    $("#btn-apply").removeLoader();
                    $("#div-datatable").html(result);
                    $("#data-table").DataTable(datatable.reports.options);
                });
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
                    })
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
                var curriculums = JSON.stringify($("#curriculum_select").val());
                if (termId == null || careerId == null || curriculums.length <= 0) {
                    toastr.error("Todos los campos son obligatorios", _app.constants.toastr.title.error);
                    return;
                } else {
                        datatable.init();
                }
            });
            $(".report").on('click', function () {
                var termId = $("#term_select").val();
                var careerId = $("#career_select").val();
                var curriculums = $("#curriculum_select").val();
                if (termId != null && careerId != null && curriculums.length <= 0) {
                    $(this).addLoader();
                    var url = "/admin/reporte_matriculados/grupos/get/pdf?termId=" + termId + "&careerId=" + careerId + "&curriculums=" + curriculums;

                    window.open((url).proto().parseURL(), "_blank");
                    $(this).removeLoader();
                } else {
                    toastr.error("Todos los campos son obligatorios", _app.constants.toastr.title.error);
                }
            });

            $("#print_excel").on("click", function () {
                var termId = $("#term_select").val();
                var careerId = $("#career_select").val();
                var curriculums = JSON.stringify($("#curriculum_select").val());
                if (termId != null && careerId != null && curriculums.length >= 0) {
                    $(this).addLoader();
                    var url = "/admin/reporte_matriculados/grupos/get/excel?termId=" + termId + "&careerId=" + careerId + "&curriculums=" + curriculums;

                    window.open((url).proto().parseURL(), "_blank");
                    $(this).removeLoader();
                } else {
                    toastr.error("Todos los campos son obligatorios", _app.constants.toastr.title.error);
                }
            })

            $("#print_pdf").on("click", function () {
                var termId = $("#term_select").val();
                var careerId = $("#career_select").val();
                var curriculums = JSON.stringify($("#curriculum_select").val());
                if (termId != null && careerId != null && curriculums.length >= 0) {
                    $(this).addLoader();
                    var url = "/admin/reporte_matriculados/grupos/get/pdf?termId=" + termId + "&careerId=" + careerId + "&curriculums=" + curriculums;

                    window.open((url).proto().parseURL(), "_blank");
                    $(this).removeLoader();
                } else {
                    toastr.error("Todos los campos son obligatorios", _app.constants.toastr.title.error);
                }
            })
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