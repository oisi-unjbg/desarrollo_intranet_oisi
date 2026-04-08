var TeacherTable = function () {
    var datatable;

    var options = {
        ajax: {
            url: `/admin/reportes/asistencia-dia/get`,
            type: "GET",
            data: function (data) {
                data.term = $("#term_select2").val();
                data.academicDepartmentId = $("#academic_department_select").val();
                data.searchValue = $("#search").val();
            }
        },
        columns: [
            {
                data: 'fullname',
                title: 'Nombre Completo',
            },
            {
                data: 'userName',
                title: 'Usuario',
            },
            {
                data: 'email',
                title: 'Correo electrónico',
            },
            {
                data: 'condition',
                title: 'Condición',
            },
            {
                data: 'dedication',
                title: 'Dedicación',
            },
            {
                data: 'hours',
                title: 'Horas por semana',
            },
            {
                data: null,
                title: 'Opciones',
                sortable: false,
                filterable: false,
                render: function (row) {
                    return '<button data-id="' + row.id + '" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit" title="Avance"><span><i class="la la-list"></i><span>Avance</span></span></button>'
                }
            }
        ]
    };

    var reloadDatatable = function () {
        if (datatable != null) {
            datatable.ajax.reload();
        } else {
            datatable = $("#ajax_data").DataTable(options);
        }
    };


    var select2 = {
        init: function () {
            this.academicDepartment.init();
        },
        academicDepartment: {
            init: function () {
                select2.academicDepartment.load();
            },
            load: function () {
                $.ajax({
                    url: `/get-departamentos-academicos/v2`.proto().parseURL()
                }).done(function (result) {
                    $("#academic_department_select").select2({
                        placeholder: "Todas",
                        data: result
                    });

                    select2.academicDepartment.events();
                });
            },
            clean: function () {
                $('#academic_department_select').val(_app.constants.guid.empty).trigger("change");
            },
            events: function () {
                $("#academic_department_select").on("change", function () {
                    reloadDatatable();
                });
            }
        }
    };

    var events = {
        edit: function () {
            //$(".m-datatable").on('click', '.btn-edit', function () {
            //    var teacherId = $(this).data('id');
            //    var url = "/admin/reportes/asistencia-dia/pdf?teacherId=" + teacherId + "&term=" + $(".select2-terms").val() + "&career=" + $("#careers").val();

            //    if ($("#StartDate").val() != "" && $("#EndDate").val() != "" )
            //        url += "&startdate=" + $("#StartDate").val() + "&enddate=" + $("#EndDate").val();
            //    else {
            //        toastr.error("Seleccione un Rango de Fechas", _app.constants.toastr.title.error);
            //        return;
            //    }
            //    window.open((url).proto().parseURL(), "_blank");
            //});
        },
        init: function () {
            $("#ajax_data").on('click', '.btn-edit', function () {
                var teacherId = $(this).data('id');
                var url = "/admin/reportes/asistencia-dia/pdf?teacherId=" + teacherId + "&term=" + $(".select2-terms").val() + "&career=" + $("#careers").val();

                if ($("#StartDate").val() != "" && $("#EndDate").val() != "")
                    url += "&startdate=" + $("#StartDate").val() + "&enddate=" + $("#EndDate").val();
                else {
                    toastr.error("Seleccione un Rango de Fechas", _app.constants.toastr.title.error);
                    return;
                }
                window.open((url).proto().parseURL(), "_blank");
            });
            $(".report").on('click', function () {
                var url = "/admin/reportes/asistencia-dia/pdf?term=" + $(".select2-terms").val() + "&academicDepartmentId=" + $("#academic_department_select").val();

                if ($("#StartDate").val() != "" && $("#EndDate").val() != "")
                    url += "&startdate=" + $("#StartDate").val() + "&enddate=" + $("#EndDate").val();
                else {
                    toastr.error("Seleccione un Rango de Fechas", _app.constants.toastr.title.error);
                    return;
                }
                window.open((url).proto().parseURL(), "_blank");
            });
            //$(".report2").on('click', function () {
            //    window.open(`/admin/respuestas/asistencia-dia/report3/${$("#careers").val()}`.proto().parseURL(), "_blank");
            //});
            $("#StartDate").datepicker({
                clearBtn: false,
                setDate: new Date(),
                orientation: "bottom",
                format: _app.constants.formats.datetimepicker
            });
            $("#EndDate").datepicker({
                clearBtn: false,
                setDate: new Date(),
                orientation: "bottom",
                format: _app.constants.formats.datetimepicker
            });
            $.ajax({
                url: "/periodos/get".proto().parseURL()
            }).done(function (result) {
                $(".select2-terms").select2({
                    data: result.items,
                    minimumResultsForSearch: -1
                }).on("change", function () {
                    reloadDatatable();

                });
                if (result.selected) {
                    $(".select2-terms").val(result.selected);
                }
                $(".select2-terms").trigger("change");
            });

            $("#search").doneTyping(function () {
                reloadDatatable();
            })
        }
    };

    return {
        init: function () {
            //datatable = $(".m-datatable").mDatatable(options);
            select2.init();
            events.init();
        }
    };
}();

$(function () {
    TeacherTable.init();
});