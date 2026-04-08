var newcomputer = function () {
    var form = {
        object: $("#add-form"),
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
                formData.append(`Files[${i}].ToDo`, 0);
                formData.append(`Files[${i}].File.FileWrapper`, conditions.files[i].file);
            }

            $.ajax({
                url: $(form).attr("action"),
                type: "POST",
                //data: toFormData(conditions.files),
                data: formData,
                contentType: false,
                processData: false,
            }).done(function (data) {
                console.log('ID  de  - '+data);
                swal({
                    type: "success",
                    title: "Completado",
                    text: "Equipo Registrado Satisfactoriamente.",
                    confirmButtonText: "Aceptar"
                }).then(function (isConfirm) {
                    if (isConfirm) {
                        var url = `/admin/computadoras`;
                        //var url = `/admin/computadoras/editar?id=${data}`;
                        location.href = url;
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
        files : [],
        counter: 0,
        events: {
            onSelect: function () {
                $("#input_Condition_File").on("change", function () {
                    var input = $(this);
                    var file = $(this)[0].files[0];
                    if (file !== undefined && file !== null) {
                        conditions.loadImage(file);
                        conditions.files.push({
                            id: conditions.counter,
                            file: file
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
                            var indexOf = conditions.files.indexOf(file);
                            conditions.files.splice(indexOf, 1);
                            div.remove();
                            console.log(conditions.files);
                        }
                    });

                });
            },
            init: function () {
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
        buildNewImage: function (src) {
            var html = `<div class="col-lg-3 col-md-4 col-sm-6 row">
                            <div class="col-12 condition_file">
                                <img data-id="${conditions.counter}" style="width:100%;" src="${src}"/>
                            </div>
                            <div class="mt-2 col-12 d-flex justify-content-center align-items-center">
                                <button data-id="${conditions.counter}" title="Eliminar" type="button" class="btn_delete_file d-flex justify-content-center btn btn-danger m-btn m-btn--icon m-btn--icon-only m-btn--custom m-btn--pill"><span><i class="la la-close"></i></span></button>
                            </div>
                        </div>`;

            $("#container_condition_files").append(html);
            conditions.counter++;
        },
        init: function () {
            conditions.events.init();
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
                    $("#addComputerSupplier").select2({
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
                    $("#addDependency").select2({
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
                    $("#addComputerType").select2({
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
        }
    };
}();

$(function () {
    newcomputer.init();
});