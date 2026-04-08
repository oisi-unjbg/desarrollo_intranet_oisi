var reportCourse = function () {
    var datatable = {
        object: null,
        options: getSimpleDataTableConfiguration({
            url: `/admin/reporte_asistencia_curso/curso/periodo`.proto().parseURL(),
            data: function (data) {
                data.pid = $("#select_terms").val();
                data.cid = $("#select_courses").val();
                data.search = $("#search").val();
            },
            pageLength: 10,
            orderable: [],
            columns: [
                {
                    data: 'code',
                    title: 'Código'
                },
                {
                    data: 'name',
                    title: 'Nombre'
                },
                {
                    data: null,
                    title: "Opciones",
                    render: function (row) {
                        return `<button data-id="${row.idcourseterm}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-detail"<span><i class="la la-eye"> </i> </span>Ver Detalle </span></span></button>`;
                    }
                }
            ]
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
                $("#report-datatable").on('click', '.btn-detail', function () {
                    var ctid = $(this).data("id");
                    location.href = `/admin/reporte_asistencia_curso/reporte_curso_vista/${ctid}`.proto().parseURL();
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
                this.search();
                this.onDetails();
            }
        },
        init: function () {
            datatable.events.init();
            datatable.object = $("#report-datatable").DataTable(datatable.options);
        }
    };
    
    var loadCoursesSelect = function () {
        var pid = $("#select_terms").val();
        $.ajax({
            url: `/admin/reporte_asistencia_curso/cursos/periodo/${pid}`.proto().parseURL()
        }).done(function (data) {
            $("#select_courses").empty();
            $("#select_courses").select2({
                data: data,                
                placeholder: "Cursos"
            }).trigger("change");
        });
        $("#select_courses").on('change', function () {
            datatable.reloadTable();            
        });
    }    

    var loadTermsSelect = function () {
        $.ajax({
            url: `/periodos/get`.proto().parseURL()
        }).done(function (data) {
            $("#select_terms").select2({
                data: data.items
            }).val(data.selected).trigger('change');            
            });
        $("#select_terms").on('change', function () {
            loadCoursesSelect();            
        });
    }  
    
    return {
        load: function () {
            loadTermsSelect();                        
        }
    }
}();

$(function () {
    reportCourse.load();    
})