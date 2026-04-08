var InitApp = function () {

    var datatable = {
        reports: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: "/admin/generacion-actas/get".proto().parseURL(),
                data: function (data) {
                    delete data.columns;

                    data.careerId = $("#faculty_select").val();
                    data.teacher = $("#teacher_select").val();
                    data.teacherCode = $("#teacher_code").val();
                    data.departmentId = $("#department_select").val();
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        data: "career",
                        title: "Escuela"
                    },
                    {
                        data: "course",
                        title: "Curso"
                    },
                    {
                        data: "section",
                        title: "Sección"
                    },
                    {
                        data: "teachers",
                        title: "Profesor(es)"
                    },
                    {
                        data: "printQuantity",
                        title: "Impresiones Realizadas"
                    },
                    {
                        data: "status",
                        title: "Estado",
                        render: function (data) {
                            var status = {
                                "Recibido": { "title": "Recibido", "class": " m-badge--success" },
                                "Generado": { "title": "Generado", "class": " m-badge--warning" },
                                "Pendiente": { "title": "Pendiente", "class": " m-badge--metal" }
                            };
                            return '<span class="m-badge ' + status[data].class + ' m-badge--wide">' + status[data].title + "</span>";
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (data) {
                            var buttons = ``;
                            var url = `/admin/generacion-actas/acta-final/${data.id}`.proto().parseURL();
                            var url2 = `/admin/generacion-actas/acta-final-detallada/${data.id}`.proto().parseURL();
                            if (data.hasSustituteExams) {
                                buttons = `<button class="btn btn-primary btn-sm m-btn m-btn--icon btn-sustitute-exams" download><span><i class="la la-file-text-o"></i><span> Generar </span></span></button>`;
                            }
                            if (!data.wasGenerated) {
                                if (data.complete) {
                                    buttons= `<button data-url=${url} class="btn btn-primary btn-sm m-btn m-btn--icon btn-report" download><span><i class="la la-file-text-o"></i><span> Generar </span></span></button>`;
                                }
                                else {
                                    buttons= `<button data-url=${url} class="btn btn-primary btn-sm m-btn m-btn--icon btn-report-incomplete" download><span><i class="la la-file-text-o"></i><span> Generar </span></span></button>`;
                                }
                            } else {
                                buttons= `<button data-url=${url} class="btn btn-brand btn-sm m-btn m-btn--icon btn-report2" download><span><i class="la la-file-text-o"></i><span> Imprimir </span></span></button>`;
                            }
                            if(data.isUNAMAD){
                                buttons += ` <button data-url=${url2} class="btn btn-brand btn-sm m-btn m-btn--icon btn-detailed-report" download><span><i class="la la-file-pdf"></i><span> Detallado </span></span></button>`;
                            }

                            return buttons;
                        }
                    }
                ]
            }),
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                $("#data-table")
                    .on("click", ".btn-report", function () {
                        var url = $(this).data("url");
                        var $btn = $(this);
                        $btn.addLoader();
                        $.fileDownload(url, {
                            httpMethod: 'GET', successCallback: function () {
                                $btn.removeLoader();
                                toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                datatable.reports.reload();
                            },
                            failCallback: function (responseHtml, url) {
                                toastr.error("No se pudo descargar el archivo", "Error");
                            }
                        });
                    });

                $("#data-table")
                    .on("click", ".btn-report2", function () {
                        var url = $(this).data("url");
                        var $btn = $(this);
                        $btn.addLoader();
                        $.fileDownload(url, {
                            httpMethod: 'GET', 
                            successCallback: function () {
                                $btn.removeLoader();
                                toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                datatable.reports.reload();
                            },
                            failCallback: function (responseHtml, url) {
                                toastr.error("No se pudo descargar el archivo", "Error");
                            }
                        });
                    });

                $("#data-table")
                    .on("click", ".btn-detailed-report", function () {
                        var url = $(this).data("url");
                        var $btn = $(this);
                        $btn.addLoader();
                        $.fileDownload(url, {
                            httpMethod: 'GET', successCallback: function () {
                                $btn.removeLoader();
                                toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                datatable.reports.reload();
                            },
                            failCallback: function (responseHtml, url) {
                                toastr.error("No se pudo descargar el archivo", "Error");
                            }
                        });
                    });
                $("#data-table")
                    .on("click", ".btn-report-incomplete", function () {
                        var url = $(this).data("url");
                        var $btn = $(this);
                        swal({
                            title: "Evaluaciones sin notas registradas",
                            text: "Existen evaluaciones sin notas registradas, ¿desea generar el acta de todos modos?",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Si",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            cancelButtonText: "Cancelar"
                        }).then(function (result) {
                            if (result.value) {
                                $btn.addLoader();

                                $.fileDownload(url, {
                                    httpMethod: 'GET', successCallback: function () {
                                        $btn.removeLoader();
                                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                        datatable.reports.reload();
                                    },
                                    failCallback: function (responseHtml, url) {
                                        toastr.error("No se pudo descargar el archivo", "Error");
                                    }
                                });
                            }
                        });
                    });

                $("#data-table")
                    .on("click", ".btn-sustitute-exams", function () {
                        swal({
                            title: "Información",
                            text: "Existen examenes sustitorios pendientes, no se puede generar el acta.",
                            type: "warning",
                            confirmButtonText: "Aceptar",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        });
                    });

                $("#teacher_code").doneTyping(function () {
                    datatable.reports.reload();
                });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var select2 = {
        faculty: {
            events: {
                load: function () {
                    $.ajax({
                        url: ("/carreras/get").proto().parseURL()
                    }).done(function (data) {
                        $("#faculty_select").select2({
                            data: data.items,
                        });
                    });

                },
                onChange: function () {
                    $("#faculty_select").on("change", function () {
                        var facultyId = $(this).val();
                        if (facultyId === _app.constants.guid.empty) {
                            $("#teacher_code").attr("disabled", true);
                            $("#teacher_select").attr("disabled", true);
                            select2.teacher.events.clean(); 
                            $("#teacher_code").val("");

                        } else {
                            $("#teacher_code").attr("disabled", false);
                            $("#teacher_select").attr("disabled", false);
                        }

                        datatable.reports.reload();
                    });
                },
                init: function () {
                    this.load();
                    this.onChange();
                }
            },
            init: function () {
                select2.faculty.events.init();
            }
        },

        academicDepartments: {
            events: {
                load: function () {
                    $.ajax({
                        url: ("/departamentos-academicos/get").proto().parseURL()
                    }).done(function (data) {
                        $(".department-select").select2({
                            data: data,
                            minimumResultsForSearch: -1
                        });
                    });

                },
                onChange: function () {
                    $(".department-select").on("change", function () {
                        var departmentId = $(this).val();
                        if (departmentId === _app.constants.guid.empty) {
                            $("#teacher_code").attr("disabled", true);
                            $("#teacher_select").attr("disabled", true);

                            select2.teacher.events.clean();
                            $("#teacher_code").val("");

                        } else {
                            $("#teacher_code").attr("disabled", false);
                            $("#teacher_select").attr("disabled", false);
                        }

                        datatable.reports.reload();
                    });
                },
                init: function () {
                    this.load();
                    this.onChange();
                }
            },
            init: function () {
                select2.academicDepartments.events.init();
            }
        },

        teacher: {
            events: {
                load: function () {
                    $("#teacher_select").select2({
                        ajax: {
                            delay: 1000,
                            url: (`/facultades/${$("faculty_select").val()}/docentes/get`).proto().parseURL(),
                            data: function (params) {
                                return {
                                    search: params.term
                                };                                
                            }
                        },
                        allowClear: true,
                        minimumInputLength: 1,
                        placeholder: "Seleccione docente"
                    });
                },
                onChange: function () {
                    $("#teacher_select").on("change", function () {
                        datatable.reports.reload();
                    });
                },
                clean: function () {
                    $("#teacher_select").val("").trigger("change");
                },
                init: function () {
                    select2.teacher.events.load();
                    select2.teacher.events.onChange();
                }
            },
            init: function () {
                select2.teacher.events.init();
            }
        },
        init: function () {
            select2.faculty.init();
            select2.teacher.init();
            this.academicDepartments.init();
        }
    };

    var signature = {
        modal: $("#signature_modal"),
        imageUrl: null,
        hasChanged : false,
        form: {
            object: $("#form_signature"),
            validate: function () {
                signature.form.object.validate({
                    rules: {
                        Signature: {
                            required: true
                        }
                    },
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        signature.form.submit(formElement);
                    }
                });
            },
            submit: function (formElement) {
                var formData = new FormData($(formElement)[0]);
                signature.form.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                $.ajax({
                    url: "/admin/generacion-actas/subir-firma",
                    type: "POST",
                    data: formData,
                    contentType: false,
                    processData: false
                })
                    .done(function (e) {
                        signature.modal.modal("hide");
                        swal({
                            type: "success",
                            title: "Completado",
                            text: "Firma actualizada satisfactoriamente.",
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
                        signature.form.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                    });
            },
            init: function () {
                this.validate();
            }
        },
        events: {
            getSignature: function () {
                signature.modal.find("button[type='submit']").attr("disabled", true);
                signature.modal.find(":input").attr("disabled", true);

                $.ajax({
                    url: "/admin/generacion-actas/get-firma",
                    type: "GET"
                })
                    .done(function (e) {
                        if (e !== null && e !== undefined) {
                            var url = `/imagenes/${e.urlSignature}`;
                            signature.imageUrl = url;
                            signature.modal.find(".custom-file-label").text(`C:\\fakepath\\firma.jpg`);
                            $("#img_signature").attr("src", url);
                        }
                        else {
                            signature.modal.find(".custom-file-label").text(``);
                            signature.modal.find("[name='file']").val("");
                            $("#img_signature").attr("src", "");
                        }
                    })
                    .always(function () {
                        signature.modal.find("button[type='submit']").attr("disabled", false);
                        signature.modal.find(":input").attr("disabled", false);
                    });
            },
            onChange: function () {
                signature.form.object.find("[name='file']").on("change", function () {
                    var input = $(this);
                    var oFReader = new FileReader();
                    var file = input[0].files[0];

                    if (file === null || file === undefined)
                        return;

                    oFReader.readAsDataURL(file);
                    oFReader.onload = function (oFREvent) {
                        $("#img_signature").attr("src", oFREvent.target.result);
                    };

                    signature.hasChanged = true;
                });
            },
            onHide: function () {
                signature.modal.on('hide.bs.modal', function (e) {
                    if (signature.hasChanged) {
                        signature.events.getSignature();
                        signature.hasChanged = false;
                    }
                });
            },
            init: function () {
                this.getSignature();
                this.onHide();
                this.onChange();
            }
        },
        init: function () {
            signature.form.init();
            signature.events.init();
        }
    };

    var events = {
        onDownloadBlock: function () {
            $("#print_block").on("click", function () {
                var teacher = $("#teacher_select").val();
                var career = $("#faculty_select").val();
                var textmessage =  "Solo se tomaran en cuenta las actas que no han sido generadas, que posean evaluaciones registradas y no tengan ningún examen sustitorio pendiente. ¿Seguro que desea generar las actas de todos modos?";
                if($(this).hasClass("isUNAMAD")){
                   textmessage = "¿Seguro que desea generar las actas en bloque?"; 
                }
                //if (career === null || career === "" || career === undefined || career == _app.constants.guid.empty || career == "Todos") {
                //    toastr.error("Se debe seleccionar una escuela", "Error");
                //    return;
                //}

                var $btn = $(this);
                //var url = `/admin/generacion-actas/imprimir-bloque-acta-final/${career}`;
                var url = `/admin/generacion-actas/imprimir-bloque-acta-final/v2`;
                swal({
                    title: "Impresión del Bloque",
                    text: textmessage,
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {
                        $btn.addLoader();
                        $.fileDownload(url, {
                            httpMethod: 'GET',
                            data: {
                                careerId: $("#faculty_select").val(),
                                departmentId: $("#department_select").val(),
                                teacherId: $("#teacher_select").val()
                            },
                            successCallback: function () {
                                $btn.removeLoader();
                                toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                datatable.reports.reload();
                            }
                        }).fail(function () {
                            $btn.removeLoader();
                            toastr.error("No se encontraron actas que cumplan con los requisitos indicados previamente.");
                        });
                    }
                });

            });
        },
        init: function () {
            events.onDownloadBlock();
        }
    };

    return {
        init: function () {
            select2.init();
            signature.init();
            datatable.reports.init();
            events.init();
        }
    };
}();

$(function () {
    InitApp.init();
});