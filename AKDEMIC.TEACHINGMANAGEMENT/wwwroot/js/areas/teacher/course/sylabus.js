var Sylabus = function () {
    var addUnitValidate;
    var editUnitValidate;
    var addActivityValidate;
    var editActivityValidate;
    var addResourceValidate;
    var editResourceValidate;
    var addEvaluationValidate;
    var editEvaluationValidate;
    var portlet;
    var evaluationsDatatable = null;
    var datatable;

    portlet = {
        init: function () {
            portlet = new mPortlet("m_portlet_sylabus");
            portlet.on("reload",
                function (p) {
                    mApp.block(p.getSelf(), { type: "loader", message: "Cargando..." });
                    $.ajax({
                        url: `${location.pathname}/unidades/get`.proto().parseURL()
                    }).always(function () {
                        mApp.unblock(p.getSelf());
                    })
                        .done(function (result) {
                            $("#sylabus-container").html(result);

                            $(".m-unit-portlet").each(function (i) {
                                new mPortlet($(this).prop("id"));
                            });

                            $(".m-week-portlet").each(function (i) {
                                new mPortlet($(this).prop("id"));
                            });

                            $(".m-scrollable").each(function (e) {
                                var t = $(this);
                                mUtil.scrollerInit(this,
                                    {
                                        disableForMobile: true,
                                        handleWindowResize: true,
                                        height: function () {
                                            return mUtil.isInResponsiveRange("tablet-and-mobile") &&
                                                t.data("mobile-height")
                                                ? t.data("mobile-height")
                                                : t.data("height");
                                        }
                                    });
                            });
                            events.partial.init();
                        });
                });
            portlet.reload();
        }
    }

    var events = {
        init: function () {
            $(".btn-add-unit").on("click",
                function () {
                    form.load.add.unit();
                });

            $(".select2-teacher-to-faculty").select2({
                placeholder: "Seleccione Docente"
            });

            $.ajax({
                url: `${location.pathname}/profesores/get`.proto().parseURL()
            }).done(function (result) {

                $(".select2-teacher-to-faculty").each(function (index, e) {
                    if ($(e).attr("id") === "Fields_SelectedTeachers") {
                        $(e).select2({
                            placeholder: "Docente",
                            allowClear: false,
                            minimumInputLength: 0,
                            width: "90%"
                        });
                    } else {
                        $(e).select2({
                            placeholder: "Seleccione Docente",
                            minimumInputLength: 0,
                            data: result.items
                        });
                    }
                });

                var selected = $("#CoordinatorTeacher_Id").val();

                $(".select2-teacher-to-faculty").val(selected).trigger("change");
            });

            var courseComponentSelectedId = $(".select2-coursecomponent").data("selected-id");
            var disabled = $(".select2-coursecomponent").data("disabled");

            $.ajax({
                url: "/componentes-por-curso"
            }).done(function (data) {
                if (data) {
                    data.unshift({ id: '', text: "Seleccionar componente..." });
                }
                $(".select2-coursecomponent").select2({
                    data: data,
                    disable: disabled,
                    minimumResultsForSearch: -1
                });

                $(".select2-coursecomponent").val(courseComponentSelectedId).trigger("change");
            });
        },
        partial: {
            init: function () {
                $(".btn-edit-unit").on("click",
                    function () {
                        var id = $(this).data("id");
                        form.load.edit.unit(id);
                    });

                $(".btn-add-activity").on("click",
                    function () {
                        var id = $(this).data("id");
                        form.load.add.activity(id);
                    });

                $(".btn-edit-activity").on("click",
                    function () {
                        var unitId = $(this).data("unitid");
                        var id = $(this).data("id");
                        form.load.edit.activity(unitId, id);
                    });

                $(".btn-add-evaluation").on("click",
                    function () {
                        form.load.add.evaluation();
                    });

                $(".btn-add-resource").on("click",
                    function () {
                        var id = $(this).data("id");
                        form.load.add.resource(id);
                    });

                $(".btn-edit-resource").on("click",
                    function () {
                        var unitId = $(this).data("unitid");
                        var id = $(this).data("id");
                        form.load.edit.resource(unitId, id);
                    });

                $(".btn-delete-unit").on("click",
                    function () {
                        var id = $(this).data("id");
                        swal({
                            title: "¿Está seguro?",
                            text: "La unidad y todo su contenido será eliminado",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Si, removerlo",
                            cancelButtonText: "Cancelar",
                            showLoaderOnConfirm: true,
                            allowOutsideClick: () => !swal.isLoading(),
                            preConfirm: () => {
                                return new Promise((resolve) => {
                                    $.ajax({
                                        url: `${location.pathname}/unidades/eliminar/post`.proto().parseURL(),
                                        type: "POST",
                                        data: {
                                            uid: id
                                        },
                                        success: function (result) {
                                            portlet.reload();
                                            swal({
                                                type: "success",
                                                title: "Completado",
                                                text: "La unidad ha sido eliminada con éxito",
                                                confirmButtonText: "Excelente"
                                            });
                                        },
                                        error: function (errormessage) {
                                            swal({
                                                type: "error",
                                                title: "Error",
                                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                                confirmButtonText: "Entendido",
                                                text: "Ocurrió un error al intentar eliminar la unidad"
                                            });
                                        }
                                    });
                                });
                            }
                        });
                    });

                $(".btn-delete-activity").on("click",
                    function () {
                        var unitId = $(this).data("unitid");
                        var id = $(this).data("id");
                        swal({
                            title: "¿Está seguro?",
                            text: "La actividad será eliminada",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Si, removerlo",
                            cancelButtonText: "Cancelar",
                            showLoaderOnConfirm: true,
                            allowOutsideClick: () => !swal.isLoading(),
                            preConfirm: () => {
                                return new Promise((resolve) => {
                                    $.ajax({
                                        url: `${location.pathname}/unidades/${unitId}/actividades/eliminar/post`.proto().parseURL(),
                                        type: "POST",
                                        data: {
                                            id: id
                                        },
                                        success: function (result) {
                                            portlet.reload();
                                            swal({
                                                type: "success",
                                                title: "Completado",
                                                text: "La actividad ha sido eliminada con éxito",
                                                confirmButtonText: "Excelente"
                                            });
                                        },
                                        error: function (errormessage) {
                                            swal({
                                                type: "error",
                                                title: "Error",
                                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                                confirmButtonText: "Entendido",
                                                text: "Ocurrió un error al intentar eliminar la actividad"
                                            });
                                        }
                                    });
                                });
                            }
                        });
                    });

                $(".btn-delete-resource").on("click",
                    function () {
                        var unitId = $(this).data("unitid");
                        var id = $(this).data("id");
                        swal({
                            title: "¿Está seguro?",
                            text: "El recurso será eliminado",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Si, removerlo",
                            cancelButtonText: "Cancelar",
                            showLoaderOnConfirm: true,
                            allowOutsideClick: () => !swal.isLoading(),
                            preConfirm: () => {
                                return new Promise((resolve) => {
                                    $.ajax({
                                        //url: `${location.pathname}/unidades/${unitId}/recursos/eliminar/post`.proto().parseURL(),
                                        url: `${location.pathname}/recursos/eliminar/post`.proto().parseURL(),
                                        type: "POST",
                                        data: {
                                            id: id
                                        },
                                        success: function (result) {
                                            portlet.reload();
                                            swal({
                                                type: "success",
                                                title: "Completado",
                                                text: "El recurso ha sido eliminado con éxito",
                                                confirmButtonText: "Excelente"
                                            });
                                        },
                                        error: function (errormessage) {
                                            swal({
                                                type: "error",
                                                title: "Error",
                                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                                confirmButtonText: "Entendido",
                                                text: "Ocurrió un error al intentar eliminar el recurso"
                                            });
                                        }
                                    });
                                });
                            }
                        });
                    });

                $("#add-evaluation").on("click", function () {
                    var id = $(this).data("id");
                    form.load.add.evaluation(id);
                });


                $("#Edit_EquivalentUnits").on("change", function () {
                    if ($(this).is(":checked")) {
                        $("#Edit_AcademicProgressPercentage").val(0);
                        $("#Edit_AcademicProgressPercentage").attr("disabled", true);
                    } else {
                        $("#Edit_AcademicProgressPercentage").val(0);
                        $("#Edit_AcademicProgressPercentage").attr("disabled", false);
                    }
                })
            }
        }
    }

    var form = {
        load: {
            add: {
                unit: function () {
                    $("#add-unit-modal").modal("show");
                    $("#Add_SylabusId").val($("#Id").val());
                    $("#add-unit-modal").one("hidden.bs.modal",
                        function () {
                            form.reset.add.unit();
                        });
                },
                activity: function (unitId) {
                    select.weeks.initForUnit("#AddActivity_Week", unitId);
                    $("#add-activity-modal").modal("show");
                    $("#AddActivity_CourseUnitId").val(unitId);
                    $("#add-activity-modal").one("hidden.bs.modal",
                        function () {
                            form.reset.add.activity();
                        });
                },
                evaluation: function () {
                    //select.weeks.initForUnit("#AddEvaluation_Week", unitId);
                    $("#add-evaluation-modal").modal("show");
                    $("#AddEvaluation_SylabusId").val($("#Id").val());
                    $("#add-evaluation-modal").one("hidden.bs.modal",
                        function () {
                            form.reset.add.evaluation();
                            $("#add-evaluation-modal").find(".select-evaluation-type").val(null).trigger("change");
                        });
                },
                resource: function (unitId) {
                    select.weeks.initForUnit("#AddResource_Week", unitId);
                    $("#add-resource-modal").modal("show");
                    $("#AddResource_CourseUnitId").val(unitId);
                    $("#add-resource-modal").one("hidden.bs.modal",
                        function () {
                            form.reset.add.resource();
                        });
                }
            },
            edit: {
                unit: function (id) {
                    mApp.blockPage();
                    $.ajax({
                        url: `${location.pathname}/unidades/${id}/get`.proto().parseURL()
                    }).done(function (result) {
                        var formElements = $("#edit-unit-form").get(0);
                        formElements["Edit_Id"].value = result.id;
                        formElements["Edit_Name"].value = result.name;
                        formElements["Edit_SylabusId"].value = result.sylabusId;
                        $("#Edit_WeekNumberStart").val(result.weekNumberStart).trigger("change");
                        $("#Edit_WeekNumberEnd").val(result.weekNumberEnd).trigger("change");
                        if (result.equivalentUnits) {
                            $("#Edit_EquivalentUnits").prop("checked", true).trigger("change");
                        } else {
                            $("#Edit_EquivalentUnits").prop("checked", false).trigger("change");
                        }
                        formElements["Edit_AcademicProgressPercentage"].value = result.academicProgressPercentage;

                        mApp.unblockPage();
                        $("#edit-unit-modal").modal("show");
                        $("#edit-unit-modal").one("hidden.bs.modal",
                            function () {
                                form.reset.edit.unit();
                            });
                    });
                },
                activity: function (unitId, id) {
                    mApp.blockPage();
                    $.ajax({
                        url: `${location.pathname}/unidades/${unitId}/actividades/${id}/get`.proto().parseURL()
                    }).done(function (result) {
                        var formElements = $("#edit-activity-form").get(0);
                        formElements["EditActivity_Id"].value = result.id;
                        formElements["EditActivity_Name"].value = result.name;
                        formElements["EditActivity_Week"].value = result.week;
                        formElements["EditActivity_CourseUnitId"].value = result.unitId;
                        formElements["EditActivity_Order"].value = result.order;
                        mApp.unblockPage();
                        $("#edit-activity-modal").modal("show");
                        $("#edit-activity-modal").one("hidden.bs.modal",
                            function () {
                                form.reset.edit.activity();
                            });
                    });
                },
                evaluation: function (id) {
                    mApp.blockPage();
                    //select.weeks.initForUnitEdit("#EditEvaluation_Week", unitId, id, 2);
                    $.ajax({
                        url: `${location.pathname}/evaluaciones/${id}/get`.proto().parseURL()
                    }).done(function (result) {
                        var formElements = $("#edit-evaluation-form").get(0);
                        formElements["Evaluation_EvaluationId"].value = result.id;
                        formElements["Fields_Name"].value = result.name;
                        formElements["Fields_Percentage"].value = result.percentage;
                        //formElements["Fields_Retrievable"].checked = result.retrievable;
                        formElements["Fields_Description"].value = result.description;

                        $("#edit-evaluation-form").find(".select-evaluation-type").val(result.evaluationTypeId).trigger("change");

                        $("#edit-evaluation-form").find(".select2-units-2").val(result.unitId).trigger("change");
                        setTimeout(function () {
                            $("#edit-evaluation-form").find(".select2-week-2").val(result.weekNumber).trigger("change");
                            mApp.unblockPage();
                            $("#edit-evaluation-modal").modal("show");
                        }, 2000);
                        $("#edit-evaluation-modal").one("hidden.bs.modal",
                            function () {
                                form.reset.edit.evaluation();
                            });
                    });
                },
                resource: function (unitId, id) {
                    mApp.blockPage();
                    select.weeks.initForUnitEdit("#EditResource_Week", unitId, id, 3);
                    $.ajax({
                        url: `${location.pathname}/unidades/${unitId}/recursos/${id}/get`.proto().parseURL()
                    }).done(function (result) {
                        var formElements = $("#edit-resource-form").get(0);
                        formElements["EditResource_Id"].value = result.id;
                        formElements["EditResource_Name"].value = result.name;
                        formElements["EditResource_Week"].value = result.week;
                        formElements["EditResource_CourseUnitId"].value = result.unitId;

                        mApp.unblockPage();
                        $("#edit-resource-modal").modal("show");
                        $("#edit-resource-modal").one("hidden.bs.modal",
                            function () {
                                form.reset.edit.resource();
                            });
                    });
                }
            }
        },
        reset: {
            add: {
                unit: function () {
                    addUnitValidate.resetForm();
                    $("#add-unit-form select").prop("selectedIndex", 0).trigger("change");
                    $("#add_unit_msg").addClass("m--hide").hide();
                },
                activity: function () {
                    addActivityValidate.resetForm();
                    $("#add_activity_msg").addClass("m--hide").hide();
                },
                evaluation: function () {
                    addEvaluationValidate.resetForm();
                    $("#add-evaluation-modal").find(".select-evaluation-type").val(null).trigger("change");
                    $("#add-evaluation-form select").prop("selectedIndex", 0).trigger("change");
                    $("#add_evaluation_msg").addClass("m--hide").hide();
                },
                resource: function () {
                    addResourceValidate.resetForm();
                    $("#add_resource_msg").addClass("m--hide").hide();
                }
            },
            edit: {
                unit: function () {
                    editUnitValidate.resetForm();
                    $("#edit-unit-form select").prop("selectedIndex", 0).trigger("change");
                    $("#edit_unit_msg").addClass("m--hide").hide();
                },
                activity: function () {
                    editActivityValidate.resetForm();
                    $("#edit_activity_msg").addClass("m--hide").hide();
                },
                evaluation: function () {
                    editEvaluationValidate.resetForm();
                    $("#edit-evaluation-form select").prop("selectedIndex", 0).trigger("change");
                    $("#edit_evaluation_msg").addClass("m--hide").hide();
                },
                resource: function () {
                    editResourceValidate.resetForm();
                    $("#edit_resource_msg").addClass("m--hide").hide();
                }
            }
        },
        submit: {
            add: {
                unit: function (formElement) {
                    var formData = $(formElement).serialize();
                    $(formElement).find("input").prop("disabled", true);
                    $(formElement).find("select").prop("disabled", true);
                    $(formElement).find(".btn-submit").addLoader();
                    $.ajax({
                        url: `${location.pathname}/unidades/crear/post`.proto().parseURL(),
                        data: formData,
                        type: "POST"
                    }).always(function () {
                        $(formElement).find("input").prop("disabled", false);
                        $(formElement).find("select").prop("disabled", false);
                        $(formElement).find(".btn-submit").removeLoader();
                    })
                        .done(function () {
                            toastr.success(_app.constants.toastr.message.success.task,
                                _app.constants.toastr.title.success);
                            $("#add-unit-modal").modal("hide");
                            portlet.reload();
                            evaluationsDatatable.ajax.reload();
                        })
                        .fail(function (e) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            if (e.responseText != null) $("#add_unit_msg_txt").html(e.responseText);
                            else $("#add_unit_msg_txt").html(_app.constants.ajax.message.error);
                            $("#add_unit_msg").removeClass("m--hide").show();
                        });
                },
                activity: function (formElement) {
                    var formData = $(formElement).serialize();
                    var unitId = $("#AddActivity_CourseUnitId").val();
                    $(formElement).find("input").prop("disabled", true);
                    $(formElement).find("select").prop("disabled", true);
                    $(formElement).find(".btn-submit").addLoader();
                    $.ajax({
                        url: `${location.pathname}/unidades/${unitId}/actividades/crear/post`.proto().parseURL(),
                        data: formData,
                        type: "POST"
                    }).always(function () {
                        $(formElement).find("input").prop("disabled", false);
                        $(formElement).find("select").prop("disabled", false);
                        $(formElement).find(".btn-submit").removeLoader();
                    })
                        .done(function () {
                            toastr.success(_app.constants.toastr.message.success.task,
                                _app.constants.toastr.title.success);
                            $("#add-activity-modal").modal("hide");
                            portlet.reload();
                        })
                        .fail(function (e) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            if (e.responseText != null) $("#add_activity_msg_txt").html(e.responseText);
                            else $("#add_activity_msg_txt").html(_app.constants.ajax.message.error);
                            $("#add_activity_msg").removeClass("m--hide").show();
                        });
                },
                evaluation: function (formElement) {
                    var formData = $(formElement).serialize();
                    //var unitId = $("#AddEvaluation_CourseUnitId").val();
                    $(formElement).find("input").prop("disabled", true);
                    $(formElement).find("select").prop("disabled", true);
                    $(formElement).find(".btn-submit").addLoader();
                    $.ajax({
                        url: `${location.pathname}/evaluaciones/crear/post`.proto().parseURL(),
                        data: formData,
                        type: "POST"
                    }).always(function () {
                        $(formElement).find("input").prop("disabled", false);
                        $(formElement).find("select").prop("disabled", false);
                        $(formElement).find(".btn-submit").removeLoader();
                    })
                        .done(function () {
                            toastr.success(_app.constants.toastr.message.success.task,
                                _app.constants.toastr.title.success);
                            $("#add-evaluation-modal").modal("hide");
                            //portlet.reload();
                            evaluationsDatatable.ajax.reload();
                        })
                        .fail(function (e) {
                            console.log(e);
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            if (e.responseText != null) $("#add_evaluation_msg_txt").html(e.responseText);
                            else $("#add_evaluation_msg_txt").html(_app.constants.ajax.message.error);
                            $("#add_form_evs_msg").removeClass("m--hide").show();
                        });
                },
                resource: function (formElement) {
                    var formData = $(formElement).serialize();
                    //var unitId = $("#AddResource_CourseUnitId").val();
                    $(formElement).find("input").prop("disabled", true);
                    $(formElement).find("select").prop("disabled", true);
                    $(formElement).find(".btn-submit").addLoader();
                    $.ajax({
                        url: `${location.pathname}/recursos/crear/post`.proto().parseURL(),
                        data: formData,
                        type: "POST"
                    }).always(function () {
                        $(formElement).find("input").prop("disabled", false);
                        $(formElement).find("select").prop("disabled", false);
                        $(formElement).find(".btn-submit").removeLoader();
                    })
                        .done(function () {
                            toastr.success(_app.constants.toastr.message.success.task,
                                _app.constants.toastr.title.success);
                            $("#add-resource-modal").modal("hide");
                            portlet.reload();
                        })
                        .fail(function (e) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            if (e.responseText != null) $("#add_resource_msg_txt").html(e.responseText);
                            else $("#add_resource_msg_txt").html(_app.constants.ajax.message.error);
                            $("#add_resource_msg").removeClass("m--hide").show();
                        });
                }
            },
            edit: {
                unit: function (formElement) {
                    var formData = $(formElement).serialize();
                    $(formElement).find("input").prop("disabled", true);
                    $(formElement).find("select").prop("disabled", true);
                    $(formElement).find(".btn-submit").addLoader();
                    $.ajax({
                        url: `${location.pathname}/unidades/editar/post`.proto().parseURL(),
                        data: formData,
                        type: "POST"
                    }).always(function () {
                        $(formElement).find("input").prop("disabled", false);
                        $(formElement).find("select").prop("disabled", false);
                        $(formElement).find(".btn-submit").removeLoader();
                    }).done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        $("#edit-unit-modal").modal("hide");
                        portlet.reload();
                        evaluationsDatatable.ajax.reload();
                    }).fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#edit_unit_msg_txt").html(e.responseText);
                        else $("#edit_unit_msg_txt").html(_app.constants.ajax.message.error);
                        $("#edit_unit_msg").removeClass("m--hide").show();
                    });
                },
                activity: function (formElement) {
                    var formData = $(formElement).serialize();
                    var unitId = $("#EditActivity_CourseUnitId").val();
                    $(formElement).find("input").prop("disabled", true);
                    $(formElement).find("select").prop("disabled", true);
                    $(formElement).find(".btn-submit").addLoader();
                    $.ajax({
                        url: `${location.pathname}/unidades/${unitId}/actividades/editar/post`.proto().parseURL(),
                        data: formData,
                        type: "POST"
                    }).always(function () {
                        $(formElement).find("input").prop("disabled", false);
                        $(formElement).find("select").prop("disabled", false);
                        $(formElement).find(".btn-submit").removeLoader();
                    })
                        .done(function () {
                            toastr.success(_app.constants.toastr.message.success.task,
                                _app.constants.toastr.title.success);
                            $("#edit-activity-modal").modal("hide");
                            portlet.reload();
                        })
                        .fail(function (e) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            if (e.responseText != null) $("#edit_activity_msg_txt").html(e.responseText);
                            else $("#edit_activity_msg_txt").html(_app.constants.ajax.message.error);
                            $("#edit_activity_msg").removeClass("m--hide").show();
                        });
                },
                evaluation: function (formElement) {
                    var formData = $(formElement).serialize();
                    //var unitId = $("#EditEvaluation_CourseUnitId").val();
                    $(formElement).find("input").prop("disabled", true);
                    $(formElement).find("select").prop("disabled", true);
                    $(formElement).find(".btn-submit").addLoader();
                    $.ajax({
                        url: `${location.pathname}/evaluaciones/editar/post`.proto().parseURL(),
                        data: formData,
                        type: "POST"
                    }).always(function () {
                        $(formElement).find("input").prop("disabled", false);
                        $(formElement).find("select").prop("disabled", false);
                        $(formElement).find(".btn-submit").removeLoader();
                    })
                        .done(function () {
                            toastr.success(_app.constants.toastr.message.success.task,
                                _app.constants.toastr.title.success);
                            $("#edit-evaluation-modal").modal("hide");
                            evaluationsDatatable.ajax.reload();
                        })
                        .fail(function (e) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            if (e.responseText != null) $("#edit_evaluation_msg_txt").html(e.responseText);
                            else $("#edit_evaluation_msg_txt").html(_app.constants.ajax.message.error);
                            $("#edit_evaluation_msg").removeClass("m--hide").show();
                        });
                },
                resource: function (formElement) {
                    var formData = $(formElement).serialize();
                    var unitId = $("#EditResource_CourseUnitId").val();
                    $(formElement).find("input").prop("disabled", true);
                    $(formElement).find("select").prop("disabled", true);
                    $(formElement).find(".btn-submit").addLoader();
                    $.ajax({
                        url: `${location.pathname}/recursos/editar/post`.proto().parseURL(),
                        data: formData,
                        type: "POST"
                    }).always(function () {
                        $(formElement).find("input").prop("disabled", false);
                        $(formElement).find("select").prop("disabled", false);
                        $(formElement).find(".btn-submit").removeLoader();
                    })
                        .done(function () {
                            toastr.success(_app.constants.toastr.message.success.task,
                                _app.constants.toastr.title.success);
                            $("#edit-resource-modal").modal("hide");
                            portlet.reload();
                        })
                        .fail(function (e) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            if (e.responseText != null) $("#edit_resource_msg_txt").html(e.responseText);
                            else $("#edit_resource_msg_txt").html(_app.constants.ajax.message.error);
                            $("#edit_resource_msg").removeClass("m--hide").show();
                        });
                }
            }
        }
    }

    datatable = {
        evaluations: {
            options: {
                ajax: {
                    url: `${location.pathname}/evaluaciones/get`.proto().parseURL(),
                    type: "GET"
                },
                columns: [
                    {
                        data: "group.id",
                        title: "Evaluación",
                        orderable: false
                    },
                    {
                        data: "name",
                        title: "Evaluación",
                        orderable: false
                    },
                    {
                        data: "week",
                        title: "Semana",
                        orderable: false
                    },
                    {
                        data: "percentage",
                        title: "Peso",
                        orderable: false
                    },

                    {
                        data: null,
                        title: "Gestión",
                        orderable: false,
                        render: function (row) {
                            if (isCoordinator) {
                                return `<button data-id='${row.id}' class='btn btn-info btn-sm m-btn m-btn--icon btn-edit-evaluation'><span><i class='la la-edit'></i><span>Editar</span></span></button> ` +
                                    `<button data-id='${row.id}' class='btn btn-danger btn-sm m-btn m-btn--icon m-btn--icon-only btn-delete-evaluation'><i class='la la-trash'></i></button>`;
                            }

                            return "-";
                        }
                    }
                ],
                rowGroup: {
                    dataSrc: "group.name"
                },
                columnDefs: [
                    {
                        visible: false,
                        targets: 0
                    }
                ],
            },
            init: function () {
                evaluationsDatatable = $("#m-evaluations-datatable").DataTable(this.options);
                this.initEvents();
            },
            initEvents: function () {

                evaluationsDatatable.on("click",
                    ".btn-edit-evaluation",
                    function () {
                        var id = $(this).data("id");
                        form.load.edit.evaluation(id);
                    });

                $("#section_evaluation_datatable").on("click",
                    ".btn-edit-evaluation",
                    function () {
                        var data = $(this).data("object").proto().decode();
                        console.log(data);
                    });

                evaluationsDatatable.on("click",
                    ".btn-delete-evaluation",
                    function () {
                        var unitId = $(this).data("unitid");
                        var id = $(this).data("id");
                        swal({
                            title: "¿Está seguro?",
                            text: "La evaluación será eliminada",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Si, removerlo",
                            cancelButtonText: "Cancelar",
                            showLoaderOnConfirm: true,
                            allowOutsideClick: () => !swal.isLoading(),
                            preConfirm: () => {
                                return new Promise((resolve) => {
                                    $.ajax({
                                        url: `${location.pathname}/unidades/${id}/evaluaciones/eliminar/post`
                                            .proto().parseURL(),
                                        type: "POST",
                                        data: {
                                            id: id
                                        },
                                        success: function (result) {
                                            evaluationsDatatable.ajax.reload();
                                            swal({
                                                type: "success",
                                                title: "Completado",
                                                text: "La evaluación ha sido eliminada con éxito",
                                                confirmButtonText: "Excelente"
                                            });
                                        },
                                        error: function (errormessage) {
                                            swal({
                                                type: "error",
                                                title: "Error",
                                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                                confirmButtonText: "Entendido",
                                                text: errormessage.responseText
                                            });
                                        }
                                    });
                                });
                            }
                        });
                    });
            }
        },
        section_evaluation: {
            object: null,
            options: {
                ajax: {
                    url: `${location.pathname}/evaluaciones-por-seccion/get-datatable`,
                    type: "GET",
                    data: function (data) {
                        data.sectionId = $(".select2-sections-teacher").val();
                    }
                },
                columns: [
                    {
                        data: "group.id",
                        title: "Evaluación",
                        orderable: false
                    },
                    {
                        data: "name",
                        title: "Evaluación",
                        orderable: false
                    },
                    {
                        data: "week",
                        title: "Semana",
                        orderable: false
                    },
                    {
                        data: "percentage",
                        title: "Peso",
                        orderable: false,
                        render: function (data) {
                            var number = parseFloat(data);
                            var tpm = "";
                            if (isNaN(number)) {
                                return data;
                            } else {
                                return `${data}%`;
                            }
                            return tpm;
                        }
                    },
                    {
                        data: null,
                        title: "Gestión",
                        orderable: false,
                        render: function (row) {
                            return `<button data-object="${row.proto().encode()}" data-id='${row.id}' class='btn btn-info btn-sm m-btn m-btn--icon btn-edit-section-evaluation'><span><i class='la la-edit'></i><span>Editar</span></span></button>`;
                        }
                    }
                ],
                rowGroup: {
                    dataSrc: "group.name"
                },
                columnDefs: [
                    {
                        visible: false,
                        targets: 0
                    }
                ]
            },
            reload: function () {
                if (datatable.section_evaluation.object == null) {
                    datatable.section_evaluation.object = $("#section_evaluation_datatable").DataTable(datatable.section_evaluation.options);
                } else {
                    datatable.section_evaluation.object.ajax.reload();
                }
            }
        }
    };

    var select = {
        init: function () {
            this.weeks.initAll();
            this.sections.init();
        },
        weeks: {
            initAll: function () {
                $.ajax({
                    url: `/periodos/${$("#TermId").val()}/semanas/get`.proto().parseURL()
                }).done(function (result) {
                    $(".select2-weeks").each(function (index, e) {
                        $(e).select2({
                            data: result.items,
                            placeholder: "Seleccione una semana",
                            dropdownParent: $(e).closest(".modal-body")
                        });
                    });
                });

                $(".select2-week-2").select2({
                    //data: null,
                    placeholder: "Seleccione una semana",
                    dropdownParent: $(".select2-week-2").closest(".modal-body")
                });


                var byUnits = $("#add-evaluation-modal").find(".select2-units-2");
                if (!byUnits.length) {
                    var termId = $("#TermId").val();
                    $.ajax({
                        url: `/periodos/${termId}/semanas/get`
                    })
                        .done(function (result) {
                            var selects = $(".select-week-withoutunits");
                            $.each(selects, function (i, v) {
                                $(v).empty();
                                $(v).select2({
                                    data: result.items,
                                    placeholder: "Seleccione una semana",
                                    dropdownParent: $(v).closest(".modal-body")
                                });
                            });

                        });
                }


                $.ajax({
                    url: `/unidades/curso/${$("#CourseId").val()}/periodo/${$("#TermId").val()}/get`.proto().parseURL()
                }).done(function (result) {
                    if (result) {
                        result.items.unshift({ id: "", text: "Seleccionar unidad" });
                    }

                    $(".select2-units-2").each(function (index, e) {
                        $(e).select2({
                            data: result.items,
                            placeholder: "Seleccione una unidad",
                            dropdownParent: $(e).closest(".modal-body")
                        });

                        $(e).change(function () {
                            var unitValue = $(this).val();
                            var tinyform = $(this).closest("form");
                            var weeksSelect = $(tinyform).find(".select2-week-2");

                            if (unitValue !== null && unitValue !== undefined && unitValue !== "") {

                                $.ajax({
                                    url: `/unidades/${unitValue}/semanas/get`
                                })
                                    .done(function (result2) {

                                        if (result2) {
                                            result2.items.unshift({ id: "", text: "Seleccionar unidad" });
                                        }

                                        if ($(weeksSelect).hasClass("select2-hidden-accessible")) {
                                            $(weeksSelect).select2("destroy");
                                        }

                                        $(weeksSelect).select2({
                                            data: result2.items,
                                            placeholder: "Seleccione una semana",
                                            dropdownParent: $(e).closest(".modal-body")
                                        });
                                    });
                            }

                        });
                    });
                });
            },
            initForUnit: function (id, unitId) {
                $(id).empty();
                $(id).select2({
                    placeholder: "Semana"
                });
                $(id).prop("disabled", true);
                $.ajax({
                    url: `/unidades/${unitId}/semanas/get`.proto().parseURL()
                }).done(function (result) {
                    $(id).select2({
                        data: result.items,
                        dropdownParent: $(id).closest(".modal-body")
                    });
                    if (result.items) {
                        $(id).prop("disabled", false);
                    }
                });
            },
            initForUnitEdit: function (id, unitId, activityId, type) {
                $(id).empty();
                $(id).select2({
                    placeholder: "Semana"
                });
                $(id).prop("disabled", true);
                $.ajax({
                    url: `/unidades/${unitId}/semanas/get?aid=${activityId}&type=${type}`.proto().parseURL()
                }).done(function (result) {
                    $(id).select2({
                        data: result.items,
                        dropdownParent: $(id).closest(".modal-body")
                    });
                    if (result.items) {
                        $(id).prop("disabled", false);
                    }
                    if (result.selected) {
                        $(id).val(result.selected).trigger("change");
                    }
                });
            }
        },
        sections: {
            init: function () {
                var courseId = $("#CourseId").val();
                var termId = $("#TermId").val();

                $.ajax({
                    url: `/secciones-por-curso/${courseId}/periodo/${termId}`,
                    type: "GET"
                })
                    .done(function (e) {

                        $(".select2-sections-teacher").on("change", function () {
                            datatable.section_evaluation.reload();
                        })

                        $(".select2-sections-teacher").select2({
                            data: e,
                            placholder: "Seleccionar sección"
                        }).trigger("change");
                    })
            }
        }
    }

    var validate = {
        init: function () {
            addUnitValidate = $("#add-unit-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit.add.unit(formElement);
                }
            });

            editUnitValidate = $("#edit-unit-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit.edit.unit(formElement);
                }
            });

            addActivityValidate = $("#add-activity-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit.add.activity(formElement);
                }
            });

            editActivityValidate = $("#edit-activity-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit.edit.activity(formElement);
                }
            });

            addEvaluationValidate = $("#add-evaluation-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit.add.evaluation(formElement);
                }
            });

            editEvaluationValidate = $("#edit-evaluation-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit.edit.evaluation(formElement);
                }
            });

            addResourceValidate = $("#add-resource-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit.add.resource(formElement);
                }
            });

            editResourceValidate = $("#edit-resource-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit.edit.resource(formElement);
                }
            });
        }
    }

    var modal = {
        section_evaluation: {
            object: $("#modal_section_evaluation"),
            form: {
                object: $("#form_section_evaluation").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        var formData = new FormData(formElement);
                        modal.section_evaluation.object.find(":input").attr("disabled", true);

                        $.ajax({
                            url: "/docente/cursos/evaluaciones-por-seccion/editar",
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false,
                        })
                            .done(function (e) {
                                modal.section_evaluation.object.modal("hide");
                                datatable.section_evaluation.reload();
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Evaluación editada con éxito.",
                                    confirmButtonText: "Excelente"
                                });
                            })
                            .fail(function (e) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                });
                            })
                            .always(function () {
                                modal.section_evaluation.object.find(":input").attr("disabled", false);
                            });

                    }
                })
            },
            edit: function () {
                $("#section_evaluation_datatable").on("click", ".btn-edit-section-evaluation", function () {
                    var data = $(this).data("object").proto().decode();

                    modal.section_evaluation.object.find("[name='EvaluationId']").val(data.id);
                    modal.section_evaluation.object.find("[name='SectionId']").val(data.sectionId);
                    modal.section_evaluation.object.find(".section_evaluation_name").text(`${data.unitName}-${data.name}`);
                    console.log(data.percentage);
                    modal.section_evaluation.object.find("[name='Percentage']").val(data.percentage);

                    modal.section_evaluation.object.modal("show");

                })
            },
            init: function () {
                this.edit();
            }
        },
        init: function () {
            modal.section_evaluation.init();
        }
    }

    return {
        init: function () {
            datatable.evaluations.init();
            portlet.init();
            validate.init();
            modal.init();
            events.init();
            select.init();
        },
        EvaluationForm: {
            Create: {
                begin: function () {
                    create.begin();
                },
                complete: function () {
                    create.complete();
                },
                success: function (e) {
                    create.success(e);
                },
                failure: function (e) {
                    create.failure(e);
                }
            },
            Edit: {
                begin: function () {
                    edit.begin();
                },
                complete: function () {
                    edit.complete();
                },
                success: function (e) {
                    edit.success(e);
                },
                failure: function (e) {
                    edit.failure(e);
                }
            }
        }
    };
}();

$(function () {
    Sylabus.init();
});