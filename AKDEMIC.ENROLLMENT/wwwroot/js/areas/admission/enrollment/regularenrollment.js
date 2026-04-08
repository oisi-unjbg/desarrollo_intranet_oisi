var InitApp = function () {

    var datatable = {
        students: {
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
                        field: "code",
                        title: "Código",
                        width: 100
                    },
                    {
                        field: "name",
                        title: "Estudiante"
                    },
                    {
                        field: "career",
                        title: "Escuela Profesional"
                    },
                    {
                        field: "faculty",
                        title: "Facultad"
                    },
                    {
                        field: "academicYear",
                        title: "Ciclo",
                        width: 60
                    },
                    {
                        field: "credits",
                        title: "Créditos",
                        width: 70
                    },
                    {
                        field: "options",
                        title: "Detalle",
                        sortable: false,
                        filterable: false,
                        template: function (row) {
                            return '<button class="btn btn-primary btn-sm m-btn m-btn--icon detail" data-id="' + row.id + '"><span><i class="la la-edit"></i><span> Detalle </span></span></button> ' +
                                '<a href="/admin/matricula/reporte/' + row.id + '" class="btn btn-brand btn-sm m-btn m-btn--icon report" data-id="' + row.id + '"><span><i class="la la-edit"></i><span> Ficha </span></span></a>';
                        }
                    }
                ]
            },
            load: function (id) {
                if (datatable.students.object !== undefined && datatable.students.object !== null) datatable.students.object.destroy();

                datatable.students.options.data.source.read.url = "/matricula/admision/alumnos/get".proto().parseURL();

                datatable.students.object = $("#studentsTable").mDatatable(datatable.students.options);
                datatable.students.object
                    .on("click", ".detail", function () {
                        var code = $(this).closest(".m-datatable__row").find("span")[0].innerHTML;
                        var name = $(this).closest(".m-datatable__row").find("span")[1].innerHTML;
                        
                        $("#codeStudent").html(code);
                        $("#nameStudent").html(name);

                        $("#detail_modal").modal();
                        datatable.sections.load($(this).data("id"));
                    });
            }
        },
        sections: {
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
                sortable: false,
                pagination: false,
                columns: [
                    {
                        field: "Id",
                        title: "#",
                        sortable: false,
                        width: 20,
                        template: function (row, index) {
                            var id = index + 1;
                            return "<span>" + id + "</span>";
                        }
                    },
                    {
                        field: "code",
                        title: "Curso"
                    },
                    {
                        field: "course",
                        title: "Asignatura"
                    },
                    {
                        field: "section",
                        title: "Sección"
                    },
                    {
                        field: "credits",
                        title: "Créditos"
                    }
                ],
                translate: {
                    records: {
                        noRecords: "No tiene cursos matriculados"
                    }
                }
            },
            load: function(id) {
                datatable.sections.options.data.source.read.url = `/admin/matricula/alumnos/detalle/${id}/${$("#selectCareer").val()}`.proto().parseURL();

                datatable.sections.object = $("#data_sections").mDatatable(datatable.sections.options);
            },
            destroy: function() {
                if (datatable.sections.object !== undefined && datatable.sections.object !== null)
                    datatable.sections.object.destroy();
            }
        }
    }

    var select = {
        init: function() {
            $.ajax({
                url: ("/carreras/get").proto().parseURL()
            }).done(function (data) {
                $("#selectCareer").select2({
                    placeholder: "Seleccione una escuela",
                    data: data.items
                });

                if (data.selected !== null) {
                    $("#selectCareer").val(data.selected);
                    $("#selectCareer").trigger("change.select2");
                }

                datatable.students.load($("#selectCareer").val());

                $("#selectCareer").on("change", function (e) {
                    datatable.students.load($("#selectCareer").val());
                });
            });
        }
    }

    var btnReport = {
        init: function() {

            $(".report").on("click", function () {
                if ($("#selectCareer").val() == "")
                    return false;

                $.fileDownload(`/matricula/admision/reporteIngresantesMatriculados/${$("#selectCareer").val()}`.proto().parseURL(), {
                    httpMethod: 'GET', successCallback: function (url) {
                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                    }
                });  
            });
        }
    }

    var events = {
        init: function() {
            $("#detail_modal").on("hidden.bs.modal", function () {
                datatable.sections.destroy();
            });

        }
    }

    return {
        init: function () {
            datatable.students.load();
            btnReport.init();
            select.init();
            events.init();
        }
    }
}();

jQuery(document).ready(function () {
    InitApp.init();
});