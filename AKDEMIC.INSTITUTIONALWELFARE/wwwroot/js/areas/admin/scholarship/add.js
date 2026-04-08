var addscholarship = function () {

    var form = {
        object: $("#add_scholarship_form").validate({
            submitHandler: function (formElement, e) {
                e.preventDefault();
                var formData = new FormData(formElement);

                for (var i = 0; i < datatable.requirement.data.length; i++) {
                    formData.append(`Requirements[${i}].Name`, datatable.requirement.data[i].name);
                    formData.append(`Requirements[${i}].Description`, datatable.requirement.data[i].description);
                }

                for (var i = 0; i < datatable.format.data.length; i++) {
                    formData.append(`Formats[${i}].Name`, datatable.format.data[i].name);
                    formData.append(`Formats[${i}].Description`, datatable.format.data[i].description);
                    formData.append(`Formats[${i}].File`, datatable.format.data[i].file);
                }

                $("#add_scholarship_form").find(":input").attr("disabled", true);

                $.ajax({
                    url: "/admin/becas/agregar-beca",
                    type: "post",
                    data: formData,
                    contentType: false,
                    processData: false
                })
                    .done(function (e) {
                        swal({
                            type: "success",
                            title: "Completado",
                            text: "Beca creada satisfactoriamente.",
                            confirmButtonText: "Aceptar",
                            allowOutsideClick: false
                        }).then(function (isConfirm) {
                            if (isConfirm) {
                                location.href = `/admin/becas`;
                            }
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
                        $("#add_scholarship_form").find(":input").attr("disabled", false);
                    });
            }
        })
    };

    var datatable = {
        requirement: {
            index : 0,
            data: [],
            object: null,
            options: {
                columns: [
                    {
                        title: "Nombre",
                    },
                    {
                        title: "Descripción",
                    },
                    {
                        title: "Opciones"
                    }
                ],
                orderMulti: false,
                pagingType: "full_numbers",
                processing: true,
                responsive: true,
                serverSide: false
            },
            events: {
                onDelete: function () {
                    $("#add_scholarship_form").on("click", ".btn-delete-requirement", function () {
                        var id = $(this).data("id");
                        var trParent = $(this).parent().parent();

                        swal({
                            type: "error",
                            title: "Elimnará el registro.",
                            text: "¿Seguro que desea eliminar el registro seleccionado?.",
                            confirmButtonText: "Aceptar",
                            showCancelButton: true,
                        }).then(function (isConfirm) {
                            if (isConfirm.value) {
                                var file = datatable.requirement.data.filter((v) => v.Id === id)[0];
                                var indexOf = datatable.requirement.data.indexOf(file);
                                datatable.requirement.data.splice(indexOf, 1);
                                datatable.requirement.object.row(trParent).remove().draw(false);
                            }
                        });

                    });
                },
                init: function () {
                    this.onDelete();
                }
            },
            init: function () {
                datatable.requirement.object = $("#datatable_requirements").DataTable(datatable.requirement.options);
                datatable.requirement.events.init();
            }
        },
        format: {
            index: 0,
            data: [],
            object: null,
            options: {
                columns: [
                    {
                        title: "Nombre",
                    },
                    {
                        title: "Descripción",
                    },
                    {
                        title: "Opciones"
                    }
                ],
                orderMulti: false,
                pagingType: "full_numbers",
                processing: true,
                responsive: true,
                serverSide: false
            },
            events: {
                onDelete: function () {
                    $("#add_scholarship_form").on("click", ".btn-delete-format", function () {
                        var id = $(this).data("id");
                        var trParent = $(this).parent().parent();

                        swal({
                            type: "error",
                            title: "Elimnará el registro.",
                            text: "¿Seguro que desea eliminar el registro seleccionado?.",
                            confirmButtonText: "Aceptar",
                            showCancelButton: true,
                        }).then(function (isConfirm) {
                            if (isConfirm.value) {
                                var file = datatable.format.data.filter((v) => v.Id === id)[0];
                                var indexOf = datatable.format.data.indexOf(file);
                                datatable.format.data.splice(indexOf, 1);
                                datatable.format.object.row(trParent).remove().draw(false);
                            }
                        });

                    });
                },
                init: function () {
                    this.onDelete();
                }
            },
            init: function () {
                datatable.format.object = $("#datatable_formats").DataTable(datatable.format.options);
                datatable.format.events.init();
            }
        },
        init: function () {
            datatable.requirement.init();
            datatable.format.init();
        }
    }

    var select = {
        scholarshipTypes: {
            load: function () {
                $.ajax({
                    url: "/get-tipos-beca",
                    type: "GEt"
                })
                    .done(function (e) {
                        $("#ScholarshipTypeId").select2({
                            data: e,
                            placeholder: "Seleccionar tipo de beca..."
                        });

                        $("#ScholarshipTypeId").val(null).trigger("change");
                    })
            },
            init: function () {
                this.load();
            }
        },
        init: function () {
            select.scholarshipTypes.init();
        }
    };

    var datepicker = {
        startDate: function () {
            $("#ApplicationStartDate").datepicker({
                clearBtn: false,
                orientation: "bottom",
                format: "dd/mm/yyyy"
            })
                .on('changeDate', function (selected) {
                    $("#ApplicationEndDate").datepicker('setStartDate', $(this).val());
                });
        },
        endDate: function () {
            $("#ApplicationEndDate").datepicker({
                clearBtn: false,
                orientation: "bottom",
                minDate: 0,
                startDate: '+0d',
                format: "dd/mm/yyyy"
            })
                .on('changeDate', function (selected) {
                    $("#ApplicationStartDate").datepicker('setEndDate', $(this).val());
                });
        },
        init: function () {
            this.startDate();
            this.endDate();
        }
    }

    var modal = {
        requirement: {
            object: $("#modal_requirement"),
            form: {
                object: $("#form_requirement").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        var name = $("#form_requirement").find("[name='Name']").val();
                        var description = $("#form_requirement").find("[name='Description']").val();

                        var data = {
                            id: datatable.requirement.index,
                            name,
                            description
                        }

                        datatable.requirement.index++;

                        datatable.requirement.data.push(data);
                        datatable.requirement.object.row.add([
                            name,
                            events.getFormatStringDescription(data.description),
                            `<button type='button' data-id='${data.id}' class='btn btn-danger btn-sm m-btn--icon btn-delete-requirement'><i class='la la-trash'></i></button>`
                        ]).draw(false);

                        modal.requirement.object.modal("hide");
                    }
                })
            },
            events: {
                onHidden: function () {
                    modal.requirement.object.on('hidden.bs.modal', function (e) {
                        modal.requirement.form.object.resetForm();
                    })
                },
                init: function () {
                    this.onHidden();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        format: {
            object: $("#modal_format"),
            form: {
                object: $("#form_format").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        var name = $("#form_format").find("[name='Name']").val();
                        var description = $("#form_format").find("[name='Description']").val();
                        var file = $("#form_format").find("[name='File']")[0].files[0];

                        var data = {
                            id: datatable.requirement.index,
                            name,
                            description,
                            file
                        }

                        datatable.format.index++;

                        datatable.format.data.push(data);
                        datatable.format.object.row.add([
                            name,
                            events.getFormatStringDescription(data.description),
                            `<button type='button' data-id='${data.id}' class='btn btn-danger btn-sm m-btn--icon btn-delete-format'><i class='la la-trash'></i></button>`
                        ]).draw(false);

                        modal.format.object.modal("hide");
                    }
                })
            },
            events: {
                onHidden: function () {
                    modal.format.object.on('hidden.bs.modal', function (e) {
                        modal.format.form.object.resetForm();
                        modal.format.object.find(".custom-file-label").text("Seleccionar archivo");
                    })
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
            modal.requirement.init();
            modal.format.init();
        }
    }

    var events = {
        getFormatStringDescription: function (string) {
            if (string && string.length > 35)
                return `${string.substring(0,34)}...`

            return string;
        }
    }

    return {
        init: function () {
            select.init();
            datepicker.init();
            datatable.init();
            modal.init();
        }
    }
}();

$(() => {
    addscholarship.init();
});