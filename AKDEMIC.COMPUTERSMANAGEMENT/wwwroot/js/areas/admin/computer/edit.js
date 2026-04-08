var editcomputer = function () {
    var form = {
        object: $("#edit-form"),
        validate: function () {
            form.object.validate({
                submitHandler: function (formElement, e) {
                    $("#btnSave").addLoader();
                    e.preventDefault();
                    form.submit(formElement);
                }
            });
        },
        submit: function (form) {
            var formData = new FormData(form);

            for (var i = 0; i < conditions.files.length; i++) {
                formData.append(`Files[${i}].Id`, conditions.files[i].id);
                formData.append(`Files[${i}].File.FileWrapper`, conditions.files[i].file);
                formData.append(`Files[${i}].ToDo`, conditions.files[i].toDo);
            }

            $.ajax({
                url: $(form).attr("action"),
                type: "POST",
                data: formData,
                contentType: false,
                processData: false,
            }).done(function () {
                swal({
                    type: "success",
                    title: "Completado",
                    text: "Equipo Editado Satisfactoriamente.",
                    confirmButtonText: "Aceptar"
                }).then(function (isConfirm) {
                    if (isConfirm) {
                        location.href = '/admin/computadoras';
                    }
                });
            }).fail(function (e) {
                swal({
                    type: "error",
                    title: "Error",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    confirmButtonText: "Aceptar",
                    text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                });
            }).always(function () {
                $("#btnSave").removeLoader();
            });
        },
        init: function () {
            form.validate();
        }
    };

    var conditions = {
        files: [],
        counter: 0,
        events: {
            get: function () {
                mApp.block("#container_condition_files", { message: "Cargando imagenes..." });

                var Id = $("#Id").val();
                $.ajax({
                    url: `/admin/computadoras/get-files?computerId=${Id}`,
                    type: "GET"
                }).done(function (e) {
                    $.each(e, function (i, v) {
                        conditions.buildNewImage(v.fileUrl, v.id);
                        conditions.files.push({
                            id: v.id,
                            toDo: 0
                        });
                    });

                }).fail(function (e) {
                    toastr.error("Error al buscar los archivos", "Error");
                }).always(function (e) {
                    mApp.unblock("#container_condition_files");
                });
            },
            onSelect: function () {
                $("#input_Condition_File").on("change", function () {
                    var input = $(this);
                    var file = $(this)[0].files[0];
                    if (file !== undefined && file !== null) {
                        conditions.loadImage(file);
                        conditions.files.push({
                            id: conditions.counter,
                            file: file,
                            toDo : 1
                        });
                        input.val("");
                        $("#lbl_condition").text("Seleccionar Archivo");
                    }
                });
            },
            onDeleteImage: function () {
                $("#container_condition_files").on("click", ".btn_delete_file", function () {
                    var div = $(this).parent().parent();
                    var id = $(this).data("id");
                    swal({
                        type: "error",
                        title: "Elimnará el archivo.",
                        text: "¿Seguro que desea eliminar el archivo seleccionado?.",
                        confirmButtonText: "Aceptar",
                        showCancelButton: true,
                    }).then(function (isConfirm) {
                        if (isConfirm.value) {
                            var file = conditions.files.filter((v) => v.id === id)[0];
                            if (file.toDo === 0) {
                                file.toDo = 3;
                            } else {
                                var indexOf = conditions.files.indexOf(file);
                                conditions.files.splice(indexOf, 1);
                            }
                            div.remove();
                        }
                    });

                });
            },
            init: function () {
                conditions.events.get();
                conditions.events.onSelect();
                conditions.events.onDeleteImage();
            }
        },
        loadImage: function (file) {
            var reader = new FileReader();

            reader.onload = function (e) {
                var src = e.target.result;
                conditions.buildNewImage(src);
            };

            reader.readAsDataURL(file);
        },
        buildNewImage: function (src, id = null) {
            var vSrc = id === null ? src : `/imagenes/${src}`;
            var html = `<div class="col-lg-3 col-md-4 col-sm-6 row">
                            <div class="col-12 condition_file">
                                <img data-id="${id === null ? conditions.counter : id}" style="width:100%;" src="${vSrc}"/>
                            </div>
                            <div class="mt-2 col-12 d-flex justify-content-center align-items-center">`;
                if (id !== null) {
                    html += `<a href='/descargar/computadoras/condiciones/archivos/${id}' target='_blank' title="Descargar" class="d-flex align-items-center mr-2 justify-content-center btn btn-primary m-btn m-btn--icon m-btn--icon-only m-btn--custom m-btn--pill"><span><i class="la la-download"></i></span></a>`;
                }
                    html+= `<button data-id="${id===null?conditions.counter:id}" title="Eliminar" type="button" class="btn_delete_file d-flex justify-content-center btn btn-danger m-btn m-btn--icon m-btn--icon-only m-btn--custom m-btn--pill"><span><i class="la la-close"></i></span></button>
                            </div>
                        </div>`;

            $("#container_condition_files").append(html);
            if (id !== null) conditions.counter++; 
        },
        init: function () {
            conditions.events.init();
        }
    };

    var events = {
        get: function () {
            var Id = $("#Id").val();
            $.ajax({
                url: `/admin/computadoras/${Id}/detalle`.proto().parseURL(),
                type: "GET"
            }).done(function (result) {
                $("#edit-form input[name=Id]").val(result.id);
                $("#edit-form input[name=Code]").val(result.code);
                $("#edit-form input[name=Brand]").val(result.brand);
                $("#edit-form input[name=Model]").val(result.model);
                $("#edit-form input[name=NSerie]").val(result.nSerie);
                $("#edit-form input[name=YearModel]").val(result.yearModel)
                $("#edit-form input[name=PDate]").datepicker("setDate", result.pDate);
                $("#edit-form input[name=WarrantyEndDate]").datepicker("setDate", result.warrantyEndDate);
                $("#edit-form select[name=StateId]").val(result.stateId).trigger('change');
                $("#edit-form select[name=PersonalId]").val(result.personalId).trigger('change');
                $("#edit-form select[name=DependencyId]").val(result.dependencyId).trigger('change');
                $("#edit-form select[name=ComputerSupplierId]").val(result.computerSupplierId).trigger('change');
                $("#edit-form select[name=TypeId]").val(result.typeId).trigger('change');
            }).fail(function (error) {
                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                $("#add_form_msg").removeClass("m--hide").show();
            }).always(function () {

            });
        },
        init: function () {
            events.get();
        }
    };

    var datepicker = {
        init: function () {
            $("#PDate").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            });
            $("#WarrantyEndDate").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            });
        }
    };

    var select2 = {
        computerSuppliers: {
            load: function () {
                $.ajax({
                    url: `/proveedores-computadoras/get`.proto().parseURL()
                }).done(function (result) {
                    $("#editComputerSupplier").select2({
                        data: result
                    });
                });
            },
            init: function () {
                this.load();
            }
        },
        computerState: {
            load: function () {
                $.ajax({
                    url: `/estados-computadoras/get`.proto().parseURL()
                }).done(function (result) {
                    $("#addComputerState").select2({
                        data: result
                    });
                });
            },
            init: function () {
                this.load();
            }
        },
        computerPersonal: {
            load: function () {
                $.ajax({
                    url: `/personal-worker/get`.proto().parseURL()
                }).done(function (result) {
                    $("#addComputerPersonal").select2({
                        data: result
                    });
                });
            },
            init: function () {
                this.load();
            }
        },
        dependency: {
            load: function () {
                $.ajax({
                    url: `/dependencias/get`.proto().parseURL()
                }).done(function (result) {
                    $("#editDependency").select2({
                        data: result
                    });
                });
            },
            init: function () {
                this.load();
            }
        },
        type: {
            load: function () {
                $.ajax({
                    url: `/tipos-computadoras/get`.proto().parseURL()
                }).done(function (result) {
                    $("#editComputerType").select2({
                        data: result
                    });
                });
            },
            init: function () {
                this.load();
            }
        },
        init: function () {
            select2.computerSuppliers.init();
            select2.computerState.init();
            select2.computerPersonal.init();
            select2.dependency.init();
            select2.type.init();
        }
    };
    return {
        init: function () {
            select2.init();
            form.init();
            datepicker.init();
            conditions.init();
            events.init();
        }
    }
}();

$(function () {
    editcomputer.init();
})