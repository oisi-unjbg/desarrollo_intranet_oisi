var index = function () {

    var datatable = {
        sections: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/casos-especiales/retiro-curso/get-secciones-datatable`,
                    type: "GET",
                    data: function (data) {
                        data.termId = $("#term_select").val();
                        data.studentId = $("#student_select").val();
                    }
                },
                columns: [
                    {
                        data: "courseCode",
                        title: " Código"
                    },
                    {
                        data: "courseName",
                        title: "Curso"
                    },
                    {
                        data: "code",
                        title: "Sección"
                    },
                    {
                        data: "statusText",
                        title: "Estado"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (row) {
                            var tpm = "";
                            tpm += `<button type="button" data-id="${row.id}" class="btn-withdrawal btn btn-sm btn-primary m-btn m-btn--custom m-btn--icon"><span><i class="la la-edit"></i><span>Retirar</span></span></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            reload: function () {
                if (datatable.sections.object == null) {
                    datatable.sections.object = $("#datatable_courses").DataTable(datatable.sections.options);
                } else {
                    datatable.sections.object.ajax.reload();
                }
            },
            events: {
                onWithdrawal: function () {
                    $("#datatable_courses").on("click", ".btn-withdrawal", function () {
                        var $btn = $(this);
                        var id = $(this).data("id");

                        $btn.addLoader();

                        var formData = new FormData();
                        formData.append("StudentSectionId", id);

                        swal({
                            title: "¿Esta seguro?",
                            text: "El alumno será retirado de la sección",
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
                                        url: `/admin/casos-especiales/retiro-curso/retirar`,
                                        type: "POST",
                                        data: formData,
                                        contentType: false,
                                        processData: false,
                                    })
                                        .done(function () {
                                            datatable.sections.reload();
                                            swal({
                                                type: "success",
                                                title: "Completado",
                                                text: "Proceso realizado satisfactoriamente.",
                                                confirmButtonText: "Excelente"
                                            });
                                        })
                                        .fail(function (e) {
                                            $btn.removeLoader();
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
                    this.onWithdrawal();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            datatable.sections.init();
        }
    }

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
        onSearch: function () {
            $("#btn_search").click(function () {
                datatable.sections.reload();
            })
        },
        init: function () {
            this.onSearch();
        }
    }


    return {
        init: function () {
            select.init();
            events.init();
            datatable.init();
        }
    }
}();

$(() => {
    index.init();
})