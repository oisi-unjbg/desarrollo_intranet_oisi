var initDatatable = function () {

    var datatable = {
        object: null,
        options: {
            data: {
                source: {
                    read: {
                        method: "GET",
                        url: null
                    }
                }
            },
            columns: [
                {
                    field: "course",
                    title: "Curso"
                },
                {
                    field: "section",
                    title: "Sección"
                },
                {
                    field: "credits",
                    title: "Cred."
                },
                {
                    field: "career",
                    title: "Carrera"
                },
                {
                    field: "term",
                    title: "Periodo"
                },
                {
                    field: "options",
                    title: "Opciones",
                    sortable: false,
                    filterable: false,
                    template: function (row) {
                        return '<a href="/profesor/notas/detalle/' +
                            row.sectionId +
                            '" class="btn btn-primary btn-sm m-btn m-btn--icon btn-notes" data-course="' +
                            row.courseId +
                            '" data-section="' +
                            row.sectionId +
                            '"><span><i class="la la-list"></i><span> Detalle </span></span></a>';
                    }
                }
            ]
        },
        load: function (term) {
            if (datatable.object !== undefined && datatable.object !== null) datatable.object.destroy();
            datatable.options.data.source.read.url = `/profesor/notas/secciones/get?term=${term}`.proto().parseURL();
            datatable.object = $(".m-datatable").mDatatable(datatable.options);
        }
    };

    var select = {
        init: function () {
            $.ajax({
                url: ("/periodos/get").proto().parseURL()
            }).done(function (data) {
                $("#select_term").select2({
                    data: data.items
                });

                if (data.selected !== null) {
                    $("#select_term").val(data.selected);
                    $("#select_term").trigger("change.select2");
                }

                datatable.load($("#select_term").val());

                $("#select_term").on("change", function (e) {
                    datatable.load($("#select_term").val());
                });
            });
        }
    };

    return {
        // public functions
        init: function() {
            //datatable = $(".m-datatable").mDatatable(options);
            select.init();
        }
    };
}();

jQuery(document).ready(function () {
    initDatatable.init();
});