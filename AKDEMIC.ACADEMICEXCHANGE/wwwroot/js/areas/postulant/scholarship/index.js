var index = function () {
    var datatable = {
        object: null,
        options: getSimpleDataTableConfiguration({
            url: `/postulante/becas/get`.proto().parseURL(),
            data: function (data) {
                data.program = $("#selectPrograms").val();
                data.date = $("#date").val();
                data.status = $("#selectStatus").val();
                data.search = $("#search").val();
            },
            pageLength: 10,
            orderable: [],
            objects: {},
            columns: [
                {
                    data: "name",
                    title: "Nombre"
                },
                {
                    data: null,
                    title: "Programa",
                    render: function (row) {
                        return Constants.ScholarshipProgram[row.program].title;                        
                    }
                },
                {
                    data: "parsedStartDate",
                    title: "Fec. Inicio"
                },
                {
                    data: "parsedEndDate",
                    title: "Fec. Fin"
                },
                {
                    data: "facultyName",
                    title: "Facultad"
                },
                {
                    data: null,
                    title: "Opciones",
                    render: function (row) {
                        var tmp = "";
                        tmp += "<button data-id='" + row.id + "' title='Detalles' class='btn btn-secondary btn-sm m-btn--icon btn-view'><i class='la la-eye'></i></button>";
                        return tmp;
                    }
                }
            ]
        }),
        events: {
            onDetail: function () {
                $("#scholarships-datatable").on("click", ".btn-view", function () {
                    var id = $(this).data("id");
                    window.location.href = `/postulante/becas/detalles/${id}`;
                });
            },
            onSearch: function () {
                $("#search").doneTyping(function () {
                    datatable.reload();
                });
            },
            init: function () {
                this.onDetail();
                this.onSearch();
            }
        },
        reload: function () {
            datatable.object.ajax.reload();
        },
        init: function () {
            datatable.object = $("#scholarships-datatable").DataTable(datatable.options);
            datatable.events.init();
        }
    };

    var select2 = {
        program: {
            events: {
                onChange: function () {
                    $("#selectPrograms").on("change", function () {
                        datatable.reload();
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                $("#selectPrograms").select2({
                    placeholder: "Seleccionar programa..."
                });
                this.events.init();
            }
        },
        status: {
            events: {
                onChange: function () {
                    $("#selectStatus").on("change", function () {
                        datatable.reload();
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                $("#selectStatus").select2({
                    placeholder: "Seleccionar estado..."
                });
                this.events.init();
            }
        },
        init: function () {
            select2.program.init();
            select2.status.init();
        }
    };

    var datepickers = {
        date: {
            events: {
                onChange: function () {
                    $("#date").on("change", function () {
                        datatable.reload();
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                $("#date").datepicker({
                    endDate: '+0d',
                    clearBtn: false,
                    orientation: "bottom",
                    format: _app.constants.formats.datetimepicker
                });
                this.events.init();
            }
        },
        init: function () {
            this.date.init();
        }
    };

    return {
        init: function () {
            datatable.init();
            datepickers.init();
            select2.init();
        }
    };
}();

$(function () {
    index.init();
})