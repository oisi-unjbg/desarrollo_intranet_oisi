var edit = function () {
    var form = {
        object: $("#edit_scholarship"),
        events: {
            validate: function () {
                form.object.validate({
                    rules: {
                        Name: {
                            required: true,
                        },
                        Programs: {
                            required: true
                        },
                        StartDate: {
                            required: true
                        },
                        EndDate: {
                            required: true
                        },
                        TermId: {
                            required: true
                        },
                        Requirements: {
                            required: true,
                        },
                        Banner: {
                            required: true
                        }
                    },
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        form.events.submit(formElement);
                    }
                });
            },
            submit: function (formElement) {
                mApp.block("#new__portlet");

                if (datatable.files.data.filter((v) => v.ToDo !== 3).length <= 0) {
                    swal({
                        type: "error",
                        title: "Error!",
                        text: "Es necesario agregar por lo menos un documento de requisitos.",
                        confirmButtonText: "Aceptar"
                    });
                    mApp.unblock("#new__portlet");
                    return;
                }

                form.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                var formData = new FormData($(formElement)[0]);

                for (var i = 0; i < datatable.files.data.length; i++) {
                    formData.append(`Files[${i}].Name`, datatable.files.data[i].name);
                    formData.append(`Files[${i}].File.FileWrapper`, datatable.files.data[i].file);
                    formData.append(`Files[${i}].ToDo`, datatable.files.data[i].ToDo);
                    formData.append(`Files[${i}].Id`, datatable.files.data[i].Id);
                }

                $.ajax({
                    url: "/admin/becas/editar",
                    type: "POST",
                    data: formData,
                    contentType: false,
                    processData: false
                })
                    .done(function (e) {
                        swal({
                            type: "success",
                            title: "Hecho!",
                            text: "La beca ha sido actualizada satisfactoriamente.",
                            confirmButtonText: "Aceptar"
                        }).then(function (isConfirm) {
                            if (isConfirm) {
                                window.location.href = "/admin/becas";
                            };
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
                        mApp.unblock("#new__portlet");
                        form.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                    });
            },
            init: function () {
                this.validate();
            }
        },
        init: function () {
            form.events.init();
        }
    };

    var datatable = {
        files: {
            data: [],
            object: null,
            options: {
                dom: "<'top'i>rt<'bottom'lp><'clear'>",
                language: {
                    "sProcessing": "<div class='m-blockui' style='display: inline; background: none; box-shadow: none;'><span>Cargando...</span><span><div class='m-loader  m-loader--brand m-loader--lg'></div></span></div>",
                    "sLengthMenu": "Mostrar _MENU_ registros",
                    "sZeroRecords": "No se encontraron resultados",
                    "sEmptyTable": "Ningún dato disponible en esta tabla",
                    "sInfo": "Mostrando _START_ - _END_ de _TOTAL_ registros",
                    "sInfoEmpty": "Mostrando 0 - 0 de 0 registros",
                    "sInfoFiltered": "(filtrado de _MAX_ registros)",
                    "sInfoPostFix": "",
                    "sSearch": "Buscar:",
                    "sUrl": "",
                    "sInfoThousands": ",",
                    "sLoadingRecords": "Cargando...",
                    "oPaginate": {
                        "sFirst": "<i class='la la-angle-double-left'></i>",
                        "sLast": "<i class='la la-angle-double-right'></i>",
                        "sNext": "<i class='la la-angle-right'></i>",
                        "sPrevious": "<i class='la la-angle-left'></i>"
                    },
                    "oAria": {
                        "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                        "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                    }
                },
                lengthMenu: [10, 25, 50],
                orderMulti: false,
                pagingType: "full_numbers",
                processing: true,
                responsive: true,
                serverSide: false
            },
            events: {
                onDelete: function () {
                    form.object.on("click", ".btn-delete", function () {
                        var id = $(this).data("id");
                        var trParent = $(this).parent().parent();

                        swal({
                            type: "error",
                            title: "Elimnará el archivo.",
                            text: "¿Seguro que desea eliminar el archivo seleccionado?.",
                            confirmButtonText: "Aceptar",
                            showCancelButton: true,
                        }).then(function (isConfirm) {
                            if (isConfirm.value) {
                                var file = datatable.files.data.filter((v) => v.Id === id)[0];
                                if (file.isNew) {
                                    var indexOf = datatable.files.data.indexOf(file);
                                    datatable.files.data.splice(indexOf, 1);
                                } else {
                                    file.ToDo = 3;
                                }
                                datatable.files.object.row(trParent).remove().draw(false);
                            }
                        });
                    });
                },
                onDownload: function () {
                    datatable.files.object.on("click", ".btn-download", function () {
                        var id = $(this).data("id");
                        var url = "/descargar/becas/documentos/" + id;
                        window.open(url,"_blank");

                        /*var $button = $(this);
                        $button.addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                        $.fileDownload(url, {
                            successCallback: function () {
                                toastr.success("El archivo ha sido descargado.", "Hecho");
                                $button.removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                            },
                            failCallback: function () {
                                toastr.error("Error al descargar el archivo..", "Error");
                                $button.removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                            }
                        });*/
                    });
                },
                getData: function () {
                    mApp.block("#table_Files", {
                        message: "Cargando Archivos...",
                    });

                    $.ajax({
                        url: `/admin/becas/get-archivos/${$("#Id").val()}`,
                        type: "get"
                    })
                        .done(function (e) {
                            $.each(e, function (i, value) {
                                var data = {
                                    Id: value.id,
                                    name: value.name,
                                    urlFile: value.urlFile,
                                    ToDo: 0,
                                    isNew: false
                                };

                                var rowButtons = "";
                                rowButtons += "<button title='Descargar' type='button' data-id='" + data.Id + "' class='mr-1 btn btn-info btn-sm m-btn m-btn--icon btn-download'><i class='la la-angle-double-down'></i></button>";
                                rowButtons += "<button title='Eliminar' type='button' data-id='" + data.Id + "' class='btn btn-danger btn-sm m-btn--icon btn-delete'><i class='la la-trash'></i></button>";

                                datatable.files.object.row.add([
                                    value.name, rowButtons
                                ]).draw(false);

                                datatable.files.data.push(data);
                            });
                            mApp.unblock($("#table_Files"));
                        });
                },
                init: function () {
                    this.onDelete();
                    this.getData();
                    this.onDownload();
                }
            },
            init: function () {
                datatable.files.object = $("#table_Files").DataTable(datatable.files.options);
                this.events.init();
            }
        },
        init: function () {
            this.files.init();
        }
    };

    var modal = {
        addFile: {
            object: $("#modal-add-file"),
            form: $("#form_add_file"),
            events: {
                validate: function () {
                    modal.addFile.form.validate({
                        rules: {
                            name: {
                                required: true,
                            },
                            file: {
                                required: true
                            }
                        },
                        submitHandler: function (f, e) {
                            e.preventDefault();
                            modal.addFile.events.submit();
                        }
                    });
                },
                submit: function () {
                    var name = modal.addFile.form.find("[name='name']").val();
                    var file = modal.addFile.form.find("[name='file']")[0].files[0];
                    var data = {
                        Id: datatable.files.data.length,
                        name: name,
                        file: file,
                        ToDo: 1,
                        isNew: true
                    };

                    datatable.files.data.push(data);
                    datatable.files.object.row.add([
                        name, `<button type='button' data-id='${data.Id}' class='btn btn-danger btn-sm m-btn--icon btn-delete'><i class='la la-trash'></i></button>`
                    ]).draw(false);

                    toastr.success("Archivo Agregado", "Hecho!");
                    modal.addFile.object.modal("hide");
                },
                onHidden: function () {
                    modal.addFile.object.on('hidden.bs.modal', function (e) {
                        $(".custom-file-label").text("Seleccionar Archivo..");
                        modal.addFile.form.trigger("reset");
                    });
                },
                init: function () {
                    this.validate();
                    this.onHidden();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        banner: {
            object: $("#modal_banner"),
            form: $("#form_banner"),
            currentRoute : null,
            events: {
                validate: function () {
                    modal.banner.form.validate({
                        rules: {
                            banner: {
                                required: true
                            }
                        },
                        submitHandler: function (f, e) {
                            e.preventDefault();
                            modal.banner.events.submitForm(f);
                        }
                    });
                },
                submitForm(f) {
                    modal.banner.form.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                    var formData = new FormData(f);
                    $.ajax({
                        type: "POST",
                        url: "/admin/becas/editar-banner",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (e) {
                            modal.banner.object.modal("hide");
                            var url = "/imagenes/" + e;
                            modal.banner.currentRoute = url;
                            swal({
                                type: "success",
                                title: "Hecho!",
                                text: "El banner ha sido actualizado con éxito.",
                                confirmButtonText: "Aceptar",
                            });
                        })
                        .fail(function (e) {
                            toastr.error("Error al actualizar el banner.", "Error!");
                        })
                        .always(function () {
                            modal.banner.form.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                        });
                },
                onChange: function () {
                    modal.banner.form.find("[name='banner']").on("change", function () {
                        var reader = new FileReader();

                        reader.onload = function (e) {
                            $('#image_banner').attr('src', e.target.result);
                        };
                        reader.readAsDataURL($(this)[0].files[0]);
                    });
                },
                getCurrentBanner: function() {
                    var src = $("#image_banner").attr('src');
                    modal.banner.currentRoute = src;
                },
                onHidden: function () {
                    modal.banner.object.on('hidden.bs.modal', function (e) {
                        $('#image_banner').attr('src', modal.banner.currentRoute);
                        $(".custom-file-label").text("Seleccionar Archivo..");
                        modal.banner.form.trigger("reset");
                    });
                },
                init: function () {
                    this.validate();
                    this.onChange();
                    this.getCurrentBanner();
                    this.onHidden();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            this.addFile.init();
            this.banner.init();
        }
    };

    var datepickers = {
        endDate: {
            init: function () {
                $("#EndDate").datepicker({
                    clearBtn: false,
                    orientation: "bottom",
                    format: _app.constants.formats.datetimepicker,
                    startDate: $("#StartDate").val()
                });
            }
        },
        init: function () {
            this.endDate.init();
        }
    };

    var select2 = {
        faculties: {
            init: function () {
                $.ajax({
                    url: "/facultades/get"
                })
                    .done(function (e) {
                        $("#FacultyId").select2({
                            placeholder: "Seleccionar facultad...",
                            data: e.items
                        });

                        $("#FacultyId").on("change", function () {
                            var id = $(this).val();
                            if (id !== null && id !== undefined && id !== "") {
                                $.ajax({
                                    url: `/carreras/get?fid=${id}`
                                })
                                    .done(function (e) {
                                        $("#CareerId").empty();

                                        $("#CareerId").select2({
                                            placeholder: "Seleccionar escuela...",
                                            data: e.items,
                                            disabled: false
                                        });

                                        $("#CareerId").val($("#input_careerId").val()).trigger("change");

                                    })
                            }
                        })

                        $("#FacultyId").val($("#input_facultyId").val()).trigger("change");
                    })
            }
        },
        career: {
            load: function () {
                $("#CareerId").select2({
                    disabled: true,
                    placeholder: "Seleccionar escuela"
                });


            },
            init: function () {
                this.load();
            }
        },
        programs: {
            init: function () {
                $("#Programs").select2({
                    placeholder: "Seleccionar programa...",
                    minimumResultsForSearch: -1
                });
            }
        },
        terms: {
            init: function () {
                $.ajax({
                    url: "/get/periodos",
                    type: "GET"
                })
                    .done(function (data) {
                        data.filter((v) => v.id === $("#input_termId").val())[0].selected = true;
                        $("#TermId").select2({
                            placeholder: "Seleccionar periodo académico...",
                            data: data
                        });
                    });
            }
        },
        init: function () {
            select2.programs.init();
            select2.terms.init();
            select2.faculties.init();
            select2.career.init();
        }
    };


    var events = {
        onGallery: function () {
            $(".btn-gallery").on("click", function () {
                var id = $(this).data("id");
                window.location.href = `/admin/galeria/${id}`.proto().parseURL();
            });
        },
        onQuestionnaire: function () {
            $(".btn-questionnaire").on("click", function () {
                var id = $(this).data("id");
                window.location.href = `/admin/formulario/${id}/Editar`.proto().parseURL();
            });
        },
        onBack: function () {
            $("#btn-back").click(function () {
                swal({
                    type: "warning",
                    title: "¿Seguro que desea salir?",
                    text: "Los datos no han sido guardados.",
                    confirmButtonText: "Aceptar",
                    showCancelButton: true
                }).then(function (isConfirm) {
                    if (isConfirm.value) {
                        window.location.href = "/admin/becas";
                    }
                });
            });
        },
        init: function () {
            this.onGallery();
            this.onBack();
            this.onQuestionnaire();
        }
    };



    return {
        init: function () {
            select2.init();
            form.init();
            datepickers.init();
            modal.init();
            datatable.init();
            events.init();
        }
    };
}();

$(function () {
    edit.init();
});