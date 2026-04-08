var index = function () {

    var datatable = {
        course: {
            object: null,
            options: {
                ajax: {
                    url: '/profesor/cursos/get-courses-datatable',
                    data: function (data) {
                        data.termId = $("#select_term").val();
                    }
                },
                columns: [
                    {
                        data: 'code',
                        title : 'Código'
                    },
                    {
                        data: 'name',
                        title : 'Nombre'
                    },
                    {
                        data: null,
                        title: 'Opciones',
                        render: function (row) {
                            var tpm = "";
                            tpm += `<a href="/profesor/cursos/${row.courseId}/periodo/${row.termId}/configuracion" class="btn btn-primary btn-sm m-btn  m-btn m-btn--icon"><span><i class="la la-cogs"></i><span>Actividades</span></span></a> `;
                            tpm += `<a href="/profesor/cursos/${row.courseId}/periodo/${row.termId}/evaluaciones" class="btn btn-primary btn-sm m-btn  m-btn m-btn--icon"><span><i class="la la-edit"></i><span>Evaluaciones</span></span></a> `;

                            if (row.syllabusUrl) {
                                tpm += `<a target="_blank" href="/file/${row.syllabusUrl}" class="btn btn-info btn-sm m-btn  m-btn m-btn--icon"><span><i class="la la-download"></i><span>Descagar Silabo</span></span></a>`;
                            }

                            return tpm;
                        }
                    }
                ]
            },
            reload: function () {
                if (datatable.course.object == null) {
                    datatable.course.object = $("#courses_datatable").DataTable(datatable.course.options);
                } else {
                    datatable.course.object.ajax.reload();
                }
            }
        },
        init: function () {

        }
    }

    var select = {
        term: {
            load: function () {
                $.ajax({
                    url: `/periodos/get`,
                    type: "GET"
                })
                    .done(function (e) {
                        $("#select_term").select2({
                            data: e.items,
                            placeholder: "Seleccionar periodo"
                        });

                        $("#select_term").on("change", function () {
                            datatable.course.reload();
                        })

                        $("#select_term").val(e.selected).trigger("change");
                    })
            },
            init: function () {
                select.term.load();
            }
        },
        init: function () {
            select.term.init();
        }
    }

    return {
        init: function () {
            select.init();
        }
    }
}();

$(() => {
    index.init();
});