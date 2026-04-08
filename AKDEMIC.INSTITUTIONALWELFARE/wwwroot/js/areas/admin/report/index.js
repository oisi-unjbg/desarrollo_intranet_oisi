var report = function () {    
    var datatable = {
        object: null,
        options: getSimpleDataTableConfiguration({
            url: `/admin/reporte_asistencia/get`,
            data: function (data) {
                data.cid = $("#select_career").val();
                data.fid = $("#select_faculties").val();
                data.search = $("#search").val();
            },
            pageLength: 10,
            orderable: [],
            columns: [
                {
                    data: 'paternalSurname',
                    title: 'Apellido Paterno',
                },
                {
                    data: 'maternalSurname',
                    title: 'Apellido Materno',
                },
                {
                    data: 'names',
                    title: 'Nombres',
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
                    data: 'phoneNumber',
                    title: 'Teléfono',
                },
                {
                    data: null,
                    title: "Opciones",
                    render: function (row) {
                        return `<button data-id="${row.id}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-detail" <span><i class="la la-eye"> </i> </span>Ver Reporte </span></span></button>`;
                    }
                }]
        }),
        reloadTable: function () {
            if (datatable.object === null) {
                datatable.init();
            } else {
                datatable.object.ajax.reload();
            }
        },
        events: {
            onDetails: function () {
                $("#datatable_report").on('click', '.btn-detail', function () {
                    var sid = $(this).data("id");
                    location.href = `/admin/reporte_asistencia/${sid}`.proto().parseURL();
                });
            },
            search: function () {
                var timing = 0;
                $("#search").keyup(function () {
                    clearTimeout(timing);
                    timing = setTimeout(function () {
                        datatable.reloadTable();
                    }, 500);
                });
            },
            init: function () {
                this.onDetails();
                this.search();
            }
        },
        init: function () {
            datatable.events.init();
            datatable.object = $("#datatable_report").DataTable(datatable.options);
        }
    };
    
    var loadFacultiesSelect = function () {
        $.ajax({
            url: `/admin/reporte_asistencia/getfaculties`.proto().parseURL()
        }).done(function (data) {
            $("#select_faculties").select2({
                data: data.items
            }).trigger("change");            
        });
    }

    var loadCareerSelect = function () {
        $("#select_faculties").on('change', function () {
            var fid = $("#select_faculties").val();
            $.ajax({
                url: `/admin/reporte_asistencia/getcareers/${fid}`.proto().parseURL()
            }).done(function (data) {
                $("#select_career").empty();
                $("#select_career").select2({
                    data: data.items,                    
                    placeholder: "Carrera"
                }).trigger("change");
            });
        });
        $("#select_career").on('change', function () {
            datatable.reloadTable();
        });
    }

    var getReportDetail = function () {
        $(".m-datatable").on('click', '.btn-detail', function () {
            var sid = $(this).data("id");
            location.href = `/admin/reporte_asistencia/${sid}`.proto().parseURL();
        });
    }

    return {
        load: function () {
            loadFacultiesSelect();
            loadCareerSelect();
        }
    }
}();

$(function () {
    report.load();    
})