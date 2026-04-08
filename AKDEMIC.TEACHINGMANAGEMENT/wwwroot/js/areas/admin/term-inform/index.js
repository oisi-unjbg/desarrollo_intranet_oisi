var index = function () {

    var datatable = {
        termInform: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/informes/get",
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.termId = $("#select_terms").val();
                    }
                },
                columns: [
                    {
                        data: "term",
                        title: "Periodo"
                    },
                    {
                        data: "type",
                        title: "Informe de"
                    },
                    {
                        data: "requestType",
                        title: "Tipo"
                    },
                    {
                        data: "start",
                        title: "Fec. Inicio"
                    },
                    {
                        data: "end",
                        title: "Fec. Fin"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (row) {
                            var tpm = `<button data-id='${row.id}' class="btn btn-danger m-btn m-btn--icon m-btn--icon-only btn-delete"><i class="la la-trash"></i></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            events: {
                onDelete: function () {
                    $("#ajax_data").on("click", ".btn-delete", function () {
                        var id = $(this).data("id");
                        swal({
                            title: '¿Está seguro?',
                            text: "Se eliminará el registro seleccionado",
                            type: 'warning',
                            showCancelButton: true,
                            confirmButtonText: 'Sí, eliminarla',
                            confirmButtonClass: 'btn btn-danger m-btn m-btn--custom',
                            cancelButtonText: 'Cancelar',
                            showLoaderOnConfirm: true,
                            allowOutsideClick: () => !swal.isLoading(),
                            preConfirm: () => {
                                return new Promise((resolve) => {
                                    $.ajax({
                                        url: `/admin/informes/delete?id=${id}`,
                                        type: "POST"
                                    })
                                        .done(function (e) {
                                            datatable.termInform.reload();
                                            swal({
                                                type: 'success',
                                                title: 'Completado',
                                                text: 'El registro ha sido eliminado con éxito',
                                                confirmButtonText: 'Excelente'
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
                    });
                },
                init: function () {
                    this.onDelete();
                }
            },
            reload: function () {
                datatable.termInform.object.ajax.reload();
            },
            init: function () {
                this.object = $("#ajax_data").DataTable(this.options);
                this.events.init();
            }
        },
        init: function () {
            this.termInform.init();
        }
    };

    var select = {
        type: {
            load: function () {
                $("[name='Type']").select2({
                    placeholder: "Seleccionar el tipo",
                    minimumResultsForSearch: -1
                });
            },
            init: function () {
                this.load();
            }
        },
        requestType: {
            load: function () {
                $("[name='RequestType']").select2({
                    placeholder: "Seleccionar un opción",
                    minimumResultsForSearch: -1
                });
            },
            init: function () {
                this.load();
            }
        },
        term: {
            load: function () {
                $.ajax({
                    url: "/periodos/get/v2",
                    type: "GET"
                })
                    .done(function (e) {
                        $("#select_terms").select2({
                            placeholder: "Seleccionar periodo",
                            data: e
                        });
                    });
            },
            events: {
                onChange: function () {
                    $("#select_terms").on("change", function () {
                        datatable.termInform.reload();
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
            this.term.init();
            this.type.init();
            this.requestType.init();
        }
    };

    var datepicker = {
        init: function () {
            $(".datepicker-input").datepicker({
                startDate: '0d',
                minDate: 0,
                clearBtn: false,
                orientation: "bottom",
                format: _app.constants.formats.datetimepicker
            });
        }
    };

    var modal = {
        inform: {
            object: $("#request-modal-create"),
            form: {
                object: $("#request-modal-create-form").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        var $btn = modal.inform.object.find("button[type='submit']");
                        $btn.addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                        var formData = new FormData(formElement);


                        $.ajax({
                            url: "/admin/informes/add",
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (data) {
                                datatable.termInform.reload();
                                modal.inform.object.modal("hide");
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Solicitud generada satisfactoriamente.",
                                    confirmButtonText: "Aceptar"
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
                            })
                            .always(function () {
                                $btn.removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                            });
                    }
                })
            },
            events: {
                onHidden: function () {
                    modal.inform.object.on('hidden.bs.modal', function (e) {
                        $("[name='Type']").val(null).trigger("change");
                        modal.inform.form.object.resetForm();
                    });
                },
                init: function () {
                    this.onHidden();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            this.inform.init();
        }
    };

    return {
        init: function () {
            datatable.init();
            select.init();
            datepicker.init();
            modal.init();
        }
    };
}();

$(() => {
    index.init();
});