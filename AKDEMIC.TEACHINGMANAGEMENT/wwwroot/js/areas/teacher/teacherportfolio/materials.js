var index = function () {

    var CurrentSectionId = null;

    var select = {
        term: {
            load: function () {
                $.ajax({
                    url: `/periodos-portafolio/get`,
                    type: "GET"
                })
                    .done(function (e) {
                        $("#select_term").select2({
                            data: e.items,
                            placeholder: "Seleccionar periodo académico"
                        });


                        $("#select_term").on("change", function () {
                            datatable.sections.reload();
                        })

                        if (e.selected != null) {
                            $("#select_term").val(e.selected).trigger("change");
                        }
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

    var datatable = {
        sections: {
            object: null,
            options: {
                ajax: {
                    url: `/docente/portafolio/materiales/secciones/get-datatable`,
                    type: "GET",
                    data: function (data) {
                        data.teacherId = $("#TeacherId").val();
                        data.termId = $("#select_term").val();
                    }
                },
                columns: [
                    {
                        data: "course",
                        title: "Curso",
                        orderable: false
                    },
                    {
                        data: "section",
                        title: "Sección",
                        orderable: false
                    },
                    {
                        data: "isPrincipal",
                        title: "¿Docente Principal?",
                        orderable: false,
                        render: function (row) {
                            if (row) {
                                return `Sí`;
                            }
                            else {
                                return `No`;
                            }
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (row) {
                            var tpm = "";
                            tpm += `<a href="/docente/portafolio/materiales/secciones/${row.sectionId}/detalles" class="btn btn-primary btn-sm m-btn  m-btn m-btn--icon"><span><i class="la la-eye"></i><span>Detalle</span></span></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            reload: function () {

                if (datatable.sections.object == null) {
                    datatable.sections.object = $("#sections_datatable").DataTable(datatable.sections.options);
                } else {
                    datatable.sections.object.ajax.reload();
                }
            },
            init: function () {

            }
        },
        init: function () {
            datatable.sections.init();
        }
    }

    return {
        init: function () {
            datatable.init();
            select.init();
        }
    }
}();

$(() => {
    index.init();
});