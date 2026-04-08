var index = function () {

    var NoNTeachingLoadId = null;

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
                            datatable.nonteachingload.reload();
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
        nonteachingload: {
            object: null,
            options: {
                ajax: {
                    url: `/docente/portafolio/carga-no-lectiva/get-datatable`,
                    type: "GET",
                    data: function (data) {
                        data.teacherId = $("#TeacherId").val();
                        data.termId = $("#select_term").val();
                    }
                },
                columns: [
                    {
                        data: "teachingLoadType",
                        title: "Tipo de carga",
                        orderable: false
                    },
                    {
                        data: "name",
                        title: "Nombre",
                        orderable: false
                    },
                    {
                        data: "startDate",
                        title: "Fec. Inicio",
                        orderable: false
                    },
                    {
                        data: "endDate",
                        title: "Fec. Fin",
                        orderable: false
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (row) {
                            var tpm = "";
                            tpm += `<button data-id="${row.id}" class="btn btn-primary btn-sm m-btn btn-nonteaching-schedule m-btn m-btn--icon"><span><i class="la la-calendar"></i><span>Horario</span></span></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            events: {
                init: function () {
                    $("#nonteachingload_datatable").on("click", ".btn-nonteaching-schedule", function () {
                        var id = $(this).data("id");
                        NoNTeachingLoadId = id;
                        modal.schedules.show();
                    })
                }
            },
            reload: function () {
                if (datatable.nonteachingload.object == null) {
                    datatable.nonteachingload.object = $("#nonteachingload_datatable").DataTable(datatable.nonteachingload.options);
                } else {
                    datatable.nonteachingload.object.ajax.reload();
                }

            },
            init: function () {
                datatable.nonteachingload.events.init();
            }
        },
        schedules: {
            object: null,
            options: {
                ajax: {
                    url: `/docente/portafolio/carga-no-lectiva/horarios/get-datatable`,
                    data: function (data) {
                        data.id = NoNTeachingLoadId;
                    }
                },
                columns: [
                    {
                        data: "weekday",
                        orderable: false,
                        title: "Día"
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
                    },
                    {
                        data: "duration",
                        orderable: false,
                        title: "Duración (Horas)"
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
            datatable.nonteachingload.init();
            datatable.schedules.init();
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