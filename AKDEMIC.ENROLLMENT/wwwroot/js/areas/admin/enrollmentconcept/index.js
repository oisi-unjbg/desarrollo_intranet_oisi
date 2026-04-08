var InitApp = function () {

    var datatable = {
        admission: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/conceptos-matricula/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.type = 1;
                        data.search = "";
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Cod. Concepto",
                        data: "code"
                    },
                    {
                        title: "Concepto",
                        data: "name"
                    },
                    {
                        title: "Condición",
                        data: "condition"
                    },
                    {
                        title: "Monto",
                        data: "amount"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        width: "50px",
                        render: function (data) {
                            return `<button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only btn-delete" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#admission-table").DataTable(this.options);

                $('#admission-table').on('click', '.btn-delete', function (e) {
                    var id = $(this).data("id");
                    form.delete.load(id);
                });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        },
        regular: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/conceptos-matricula/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.type = 2;
                        data.search = "";
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Cod. Concepto",
                        data: "code"
                    },
                    {
                        title: "Concepto",
                        data: "name"
                    },
                    {
                        title: "Condición",
                        data: "condition"
                    },
                    {
                        title: "Monto",
                        data: "amount"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        width: "50px",
                        render: function (data) {
                            return `<button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only btn-delete" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#regular-table").DataTable(this.options);

                $('#regular-table').on('click', '.btn-delete', function (e) {
                    var id = $(this).data("id");
                    form.delete.load(id);
                });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        },
        enrollment: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/conceptos-matricula/matricula/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.search = "";
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Tipo",
                        data: "type",
                        width: "80px"
                    },
                    {
                        title: "Escuela Profesional",
                        data: "career",
                        width: "250px"
                    },
                    {
                        title: "Modalidad",
                        data: "admissionType",
                        //width: "100px"
                    },
                    {
                        title: "Concepto",
                        data: "name"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        width: "50px",
                        render: function (data) {
                            return `<button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only btn-delete" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#enrollment-table").DataTable(this.options);

                $('#enrollment-table').on('click', '.btn-delete', function (e) {
                    var id = $(this).data("id");
                    form.delete.load(id);
                });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        },

        admissionReplace: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/conceptos-matricula/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.type = 10;
                        data.search = "";
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Concepto a Reemplazar",
                        data: "conceptToReplace"
                    },
                    {
                        title: "Cod. Concepto",
                        data: "code"
                    },
                    {
                        title: "Concepto",
                        data: "name"
                    },
                    {
                        title: "Escuela Profesional",
                        data: "career"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        width: "50px",
                        render: function (data) {
                            return `<button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only btn-delete" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#admission-replace-table").DataTable(this.options);

                $('#admission-replace-table').on('click', '.btn-delete', function (e) {
                    var id = $(this).data("id");
                    form.delete.load(id);
                });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        },
        regularReplace: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/conceptos-matricula/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.type = 11;
                        data.search = "";
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Concepto a reemplazar",
                        data: "conceptToReplace"
                    },
                    {
                        title: "Cod. Concepto",
                        data: "code"
                    },
                    {
                        title: "Concepto",
                        data: "name"
                    },
                    {
                        title: "Escuela Profesional",
                        data: "career"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        width: "50px",
                        render: function (data) {
                            return `<button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only btn-delete" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#regular-replace-table").DataTable(this.options);

                $('#regular-replace-table').on('click', '.btn-delete', function (e) {
                    var id = $(this).data("id");
                    form.delete.load(id);
                });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        },
    };

    var form = {
        create: {
            object: $("#create-form").validate({
                submitHandler: function (e) {
                    //mApp.block("#create-modal .modal-content");
                    $("#saveBtn").addLoader();

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.admission.reload();
                        datatable.regular.reload();

                        form.create.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#createAlertText").html(error.responseText);
                        else $("#createAlertText").html(_app.constants.ajax.message.error);

                        //toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        $("#createAlert").removeClass("m--hide").show();
                    }).always(function () {
                        $("#saveBtn").removeLoader();
                        //mApp.unblock("#create-modal .modal-content");
                    });
                }
            }),
            clear: function () {
                form.create.object.resetForm();
                $("#type-select").val(1).trigger("change");
            }
        },
        enrollment: {
            object: $("#create-enrollment-form").validate({
                submitHandler: function (e) {
                    mApp.block("#create-enrollment-modal .modal-content");
                    //$("#saveBtn").addLoader();

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.enrollment.reload();

                        form.enrollment.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#create-enrollment-alert-txt").html(error.responseText);
                        else $("#create-enrollment-alert-txt").html(_app.constants.ajax.message.error);
                        $("#create-enrollment-alert").removeClass("m--hide").show();
                    }).always(function () {
                        //$("#saveBtn").removeLoader();
                        mApp.unblock("#create-enrollment-modal .modal-content");
                    });
                }
            }),
            clear: function () {
                form.enrollment.object.resetForm();
                $("#type-select-2").val(3).trigger("change");
            }
        },
        delete: {
            load: function (id) {
                swal({
                    title: "¿Está seguro?",
                    text: "Se eliminará y no se realizará su cobro en la matrícula",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si, eliminarlo",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            url: "/admin/conceptos-matricula/eliminar",
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function () {
                                datatable.admission.reload();
                                datatable.regular.reload();
                                datatable.admissionReplace.reload();
                                datatable.regularReplace.reload();
                                datatable.enrollment.reload();

                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            },
                            error: function () {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                    }
                });
            }
        },
        createReplace: {
            object: $("#create-replace-form").validate({
                submitHandler: function (e) {
                    //mApp.block("#create-modal .modal-content");
                    $("#saveBtn3").addLoader();

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    })
                        .done(function () {
                            $(".modal").modal("hide");
                            $(".m-alert").addClass("m--hide");

                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                            datatable.admissionReplace.reload();
                            datatable.regularReplace.reload();
                            form.createReplace.clear();
                        })
                        .fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $("#create-replace-alert-txt").html(error.responseText);
                            else $("#create-replace-alert-txt").html(_app.constants.ajax.message.error);
                            $("#create-replace-alert").removeClass("m--hide").show();
                        })
                        .always(function () {
                            $("#saveBtn3").removeLoader();
                        });
                }
            }),
            clear: function () {
                form.createReplace.object.resetForm();
                //$("#type-select").val(1).trigger("change");
            }
        },
    };

    var select = {
        init: function () {
            $.ajax({
                url: ("/conceptos/get").proto().parseURL()
            }).done(function (data) {
                $("#concept-select").select2({
                    data: data.items,
                    dropdownParent: $("#create-modal")
                });

                $("#concept-select-2").select2({
                    data: data.items,
                    dropdownParent: $("#create-enrollment-modal")
                });

                $("#concept-select-3").select2({
                    data: data.items,
                    dropdownParent: $("#create-replace-modal")
                });
            });

            $("#type-select").select2({
                minimumResultsForSearch: 10,
                dropdownParent: $("#create-modal")
            });

            $("#type-select-2").select2({
                minimumResultsForSearch: 10,
                dropdownParent: $("#create-enrollment-modal")
            });

            $("#type-select-3").select2({
                minimumResultsForSearch: 10,
                dropdownParent: $("#create-replace-modal")
            });
            $("#type-select-3").on("change", function (e) {
                $("#concept-type-select").empty();

                $.ajax({
                    url: "/admin/conceptos-matricula/conceptos-tipo/get".proto().parseURL(),
                    data: {
                        type: $("#type-select-3").val(),
                    }
                }).done(function (data) {
                    $("#concept-type-select").select2({
                        data: data.items,
                        dropdownParent: $("#create-replace-modal")
                    });
                });
            });
            $("#type-select-3").trigger("change");

            $.ajax({
                url: ("/carreras/get").proto().parseURL()
            }).done(function (data) {

                $("#career-select-2").select2({
                    data: data.items,
                    dropdownParent: $("#create-replace-modal")
                });

                data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                $("#CareerId").select2({
                    data: data.items,
                    dropdownParent: $("#create-enrollment-modal")
                });
            });

            $.ajax({
                url: ("/tiposadmision/get").proto().parseURL()
            }).done(function (data) {
                data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });
                $("#AdmissionTypeId").select2({
                    data: data.items,
                    dropdownParent: $("#create-enrollment-modal")
                });
            });

            $("#condition-select").select2({
                dropdownParent: $("#create-modal")
            });

            $("#condition-select-2").select2({
                dropdownParent: $("#create-enrollment-modal")
            });
        }
    };

    var events = {
        init: function () {
            $("#apply-concepts").change(function () {
                var checked = this.checked;

                console.log(checked);

                mApp.block("#configuration-portlet .m-portlet__body");

                $.ajax({
                    url: "/admin/conceptos-matricula/aplicar-conceptos".proto().parseURL(),
                    type: "POST",
                    data: {
                        apply: checked
                    }
                }).done(function () {
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                }).fail(function (error) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                }).always(function () {
                    mApp.unblock("#configuration-portlet .m-portlet__body");
                });
            });

            $("#btn-generate").click(function () {
                swal({
                    title: "Generar pagos de matrícula",
                    text: "Se generarán los pagos de matrícula de los alumnos habilitados. En caso de ya existir pagos, estos volverán a re-generarse solo si no han sido pagados aún.",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Confirmar",
                    confirmButtonClass: "btn btn-success m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {
                        mApp.block("#configuration-portlet");

                        $.ajax({
                            url: "/admin/conceptos-matricula/generar-pagos".proto().parseURL(),
                            type: "POST"
                        }).done(function () {
                            toastr.success("Generación de pagos satisfactoria", _app.constants.toastr.title.success);
                        }).fail(function (error) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }).always(function () {
                            mApp.unblock("#configuration-portlet");
                        });
                    }
                });
            });
        }
    };

    return {
        init: function () {
            datatable.admission.init();
            datatable.regular.init();
            datatable.enrollment.init();
            datatable.admissionReplace.init();
            datatable.regularReplace.init();

            select.init();

            events.init();
        }
    };
}();

$(function () {
    InitApp.init();
});