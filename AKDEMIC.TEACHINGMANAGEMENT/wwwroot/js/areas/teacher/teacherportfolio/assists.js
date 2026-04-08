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
                    url: `/docente/portafolio/asistencias/secciones/get-datatable`,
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
                            tpm += `<button type="button" data-id="${row.sectionId}" class="btn btn-primary btn-sm m-btn  m-btn m-btn--icon btn-show"><span><i class="la la-users"></i><span>Estudiantes</span></span></button>`;
                            //tpm += `<a href="/docente/portafolio/materiales/secciones/${row.sectionId}/detalles" class="btn btn-primary btn-sm m-btn  m-btn m-btn--icon"><span><i class="la la-eye"></i><span>Detalle</span></span></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            events: {
                onChange: function () {
                    $("#sections_datatable").on("click", ".btn-show", function () {
                        var id = $(this).data("id");
                        console.log(id);
                        CurrentSectionId = id;
                        modal.students.show();
                    })
                },
                init: function () {
                    this.onChange();
                }
            },
            reload: function () {

                if (datatable.sections.object == null) {
                    datatable.sections.object = $("#sections_datatable").DataTable(datatable.sections.options);
                } else {
                    datatable.sections.object.ajax.reload();
                }
            },
            init: function () {
                datatable.sections.events.init();
            }
        },
        students: {
            object: null,
            options: {
                bPaginate: false,
                bLengthChange: false,
                bFilter: false,
                bInfo: false,
                ajax: {
                    url: `/docente/portafolio/asistencias/secciones/detalle/get-datatable`,
                    type: "GET",
                    dataSrc: "",
                    data: function (data) {
                        data.sectionId = CurrentSectionId;
                    }
                },
                columns: [
                    {
                        data: "userName",
                        title: "Usuario",
                        orderable: false
                    },
                    {
                        data: "fullName",
                        title: "Nombre Completo",
                        orderable: false
                    },
                    {
                        data: "totalClasses",
                        title: "Clases Totales",
                        orderable: false
                    },
                    {
                        data: "absences",
                        title: "Faltas",
                        orderable: false
                    },
                    {
                        data: "assisted",
                        title: "Asistencias",
                        orderable: false
                    },
                    {
                        data: "absencesPercentage",
                        title: "% de Inasistencias",
                        orderable: false
                    },
                ]
            },
            reload: function () {

                if (datatable.students.object == null) {
                    datatable.students.object = $("#students_datatable").DataTable(datatable.students.options);
                } else {
                    datatable.students.object.ajax.reload();
                }
            },
        },
        init: function () {
            datatable.sections.init();
        }
    }

    var modal = {
        students: {
            object: $("#modal_students"),
            show: function () {
                modal.students.object.modal("show");
                datatable.students.reload();
            }
        },
        init: function () {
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