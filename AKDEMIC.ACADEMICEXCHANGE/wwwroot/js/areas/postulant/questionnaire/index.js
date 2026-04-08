var index = function () {
    var wizard = {
        init: function () {
            wizard = new mWizard('m_wizard', {
                startStep: 1
            });

            //== Validation before going to next page
            wizard.on('beforeNext', function (wizardObj) {
                if ($("#m_form").valid() === true && !questionnaire.events.wasSend && !$("#m_form").hasClass("hasBeenSended")) {
                    $("#m_form").submit();
                } else if ($("#m_form").hasClass("isObserved") && !$("#m_form").valid()) {
                    wizardObj.stop();  // don't go to the next step
                    mUtil.scrollTop();
                }
                else if ($("#m_form").valid() !== true && !questionnaire.events.wasSend && !$("#m_form").hasClass("hasBeenSended")) {
                    wizardObj.stop();  // don't go to the next step
                    mUtil.scrollTop();
                }
            })

            //== Change event
            wizard.on('change', function (wizard) {
                mUtil.scrollTop();
            });

            //== Change event
            wizard.on('change', function (wizard) {
                if (wizard.getStep() === 2) {
                    $("#requirementFile").attr("disabled", false);
                    $("#add_file").css({ display: "" });
                }
            });
        }
    };

    var questionnaire = {
        events: {
            wasSend: $("#m_form").hasClass("hasBeenSended"),
            send: {
                object: $("#m_form").validate({
                    submitHandler: function (formElements, e) {
                        e.preventDefault();
                        if (!questionnaire.events.wasSend) {
                            mApp.block("#questions");
                            var formData = new FormData($(formElements)[0]);

                            $("input[type=text]", $("#m_form")).each(function () {
                                if ($(this).val() === "") {
                                    return;
                                }
                            });

                            $(".btn-send").addClass("disabled").addLoader();
                            $(`#m_form input`).attr("disabled", true);

                            wizard.stop();
                            $.ajax({
                                url: $(formElements).attr("action"),
                                type: "POST",
                                data: formData,
                                contentType: false,
                                processData: false
                            }).always(function () {
                                mApp.unblock("#questions");
                                $(".btn-send").removeClass("disabled").removeLoader();
                            }).done(function () {
                                $("#m_form button").hide();
                                questionnaire.events.wasSend = true;
                                $("#firts_button").text("Siguiente");
                                wizard.goNext();
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            }).fail(function (e) {
                                $(`#m_form input`).attr("disabled", false);
                                toastr.error(e.responseText, _app.constants.toastr.title.error);
                            });
                        }
                    }
                })
            },
            get: function () {
                mApp.block("#questions", {
                    message: "Cargando Cuestionario.."
                });

                $.ajax({
                    url: `/postulante/formulario/get/` + $("#scholarshipId").val(),
                    type: "GET"
                })
                    .done(function (data) {
                        $("#questions").html(data);
                    })
                    .fail(function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    })
                    .always(function () {
                        mApp.unblock("#questions");
                        $('.btn-send, .btn-cancel').show();

                        //VALIDAR FORMULARIO AQUI 
                        $('.form-text-input').each(function () {
                            var type = $(this).data("inputtype");
                            var input = $(this);
                            AddRulesOnFormValidateForInputText(input, type, false);
                        });

                        $('.form-checkbox-input').each(function () {
                            $(this).rules("add",
                                {
                                    required: true,
                                });
                        });
                        $('.form-radio-input').each(function () {
                            $(this).rules("add",
                                {
                                    required: true
                                });
                        });


                        ///
                    });
            },
            init: function () {
                this.get();
            }
        },
        init: function () {
            this.events.init();
        }
    };

    var requirements = {
        files: [],
        events: {
            loadRequirements: function () {
                mApp.block('#scholarship_files', {
                    message: 'Cargando documentos..'
                });

                $.ajax({
                    url: `/postulante/becas/get-archivos/${$("#scholarshipId").val()}`
                })
                    .done(function (e) {
                        var newHtml = "";
                        $.each(e, function (i, v) {
                            var url = `/descargar/becas/documentos/${v.id}`;
                            newHtml += `<li>${v.name} : Descargar <a href="${url}" class="m-link m--font-boldest">Aqui</a></li>`;
                        });
                        $("#ul_files").append(newHtml);
                    })
                    .fail(function (e) {

                    })
                    .always(function () {
                        mApp.unblock("#scholarship_files");
                    });
            },
            onChange: function () {
                $("#requirementFile").on("change", function () {
                    var fileName = $(this).val();
                    $(".custom-file-label").text(fileName);
                });
            },
            submit: function () {
                var btn = $("#send_requeriments");

                btn.on("click", function () {

                    if (requirements.files.length <=0) {
                        swal({
                            type: "error",
                            title: "Error!",
                            text: "Es necesario adjuntar los documentos de requisitos"
                        });
                        return;
                    }

                    var formData = new FormData();

                    formData.append("ScholarshipId", $("#scholarshipId").val());

                    for (var i = 0; i < requirements.files.length; i++) {
                        formData.append(`Files[${i}].File.FileWrapper`, requirements.files[i].file);
                        formData.append(`Files[${i}].Name`, requirements.files[i].name);
                    }

                    btn.addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                    $.ajax({
                        type: "POST",
                        url: "/postulante/formulario/enviar-archivos",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function () {
                            swal({
                                type: "success",
                                title: "Hecho!",
                                text: "La postulación ha sido registrada satisfactoriamente.",
                                confirmButtonText: "Aceptar"
                            }).then(function (isConfirm) {
                                if (isConfirm) {
                                    window.location.href = "/postulante/becas/detalles/"+$("#scholarshipId").val()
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
                            btn.removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                        });
                });
            },
            init: function () {
                this.loadRequirements();
                this.onChange();
                this.submit();
            }
        },
        datatable: {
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
                },
                lengthMenu: [10, 25, 50],
                orderMulti: false,
                pagingType: "full_numbers",
                processing: true,
                responsive: true,
                serverSide: false
            },
            events: {
                onAdd: function () {
                    $("#add_file").click(function () {
                        var file = $("#requirementFile")[0].files[0];
                        var data = {
                            Id: requirements.files.length,
                            name: file.name,
                            file: file,
                            ToDo : 1
                        };

                        requirements.files.push(data);
                        requirements.datatable.object.row.add([
                            file.name, `<button type='button' data-id='${data.Id}' class='btn btn-danger btn-sm m-btn--icon btn-delete'><i class='la la-trash'></i></button>`
                        ]).draw(false);

                        $("#requirementFile").val("");
                        $(".custom-file-label").text("Seleccionar un archivo");

                        if (requirements.files.length > 0) {
                            $("#table_collapse").collapse("show");
                        } 

                    });
                },
                onDelete: function () {
                    requirements.datatable.object.on("click", ".btn-delete", function () {
                        var id = $(this).data("id");
                        var trParent = $(this).parent().parent();
                        swal({
                            type: "error",
                            title: "Elimnará el archivo.",
                            text: "¿Seguro que desea eliminar el archivo seleccionado?.",
                            confirmButtonText: "Aceptar",
                            showCancelButton: true,
                        }).then(function (isConfirm) {
                            var isObserved = $("#m_form").hasClass("isObserved");

                            if (isConfirm.value) {
                                var file = requirements.files.filter((v) => v.Id === id)[0];

                                if (isObserved && file.ToDo === 0) {
                                    file.ToDo = 3;
                                    requirements.datatable.object.row(trParent).remove().draw(false);

                                    if (requirements.files.filter((v) => v.ToDo !== 3).length <= 0) {
                                        $("#table_collapse").collapse("hide");
                                    }

                                } else {
                                    var indexOf = requirements.files.indexOf(file);
                                    requirements.files.splice(indexOf, 1);
                                    requirements.datatable.object.row(trParent).remove().draw(false);

                                    if (requirements.files.length <= 0) {
                                        $("#table_collapse").collapse("hide");
                                    }
                                }
                            }
                        });
                    });
                },
                onDownload: function () {
                    requirements.datatable.object.on("click", ".btn-download", function () {
                        var id = $(this).data("id");
                        var url = `/descargar/becas/postulaciones/archivos/${id}`;
                        window.open(url,"_blank");

                        /*var $button = $(this);
                        $button.addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                        $.fileDownload(url, {
                            successCallback: function () {
                                toastr.success("El archivo ha sido descargado.", "Hecho");
                                $button.removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                            },
                            failCallback: function () {
                                toastr.error("Error al descargar el archivo..", "Error");
                                $button.removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                            }
                        });*/
                    });
                },
                loadFiles: function () {
                    var isCompleted = $("#m_form").hasClass("isCompleted");
                    var isObserved = $("#m_form").hasClass("isObserved");
                    if (isCompleted) {
                        $("#table_collapse").collapse("show");
                        $.ajax({
                            url: "/postulante/formulario/get-archivos?scholarshipId="+$("#scholarshipId").val(),
                            type: "GET"
                        })
                            .done(function (e) {
                                $.each(e, function (i, value) {
                                    var data = {
                                        Id: value.id,
                                        name: "Archivo" + i,
                                        ToDo : 0,
                                        url : value.urlFile
                                    };
                                    requirements.files.push(data);

                                    if (isObserved) {
                                        var rowButtons = "";
                                        rowButtons += `<button title="Descargar" type='button' data-id=${data.Id} class='btn btn-secondary btn-sm m-btn--icon btn-download'><i class='la la-download'></i></button>`;
                                        rowButtons += `<button title="Eliminar" type='button' data-id=${data.Id} class='ml-2 btn btn-danger btn-sm m-btn--icon btn-delete'><i class='la la-trash'></i></button>`;

                                        requirements.datatable.object.row.add([
                                            "Archivo", rowButtons
                                        ]).draw(false);
                                    } else {
                                        requirements.datatable.object.row.add([
                                            "Archivo", `<button title="Descargar" type='button' data-id=${data.Id} class='btn btn-secondary btn-sm m-btn--icon btn-download'><i class='la la-download'></i></button>`
                                        ]).draw(false);
                                    }
                                });
                           
                            })
                            .always(function () {

                            });
                    }
                },
                init: function () {
                    this.onAdd();
                    this.onDelete();
                    this.loadFiles();
                    this.onDownload();
                }
            },
            init: function () {
                requirements.datatable.object = $("#table_Files").DataTable(requirements.datatable.options);
                $("#table_Files_length").addClass("d-none");
                this.events.init();
            }
        },
        init: function () {
            this.events.init();
            this.datatable.init();
        }
    };

    var editPostulation = {
        events: {
            submit: function () {
                $("#edit_postulation").on("click", function () {
                    if (requirements.files.filter((v) => v.ToDo !== 3).length <= 0) {
                        swal({
                            type: "error",
                            title: "Error!",
                            text: "Es necesario adjuntar los documentos de requisitos"
                        });
                        return;
                    }

                    var formData = new FormData();
                    formData.append("ScholarshipId", $("#scholarshipId").val());

                    for (var i = 0; i < requirements.files.length; i++) {
                        formData.append(`Files[${i}].Id`, requirements.files[i].Id);
                        formData.append(`Files[${i}].Name`, requirements.files[i].name);
                        formData.append(`Files[${i}].ToDo`, requirements.files[i].ToDo);
                        formData.append(`Files[${i}].File.FileWrapper`, requirements.files[i].file);
                    }

                    var questionnarieFormData = new FormData($("#m_form")[0]);

                    return new Promise((resolve, reject) => {
                        $("#edit_postulation").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                        $.ajax({
                            url: "/postulante/formulario/actualizar-archivos",
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false,
                            success: function (e) {
                                resolve();
                            },
                            error: function (e) {
                                reject(e);
                            }
                        });
                    }).then((e) => {
                        $.ajax({
                            url: "/postulante/formulario/actualizar-formulario",
                            type: "POST",
                            data: questionnarieFormData,
                            contentType: false,
                            processData: false,
                            success: function (e) {
                                $("#edit_postulation").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                                swal({
                                    type: "success",
                                    title: "Hecho!",
                                    text: "La postulación ha sido actualizada satisfactoriamente.",
                                    confirmButtonText: "Aceptar"
                                }).then(function (isConfirm) {
                                    if (isConfirm) {
                                        window.location.href = "/postulante/becas/detalles/" + $("#scholarshipId").val();
                                    }
                                });
                            },
                            error: function (e) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Aceptar",
                                    text: e.status === 502 ? "No hay respuesta del servidor" : "Error al actualizar el cuestionario."
                                });
                                $("#edit_postulation").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                            }
                        });
                    }).catch((e) => {
                        $("#edit_postulation").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                        swal({
                            type: "error",
                            title: "Error",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            confirmButtonText: "Aceptar",
                            text: e.status === 502 ? "No hay respuesta del servidor" : "Error al actualizar los archivos."
                        });
                    });
                });
            },
            init: function () {
                this.submit();
            }
        },
        init: function () {
            this.events.init();
        }
    };

    return {
        init: function () {
            wizard.init();
            questionnaire.init();
            requirements.init();
            editPostulation.init();
        }
    };
}();

$(function () {
    index.init();
});