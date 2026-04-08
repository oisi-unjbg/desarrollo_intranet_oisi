var InitApp = function () {

    var datatable = {
        students: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: "/admin/matricula-ingresantes/alumnos/get".proto().parseURL(),
                data: function (data) {
                    delete data.columns;

                    data.search = $("#search").val();
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        data: "code",
                        title: "Código"
                    },
                    {
                        data: "name",
                        title: "Estudiante"
                    },
                    {
                        data: "faculty",
                        title: "Facultad"
                    },
                    {
                        data: "career",
                        title: "Escuela Profesional"
                    },
                    {
                        data: "academicProgram",
                        title: "Programa"
                    },
                    {
                        data: "academicYear",
                        title: "Ciclo"
                    },
                    {
                        data: "credits",
                        title: "Créditos",
                        orderable: false
                    },
                    {
                        data: "type",
                        title: "Estado",
                        orderable: false
                    },
                    {
                        data: null,
                        title: "Detalle",
                        orderable: false,
                        width: "170",
                        render: function (row) {

                            var html = "";
                            var edit = `/admin/matricula-ingresantes/alumno/editar/${row.id}`.proto().parseURL();
                            html = html + `<a href="${edit}" class="btn btn-primary btn-sm m-btn m-btn--icon"><span><i class="la la-edit"></i><span> Editar </span></span></a> `;
                            var report = `/admin/matricula/reporte/${row.id}/${$("#select_term").val()}`.proto().parseURL();
                            html = html + `<a href="${report}" class="btn btn-brand btn-sm m-btn m-btn--icon report"><span><i class="la la-file-text-o"></i><span> Ficha </span></span></a>`;


                            return html;
                        }
                    }
                ]
            }),
            init: function () {
                datatable.students.object = $("#data-table").DataTable(datatable.students.options);
            },
            reload: function () {
                datatable.students.object.ajax.reload();
            }
        }
    };


    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.students.reload();
            });
        }
    };

    return {
        init: function () {
            search.init();
            datatable.students.init();
        }
    };
}();

var Search = function () {
    var select = {
        search: {
            init: function () {
                $("#search").select2({
                    width: "100%",
                    placeholder: "Buscar...",
                    ajax: {
                        url: "/admin/matricula-ingresantes/buscar".proto().parseURL(),
                        dataType: "json",
                        data: function (params) {
                            return {
                                term: params.term,
                                page: params.page
                            };
                        },
                        processResults: function (data, params) {
                            return {
                                results: data.items
                            };
                        },
                        cache: true
                    },
                    escapeMarkup: function (markup) {
                        return markup;
                    },
                    minimumInputLength: 3
                });

                $("#btn-search").on("click", function () {
                    var id = $("#search").val();
                    if (id == "") {
                        swal("Seleccione un estudiante", "Debe buscar y seleccionar un estudiante primero", "warning");
                        return false;
                    }
                    window.location.href = `/admin/matricula-ingresantes/alumno/editar/${id}`.proto().parseURL();
                });
            }
        }
    };

    return {
        init: function () {
            select.search.init();
        }
    };
}();


$(function () {
    //InitApp.init();

    Search.init();
});