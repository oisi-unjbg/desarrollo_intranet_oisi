var reportAssistControl = function () {

    var datatable = {
        sections: {
            object: null,
            options: {
                bPaginate: false,
                bLengthChange: false,
                bFilter: false,
                bInfo: false,
                ajax: {
                    url: '/profesor/reporte_asistencia/cursos',
                    method: 'GET',
                    dataSrc: "",
                    data: function (data) {
                        delete data.columns;
                        data.termId = $("#select_term").val();
                    }
                },
                columns: [
                    {
                        data: "code",
                        title: "Código",
                        orderable : false
                    },
                    {
                        data: "name",
                        title: "Nombre",
                        orderable: false
                    },
                    {
                        data: "sectioncode",
                        title: '´Código de Sección',
                        orderable: false
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        data: function (row) {
                            var template = "";
                            template += `<div style="display:flex; grid-column-gap:4px;">`
                            template += `<a href="/profesor/reporte_asistencia/asistencias/${row.idsection}" class="btn btn-primary btn-sm m-btn m-btn--icon"<span><i class="la la-list"> </i> </span>Tomar Asist.</span></span></a>`;

                            //dropdown
                            template += `<span class="dropdown">`;
                            template += `<a href="#" class="btn btn-outline-primary m-btn m-btn--primary m-btn--icon m-btn--icon-only m-btn--pill" data-toggle="dropdown" aria-expanded="false">`;
                            template += `<i class="la la-ellipsis-h"></i></a>`;
                            template += `<div class="dropdown-menu dropdown-menu-right" x-placement="bottom-end">`;

                            template += `<a class="dropdown-item" href="/profesor/reporte_asistencia/secciones/detalles/${row.idsection}"><i class="la la-eye"></i>Reporte Asistencia</a>`;
                            template += `<a class="dropdown-item" target="_blank" href='/profesor/secciones/${row.idsection}/registro-avance/pdf'><i class="la la-file-pdf-o"></i>Avance Académico</a>`;
                            template += `<a class="dropdown-item" target="_blank" href='/profesor/secciones/${row.idsection}/matriculados/pdf'><i class="la la-file-pdf-o"></i>Listado de Estudiantes</a>`;


                            if (row.sectionGroups != null && row.sectionGroups.length > 0) {
                                $.each(row.sectionGroups, function (index, value) {
                                    template += `<a class="dropdown-item" target="_blank"  href='/profesor/secciones/${row.idsection}/matriculados/pdf?sectionGroupId=${value.id}'><i class="la la-eye"></i>${value.code}</a>`;
                                });
                            }

                            template += `</div></span>`;
                            //end dropdown

                            template += "</div>"

                            return template;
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
            events: {
                init: function () {

                }
            },
            init: function () {
            }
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
                            datatable.sections.reload();
                            //loadDatatable();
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
        load: function () {
            select.init();
        }
    }
}();

$(function () {
    reportAssistControl.load();
})