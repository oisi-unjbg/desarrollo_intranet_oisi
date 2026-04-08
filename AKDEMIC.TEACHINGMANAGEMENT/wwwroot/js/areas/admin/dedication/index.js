var index = function () {

    var datatable = {
        teacher: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/dedicacion-docente/get-datatable`,
                    data: function (data) {
                        data.termId = $("#term_select").val();
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "fullName",
                        title : "Nombre Completo"
                    },
                    {
                        data: "academicDepartment",
                        title : "Departamento Académico"
                    },
                    {
                        data: "teacherDedication",
                        title : "Dedicación"
                    },
                    {
                        data: "minLessonHours",
                        title : "Min. Horas Lectivas"
                    },
                    {
                        data: "maxLessonHours",
                        title : "Max. Horas Lectivas"
                    },
                    {
                        data: "hours",
                        title: "Horas Lectivas"
                    },
                    {
                        data: "minNoLessonHours",
                        title: "Min. Horas No Lectivas"
                    },
                    {
                        data: "maxNoLessonHours",
                        title: "Max. Horas No Lectivas"
                    },
                    {
                        data: "nonTeaching",
                        title: "Horas No Lectivas"
                    },
                ]
            },
            reload: function () {
                if (datatable.teacher.object == null) {
                    datatable.teacher.object = $("#data-table").DataTable(datatable.teacher.options);
                } else {
                    datatable.teacher.object.ajax.reload();
                }
            },
        },
        init: function () {
        }
    }

    var select = {
        term: {
            load: function () {
                $.ajax({
                    url: `/periodos/get`,
                    type : "GET"
                })
                    .done(function (e) {
                        $("#term_select").select2({
                            placeholder: "Seleccionar periodo",
                            data: e.items
                        });

                        if (e.selected != null) {
                            $("#term_select").val(e.selected).trigger("change");
                        }
                    })
            },
            events: {
                onChange: function () {
                    $("#term_select").on("change", function () {
                        datatable.teacher.reload();
                    })
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.load();
                this.events.init();
            }
        },
        init: function () {
            select.term.init();
        }
    }

    var events = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.teacher.reload();
            })
        }
    }


    return {
        init: function () {
            select.init();
            events.init();
        }
    }
}();

$(() => {
    index.init();
})