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
                    url: `/docente/portafolio/carga-lectiva/secciones/get-datatable`,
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
                            tpm += `<button data-id="${row.sectionId}" class="btn btn-primary btn-sm m-btn  btn-section-schedule m-btn m-btn--icon"><span><i class="la la-calendar"></i><span>Horario</span></span></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            events: {
                init: function () {
                    $("#teachingload_datatable").on("click", ".btn-section-schedule", function () {
                        var id = $(this).data("id");
                        CurrentSectionId = id;
                        modal.schedules.show();
                    })
                }
            },
            reload: function () {

                if (datatable.sections.object == null) {
                    datatable.sections.object = $("#teachingload_datatable").DataTable(datatable.sections.options);
                } else {
                    datatable.sections.object.ajax.reload();
                }
            },
            init: function () {
                datatable.sections.events.init();
            }
        },
        schedules: {
            object: null,
            options: {
                ajax: {
                    url: `/docente/portafolio/carga-lectiva/secciones/horarios/get-datatable`,
                    data: function (data) {
                        data.sectionId = CurrentSectionId;
                    }
                },
                columns: [
                    {
                        data: "weekDay",
                        orderable: false,
                        title: "Día"
                    },
                    {
                        data: null,
                        orderable: false,
                        title: "Tipo",
                        render: function (row) {
                            var sessionTypes = {
                                1: { text: _app.constants.sessionType.theory.text, value: _app.constants.sessionType.theory.value, class: "m-badge--info" },
                                2: { text: _app.constants.sessionType.practice.text, value: _app.constants.sessionType.practice.value, class: "m-badge--brand" },
                                3: { text: _app.constants.sessionType.virtual.text, value: _app.constants.sessionType.virtual.value, class: "m-badge--accent" },
                                4: { text: _app.constants.sessionType.seminar.text, value: _app.constants.sessionType.seminar.value, class: "m-badge--focus" }
                            };
                            return `<span class=\"m-badge ${sessionTypes[row.sessionType].class} m-badge--wide\">${sessionTypes[row.sessionType].text}</span>`;
                        }
                    },
                    {
                        data: "startTime",
                        orderable: false,
                        title: "Inicio"
                    },
                    {
                        data: "endTime",
                        orderable: false,
                        title: "Fin"
                    }
                ]
            },
            reload: function () {
                datatable.schedules.object.ajax.reload();
            },
            init: function () {
                datatable.schedules.object = $("#schedules_datatable").DataTable(datatable.schedules.options);
            }
        },
        init: function () {
            datatable.schedules.init();
            datatable.sections.init();
        }
    }

    var modal = {
        schedules: {
            object: $("#modal_schedule"),
            show: function () {
                modal.schedules.object.modal("show");
                datatable.schedules.reload();
            },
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