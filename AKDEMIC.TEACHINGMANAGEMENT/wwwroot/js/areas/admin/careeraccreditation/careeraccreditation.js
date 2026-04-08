var index = function () {

    var CareerId = $("#CareerId").val();

    var datatable = {
        history: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/acreditaciones-carreras/get-historial",
                    type: "GET",
                    data: function (data) {
                        data.careerId = CareerId;
                    }
                },
                columns: [
                    {
                        data: "startDate",
                        title: "Fec. Inicio"
                    },
                    {
                        data: "endDate",
                        title: "Fec. Fin"
                    },
                    {
                        data: null,
                        title: "Resolución",
                        render: function (row) {
                            return `<a target="_blank" href="/documentos/${row.resolutionFile}" class="btn btn-primary btn-sm m-btn m-btn m-btn--icon"><span><i class="la la-download"></i><span>Descargar</span></span></a>`;
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (row) {
                            return `<button data-id="${row.id}" class="btn btn-primary btn-sm m-btn m-btn m-btn--icon btn-details"><span><i class="la la-eye"></i><span>Detalles</span></span></a>`;
                        }
                    }
                ]
            },
            events: {
                onDetail: function () {
                    $("#data-table").on("click",".btn-details", function () {
                        var id = $(this).data("id");
                        modal.accreditation.events.show(id);
                    });
                },
                init: function () {
                    this.onDetail();
                }
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
                this.events.init();
            }
        },
        licensure: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/acreditaciones-carreras/get-historial-licenciamientos",
                    type: "GET",
                    data: function (data) {
                        data.careerId = CareerId;
                    }
                },
                columns: [
                    {
                        data: "startDate",
                        title: "Fec. Inicio"
                    },
                    {
                        data: "endDate",
                        title: "Fec. Fin"
                    },
                    {
                        data: null,
                        title: "Resolución",
                        render: function (row) {
                            return `<a target="_blank" href="/documentos/${row.resolutionFile}" class="btn btn-primary btn-sm m-btn m-btn m-btn--icon"><span><i class="la la-download"></i><span>Descargar</span></span></a>`;
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (row) {
                            return `<button data-id="${row.id}" class="btn btn-primary btn-sm m-btn m-btn m-btn--icon btn-details"><span><i class="la la-eye"></i><span>Detalles</span></span></a>`;
                        }
                    }
                ]
            },
            events: {
                onDetail: function () {
                    $("#data-table-licensure").on("click", ".btn-details", function () {
                        var id = $(this).data("id");
                        modal.licensure.events.show(id);
                    });
                },
                init: function () {
                    this.onDetail();
                }
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table-licensure").DataTable(this.options);
                this.events.init();
            }
        },
        init: function () {
            this.history.init();
            this.licensure.init();
        }
    };

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.career.reload();
            });
        },
        onHidden: function () {
            modal.accreditation.object.on('hidden.bs.modal', function (e) {
                modal.accreditation.object.find(".modal-title").text("Agregar Acreditación");
                modal.accreditation.object.find(".modal-footer").removeClass("d-none");
                modal.accreditation.object.find(".div_file").removeClass("d-none");
                modal.accreditation.form.object.resetForm();
            });
        },
        init: function () {
            this.onSearch();
            this.onHidden();
        }
    };

    var modal = {
        accreditation: {
            object: $("#accreditation_modal"),
            form: {
                object: $("#accreditation_form").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        var $btn = $("#accreditation_form").find("button[type='submit']");
                        $btn.addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                        var formData = new FormData(formElement);
                        $.ajax({
                            url: "/admin/acreditaciones-carreras/agregar",
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (data) {
                                modal.accreditation.object.modal("hide");
                                datatable.history.reload();
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Acreditación agregada satisfactoriamente.",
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
                show: function (id) {
                    modal.accreditation.object.modal("show");
                    $.ajax({
                        url: `/admin/acreditaciones-carreras/get?id=${id}`,
                        type: "GET"
                    })
                        .done(function (e) {
                            console.log(e);
                            modal.accreditation.object.find(".div_file").addClass("d-none");
                            modal.accreditation.object.find(".modal-footer").addClass("d-none");
                            modal.accreditation.object.find("[name='StartDate']").val(e.startDate);
                            modal.accreditation.object.find("[name='EndDate']").val(e.endDate);
                            modal.accreditation.object.find("[name='Description']").val(e.description);
                        });
                }
            }
        },
        licensure: {
            object: $("#licensure_modal"),
            form: {
                object: $("#licensure_form").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        var $btn = $("#licensure_form").find("button[type='submit']");
                        $btn.addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                        var formData = new FormData(formElement);
                        $.ajax({
                            url: "/admin/acreditaciones-carreras/agregar-licenciamiento",
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (data) {
                                modal.licensure.object.modal("hide");
                                datatable.licensure.reload();
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Licenciamiento agregado satisfactoriamente.",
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
                show: function (id) {
                    modal.licensure.object.modal("show");
                    $.ajax({
                        url: `/admin/acreditaciones-carreras/get-licenciamiento?id=${id}`,
                        type: "GET"
                    })
                        .done(function (e) {
                            modal.licensure.object.find(".div_file").addClass("d-none");
                            modal.licensure.object.find(".modal-footer").addClass("d-none");
                            modal.licensure.object.find("[name='StartDate']").val(e.startDate);
                            modal.licensure.object.find("[name='EndDate']").val(e.endDate);
                            modal.licensure.object.find("[name='Description']").val(e.description);
                        });
                }
            }
        }
    };

    var datepicker = {
        init: function () {
            $(".input-datepicker").datepicker({
                clearBtn: false,
                orientation: "bottom",
                format: _app.constants.formats.datetimepicker
            });
        }
    };

    return {
        init: function () {
            datatable.init();
            events.init();
            datepicker.init();
        }
    };
}();

$(() => {
    index.init();
});
