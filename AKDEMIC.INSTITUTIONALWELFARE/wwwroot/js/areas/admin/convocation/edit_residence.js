var edit = function () {

    var Id = $("#Id").val();

    var form = {
        convocation: {
            object: $("#edit_convocation_form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();

                    var formData = new FormData(formElement);

                    for (var i = 0; i < datatable.requirement.localData.length; i++) {
                        formData.append(`Requirements[${i}].Id`, datatable.requirement.localData[i].id);
                        formData.append(`Requirements[${i}].Code`, datatable.requirement.localData[i].code);
                        formData.append(`Requirements[${i}].Name`, datatable.requirement.localData[i].name);
                        formData.append(`Requirements[${i}].Description`, datatable.requirement.localData[i].description);
                        formData.append(`Requirements[${i}].ToDo`, datatable.requirement.localData[i].toDo);
                    }

                    for (var i = 0; i < datatable.format.localData.length; i++) {
                        formData.append(`Formats[${i}].Id`, datatable.format.localData[i].id);
                        formData.append(`Formats[${i}].Code`, datatable.format.localData[i].code);
                        formData.append(`Formats[${i}].Name`, datatable.format.localData[i].name);
                        formData.append(`Formats[${i}].File`, datatable.format.localData[i].file);
                        formData.append(`Formats[${i}].ToDo`, datatable.format.localData[i].toDo);
                    }

                    $("#edit_convocation_form").find(":input").attr("disabled", true);

                    mApp.block("#edit_convocation_form", {
                        message: "Editando convocatoria..."
                    });

                    $.ajax({
                        url: `/admin/convocatorias/editar`,
                        type: "post",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (e) {
                            swal({
                                type: "success",
                                title: "Completado",
                                text: "Convocatoria editada satisfactoriamente.",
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
                            $("#edit_convocation_form").find(":input").attr("disabled", false);
                            mApp.unblock("#edit_convocation_form");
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
                    { title: "Código", data: "code" },
                    { title: "Nombre", data: "name" },
                    { title: "Descripción", data: "description" },
                    {
                        title: "Opciones", data: null, render: function (row) {
                            var tpm = "";
                            if (!row.isNew) {
                                tpm += `<button type="button" data-id="${row.id}" data-object="${row.proto().encode()}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit" title="Editar"><span><i class="la la-edit"></i><span>Editar</span></span></button> `;
                            }
                            tpm += `<button type="button" data-id="${row.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="Eliminar"><span><i class="la la-trash"></i><span>Eliminar</span></span></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            reload: function () {
                datatable.requirement.object.clear();
                datatable.requirement.object.rows.add(datatable.requirement.localData.filter((v) => v.toDo != 3));
                datatable.requirement.object.draw(false);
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
                                var entity = datatable.requirement.localData.filter((v) => v.id == id)[0];
                                if (entity.isNew) {
                                    var indexOf = datatable.requirement.localData.indexOf(entity);
                                    datatable.requirement.localData.splice(indexOf, 1);
                                } else {
                                    entity.toDo = 3;
                                }

                                datatable.requirement.reload();
                            }
                        });
                    })
                },
                onEdit: function () {
                    $("#table_requirements").on("click", ".btn-edit", function () {
                        var data = $(this).data("object");
                        data = data.proto().decode();
                        modal.requirement.events.show(data);
                    })
                },
                getData: function () {
                    mApp.block("#table_requirements", {
                        message: "Cargando requerimientos..."
                    });
                    $.ajax({
                        url: `/admin/convocatorias/requerimientos/get`,
                        data: {
                            convocationId: Id
                        },
                        type: "get"
                    }).done(function (data) {

                        for (var i = 0; i < data.length; i++) {
                            var entity = {
                                id: data[i].id,
                                name: data[i].name,
                                code: data[i].code,
                                description: data[i].description,
                                toDo: 0,
                                isNew: false
                            };
                            datatable.requirement.localData.push(entity);
                        }

                        datatable.requirement.reload();

                        mApp.unblock("#table_requirements");
                    });
                },
                init: function () {
                    this.getData();
                    this.onEdit();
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
                    { title: "Código", data: "code" },
                    { title: "Nombre", data: "name" },
                    {
                        title: "Opciones", data: null, render: function (row) {
                            var tpm = "";
                            if (!row.isNew) {
                                if (row.toDo != 2) {
                                    tpm += `<a href="/archivos/${row.fileUrl}" target='_blank' class="btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-download"></i></a> `;
                                }
                                tpm += `<button type="button" data-id="${row.id}" data-object="${row.proto().encode()}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit" title="Eliminar"><span><i class="la la-edit"></i><span>Editar</span></span></button> `;
                            }
                            tpm += `<button type="button" data-id="${row.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="Eliminar"><span><i class="la la-trash"></i><span>Eliminar</span></span></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            reload: function () {
                datatable.format.object.clear();
                datatable.format.object.rows.add(datatable.format.localData.filter((v) => v.toDo != 3));
                datatable.format.object.draw(false);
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
                                var entity = datatable.format.localData.filter((v) => v.id == id)[0];
                                if (entity.isNew) {
                                    var indexOf = datatable.format.localData.indexOf(entity);
                                    datatable.format.localData.splice(indexOf, 1);
                                } else {
                                    entity.toDo = 3;
                                }

                                datatable.format.reload();
                            }
                        });
                    })
                },
                onEdit: function () {
                    $("#table_formats").on("click", ".btn-edit", function () {
                        var data = $(this).data("object");
                        data = data.proto().decode();
                        modal.format.events.show(data);
                    })
                },
                getData: function () {
                    mApp.block("#table_formats", {
                        message: "Cargando formatos..."
                    });
                    $.ajax({
                        url: `/admin/convocatorias/formatos/get`,
                        data: {
                            convocationId: Id
                        },
                        type: "get"
                    }).done(function (data) {
                        console.log(data);
                        for (var i = 0; i < data.length; i++) {
                            var entity = {
                                id: data[i].id,
                                name: data[i].name,
                                code: data[i].code,
                                fileUrl: data[i].fileUrl,
                                toDo: 0,
                                isNew: false
                            };
                            datatable.format.localData.push(entity);
                        }

                        datatable.format.reload();

                        mApp.unblock("#table_formats");
                    });
                },
                init: function () {
                    this.getData();
                    this.onDelete();
                    this.onEdit();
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
                        var id = modal.requirement.object.find("[name='Id']").val();
                        var code = modal.requirement.object.find("[name='Code']").val();
                        var name = modal.requirement.object.find("[name='Name']").val();
                        var description = modal.requirement.object.find("[name='Description']").val();


                        if (id == "" || id == null) {
                            var data = {
                                id: modal.requirement.counter,
                                code: code,
                                name: name,
                                description: description,
                                toDo: 1,
                                isNew: true
                            };

                            datatable.requirement.localData.push(data);
                            modal.requirement.counter += 1;
                            toastr.success("Requerimiento agregado", "Hecho!");

                        } else {
                            var entity = datatable.requirement.localData.filter((v) => v.id == id)[0];
                            entity.code = code;
                            entity.name = name;
                            entity.description = description;

                            if (!entity.isNew) {
                                entity.toDo = 2;
                            }

                            toastr.success("Requerimiento editado", "Hecho!");
                        }

                        modal.requirement.object.modal("hide");
                        datatable.requirement.reload();
                    }
                })
            },
            events: {
                show: function (data) {
                    modal.requirement.object.find(".modal-title").text("Editar Requerimiento");
                    modal.requirement.object.modal("show");
                    modal.requirement.object.find("[name='Id']").val(data.id);
                    modal.requirement.object.find("[name='Code']").val(data.code);
                    modal.requirement.object.find("[name='Name']").val(data.name);
                    modal.requirement.object.find("[name='Description']").val(data.description);

                },
                onHidden: function () {
                    modal.requirement.object.on('hidden.bs.modal', function (e) {
                        modal.requirement.object.find("[name='Id']").val(null);
                        modal.requirement.form.object.resetForm();
                        modal.requirement.object.find(".modal-title").text("Agregar Requerimiento");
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
                        var id = modal.format.object.find("[name='Id']").val();
                        var code = modal.format.object.find("[name='Code']").val();
                        var name = modal.format.object.find("[name='Name']").val();
                        var file = modal.format.object.find("[name='File']")[0].files[0];

                        if (id == "" || id == null) {
                            var data = {
                                id: modal.format.counter,
                                code: code,
                                name: name,
                                file: file,
                                toDo: 1,
                                isNew: true
                            };

                            datatable.format.localData.push(data);

                            modal.format.counter += 1;
                            toastr.success("Formato agregado", "Hecho!");
                        } else {

                            var entity = datatable.format.localData.filter((v) => v.id == id)[0];
                            entity.code = code;
                            entity.name = name;

                            if (!entity.isNew) {
                                entity.toDo = 2;
                            }

                            if (file != null) {
                                entity.file = file;
                            }

                            toastr.success("Formato Editado", "Hecho!");
                        }

                        modal.format.object.modal("hide");
                        datatable.format.reload();

                    }
                })
            },
            events: {
                show: function (data) {
                    modal.format.object.find(".modal-title").text("Editar formato");
                    modal.format.object.modal("show");
                    modal.format.object.find("[name='Id']").val(data.id);
                    modal.format.object.find("[name='Code']").val(data.code);
                    modal.format.object.find("[name='Name']").val(data.name);
                    modal.format.object.find("[name='File']").prop('required', false);

                },
                onHidden: function () {
                    modal.format.object.on('hidden.bs.modal', function (e) {
                        modal.format.form.object.resetForm();
                        modal.format.object.find("[name='Id']").val(null);
                        modal.format.object.find("[name='File']").val(null).trigger("change");
                        modal.format.object.find(".custom-file-label").text("Seleccionar un archivo");
                        modal.format.object.find(".modal-title").text("Agregar formato");
                        modal.format.object.find("[name='File']").prop('required', true);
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
    edit.init();
});