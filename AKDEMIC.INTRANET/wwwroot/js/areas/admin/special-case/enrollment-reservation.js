var index = function () {

    var select = {
        term: {
            init: function () {
                $.ajax({
                    url: `/periodos/get`
                })
                    .done(function (e) {
                        $("#term_select").select2({
                            data: e.items,
                            placeholder: "Seleccionar periodo académico"
                        });

                        if (e.selected != null) {
                            $("#term_select").val(e.selected).trigger("change");
                        }
                    })
            }
        },
        student: {
            init: function () {
                $("#student_select").select2({
                    width: "100%",
                    placeholder: "Buscar...",
                    ajax: {
                        url: "/academico/alumnos/buscar".proto().parseURL(),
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
            }
        },
        init: function () {
            select.term.init();
            select.student.init();
        }
    }


    var events = {
        onRequestReservation: function () {
            $("#btn_submit").on("click", function () {
                var termId = $("#term_select").val();
                var studentId = $("#student_select").val();

                var formData = new FormData();
                formData.append("studentId", studentId);
                formData.append("termId", termId);

                swal({
                    title: "¿Esta seguro?",
                    text: "Se generará la reserva del estudiante.",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Sí, confirmar",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar",
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: `/admin/casos-especiales/reserva-matricula`,
                                type: "POST",
                                data: formData,
                                contentType: false,
                                processData: false,
                            })
                                .done(function () {
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "Proceso realizado satisfactoriamente.",
                                        confirmButtonText: "Excelente"
                                    });
                                })
                                .fail(function (e) {

                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Aceptar",
                                        text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                    });
                                });
                        });
                    }
                });
            })
        },
        init: function () {
            this.onRequestReservation();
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
