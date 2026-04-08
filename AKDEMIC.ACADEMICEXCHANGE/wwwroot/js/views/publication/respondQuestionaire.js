var initApp = function () {
    var wizard = {
        events: {
            started: function () {
                wizard = new mWizard('m_wizard', {
                    startStep: 1
                });

                wizard.on('beforeNext', function (wizardObj) {
                    if (!$("#m_form").valid()) {
                        wizardObj.stop();
                        mUtil.scrollTop();
                    }
                });

                wizard.on('change', function (wizard) {
                    mUtil.scrollTop();
                });
            },
            submit: function () {
                var btn = $("#m_form").find('[data-wizard-action="submit"]');
                btn.on("click", function (e) {
                    e.preventDefault();
                    if (requirements.files.length <= 0) {
                        swal({
                            type: "error",
                            title: "Error!",
                            text: "Es necesario adjuntar los documentos de requisitos"
                        });
                        return;
                    }
                    var form = $("#m_form");
                    console.log(form);
                    var formData = new FormData(form[0]);

                    for (var i = 0; i < requirements.files.length; i++) {
                        console.log(requirements.files[i].file);
                        formData.append(`Files[${i}].File.FileWrapper`, requirements.files[i].file);
                        formData.append(`Files[${i}].Name`, requirements.files[i].name);
                    }

                    btn.addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                    $.ajax({
                        type: "POST",
                        url: "/publicaciones/enviar-cuestionario",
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
                                    window.location.href = "/publicaciones/get/"+$("#ScholarshipId").val();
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
                this.started();
                this.submit();
            }
        },
        init: function () {
            this.events.init();
        }
    };

    var questionnaire = {
        events: {
            get: function () {
                mApp.block("#questions", {
                    message: "Cargando Cuestionario.."
                });

                $.ajax({
                    url: `/publicaciones/formulario/${$("#ScholarshipId").val()}/preguntas`.proto().parseURL(),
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

                        $("#m_form").validate();

                        $('.btn-send, .btn-cancel').show();

                        //VALIDAR FORMULARIO AQUI 
                        $('.form-text-input').each(function () {
                            var type = $(this).data("inputtype");
                            var input = $(this);
                            AddRulesOnFormValidateForInputText(input, type, true);
                        });

                        $('.form-checkbox-input').each(function () {
                            $(this).rules("add",
                                {
                                    required: true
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
            questionnaire.events.init();
        }
    };

    var requirements = {
        files: [],
        events: {
            load: function () {
                mApp.block('#scholarship_files', {
                    message: 'Cargando documentos..'
                });

                $.ajax({
                    url: `/publicaciones/get-requisitos?scholarshipId=${$("#ScholarshipId").val()}`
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
            init: function () {
                this.load();
                this.onChange();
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
                            file: file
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
                            if (isConfirm.value) {
                                var file = requirements.files.filter((v) => v.Id === id)[0];
                                var indexOf = requirements.files.indexOf(file);
                                requirements.files.splice(indexOf, 1);
                                requirements.datatable.object.row(trParent).remove().draw(false);

                                if (requirements.files.length <= 0) {
                                    $("#table_collapse").collapse("hide");
                                }
                            }
                        });

                    });
                },
                init: function () {
                    this.onAdd();
                    this.onDelete();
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

    return {
        init: function () {
            requirements.init();
            questionnaire.init();
            wizard.init();
        }
    };
}();
$(function () {
    initApp.init();
});