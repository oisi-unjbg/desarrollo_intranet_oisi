var TeacherTable = function () {

    var private = {
        objects: {}
    };
    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                private.objects["tbl-data"].draw();
            });


            $("#viewAll").on("change", function () {
                private.objects["tbl-data"].draw();
            });
        }
    };
    var options = {
        columnDefs: [
            { "orderable": false, "targets": [1] }
        ],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: `/admin/academiccharge/get`.proto().parseURL(),
            data: function (values) {
                values.search = $("#search").val();
                //values.careerId = $("#careers").val();
                values.termId = $("#terms-select").val();
                values.status = $("#status_academic_charge").val();
                values.academicDepartmentId = $("#academic_department").val();
                values.sex = $("#select_sex").val();
                values.viewAll = $("#viewAll").is(":checked");
            }
        },
        columns: [
            {
                data: 'fullname',
                orderable: false,
                title: 'Nombre Completo'
            },
            {
                data: 'userName',
                orderable: false,
                title: 'Usuario'
            },
            {
                data: 'email',
                orderable: false,
                title: 'Correo electrónico'
            },
            {
                data: 'condition',
                title: 'Condición',
                orderable: false
            },
            {
                data: 'dedication',
                orderable: false,
                title: 'Dedicación'
            },
            {
                data: 'hours',
                title: 'Horas por semana',
                orderable: false
            },
            {
                data: null,
                title: 'Estado',
                orderable: false,
                render: function (row) {
                    var tmp = "";
                    if (row.academicCharge === null) {
                        tmp += `<span class="m-badge  m-badge--warning m-badge--wide">Pendiente</span>`;
                    }
                    else if (row.academicCharge !== null && !row.academicCharge.isValidated) {
                        tmp += `<span class="m-badge  m-badge--metal m-badge--wide">Con Observaciones</span>`;
                    }
                    else if (row.academicCharge !== null && row.academicCharge.isValidated) {
                        tmp += `<span class="m-badge  m-badge--success m-badge--wide">Validado</span>`;
                    }
                    return tmp;
                }
            },
            {
                data: null,
                orderable: false,
                title: 'Opciones',
                render: function (row) {
                    var tmp = "";
                    tmp += '<button data-id="' + row.id + '" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit" title="Carga Académica"><span><i class="la la-list"></i><span>Carga Acadé.</span></span></button>';
                    if (row.academicCharge === null) {
                        tmp += '<button data-id="' + row.id + '" class="btn btn-secondary btn-sm m-btn m-btn--icon btn-validate" title="Validar Carga Académica"><span><i class="la la-gear"></i><span>Validar</span></span></button>';
                    } else {
                        tmp += '<button data-id="' + row.id + '" data-academicchargeid ="' + row.academicCharge.id + '" class="btn btn-secondary btn-sm m-btn m-btn--icon btn-edit-validate" title="Validar Carga Académica"><span><i class="la la-gear"></i><span>Validar</span></span></button>';
                    }
                    return tmp;

                }
            }
        ],
        dom: 'Bfrtip',
        buttons: [
            {
                text: "Excel",
                action: function () {

                    var termId = $("#terms-select").val();
                    var status = $("#status_academic_charge").val();
                    var academicDepartmentId = $("#academic_department").val();
                    var sex = $("#select_sex").val();
                    var viewAll = $("#viewAll").is(":checked");
                    var url = `/admin/academiccharge/get-excel?termId=${termId}&academicDepartmentId=${academicDepartmentId}&sex=${sex}&viewAll=${viewAll}`
                    window.open(url, "_blank");
                }
            },
            {
                text: "Consolidado",
                action: function () {
                    var url = `/admin/academiccharge/resumen-docente-excel`
                    window.open(url, "_blank");
                }
            }
        ]
    };


    var select2 = {
        init: function () {
            this.careers.init();
            this.terms.init();
            this.validateCharge.init();
            this.academicDepartment.init();
            this.sex.init();
            this.curriculum.load();
        },
        curriculum: {
            load: function (careerId) {
                $("#curriculums").empty();
                if (careerId === null || careerId === undefined || careerId === "" || careerId === _app.constants.guid.empty) {
                    $("#curriculums").select2({
                        minimumResultsForSearch: -1,
                        placeholder: "Seleccione un plan",
                        disabled: true
                    });
                } else {
                    $.ajax({
                        url: `/planes2?careerId=${careerId}&onlyActive=true`,
                        type: "GET"
                    })
                        .done(function (e) {
                            e.unshift({ id: _app.constants.guid.empty, text: "Todas" });
                            $("#curriculums").select2({
                                data: e,
                                placeholder: "Seleccione un plan",
                                disabled: false
                            });
                        })
                }

            }
        },
        sex: {
            load: function () {
                $("#select_sex").select2({
                    minimumResultsForSearch: -1
                });

                $("#select_sex").on("change", function () {
                    private.objects["tbl-data"].draw();
                });
            },
            init: function () {
                this.load();
            }
        },
        careers: {
            init: function () {
                select2.careers.load();
            },
            load: function () {
                $.ajax({
                    url: `/solo-carreras/v2/get`.proto().parseURL()
                }).done(function (result) {
                    $(".select2-careers").select2({
                        placeholder: "Todas",
                        data: result.items,
                    });
                    select2.careers.events();
                });
            },
            clean: function () {
                $('#careers').val(_app.constants.guid.empty).trigger("change");
            },
            events: function () {
                $("#careers").on("change", function () {

                    select2.curriculum.load($(this).val());
                    $(this).prop("disabled", true);
                    //private.objects["tbl-data"].draw();
                    $(this).prop("disabled", false);
                });
            }
        },
        terms: {
            init: function () {
                select2.terms.load();
            },
            load: function () {
                $.ajax({
                    url: `/periodos/get`.proto().parseURL()
                }).done(function (result) {
                    $("#terms-select").select2({
                        data: result.items,
                    });

                    $("#terms-select-2").select2({
                        data: result.items,
                    });
                    $("#terms-select-2").val(result.selected).trigger("change");

                    $("#terms-select").val(result.selected).trigger("change");
                    select2.terms.events();
                });
            },
            clean: function () {
                $('#terms-select').val(_app.constants.guid.empty).trigger("change");
            },
            events: function () {
                $("#terms-select").on("change", function () {
                    $(this).prop("disabled", true);
                    private.objects["tbl-data"].draw();
                    $(this).prop("disabled", false);
                });
            }
        },
        validateCharge: {
            init: function () {
                $("#IsValidated").select2({
                    placeholder: "Seleccionar opción",
                    minimumResultsForSearch: -1
                });

                $("#status_academic_charge").select2({
                    placeholder: "Seleccionar opción",
                    minimumResultsForSearch: -1
                });

                $("#status_academic_charge").on("change", function () {
                    $(this).prop("disabled", true);
                    private.objects["tbl-data"].draw();
                    $(this).prop("disabled", false);

                });
            }
        },
        academicDepartment: {
            load: function () {
                $.ajax({
                    url: `/get-departamentos-academicos/v2`.proto().parseURL()
                }).done(function (result) {
                    result.unshift({ id: _app.constants.guid.empty, text: "Todas" });
                    $("#academic_department").select2({
                        placeholder: "Todas",
                        data: result,
                    });
                });
            },
            events: {
                onChange: function () {
                    $("#academic_department").on("change", function () {
                        private.objects["tbl-data"].draw();
                    })
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.load();
                this.events.init();
            }
        }
    };

    var datatable_events = {
        init: function () {


            private.objects["tbl-data"].on("click", ".btn-edit",
                function () {
                    var aux = $(this);
                    var id = aux.data('id');
                    window.open(`/admin/academiccharge/carga-academica/${id}?termId=${$("#terms-select").val()}`.proto().parseURL(), "_blank");
                });


            private.objects["tbl-data"].on("click", ".btn-validate",
                function () {
                    var aux = $(this);
                    var teacherid = aux.data('id');
                    modal.academicCharge.events.show(teacherid);
                });

            private.objects["tbl-data"].on("click", ".btn-edit-validate",
                function () {
                    var aux = $(this);
                    var teacherid = aux.data('id');
                    var academicChargeId = aux.data('academicchargeid');
                    modal.academicCharge.events.show(teacherid, academicChargeId);
                });


            private.objects["tbl-data"].on("click", ".btn-edit-validate",
                function () {
                    var aux = $(this);
                    var teacherid = aux.data('id');
                    var academicChargeId = aux.data('academicchargeid');
                    modal.academicCharge.events.show(teacherid, academicChargeId);
                });
        }
    };

    var button_events = function () {

        $(".report-general").on('click', function () {
            window.open(`/admin/academiccharge/carga-academica-general/${$("#terms-select").val()}?academicDepartmentId=${$("#academic_department").val()}`, "_blank");
        });

        $(".report-general-excel").on('click', function () {
            console.log($("#academic_department").val());
            window.open(`/admin/academiccharge/carga-academica-general-excel/${$("#terms-select").val()}?academicDepartmentId=${$("#academic_department").val()}`, "_blank");
        });

        $(".report").on('click', function () {
            var term = $("#terms-select-2").val();
            var careerId = $("#careers").val();
            var curriculum = $("#curriculums").val();

            if (careerId === "" || careerId === null || careerId === " " || careerId === _app.constants.guid.empty) {
                window.open(`/admin/academiccharge/asignaturas/${term}`.proto().parseURL(), "_blank");
            } else {
                window.open(`/admin/academiccharge/asignaturas/${term}/${careerId}/${curriculum}`.proto().parseURL(), "_blank");
            }

        });
        $(".report2").on('click', function () {
            var term = $("#terms-select-2").val();
            var careerId = $("#careers").val();
            var curriculum = $("#curriculums").val();

            if (careerId === "" || careerId === null || careerId === " " || careerId === _app.constants.guid.empty) {
                window.open(`/admin/academiccharge/distribucion-horaria/${term}`.proto().parseURL(), "_blank");
            }
            else {
                window.open(`/admin/academiccharge/distribucion-horaria/${term}/${careerId}/${curriculum}`.proto().parseURL(), "_blank");
            }

        });
        $(".report3").on('click', function () {

            var term = $("#terms-select-2").val();
            var careerId = $("#careers").val();
            var curriculum = $("#curriculums").val();
            if (careerId === "" || careerId === null || careerId === " " || careerId === _app.constants.guid.empty) {
                window.open(`/admin/academiccharge/carga-horaria/${term}`.proto().parseURL(), "_blank");
            }
            else {
                window.open(`/admin/academiccharge/carga-horaria/${term}/${careerId}/${curriculum}`.proto().parseURL(), "_blank");
            }


        });
        $(".report-excel-1").on('click', function () {
            var term = $("#terms-select-2").val();
            var careerId = $("#careers").val();
            var curriculum = $("#curriculums").val();

            if (careerId === "" || careerId === null || careerId === " " || careerId === _app.constants.guid.empty) {
                window.open(`/admin/academiccharge/asignaturas/excel/${term}`.proto().parseURL(), "_blank");
            } else {
                window.open(`/admin/academiccharge/asignaturas/excel/${term}/${careerId}/${curriculum}`.proto().parseURL(), "_blank");
            }

        });
        $(".report-excel-2").on('click', function () {
            var term = $("#terms-select-2").val();
            var careerId = $("#careers").val();
            var curriculum = $("#curriculums").val();
            if (careerId === "" || careerId === null || careerId === " " || careerId === _app.constants.guid.empty) {
                window.open(`/admin/academiccharge/distribucion-horaria/excel/${term}`.proto().parseURL(), "_blank");
            }
            else {
                window.open(`/admin/academiccharge/distribucion-horaria/excel/${term}/${careerId}/${curriculum}`.proto().parseURL(), "_blank");
            }


        });
        $(".report-excel-3").on('click', function () {
            var term = $("#terms-select-2").val();
            var careerId = $("#careers").val();
            var curriculum = $("#curriculums").val();

            if (careerId === "" || careerId === null || careerId === " " || careerId === _app.constants.guid.empty) {
                window.open(`/admin/academiccharge/carga-horaria/excel/${term}`.proto().parseURL(), "_blank");
            }
            else {
                window.open(`/admin/academiccharge/carga-horaria/excel/${term}/${careerId}/${curriculum}`.proto().parseURL(), "_blank");
            }
        });


        $(".report-consolidated-excel").on('click', function () {
            window.open(`/admin/academiccharge/reporte-consolidado-carga-academica-excel?termId=${$("#terms-select").val()}&academicDepartmentId=${$("#academic_department").val()}&viewAll=${$("#viewAll").is(":checked")}`.proto().parseURL(), "_blank");
        });

        $(".report-consolidated-pdf").on('click', function () {
            window.open(`/admin/academiccharge/reporte-consolidado-carga-academica-pdf?termId=${$("#terms-select").val()}&academicDepartmentId=${$("#academic_department").val()}&viewAll=${$("#viewAll").is(":checked")}`.proto().parseURL(), "_blank");
        });

        $(".btn-schedules-pending-pdf").on("click", function () {
            var term = $("#terms-select-2").val();
            var careerId = $("#careers").val();
            var curriculum = $("#curriculums").val();

            var url = `/admin/academiccharge/reporte-secciones-horarios-incompletos-pdf?termid=${term}`;

            if (careerId != "" && careerId != null && careerId != _app.constants.guid.empty) {
                url = events.addParameterToURL(url, "careerId", careerId);
            }

            if (curriculum != "" && curriculum != null && curriculum != _app.constants.guid.empty) {
                url = events.addParameterToURL(url, "curriculumId", curriculum);
            }

            window.open(url, "_blank");
        })


        $(".btn-schedules-pending-excel").on("click", function () {
            var term = $("#terms-select-2").val();
            var careerId = $("#careers").val();
            var curriculum = $("#curriculums").val();

            var url = `/admin/academiccharge/reporte-secciones-horarios-incompletos-excel?termid=${term}`;

            if (careerId != "" && careerId != null && careerId != _app.constants.guid.empty) {
                url = events.addParameterToURL(url, "careerId", careerId);
            }

            if (curriculum != "" && curriculum != null && curriculum != _app.constants.guid.empty) {
                url = events.addParameterToURL(url, "curriculumId", curriculum);
            }

            window.open(url, "_blank");
        })

        $(".btn-unassigned-schedules-pdf").on("click", function () {
            var term = $("#terms-select-2").val();
            var careerId = $("#careers").val();
            var curriculum = $("#curriculums").val();

            var url = `/admin/academiccharge/reporte-horarios-sin-asignar-pdf?termid=${term}`;

            if (careerId != "" && careerId != null && careerId != _app.constants.guid.empty) {
                url = events.addParameterToURL(url, "careerId", careerId);
            }

            if (curriculum != "" && curriculum != null && curriculum != _app.constants.guid.empty) {
                url = events.addParameterToURL(url, "curriculumId", curriculum);
            }

            window.open(url, "_blank");
        })

        $(".btn-unassigned-schedules-excel").on("click", function () {
            var term = $("#terms-select-2").val();
            var careerId = $("#careers").val();
            var curriculum = $("#curriculums").val();

            var url = `/admin/academiccharge/reporte-horarios-sin-asignar-excel?termid=${term}`;

            if (careerId != "" && careerId != null && careerId != _app.constants.guid.empty) {
                url = events.addParameterToURL(url, "careerId", careerId);
            }

            if (curriculum != "" && curriculum != null && curriculum != _app.constants.guid.empty) {
                url = events.addParameterToURL(url, "curriculumId", curriculum);
            }

            window.open(url, "_blank");
        })
    };


    var dataTable = {
        init: function () {
            private.objects["tbl-data"] = $("#tbl-data").DataTable(options);
            datatable_events.init();
        }
    };

    var modal = {
        academicCharge: {
            object: $("#modal_teacher_academic_charge"),
            objValidate: null,
            validate: function () {
                modal.academicCharge.objValidate = $("#form_teacher_academic_charge").validate({
                    rules: {
                        IsValidated: {
                            required: true
                        },
                        Observation: {
                            maxlength: 250
                        }
                    },
                    submitHandler: function (formElement, e) {
                        var message = "";
                        if ($("#IsValidated").val() === 'true')
                            message = "¿Está seguro que desea validar la carga lectiva y no lectiva? Una vez confirmada la acción no se podrán generar modificaciones.";

                        if ($("#IsValidated").val() === 'false' && $("#Observation").val() === "" || $("#Observation").val() === null)
                            message = "No se ha agregado ninguna observación.";

                        if (message === "") {
                            modal.academicCharge.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                            modal.academicCharge.events.submit(formElement);
                        } else {
                            swal({
                                type: "warning",
                                title: "¿Desea continuar?",
                                text: message,
                                confirmButtonText: "Aceptar",
                                showCancelButton: true,
                                showLoaderOnConfirm: true,
                                allowOutsideClick: () => !swal.isLoading(),
                                preConfirm: () => {
                                    return new Promise(() => {
                                        modal.academicCharge.events.submit(formElement);
                                    });
                                }
                            });
                        }

                    }
                });
            },
            events: {
                show: function (id, academicChargeId) {
                    modal.academicCharge.object.modal("show");
                    modal.academicCharge.object.find("[name='TermId']").val($("#terms-select").val());
                    modal.academicCharge.object.find("[name='TeacherId']").val(id);

                    if (academicChargeId !== null && academicChargeId !== undefined) {
                        modal.academicCharge.object.find("[name='Id']").val(academicChargeId);

                        modal.academicCharge.object.find(":input").attr("disabled", true);

                        $.ajax({
                            url: "/admin/academiccharge/vaidar-carga-academica/get?id=" + academicChargeId
                        })
                            .done(function (e) {
                                modal.academicCharge.object.find("[name='Observation']").val(e.observation);
                                modal.academicCharge.object.find("[name='IsValidated']").val(`${e.isValidated}`).trigger("change");

                                modal.academicCharge.object.find(":input").attr("disabled", false);
                            });
                    }

                },
                onChangeStatus: function () {
                    $("#IsValidated").on("change", function () {
                        if ($(this).val() === 'false') {
                            modal.academicCharge.object.find("[name='Observation']").parent().collapse("show");
                        } else {
                            modal.academicCharge.object.find("[name='Observation']").parent().collapse("hide");
                        }
                    });
                },
                submit: function (formElement) {
                    var formData = new FormData(formElement);
                    $.ajax({
                        type: "POST",
                        url: `/admin/academiccharge/validar-carga-academica`.proto().parseURL(),
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (data) {
                            private.objects["tbl-data"].draw();
                            swal({
                                type: "success",
                                title: "Completado",
                                text: "Registro actualizado.",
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
                            modal.academicCharge.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                            $("#modal_teacher_academic_charge").modal("hide");
                        });
                },
                onHide: function () {
                    modal.academicCharge.object.on('hidden.bs.modal', function (e) {
                        modal.academicCharge.object.find("[name='IsValidated']").val(`true`).trigger("change");
                        modal.academicCharge.objValidate.resetForm();

                    });
                },
                init: function () {
                    this.onChangeStatus();
                    this.onHide();
                }
            },
            init: function () {
                this.events.init();
                this.validate();
            }
        },
        init: function () {
            this.academicCharge.init();
        }
    };


    var events = {
        addParameterToURL: function (_url, _key, _value) {
            var param = _key + '=' + escape(_value);

            var sep = '&';
            if (_url.indexOf('?') < 0) {
                sep = '?';
            } else {
                var lastChar = _url.slice(-1);
                if (lastChar == '&') sep = '';
                if (lastChar == '?') sep = '';
            }
            _url += sep + param;

            return _url;
        }
    }


    return {
        init: function () {
            button_events();
            inputs.init();
            dataTable.init();
            select2.init();
            modal.init();


        }
    };
}();

$(function () {
    TeacherTable.init();
});