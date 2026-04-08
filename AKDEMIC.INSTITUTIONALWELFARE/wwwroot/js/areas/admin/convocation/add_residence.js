var add = function () {

    var form = {
        convocation: {
            object: $("#add_convocation_form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();

                    var formData = new FormData(formElement);

                    for (var i = 0; i < datatable.requirement.localData.length; i++) {
                        formData.append(`Requirements[${i}].Code`, datatable.requirement.localData[i].code);
                        formData.append(`Requirements[${i}].Name`, datatable.requirement.localData[i].name);
                        formData.append(`Requirements[${i}].Description`, datatable.requirement.localData[i].description);
                    }

                    for (var i = 0; i < datatable.format.localData.length; i++) {
                        formData.append(`Formats[${i}].Code`, datatable.format.localData[i].code);
                        formData.append(`Formats[${i}].Name`, datatable.format.localData[i].name);
                        formData.append(`Formats[${i}].File`, datatable.format.localData[i].file);
                    }

                    $("#add_convocation_form").find(":input").attr("disabled", true);

                    mApp.block("#add_convocation_form", {
                        message: "Agregando convocatoria..."
                    });

                    $.ajax({
                        url: `/admin/convocatorias/agregar`,
                        type: "post",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (e) {
                            swal({
                                type: "success",
                                title: "Completado",
                                text: "Convocatoria agregada satisfactoriamente.",
                                confirmButtonText: "Aceptar",
                                allowOutsideClick: false
                            }).then(function (isConfirm) {
                                if (isConfirm) {
                                    location.href = `/admin/convocatorias/residencia-estudiantil`;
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
                            $("#add_convocation_form").find(":input").attr("disabled", false);
                            mApp.unblock("#add_convocation_form");
                        });
                }
            })
        }
    }

    var datatable = {
        requirement: {
            object: null,
            localData: [],
            options: {
                lengthMenu: [10, 25, 50],
                orderMulti: false,
                pagingType: "full_numbers",
                processing: true,
                responsive: true,
                serverSide: false,
                columns: [
                    { title: "Código" },
                    { title: "Nombre" },
                    { title: "Descripción" },
                    { title: "Opciones" }
                ]
            },
            events: {
                onDelete: function () {
                    $("#table_requirements").on("click", ".btn-delete", function () {
                        var id = $(this).data("id");
                        var trParent = $(this).parent().parent();
                        swal({
                            type: "warning",
                            title: "Eliminará el requerimiento seleccionado.",
                            text: "¿Seguro que desea eliminar el requerimiento?.",
                            confirmButtonText: "Aceptar",
                            showCancelButton: true
                        }).then(function (isConfirm) {
                            if (isConfirm.value) {
                                var entity = datatable.requirement.localData.filter((v) => v.id === id)[0];
                                var indexOf = datatable.requirement.localData.indexOf(entity);
                                datatable.requirement.localData.splice(indexOf, 1);
                                datatable.requirement.object.row(trParent).remove().draw(false);
                            }
                        });
                    })
                },
                init: function () {
                    this.onDelete();
                }
            },
            init: function () {
                datatable.requirement.object = $("#table_requirements").DataTable(datatable.requirement.options);
                datatable.requirement.events.init();
            }
        },
        format: {
            object: null,
            localData: [],
            options: {
                lengthMenu: [10, 25, 50],
                orderMulti: false,
                pagingType: "full_numbers",
                processing: true,
                responsive: true,
                serverSide: false,
                columns: [
                    { title: "Código" },
                    { title: "Nombre" },
                    { title: "Opciones" }
                ]
            },
            events: {
                onDelete: function () {
                    $("#table_formats").on("click", ".btn-delete", function () {
                        var id = $(this).data("id");
                        var trParent = $(this).parent().parent();
                        swal({
                            type: "warning",
                            title: "Eliminará el formato seleccionado.",
                            text: "¿Seguro que desea eliminar el formato?.",
                            confirmButtonText: "Aceptar",
                            showCancelButton: true
                        }).then(function (isConfirm) {
                            if (isConfirm.value) {
                                var entity = datatable.format.localData.filter((v) => v.id === id)[0];
                                var indexOf = datatable.format.localData.indexOf(entity);
                                datatable.format.localData.splice(indexOf, 1);
                                datatable.format.object.row(trParent).remove().draw(false);
                            }
                        });
                    })
                },
                init: function () {
                    this.onDelete();
                }
            },
            init: function () {
                datatable.format.object = $("#table_formats").DataTable(datatable.format.options);
                datatable.format.events.init();
            }
        },
        init: function () {
            datatable.requirement.init();
            datatable.format.init();
        }
    }

    var modal = {
        requirement: {
            counter: 0,
            object: $("#modal_requirement"),
            form: {
                object: $("#form_requirement").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        var code = modal.requirement.object.find("[name='Code']").val();
                        var name = modal.requirement.object.find("[name='Name']").val();
                        var description = modal.requirement.object.find("[name='Description']").val();

                        var data = {
                            id: modal.requirement.counter,
                            code: code,
                            name: name,
                            description: description
                        };

                        datatable.requirement.localData.push(data);
                        datatable.requirement.object.row.add([
                            data.code,
                            data.name,
                            data.description,
                            `<button type="button" data-id="${data.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="Eliminar"><span><i class="la la-trash"></i><span>Eliminar</span></span></button>`
                        ]).draw(false);

                        modal.requirement.object.modal("hide");

                        modal.requirement.counter += 1;
                        toastr.success("Requerimiento agregado", "Hecho!");
                    }
                })
            },
            events: {
                onHidden: function () {
                    modal.requirement.object.on('hidden.bs.modal', function (e) {
                        modal.requirement.form.object.resetForm();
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
        format: {
            counter: 0,
            object: $("#modal_format"),
            form: {
                object: $("#form_format").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        var code = modal.format.object.find("[name='Code']").val();
                        var name = modal.format.object.find("[name='Name']").val();
                        var file = modal.format.object.find("[name='File']")[0].files[0];

                        var data = {
                            id: modal.format.counter,
                            code: code,
                            name: name,
                            file: file
                        };

                        datatable.format.localData.push(data);
                        datatable.format.object.row.add([
                            data.code,
                            data.name,
                            `<button type="button" data-id="${data.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="Eliminar"><span><i class="la la-trash"></i><span>Eliminar</span></span></button>`
                        ]).draw(false);

                        modal.format.object.modal("hide");

                        modal.format.counter += 1;
                        toastr.success("Formato agregado", "Hecho!");
                    }
                })
            },
            events: {
                onHidden: function () {
                    modal.format.object.on('hidden.bs.modal', function (e) {
                        modal.format.form.object.resetForm();
                        modal.format.object.find("[name='File']").val(null).trigger("change");
                        modal.format.object.find(".custom-file-label").text("Seleccionar un archivo");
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
            modal.requirement.init();
            modal.format.init();
        }
    }

    var datepicker = {
        init: function () {
            $(".datepicker-input").datepicker({
                clearBtn: false,
                orientation: "bottom",
                startDate: '0d',
                format: "dd/mm/yyyy"
            });
        }
    }

    return {
        init: function () {
            datepicker.init();
            datatable.init();
            modal.init();
        }
    }
}();

$(() => {
    add.init();
});