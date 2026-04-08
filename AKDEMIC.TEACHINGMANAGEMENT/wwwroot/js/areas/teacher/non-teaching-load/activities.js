var NonTeachingLoad = function () {

    var category = categoryId;
    var loadDatatable = null;
    var createForm = null;
    var editForm = null;

    var updateHours = true;

    var options = {
        responsive: true,
        processing: true,
        serverSide: false,
        ajax: {
            url: "/profesor/carga-no-lectiva/actividades/get".proto().parseURL(),
            data: function (d) {
                d.teachingLoadTypeId = $("#type-filter").val();
            }
        },
        columns: [
            { title: "Tipo", data: "teachingLoadType" },
            { title: "Denominación", data: "name" },
            { title: "Horas", data: "hours" },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.id}" title='Editar' class="btn-edit btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-edit"></i></button> `;
                    tmp += `<button data-id="${row.id}" title="Horarios" class="btn-schedule btn btn-secondary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-calendar"></i></button> `;
                    tmp += `<button data-id="${row.id}" title="Eliminar" class="btn-delete btn btn-danger m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-trash"></i></button> `;
                    tmp += `<a href="/profesor/carga-no-lectiva/${row.id}/actividades-entregables" class="btn btn-primary btn-sm m-btn m-btn m-btn--icon"><span><i class="la la-upload"></i><span>Actividades</span></span></a>`;
                    return tmp;
                }
            }
        ]
    };

    var datatable = {
        init: function () {
            if (loadDatatable === null) {
                loadDatatable = $(".load-datatable").DataTable(options);
                this.initEvents();
            }
            else {
                loadDatatable.ajax.reload();
            }
        },
        initEvents: function () {
            loadDatatable.on("click", ".btn-edit", function () {
                let id = $(this).data("id");
                form.edit.load(id);
            });

            loadDatatable.on("click", ".btn-schedule", function () {
                let id = $(this).data("id");
                modal.schedule.add.events.show(id);
            });

            loadDatatable.on("click", ".btn-delete", function () {
                let id = $(this).data("id");
                swal({
                    title: "¿Está seguro?",
                    text: "La carga no lectiva será eliminado permanentemente",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Sí, eliminarla",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar",
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: `/profesor/carga-no-lectiva/eliminar/post`.proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function (result) {
                                    loadDatatable.ajax.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "La carga no lectiva ha sido eliminada con éxito",
                                        confirmButtonText: "Excelente"
                                    });
                                },
                                error: function (e) {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: e.responseText
                                    });
                                }
                            });
                        });
                    }
                });
            });
        }
    };

    var select2 = {
        init: function () {
            this.types.init();
            this.weekday.init();
            this.relatedCourse.init();
            this.subtypes.init();
        },
        subtypes: {
            currentSubTypes: [],
            loadAdd: function (typeId) {
                $("#Add_TeachingLoadSubTypeId").empty();

                select2.subtypes.currentSubTypes = [];

                if (typeId == null || typeId == "") {
                    $("#Add_TeachingLoadSubTypeId").select2({
                        disabled: true
                    })

                    $("#Add_TeachingLoadSubTypeId").parent().parent().addClass("d-none");
                    $("#Add_TeachingLoadSubTypeId").prop("disabled", true);
                    $("#Add_Minutes").prop("disabled", false);

                } else {
                    $.ajax({
                        url: `/subtipos-carga?teachingLoadTypeId=${typeId}&enabled=true`
                    })
                        .done(function (e) {
                            select2.subtypes.currentSubTypes = e;

                            $("#Add_TeachingLoadSubTypeId").select2({
                                data: e,
                                placeholder: "Seleccionar subtipo",
                                disabled: false,
                                allowClear: true
                            });

                            if (e.length > 0) {
                                $("#Add_TeachingLoadSubTypeId").parent().parent().removeClass("d-none");
                                $("#Add_TeachingLoadSubTypeId").prop("disabled", false);
                            }
                            else {
                                $("#Add_TeachingLoadSubTypeId").parent().parent().addClass("d-none");
                                $("#Add_TeachingLoadSubTypeId").prop("disabled", true);
                            }

                            $("#Add_TeachingLoadSubTypeId").val(null).trigger("change");
                        })
                }
            },
            loadEdit: function (typeId) {
                $("#Edit_TeachingLoadSubTypeId").empty();

                select2.subtypes.currentSubTypes = [];

                if (typeId == null || typeId == "") {
                    $("#Edit_TeachingLoadSubTypeId").select2({
                        disabled: true
                    })

                    $("#Edit_TeachingLoadSubTypeId").parent().parent().addClass("d-none");
                    $("#Edit_TeachingLoadSubTypeId").prop("disabled", true);
                    $("#Edit_Minutes").prop("disabled", false);
                } else {
                    $.ajax({
                        url: `/subtipos-carga?teachingLoadTypeId=${typeId}`
                    })
                        .done(function (e) {
                            select2.subtypes.currentSubTypes = e;

                            $("#Edit_TeachingLoadSubTypeId").select2({
                                data: e,
                                placeholder: "Seleccionar subtipo",
                                disabled: false,
                                allowClear: true
                            });

                            var currentvalue = $("#edit-form").find("[name='CurrentValue_TeachingLoadSubTypeId']").val();

                            if (e.length > 0) {
                                $("#Edit_TeachingLoadSubTypeId").parent().parent().removeClass("d-none");
                                $("#Edit_TeachingLoadSubTypeId").prop("disabled", false);
                            }
                            else {
                                $("#Edit_TeachingLoadSubTypeId").parent().parent().addClass("d-none");
                                $("#Edit_TeachingLoadSubTypeId").prop("disabled", true);
                            }

                            $("#Edit_TeachingLoadSubTypeId").val(currentvalue).trigger("change");
                        })
                }
            },
            init: function () {
                $("#Add_TeachingLoadSubTypeId").select2({
                    disabled: true
                });

                $("#Add_TeachingLoadSubTypeId").on("change", function () {
                    var id = $(this).val();

                    $("#Add_Minutes").prop("disabled", false);
                    $("#Add_Minutes").val(null);
                    $(".hours_input").val(null);

                    if (id != null && id != "") {
                        var entity = select2.subtypes.currentSubTypes.filter((v) => v.id == id)[0];
                        if (entity != null && entity.fixedTime) {
                            $("#Add_Minutes").prop("disabled", true);
                            $("#Add_Minutes").val(entity.maxHours * 60);
                            $(".hours_input").val(entity.maxHours);
                        }
                    }
                })

                $("#Edit_TeachingLoadSubTypeId").select2({
                    disabled: true
                });

                $("#Edit_TeachingLoadSubTypeId").on("change", function (evt, params) {
                    var id = $(this).val();

                    $("#Edit_Minutes").prop("disabled", false);

                    if (updateHours) {
                        $("#Edit_Minutes").val(null);
                        $(".hours_input").val(null);
                    }

                    if (id != null && id != "") {
                        var entity = select2.subtypes.currentSubTypes.filter((v) => v.id == id)[0];
                        if (entity != null && entity.fixedTime) {
                            $("#Edit_Minutes").prop("disabled", true);

                            if (updateHours) {
                                $("#Edit_Minutes").val(entity.maxHours * 60);
                                $(".hours_input").val(entity.maxHours);
                            }

                        }
                    }
                    updateHours = true;
                })
            }
        },
        types: {
            init: function () {
                $.ajax({
                    url: `/tipos-de-carga?enabled=true`.proto().parseURL()
                }).done(function (result) {
                    $(".select2-types").each(function (index, e) {
                        $(e).select2({
                            data: result.items,
                            dropdownParent: $(e).closest("body, .modal-body")
                        });

                        $(e).val(null).trigger("change");
                    });
                    $("#type-filter").on("change", function () {
                        datatable.init();
                    }).trigger("change");
                });

                $("#Add_TeachingLoadTypeId").on("change", function () {
                    select2.subtypes.loadAdd($(this).val());
                })


                $("#Edit_TeachingLoadTypeId").on("change", function () {
                    select2.subtypes.loadEdit($(this).val());
                })
            }
        },
        relatedCourse: {
            load: function () {
                $.ajax({
                    url: `/cursos-de-docente/get?teacherId=${$("#TeacherId").val()}`.proto().parseURL()
                }).done(function (data) {
                    data.unshift({ id: 0, text: "Seleccionar curso...", selected: true, disabled: true });
                    $(".select2-relatedcourse").each(function (index, e) {
                        $(e).select2({
                            data: data,
                            dropdownParent: $(e).closest("body, .modal-body"),
                            allowClear: true,
                            disabled: true,
                            placeholder: "Seleccionar curso..."
                        });
                    });
                });
            },
            setValue: function (id) {

            },
            init: function () {
                this.load();
            }
        },
        weekday: {
            init: function () {
                modal.schedule.form.object.find("[name='WeekDay']").select2({
                    minimumResultsForSearch: -1
                });
            }
        }
    };

    var form = {
        add: {
            submit: function (formElement) {
                var data = $(formElement).serialize();
                $(formElement).find(".btn-submit").addLoader();
                $.ajax({
                    data: data,
                    type: "POST",
                    url: $(formElement).attr("action")
                })
                    .always(function () {
                        $(formElement).find(".btn-submit").removeLoader();
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        loadDatatable.ajax.reload();
                        $("#add-modal").modal("hide");
                    })
                    .fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#createAlertText").html(e.responseText);
                        else $("#createAlertText").html(_app.constants.ajax.message.error);
                        $("#createAlert").removeClass("m--hide").show();
                    });
            },
            reset: function () {
                createForm.resetForm();
                $(".hours_input").val("");
                $("#createAlert").addClass("m--hide").hide();
                $("#Add_Category").prop("selectedIndex", 0).trigger("change");
                $("#Add_RelatedCourseId").attr("disabled", true);
                $("#Add_RelatedCourseId").val(null).trigger("change");
            }
        },
        edit: {
            load: function (id) {
                mApp.blockPage();
                $.ajax({
                    url: `/profesor/carga-no-lectiva/${id}/get`.proto().parseURL()
                })
                    .always(function () {
                        mApp.unblockPage();
                    })
                    .done(function (result) {
                        var formElements = $("#edit-form").get(0).elements;
                        formElements["Edit_Id"].value = id;
                        formElements["Edit_Name"].value = result.name;
                        formElements["Edit_Location"].value = result.location;
                        formElements["Edit_Resolution"].value = result.resolution;
                        formElements["Edit_Minutes"].value = result.minutes;
                        $(formElements["Edit_Minutes"]).trigger("change");
                        $("#edit-form").find("[name='CurrentValue_TeachingLoadSubTypeId']").val(result.teachingLoadSubTypeId);

                        $("#Edit_TeachingLoadTypeId").val(result.teachingLoadTypeId).trigger("change");

                        $("#Edit_StartDate").datepicker("setDate", result.parsedStartDate);
                        $("#Edit_EndDate").datepicker("setDate", result.parsedEndDate);

                        updateHours = false;

                        if (result.relatedCourseId !== null) {
                            $("#Edit_HasRelatedCourse").prop("checked", true);
                            $("#Edit_RelatedCourseId").attr("disabled", false);
                            $("#Edit_RelatedCourseId").val(result.relatedCourseId).trigger("change");
                        }

                        $("#edit-modal").modal("show");
                        $("#edit-form").find(".hours_input").attr("disabled", true);
                    })
                    .fail(function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    });
            },
            submit: function (formElement) {
                var data = $(formElement).serialize();
                $(formElement).find(".btn-submit").addLoader();
                $(formElement).find("input, select, textarea").prop("disabled", true);
                $.ajax({
                    data: data,
                    type: "POST",
                    url: $(formElement).attr("action")
                })
                    .always(function () {
                        $(formElement).find(".btn-submit").removeLoader();
                        $(formElement).find("input, select, textarea").prop("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        loadDatatable.ajax.reload();
                        $("#edit-modal").modal("hide");
                    })
                    .fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#editAlertText").html(e.responseText);
                        else $("#editAlertText").html(_app.constants.ajax.message.error);
                        $("#editAlert").removeClass("m--hide").show();
                    });
            },
            reset: function () {
                editForm.resetForm();
                $(".hours_input").val("");
                $("#editAlert").addClass("m--hide").hide();
                $("#Edit_Category").prop("selectedIndex", 0).trigger("change");
                $("#Edit_RelatedCourseId").attr("disabled", true);
                $("#Edit_RelatedCourseId").val(null).trigger("change");
                $("#Edit_HasRelatedCourse").prop("checked", false);
            }
        }
    };

    var validate = {
        init: function () {
            createForm = $("#add-form").validate({
                rules: {
                    'Add.Minutes': {
                        required: true,
                        digits: true
                    }
                },
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.add.submit(formElement);
                }
            });

            editForm = $("#edit-form").validate({
                rules: {
                    'Edit.Minutes': {
                        required: true,
                        digits: true
                    }
                },
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.edit.submit(formElement);
                }
            });
        }
    };

    var datepicker = {
        init: function () {
            this.dates.init();
        },
        dates: {
            init: function () {
                $("#Add_StartDate").datepicker({
                    endDate: $("#Add_EndDate").val()
                })
                    .on("changeDate", function (e) {
                        $(this).valid();
                        $("#Add_EndDate").datepicker("setStartDate", e.date);
                    });

                $("#Add_EndDate").datepicker({
                    startDate: $("#Add_StartDate").val()
                })
                    .on("changeDate", function (e) {
                        $(this).valid();
                        $("#Add_StartDate").datepicker("setEndDate", e.date);
                    });

                $("#Edit_StartDate").datepicker({
                    endDate: $("#Edit_EndDate").val()
                })
                    .on("changeDate", function (e) {
                        $(this).valid();
                        $("#Edit_EndDate").datepicker("setStartDate", e.date);
                    });

                $("#Edit_EndDate").datepicker({
                    startDate: $("#Edit_StartDate").val()
                })
                    .on("changeDate", function (e) {
                        $(this).valid();
                        $("#Edit_StartDate").datepicker("setEndDate", e.date);
                    });

                modal.schedule.form.object.find("[name='EndTime']").timepicker({ minuteStep: 5 }).timepicker("setTime", "7:00 AM");
                modal.schedule.form.object.find("[name='StartTime']").timepicker({ minuteStep: 5 }).timepicker("setTime", "7:00 AM");
            }
        }
    };

    var events = {
        onMinutes: function () {
            var timer, timer2, timeout = 500;
            $("#Add_Minutes").on("keyup change", function () {
                var $input = $(this);
                clearTimeout(timer);
                if ($input.val) {
                    timer = setTimeout(function () {
                        var v = $input.val();
                        var number = parseInt(v);
                        if (!isNaN(number)) {
                            number = number / 60;
                            $(".hours_input").val(number.toFixed(2));
                        }
                    }, timeout);
                }
            });

            $("#Edit_Minutes").on("keyup change", function () {
                var $input = $(this);
                clearTimeout(timer2);
                if ($input.val) {
                    timer2 = setTimeout(function () {
                        var v = $input.val();
                        var number = parseInt(v);
                        if (!isNaN(number)) {
                            number = number / 60;
                            $(".hours_input").val(number.toFixed(2));
                        }
                    }, timeout);
                }
            });
        },
        onChangeRelatedCourse: {
            onChange: function () {
                $("#Add_HasRelatedCourse").on("change", function () {
                    var value = $(this).is(":checked");
                    if (value) {
                        $("#Add_RelatedCourseId").attr("disabled", false);
                        $("#Add_RelatedCourseId").val(null).trigger("change");
                    } else {
                        $("#Add_RelatedCourseId").attr("disabled", true);
                        $("#Add_RelatedCourseId").val(null).trigger("change");
                    }
                })

                $("#Edit_HasRelatedCourse").on("change", function () {
                    var value = $(this).is(":checked");
                    if (value) {
                        $("#Edit_RelatedCourseId").attr("disabled", false);
                        $("#Edit_RelatedCourseId").val(null).trigger("change");
                    } else {
                        $("#Edit_RelatedCourseId").attr("disabled", true);
                        $("#Edit_RelatedCourseId").val(null).trigger("change");
                    }
                })
            },
            init: function () {
                this.onChange();
            }
        },
        init: function () {
            $("#add-modal").on("hidden.bs.modal", function () {
                form.add.reset();
                $("#Add_TeachingLoadTypeId").val(null).trigger("change");
            });
            $("#edit-modal").on("hidden.bs.modal", function () {
                form.edit.reset();
                $("#edit-form").find("[name='CurrentValue_TeachingLoadSubTypeId']").val(null);
            });
            this.onMinutes();
            this.onChangeRelatedCourse.init();
        }
    };

    var modal = {
        schedule: {
            object: $("#modal_schedule"),
            datatable: {
                object: null,
                options: {
                    ajax: {
                        url: "/profesor/carga-no-lectiva/actividades/get-horario-datatable".proto().parseURL(),
                        data: function (d) {
                            d.nonTeachginLoadId = $("#NonTeachingLoadId").val();
                        }
                    },
                    columns: [
                        {
                            title: "Día",
                            data: "weekday",
                            sortable: false
                        },
                        {
                            title: "Horario",
                            sortable: false,
                            data: null,
                            render: function (row) {
                                var hour = Math.floor(row.duration);
                                var minutes = row.duration % 1;
                                var tmp = "De " + row.startTime + "</br>a " + row.endTime + ((minutes === 0) ? (" (" + hour + "h)") : ("</br>(" + hour + "h " + Math.round(minutes * 60) + "m)"));
                                return tmp;
                            }
                        },
                        {
                            title: "Opciones",
                            data: null,
                            orderable: false,
                            render: function (data, type, row) {
                                var tmp = "";
                                tmp += `<button type='button' data-id="${row.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit">`;
                                tmp += `<span><i class="la la-edit"></i><span>Editar</span></span></button> `;
                                tmp += `<button type='button' data-id="${row.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete">`;
                                tmp += `<span><i class="la la-trash"></i><span>Eliminar</span></span></button> `;
                                return tmp;
                            }
                        }
                    ]
                },
                events: {
                    onEdit: function () {
                        $("#schedule_datatable").on("click", ".btn-edit", function () {
                            var id = $(this).data("id");
                            modal.schedule.edit.events.show(id);
                        });
                    },
                    onDelete: function () {
                        $("#schedule_datatable").on("click", ".btn-delete", function () {
                            var id = $(this).data("id");
                            swal({
                                type: "warning",
                                title: "Eliminará el registro selecionado seleccionado.",
                                text: "¿Seguro que desea eliminarlo?.",
                                confirmButtonText: "Aceptar",
                                showCancelButton: true,
                                showLoaderOnConfirm: true,
                                allowOutsideClick: () => !swal.isLoading(),
                                preConfirm: () => {
                                    return new Promise(() => {
                                        $.ajax({
                                            type: "POST",
                                            url: `/profesor/carga-no-lectiva/actividades/horarios/eliminar?id=${id}`.proto().parseURL()
                                        })
                                            .done(function (data) {
                                                modal.schedule.datatable.reload();
                                                swal({
                                                    type: "success",
                                                    title: "Completado",
                                                    text: "Horario eliminado satisfactoriamente.",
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
                                            });
                                    });
                                }
                            });
                        });
                    },
                    init: function () {
                        this.onEdit();
                        this.onDelete();
                    }
                },
                reload: function () {
                    modal.schedule.datatable.object.ajax.reload();
                },
                init: function () {
                    modal.schedule.datatable.object = $("#schedule_datatable").DataTable(this.options);
                    this.events.init();
                }
            },
            form: {
                object: $("#form_schedule"),
                validateObject: null,
                validate: function () {
                    modal.schedule.form.validateObject = modal.schedule.form.object.validate({
                        submitHandler: function (formElement, e) {
                            e.preventDefault();
                            var url = $(formElement).attr("action");
                            var formData = new FormData(formElement);
                            modal.schedule.object.find(":input").attr("disabled", true);
                            modal.schedule.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                            var message = $(formElement).data("message");

                            $.ajax({
                                url: url,
                                type: "POST",
                                data: formData,
                                contentType: false,
                                processData: false
                            })
                                .done(function (e) {
                                    modal.schedule.datatable.reload();
                                    modal.schedule.events.reset();
                                    modal.schedule.add.reset();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: message,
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
                                    modal.schedule.object.find(":input").attr("disabled", false);
                                    modal.schedule.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                                });

                        }
                    });
                },
                init: function () {
                    this.validate();
                }
            },
            events: {
                reset: function () {
                    modal.schedule.form.validateObject.resetForm();
                    modal.schedule.form.object.find("[name='WeekDay']").prop("selectedIndex", 0).trigger("change");
                    modal.schedule.form.object.find("[name='EndTime']").timepicker({ minuteStep: 5 }).timepicker("setTime", "7:00 AM");
                    modal.schedule.form.object.find("[name='StartTime']").timepicker({ minuteStep: 5 }).timepicker("setTime", "7:00 AM");
                    modal.schedule.form.object.find("[name='Id']").val(null);
                    $("#schedule_datatable").find(":input").attr("disabled", false);
                }
            },
            add: {
                events: {
                    show: function (nonTeachingLoadId) {
                        modal.schedule.form.object.attr("action", "/profesor/carga-no-lectiva/actividades/horarios/agregar");
                        modal.schedule.form.object.attr("data-message", "Horario agregado satisfactoriamente.");
                        modal.schedule.form.object.find("[name='NonTeachingLoadId']").val(nonTeachingLoadId);
                        modal.schedule.datatable.reload();
                        modal.schedule.object.modal("show");
                    }
                },
                reset: function () {
                    modal.schedule.form.object.attr("action", "/profesor/carga-no-lectiva/actividades/horarios/agregar");
                    modal.schedule.form.object.attr("data-message", "Horario agregado satisfactoriamente.");
                    $(".icon-btn-submit-schedule").addClass("la-plus");
                    $(".icon-btn-submit-schedule").removeClass("la-edit");
                    $(".btn-schedule-submit-text").text("Agregar Horario");
                    $("#btnCancelEdit").addClass("d-none");
                }
            },
            edit: {
                events: {
                    show: function (id) {
                        $("#btnCancelEdit").removeClass("d-none");
                        modal.schedule.form.object.attr("action", "/profesor/carga-no-lectiva/actividades/horarios/editar");
                        modal.schedule.form.object.find("[name='Id']").val(id);
                        modal.schedule.form.object.attr("data-message", "Horario editado satisfactoriamente.");
                        $(".icon-btn-submit-schedule").removeClass("la-plus");
                        $(".icon-btn-submit-schedule").addClass("la-edit");
                        $(".btn-schedule-submit-text").text("Editar Horario");
                        $("#schedule_datatable").find(":input").attr("disabled", true);
                        modal.schedule.form.object.find(":input").attr("disabled", true);
                        $.ajax({
                            url: "/profesor/carga-no-lectiva/actividades/horarios/get?id=" + id
                        })
                            .done(function (e) {
                                modal.schedule.form.object.find(":input").attr("disabled", false);
                                modal.schedule.form.object.find("[name='Id']").val(id);
                                modal.schedule.form.object.find("[name='StartTime']").timepicker("setTime", e.startTime);
                                modal.schedule.form.object.find("[name='EndTime']").timepicker("setTime", e.endTime);
                                modal.schedule.form.object.find("[name='WeekDay']").val(e.weekDay).trigger("change");
                            });
                    },
                    cancelEdit: function () {
                        $("#btnCancelEdit").click(function () {
                            modal.schedule.add.reset();
                            modal.schedule.events.reset();
                        });
                    },
                    init: function () {
                        this.cancelEdit();
                    }
                },
                init: function () {
                    this.events.init();
                }
            },
            init: function () {
                this.form.init();
                this.datatable.init();
                this.edit.init();
            }
        },
        observation: {
            object: $("#add-observation-modal"),
            form: {
                object: $("#add-observation-form").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        var data = new FormData(formElement);

                        modal.observation.object.find(":input").attr("disabled", true);
                        modal.observation.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                        $.ajax({
                            url: "/profesor/carga-no-lectiva/cambiar-observacion",
                            type: "POST",
                            data: data,
                            contentType: false,
                            processData: false
                        })
                            .done(function (e) {
                                modal.observation.object.modal("hide");
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Observación actualizada.",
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
                                modal.observation.object.find(":input").attr("disabled", false);
                                modal.observation.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                            });

                    }
                })
            }
        },
        init: function () {
            this.schedule.init();
        }
    };

    return {
        init: function () {
            events.init();
            select2.init();
            datepicker.init();
            validate.init();
            modal.init();
        }
    };
}();

$(function () {
    NonTeachingLoad.init();
});