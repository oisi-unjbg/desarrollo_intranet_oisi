var index = function () {

    var datatable = {
        report: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/reporte-horario-docentes/get-datatable`,
                    type: "GET",
                    data: function (data) {
                        data.termId = $("#select2-terms").val();
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "teacherUserName",
                        title : "Usuario"
                    },
                    {
                        data: "teacherFullName",
                        title : "Docente"
                    },
                    {
                        data: "career",
                        title: "Escuela Profesional"
                    },
                    {
                        data: "courseCode",
                        title: "Cod."
                    },
                    {
                        data: "courseName",
                        title: "Curso"
                    },
                    {
                        data: "section",
                        title : "Sección"
                    },
                    {
                        data: "weekDay",
                        title : "Día"
                    },
                    {
                        data: null,
                        title: "Horario",
                        render: function (row) {
                            var tpm = "";
                            tpm += `${row.startTimeLocalFormat} - ${row.endTimeLocalFormat}`;
                            return tpm;
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: "Excel",
                        action: function () {
                            var termId = $("#select2-terms").val();
                            var url = `/admin/reporte-horario-docentes/get-excel?termId=${termId}`;
                            window.open(url, "_blank");
                        }
                    }
                ]
            },
            reload: function () {
                if (datatable.report.object == null) {
                    datatable.report.object = $("#ajax_data").DataTable(datatable.report.options);
                } else {
                    datatable.report.object.ajax.reload();
                }
            }
        }
    }

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.report.reload();
            })
        },
        init: function () {
            this.onSearch();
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
                        $("#select2-terms").select2({
                            data: e.items,
                            placeholder: "Seleccionar periodo"
                        });

                        $("#select2-terms").val(e.selected).trigger("change");
                    })
            },
            events: {
                onChange: function () {
                    $("#select2-terms").on("change", function () {
                        datatable.report.reload();
                    })
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.events.init();
                this.load();
            }
        },
        init: function () {
            select.term.init();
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
});