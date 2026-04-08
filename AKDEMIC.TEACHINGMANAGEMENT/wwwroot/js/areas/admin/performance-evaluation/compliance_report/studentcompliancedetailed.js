var initapp = function () {

    var EvaluationId = $("#evaluationId").val();

    var datatable = {
        students: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/evaluacion-desempenio/get-cumplimiento-detallado-estudiantes",
                    type: "GET",
                    data: function (row) {
                        row.evaluationId = EvaluationId;
                        row.careerId = $("#career_select").val();
                        row.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "username",
                        title: "Usuario",
                        orderable: false
                    },
                    {
                        data: "fullName",
                        orderable: false,
                        title: "Estudiante"
                    },
                    {
                        data: "career",
                        orderable: false,
                        title: "Escuela Profesional"
                    },
                    {
                        data: "total",
                        orderable: false,
                        title: "Encuestas Totales"
                    },
                    {
                        data: "answered",
                        orderable: false,
                        title: "Encuestas respondidas"
                    },
                    {
                        data: "pendings",
                        orderable: false,
                        title: "Encuestas Pendientes"
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'Excel',
                        action: function (e, dt, node, config) {
                            var url = `/admin/evaluacion-desempenio/get-cumplimiento-detallado-estudiantes-excel?evaluationId=${EvaluationId}`;
                            var careerId = $("#career_select").val();
                            if (careerId != null && careerId != _app.constants.guid.empty && careerId != "" && careerId != undefined) {
                                url += `&careerId=${careerId}`;
                            }
                            window.open(url, "_blank");
                        }
                    }
                ]
            },
            reload: function () {
                datatable.students.object.ajax.reload();
            },
            init: function () {
                datatable.students.object = $("#students-datatable").DataTable(this.options);
            }
        },
        init: function () {
            this.students.init();
        }
    };


    var select = {
        career: {
            load: function () {
                $("#career_select").select2({
                    ajax: {
                        delay: 1000,
                        url: (`/carreras/get/v2`).proto().parseURL()
                    },
                    allowClear: true,
                    minimumInputLength: 0,
                    placeholder: "Seleccione escuela profesional"
                });
            },
            events: {
                onChange: function () {
                    $("#career_select").on("change", function () {
                        datatable.students.reload();
                    });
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
            this.career.init();
        }
    };

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.students.reload();
            });
        },
        onGenerateDebts: function () {
            $("#generate_debts").on("click", function () {

                var $btn = $(this);
                $btn.addLoader();

                $.ajax({
                    url: `/admin/evaluacion-desempenio/alumnos-pendientes-generar-deuda`,
                    data: {
                        performanceEvaluationId: EvaluationId
                    },
                    type: "GET"
                })
                    .done(function (e) {

                        swal({
                            type: "success",
                            title: "Completado",
                            text: e,
                            confirmButtonText: "Excelente"
                        });
                    })
                    .fail(function (e) {
                        swal({
                            type: "error",
                            title: "Error",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            confirmButtonText: "Entendido",
                            text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                        });
                    })
                    .always(function () {
                        $btn.removeLoader();
                    })
            })

          
        },
        getDetailed: function () {
            $.ajax({
                url: `/admin/evaluacion-desempenio/reporte-cumplimiento/${EvaluationId}/total-estudiantes-detalles`,
                type: "GET"
            })
                .done(function (e) {
                    $(".detailed_json").html(e);
                })
        },
        init: function () {
            this.onSearch();
            this.getDetailed();
            this.onGenerateDebts();
        }
    };

    return {
        init: function () {
            datatable.init();
            select.init();
            events.init();
        }
    };
}();

$(() => {
    initapp.init();
});
