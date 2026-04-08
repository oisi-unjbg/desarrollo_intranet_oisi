var index = function () {

    var CourseSyllabusId = $("#CourseSyllabusId").val();
    var SyllabusTeacherRequestId = $("#SyllabusTeacherRequest_Id").val();

    var wizard = {
        object: null,
        load: function () {
            this.object = new mWizard('m_wizard', {
                startStep: 1
            });
        },
        events: {
            onChange: function () {
                $(".m-wizard__step-number").on("click", function () {
                    var step = $(this).data("step");
                    wizard.object.goTo(step);
                });
            },
            init: function () {
                this.onChange();
            }
        },
        init: function () {
            this.events.init();
            this.load();
        }
    };

    var form = {
        object: $("#main_form"),
        steps: {
            1: {
                object: $("#m_form_syllabus_1"),
                select: {
                    area: {
                        object: $("#GeneralInformation_AreaId"),
                        objectData: $("#GeneralInformation_AreaId_Data"),
                        load: function () {
                            $.ajax({
                                url: "/areas-para-silabo/get"
                            })
                                .done(function (e) {
                                    e.items.unshift({ id: 0, text: "Seleccionar Area", selected: true, disabled: true });
                                    form.steps[1].select.area.object.select2({
                                        placeholder: "Seleccionar area",
                                        data: e.items,
                                        allowClear: true,
                                        minimumResultsForSearch: -1
                                    });
                                    var currentAreaId = form.steps[1].select.area.objectData.val();
                                    form.steps[1].select.area.object.val(currentAreaId).trigger("change");
                                })
                        },
                        hasChanges: function () {
                            if (this.object.val() != null) {
                                if (this.object.val() != this.objectData.val())
                                    return true;
                            }
                            return false;
                        },
                        init: function () {
                            this.load();
                        }
                    },
                    init: function () {
                        this.area.init();
                    }
                },
                input: {
                    features: {
                        object: $("#GeneralInformation_Features"),
                        objectData: $("#GeneralInformation_Features_Data"),
                        hasChanges: function () {
                            if (this.object.val() != this.objectData.val())
                                return true;
                            return false;
                        }
                    },
                    teacher: {
                        quantity: parseInt($("#teacherQuantity").val()),
                        name: {
                            objects: {},
                            objectsData: {},
                            init: function () {
                                for (var i = 0; i < form.steps[1].input.teacher.quantity; i++) {
                                    this.objects[i] = $(`#GeneralInformation_Teachers_${i}__Name`);
                                    this.objectsData[i] = $(`#GeneralInformation_Teacher_Name_${i}_Data`);
                                }
                            },
                            hasChanges: function () {
                                for (var i = 0; i < form.steps[1].input.teacher.quantity; i++) {
                                    if (this.objects[i].val() != this.objectsData[i].val())
                                        return true;
                                }
                                return false;
                            }
                        },
                        condition: {
                            objects: {},
                            objectsData: {},
                            init: function () {
                                for (var i = 0; i < form.steps[1].input.teacher.quantity; i++) {
                                    this.objects[i] = $(`#GeneralInformation_Teachers_${i}__TeacherCondition`);
                                    this.objectsData[i] = $(`#GeneralInformation_Teacher_TeacherCondition_${i}_Data`);
                                }
                            },
                            hasChanges: function () {
                                for (var i = 0; i < form.steps[1].input.teacher.quantity; i++) {
                                    if (this.objects[i].val() != this.objectsData[i].val())
                                        return true;
                                }
                                return false;
                            }
                        },
                        speciality: {
                            objects: {},
                            objectsData: {},
                            init: function () {
                                for (var i = 0; i < form.steps[1].input.teacher.quantity; i++) {
                                    this.objects[i] = $(`#GeneralInformation_Teachers_${i}__TeacherSpeciality`);
                                    this.objectsData[i] = $(`#GeneralInformation_Teacher_TeacherSpeciality_${i}_Data`);
                                }
                            },
                            hasChanges: function () {
                                for (var i = 0; i < form.steps[1].input.teacher.quantity; i++) {
                                    if (this.objects[i].val() != this.objectsData[i].val())
                                        return true;
                                }
                                return false;
                            }
                        },
                        hasChanges: function () {
                            if (this.name.hasChanges() ||
                                this.condition.hasChanges() ||
                                this.speciality.hasChanges()
                            )
                                return true;

                            return false;
                        },
                        init: function () {
                            this.name.init();
                            this.speciality.init();
                            this.condition.init();
                        }
                    },
                    learningEnvironment: {
                        object: $("#GeneralInformation_LearningEnvironment"),
                        objectData: $("#GeneralInformation_LearningEnvironment_Data"),
                        hasChanges: function () {
                            if (this.object.val() != this.objectData.val())
                                return true;

                            return false;
                        }
                    },
                    virtualHours: {
                        object: $("#GeneralInformation_VirtualHours"),
                        objectData: $("#GeneralInformation_VirtualHours_Data"),
                        hasChanges: function () {
                            if (this.object.val() != this.objectData.val())
                                return true;

                            return false;
                        }
                    },
                    hasChanges: function () {
                        if (this.features.hasChanges() ||
                            this.teacher.hasChanges() ||
                            this.learningEnvironment.hasChanges() ||
                            this.virtualHours.hasChanges())
                            return true;

                        return false;
                    },
                    events: {
                        init: function () {
                            form.steps[1].object.on("click", ".label-toedit", function () {
                                var $label = $(this);
                                var $div = $label.parent().find(".temp_div");
                                var $input = $div.find("input");
                                $label.addClass("d-none");
                                $div.removeClass("d-none");
                                $input.focus();
                            })
                        }
                    },
                    init: function () {
                        this.events.init();
                        this.teacher.init();
                    }
                },
                init: function () {
                    this.select.init();
                    this.input.init();
                }
            },
            2: {
                object: $("#m_form_syllabus_2"),
                summernote: {
                    summary: {
                        object: null,
                        objectData: $("#Summary_Data"),
                        hasChanges: function () {
                            if (this.objectData.val() !== summernote.events.getValue(this.object))
                                return true;

                            return false;
                        },
                        init: function () {
                            this.object = $("#Summary").summernote(summernote.defaultOptions);
                            summernote.events.setValue(this.object, this.objectData.val());
                        }
                    },
                    init: function () {
                        this.summary.init();
                    }
                },
                init: function () {
                    this.summernote.init();
                }
            },
            3: {
                object: $("#m_form_syllabus_3"),
                summernote: {
                    graduateProfile: {
                        object: null,
                        objectData: $("#GraduateProfile_Data"),
                        hasChanges: function () {
                            if (this.objectData.val() !== summernote.events.getValue(this.object))
                                return true;

                            return false;
                        },
                        init: function () {
                            this.object = $("#GraduateProfile").summernote(summernote.defaultOptions);
                            summernote.events.setValue(this.object, this.objectData.val());
                        }
                    },
                    init: function () {
                        this.graduateProfile.init();
                    }
                },
                init: function () {
                    this.summernote.init();
                }
            },
            4: {
                object: $("#m_form_syllabus_4"),
                summernote: {
                    learningAchievement: {
                        object: null,
                        objectData: $("#LearningAchievement_Data"),
                        hasChanges: function () {
                            if (this.objectData.val() !== summernote.events.getValue(this.object))
                                return true;

                            return false;
                        },
                        init: function () {
                            var customOptions = {
                                height: summernote.defaultOptions.height,
                                toolbar: summernote.defaultOptions.toolbar,
                                callbacks : {
                                    onChange: function (contents) {
                                        $(".LearningAchievement_ReadOnly").html(contents);
                                    }
                                }
                            };

                            this.object = $("#LearningAchievement").summernote(customOptions);
                            summernote.events.setValue(this.object, this.objectData.val());
                        }
                    },
                    init: function () {
                        this.learningAchievement.init();
                    }
                },
                init: function () {
                    this.summernote.init();
                }
            },
            5: {
                object: $("#m_form_syllabus_5"),
                events: {
                    onEdit: function () {
                        form.steps[5].object.on("click", ".btn-edit-courseunit", function () {
                            var id = $(this).data("id");
                            var name = $(this).data("name");
                            form.steps[5].modal.edit.object.find(".modal-title").text(name);
                            form.steps[5].modal.edit.object.find("[name='Id']").val(id);
                            form.steps[5].modal.edit.events.show(id);
                        });
                    },
                    onChangeCourseComponent: function () {
                        $("#change_course_components").on("click", function () {
                            var courseId = $("#CourseId").val();
                            var termId = $("#TermId").val();
                            var courseComponentId = $("#course_components_select").val();

                            swal({
                                title: "¿Está seguro de cambiar el número de unidades?",
                                text: "La página se actualizará.",
                                type: "warning",
                                showCancelButton: true,
                                confirmButtonText: "Sí, confirmar",
                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                cancelButtonText: "Cancelar",
                                showLoaderOnConfirm: true,
                                allowOutsideClick: () => !swal.isLoading(),
                                preConfirm: () => {
                                    return new Promise((resolve) => {
                                        $.ajax({
                                            url: `/admin/curso-silabo/curso/${courseId}/periodo/${termId}/cambiar-cantidad-unidades?courseComponentId=${courseComponentId}`,
                                            type: "POST"
                                        })
                                            .done(function (e) {
                                                window.location.reload();
                                            })
                                            .fail(function (e) {
                                                swal({
                                                    type: "error",
                                                    title: "Error",
                                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                                    confirmButtonText: "Entendido",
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
                        this.onChangeCourseComponent();
                    }
                },
                modal: {
                    edit: {
                        object: $("#edit_course_unit_modal"),
                        formObject: $("#edit_course_unit_form"),
                        validate: function () {
                            form.steps[5].modal.edit.formObject.validate({
                                submitHandler: function (formElement, e) {
                                    e.preventDefault();
                                    var $btn = form.steps[5].modal.edit.object.find("button[type='submit']");
                                    $btn.addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                                    var formData = new FormData(formElement);

                                    $.ajax({
                                        url: "/admin/curso-silabo/curso/0/periodo/0/plan/0/silabo/unidad/actualizar",
                                        type: "POST",
                                        data: formData,
                                        contentType: false,
                                        processData: false
                                    })
                                        .done(function (data) {
                                            form.steps[5].modal.edit.object.modal("hide");
                                            form.steps[5].modal.edit.events.setData(data);
                                            swal({
                                                type: "success",
                                                title: "Completado",
                                                text: "Unidad actualizada satisfactoriamente.",
                                                confirmButtonText: "Aceptar"
                                            }).then(function () {
                                                if (data.needUpdated) {
                                                    window.location.reload();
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
                                            $btn.removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                                        });
                                }
                            });
                        },
                        events: {
                            show: function (id) {
                                this.getData(id);
                                form.steps[5].modal.edit.object.modal("show");
                            },
                            getData: function (id) {
                                form.steps[5].modal.edit.object.find(":input").attr("disabled", true);
                                $.ajax({
                                    url: "/admin/curso-silabo/curso/0/periodo/0/plan/0/silabo/unidad/get?id=" + id,
                                    type: "GET"
                                })
                                    .done(function (e) {
                                        form.steps[5].modal.edit.object.find("[name='LearningAchievements']").val(e.learningAchievements);
                                        form.steps[5].modal.edit.object.find("[name='GradeEntryDate']").val(e.gradeEntryDate);
                                        form.steps[5].modal.edit.object.find("[name='PerformanceCriterion']").val(e.performanceCriterion);
                                        form.steps[5].modal.edit.object.find("[name='EssentialKnowledge']").val(e.essentialKnowledge);
                                        form.steps[5].modal.edit.object.find("[name='Weighing']").val(e.weighing);
                                        form.steps[5].modal.edit.object.find("[name='WeekNumberStart']").val(e.weekNumberStart).trigger("change");
                                        form.steps[5].modal.edit.object.find("[name='WeekNumberEnd']").val(e.weekNumberEnd).trigger("change");
                                        form.steps[5].modal.edit.object.find(":input").attr("disabled", false);
                                    })
                                    .fail(function (e) {
                                        toastr.error("Error al obtener la unidad", "Error!");
                                    });
                            },
                            setData: function (data) {
                                var $obj = $(`#${data.id}`);
                                $obj.find("[name='LearningAchievements']").text(data.learningAchievements);
                                $obj.find("[name='GradeEntryDate']").text(data.gradeEntryDateFormatted);
                                $obj.find("[name='PerformanceCriterion']").text(data.performanceCriterion);
                                $obj.find("[name='EssentialKnowledge']").text(data.essentialKnowledge);
                                $obj.find("[name='Weighing']").text(`${data.weighing}%`);
                                $obj.find("[name='VirtualHours']").text(data.virtualHours);

                                var $obj2 = $(`#${data.id}_v2`);
                                $obj2.find("[name='LearningAchievements']").text(data.learningAchievements);
                            }
                        },
                        init: function () {
                            this.validate();
                        }
                    },
                    init: function () {
                        this.edit.init();
                    }
                },
                summernote: {
                    totalWeeks: $("#TotalWeeks").val(),
                    weeks: {
                        objects: {},
                        hasChanges: function () {
                            for (var i = 1; i <= form.steps[5].summernote.totalWeeks; i++) {
                                var objCriterionData = $(`#CourseSyllabusWeek_PerformanceCriterion_${i}_Data`);
                                var objKnowledgeData = $(`#CourseSyllabusWeek_EssentialKnowledge_${i}_Data`);

                                if (objCriterionData.length && objKnowledgeData.length) {
                                    if (objCriterionData.val() !== summernote.events.getValue(this.objects[i].criterion))
                                        return true;

                                    if (objKnowledgeData.val() !== summernote.events.getValue(this.objects[i].knowledge))
                                        return true;
                                }

                            }

                            return false;
                        },
                        init: function () {
                            for (var i = 1; i <= form.steps[5].summernote.totalWeeks; i++) {
                                var objCriterion = $(`#CourseSyllabusWeek_PerformanceCriterion_${i}`);
                                var objKnowledge = $(`#CourseSyllabusWeek_EssentialKnowledge_${i}`);

                                if (objCriterion.length && objKnowledge.length) {
                                    this.objects[i] = {
                                        criterion: objCriterion.summernote(summernote.defaultOptions),
                                        knowledge: objKnowledge.summernote(summernote.defaultOptions)
                                    };

                                    summernote.events.setValue(this.objects[i].criterion, $(`#CourseSyllabusWeek_PerformanceCriterion_${i}_Data`).val());
                                    summernote.events.setValue(this.objects[i].knowledge, $(`#CourseSyllabusWeek_EssentialKnowledge_${i}_Data`).val());
                                }
                            }
                        }
                    },
                    init: function () {
                        this.weeks.init();
                    }
                },
                select: {
                    courseComponents: {
                        load: function () {
                            $.ajax({
                                url: "/componentes-por-curso",
                                type: "GET"
                            })
                                .done(function (e) {
                                    $("#course_components_select").select2({
                                        placeholder: "Seleccionar componente",
                                        data: e
                                    });

                                    $("#course_components_select").val($("#CourseComponentId").val()).trigger("change");
                                })
                        },
                        init: function () {
                            this.load();
                        }
                    },
                    weeks: {
                        load: function () {
                            var termId = $("#TermId").val();
                            $.ajax({
                                url: `/periodos/${termId}/semanas/get`,
                                type: "GET"
                            })
                                .done(function (e) {
                                    form.steps[5].modal.edit.object.find("[name='WeekNumberStart']").select2({
                                        placeholdder: "Seleccionar semana",
                                        data: e.items
                                    });

                                    form.steps[5].modal.edit.object.find("[name='WeekNumberEnd']").select2({
                                        placeholdder: "Seleccionar semana",
                                        data: e.items
                                    });
                                });
                        },
                        init: function () {
                            this.load();
                        }
                    },
                    init: function () {
                        this.courseComponents.init();
                        this.weeks.init()
                    }
                },
                init: function () {
                    this.events.init();
                    this.modal.init();
                    this.summernote.init();
                    this.select.init();
                }
            },
            6: {
                object: $("#m_form_syllabus_6"),
                summernote: {
                    teaching: {
                        object: null,
                        objectData: $("#MethodologicalStrategiesTeaching_Data"),
                        hasChanges: function () {
                            if (this.objectData.val() !== summernote.events.getValue(this.object))
                                return true;

                            return false;
                        },
                        init: function () {
                            this.object = $("#MethodologicalStrategiesTeaching").summernote(summernote.defaultOptions);
                            summernote.events.setValue(this.object, this.objectData.val());
                        }
                    },
                    learning: {
                        object: null,
                        objectData: $("#MethodologicalStrategiesLearning_Data"),
                        hasChanges: function () {
                            if (this.objectData.val() !== summernote.events.getValue(this.object))
                                return true;

                            return false;
                        },
                        init: function () {
                            this.object = $("#MethodologicalStrategiesLearning").summernote(summernote.defaultOptions);
                            summernote.events.setValue(this.object, this.objectData.val());
                        }
                    },
                    research: {
                        object: null,
                        objectData: $("#MethodologicalStrategiesResearch_Data"),
                        hasChanges: function () {
                            if (this.objectData.val() !== summernote.events.getValue(this.object))
                                return true;

                            return false;
                        },
                        init: function () {
                            this.object = $("#MethodologicalStrategiesResearch").summernote(summernote.defaultOptions);
                            summernote.events.setValue(this.object, this.objectData.val());
                        }
                    },
                    socialResponsability: {
                        object: null,
                        objectData: $("#MethodologicalStrategiesSocialResponsability_Data"),
                        hasChanges: function () {
                            if (this.objectData.val() !== summernote.events.getValue(this.object))
                                return true;

                            return false;
                        },
                        init: function () {
                            this.object = $("#MethodologicalStrategiesSocialResponsability").summernote(summernote.defaultOptions);
                            summernote.events.setValue(this.object, this.objectData.val());
                        }
                    },
                    virutalTeaching: {
                        object: null,
                        objectData: $("#MethodologicalStrategiesVirtualTeaching_Data"),
                        hasChanges: function () {
                            if (this.objectData.val() !== summernote.events.getValue(this.object))
                                return true;

                            return false;
                        },
                        init: function () {
                            this.object = $("#MethodologicalStrategiesVirtualTeaching").summernote(summernote.defaultOptions);
                            summernote.events.setValue(this.object, this.objectData.val());
                        }
                    },
                    init: function () {
                        this.teaching.init();
                        this.learning.init();
                        this.research.init();
                        this.socialResponsability.init();
                        this.virutalTeaching.init();
                    }
                },
                init: function () {
                    this.summernote.init();
                }
            },
            7: {
                object: $("#m_form_syllabus_7"),
                summernote: {
                    didacticMaterials: {
                        object: null,
                        objectData: $("#DidacticMaterials_Data"),
                        hasChanges: function () {
                            if (this.objectData.val() !== summernote.events.getValue(this.object))
                                return true;

                            return false;
                        },
                        init: function () {
                            this.object = $("#DidacticMaterials").summernote(summernote.defaultOptions);
                            summernote.events.setValue(this.object, this.objectData.val());
                        }
                    },
                    init: function () {
                        this.didacticMaterials.init();
                    }
                },
                init: function () {
                    this.summernote.init();
                }
            },
            8: {
                object: $("#m_form_syllabus_8"),
                summernote: {
                    presentationDate: {
                        object: null,
                        objectData: $("#LearningProductPresentationDate_Data"),
                        hasChanges: function () {
                            if (this.objectData.val() !== summernote.events.getValue(this.object))
                                return true;

                            return false;
                        },
                        init: function () {
                            this.object = $("#LearningProductPresentationDate").summernote(summernote.defaultOptions);
                            summernote.events.setValue(this.object, this.objectData.val());
                        }
                    },
                    product: {
                        object: null,
                        objectData: $("#LearningProductProduct_Data"),
                        hasChanges: function () {
                            if (this.objectData.val() !== summernote.events.getValue(this.object))
                                return true;

                            return false;
                        },
                        init: function () {
                            this.object = $("#LearningProductProduct").summernote(summernote.defaultOptions);
                            summernote.events.setValue(this.object, this.objectData.val());
                        }
                    },
                    raiting: {
                        object: null,
                        objectData: $("#Raiting_Data"),
                        hasChanges: function () {
                            if (this.objectData.val() !== summernote.events.getValue(this.object))
                                return true;

                            return false;
                        },
                        init: function () {
                            this.object = $("#Raiting").summernote(summernote.defaultOptions);
                            summernote.events.setValue(this.object, this.objectData.val());
                        }
                    },
                    init: function () {
                        this.presentationDate.init();
                        this.product.init();
                        this.raiting.init();
                    }
                },
                events: {
                    onEdit: function () {
                        form.steps[8].object.on("click", ".btn-edit-courseunit", function () {
                            var id = $(this).data("id");
                            var name = $(this).data("name");
                            form.steps[8].modal.edit.object.find(".modal-title").text(name);
                            form.steps[8].modal.edit.object.find("[name='Id']").val(id);
                            form.steps[8].modal.edit.events.show(id);
                        });
                    },
                    init: function () {
                        this.onEdit();
                    }
                },
                modal: {
                    edit: {
                        object: $("#edit_course_unit_modal_v2"),
                        formObject: $("#edit_course_unit_form_v2"),
                        validate: function () {
                            form.steps[8].modal.edit.formObject.validate({
                                submitHandler: function (formElement, e) {
                                    e.preventDefault();
                                    var $btn = form.steps[8].modal.edit.object.find("button[type='submit']");
                                    $btn.addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                                    var formData = new FormData(formElement);

                                    $.ajax({
                                        url: "/admin/curso-silabo/curso/0/periodo/0/plan/0/silabo/unidad/actualizar/v2",
                                        type: "POST",
                                        data: formData,
                                        contentType: false,
                                        processData: false
                                    })
                                        .done(function (data) {
                                            form.steps[8].modal.edit.object.modal("hide");
                                            form.steps[8].modal.edit.events.setData(data);
                                            swal({
                                                type: "success",
                                                title: "Completado",
                                                text: "Unidad actualizada satisfactoriamente.",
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
                                            $btn.removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                                        });
                                }
                            });
                        },
                        events: {
                            show: function (id) {
                                this.getData(id);
                                form.steps[8].modal.edit.object.modal("show");
                            },
                            getData: function (id) {
                                form.steps[8].modal.edit.object.find(":input").attr("disabled", true);
                                $.ajax({
                                    url: "/admin/curso-silabo/curso/0/periodo/0/plan/0/silabo/unidad/get?id=" + id,
                                    type: "GET"
                                })
                                    .done(function (e) {
                                        form.steps[8].modal.edit.object.find("[name='PerformanceEvidence']").val(e.performanceEvidence);
                                        form.steps[8].modal.edit.object.find("[name='Techniques']").val(e.techniques);
                                        form.steps[8].modal.edit.object.find("[name='Tools']").val(e.tools);
                                        form.steps[8].modal.edit.object.find(":input").attr("disabled", false);
                                        form.steps[8].modal.edit.object.find("[name='EquivalentUnits']").val(`${e.equivalentUnits}`).trigger("change");
                                        form.steps[8].modal.edit.object.find("[name='AcademicProgressPercentage']").val(e.academicProgressPercentage);
                                    })
                                    .fail(function (e) {
                                        toastr.error("Error al obtener la unidad", "Error!");
                                    });
                            },
                            setData: function (data) {
                                var $obj = $(`#${data.id}_v2`);
                                $obj.find("[name='PerformanceEvidence']").text(data.performanceEvidence);
                                $obj.find("[name='AcademicProgressPercentage']").text(data.academicProgressPercentage);
                                $obj.find("[name='Techniques']").text(data.techniques);
                                $obj.find("[name='Tools']").text(data.tools);
                            }
                        },
                        init: function () {
                            this.validate();
                        }
                    },
                    init: function () {
                        this.edit.init();
                    }
                },
                select: {
                    equivalnetUnits: {
                        load: function () {
                            form.steps[8].modal.edit.object.find("[name='EquivalentUnits']").select2({
                                minimumResultsForSearch: -1
                            });
                        },
                        events: {
                            onChange: function () {
                                form.steps[8].modal.edit.object.find("[name='EquivalentUnits']").on("change", function () {
                                    var value = $(this).val();
                                    if (value === "true") {
                                        form.steps[8].modal.edit.object.find("[name='AcademicProgressPercentage']").attr("disabled", true);
                                    } else {
                                        form.steps[8].modal.edit.object.find("[name='AcademicProgressPercentage']").val(0);
                                        form.steps[8].modal.edit.object.find("[name='AcademicProgressPercentage']").attr("disabled", false);
                                    }
                                });
                            },
                            inti: function () {
                                this.onChange();
                            }
                        },
                        init: function () {
                            this.events.inti();
                            this.load();
                        }
                    },
                    init: function () {
                        this.equivalnetUnits.init();
                    }
                },
                init: function () {
                    this.events.init();
                    this.modal.init();
                    this.summernote.init();
                    this.select.init();
                }
            },
            9: {
                object: $("#m_form_syllabus_10"),
                summernote: {
                    basic: {
                        object: null,
                        objectData: $("#BasicBibliographicReferences_Data"),
                        hasChanges: function () {
                            if (this.objectData.val() !== summernote.events.getValue(this.object))
                                return true;

                            return false;
                        },
                        init: function () {
                            this.object = $("#BasicBibliographicReferences").summernote(summernote.defaultOptions);
                            summernote.events.setValue(this.object, this.objectData.val());
                        }
                    },
                    complementary: {
                        object: null,
                        objectData: $("#ComplementaryBibliographicReferences_Data"),
                        hasChanges: function () {
                            if (this.objectData.val() !== summernote.events.getValue(this.object))
                                return true;

                            return false;
                        },
                        init: function () {
                            this.object = $("#ComplementaryBibliographicReferences").summernote(summernote.defaultOptions);
                            summernote.events.setValue(this.object, this.objectData.val());
                        }
                    },
                    electronic: {
                        object: null,
                        objectData: $("#ElectronicBibliographicReferences_Data"),
                        hasChanges: function () {
                            if (this.objectData.val() !== summernote.events.getValue(this.object))
                                return true;

                            return false;
                        },
                        init: function () {
                            this.object = $("#ElectronicBibliographicReferences").summernote(summernote.defaultOptions);
                            summernote.events.setValue(this.object, this.objectData.val());
                        }
                    },
                    intellectualProduction: {
                        object: null,
                        objectData: $("#IntellectualProductionBibliographicReferences_Data"),
                        hasChanges: function () {
                            if (this.objectData.val() !== summernote.events.getValue(this.object))
                                return true;

                            return false;
                        },
                        init: function () {
                            this.object = $("#IntellectualProductionBibliographicReferences").summernote(summernote.defaultOptions);
                            summernote.events.setValue(this.object, this.objectData.val());
                        }
                    },
                    init: function () {
                        this.basic.init();
                        this.complementary.init();
                        this.electronic.init();
                        this.intellectualProduction.init();
                    }
                },
                init: function () {
                    this.summernote.init();
                }
            },
            init: function () {
                form.steps[1].init();
                form.steps[2].init();
                form.steps[3].init();
                form.steps[4].init();
                form.steps[5].init();
                form.steps[6].init();
                form.steps[7].init();
                form.steps[8].init();
                form.steps[9].init();
            }
        },
        events: {
            submit: function (formElement) {
                var $btn = $("#save_data");
                $btn.addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                if (!form.events.hasChanges()) {
                    toastr.info("No se han encontrado cambios pendientes por realizar.", "Información!");
                    $btn.removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                    return;
                }

                var formData = new FormData(formElement);
                formData = form.events.setData(formData);
                $.ajax({
                    url: "/admin/curso-silabo/curso/0/periodo/0/plan/0/silabo/actualizar",
                    type: "POST",
                    data: formData,
                    contentType: false,
                    processData: false
                })
                    .done(function (data) {
                        swal({
                            type: "success",
                            title: "Completado",
                            text: "Datos guardados correctamente.",
                            confirmButtonText: "Aceptar"
                        });
                        form.events.replaceOldData();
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
                        $btn.removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                    });
            },
            setData: function (formData) {
                formData.append(`Summary`, summernote.events.getValue(form.steps[2].summernote.summary.object));
                formData.append(`GraduateProfile`, summernote.events.getValue(form.steps[3].summernote.graduateProfile.object));
                //formData.append(`Competences`, summernote.events.getValue(form.steps[4].summernote.competences.object));
                formData.append(`LearningAchievement`, summernote.events.getValue(form.steps[4].summernote.learningAchievement.object));
                formData.append(`MethodologicalStrategies.Teaching`, summernote.events.getValue(form.steps[6].summernote.teaching.object));
                formData.append(`MethodologicalStrategies.Learning`, summernote.events.getValue(form.steps[6].summernote.learning.object));
                formData.append(`MethodologicalStrategies.Research`, summernote.events.getValue(form.steps[6].summernote.research.object));
                formData.append(`MethodologicalStrategies.SocialResponsability`, summernote.events.getValue(form.steps[6].summernote.socialResponsability.object));
                formData.append(`MethodologicalStrategies.VirtualTeaching`, summernote.events.getValue(form.steps[6].summernote.virutalTeaching.object));
                formData.append(`DidacticMaterials`, summernote.events.getValue(form.steps[7].summernote.didacticMaterials.object));
                formData.append(`LearningProduct.PresentationDate`, summernote.events.getValue(form.steps[8].summernote.presentationDate.object));
                formData.append(`LearningProduct.Product`, summernote.events.getValue(form.steps[8].summernote.product.object));
                formData.append(`Raiting`, summernote.events.getValue(form.steps[8].summernote.raiting.object));
                formData.append(`BibliographicReferences.Basic`, summernote.events.getValue(form.steps[9].summernote.basic.object));
                formData.append(`BibliographicReferences.Complementary`, summernote.events.getValue(form.steps[9].summernote.complementary.object));
                formData.append(`BibliographicReferences.Electronic`, summernote.events.getValue(form.steps[9].summernote.electronic.object));
                formData.append(`BibliographicReferences.IntellectualProduction`, summernote.events.getValue(form.steps[9].summernote.intellectualProduction.object));

                var index = 0;
                $.each(form.steps[5].summernote.weeks.objects, function (i, value) {
                    formData.append(`CourseSyllabusWeek[${index}].Week`, i);
                    formData.append(`CourseSyllabusWeek[${index}].PerformanceCriterion`, summernote.events.getValue(value.criterion));
                    formData.append(`CourseSyllabusWeek[${index}].EssentialKnowledge`, summernote.events.getValue(value.knowledge));
                    index++;
                })

                return formData;
            },
            hasChanges: function () {
                if (
                    form.steps[1].select.area.hasChanges() ||
                    form.steps[1].input.hasChanges() ||
                    form.steps[2].summernote.summary.hasChanges() ||
                    form.steps[3].summernote.graduateProfile.hasChanges() ||
                    form.steps[4].summernote.learningAchievement.hasChanges() ||
                    form.steps[5].summernote.weeks.hasChanges() ||
                    form.steps[6].summernote.teaching.hasChanges() ||
                    form.steps[6].summernote.learning.hasChanges() ||
                    form.steps[6].summernote.research.hasChanges() ||
                    form.steps[6].summernote.socialResponsability.hasChanges() ||
                    form.steps[6].summernote.virutalTeaching.hasChanges() ||
                    form.steps[7].summernote.didacticMaterials.hasChanges() ||
                    form.steps[8].summernote.presentationDate.hasChanges() ||
                    form.steps[8].summernote.product.hasChanges() ||
                    form.steps[8].summernote.raiting.hasChanges() ||
                    form.steps[9].summernote.basic.hasChanges() ||
                    form.steps[9].summernote.complementary.hasChanges() ||
                    form.steps[9].summernote.electronic.hasChanges() ||
                    form.steps[9].summernote.intellectualProduction.hasChanges()
                )
                    return true;

                return false;
            },
            replaceOldData: function () {
                form.steps[1].select.area.objectData.val(form.steps[1].select.area.object.val());
                form.steps[1].input.features.objectData.val(form.steps[1].input.features.object.val());
                form.steps[1].input.virtualHours.objectData.val(form.steps[1].input.virtualHours.object.val());
                form.steps[1].input.learningEnvironment.objectData.val(form.steps[1].input.learningEnvironment.object.val());
                form.steps[2].summernote.summary.objectData.val(summernote.events.getValue(form.steps[2].summernote.summary.object));
                form.steps[3].summernote.graduateProfile.objectData.val(summernote.events.getValue(form.steps[3].summernote.graduateProfile.object));
                form.steps[4].summernote.learningAchievement.objectData.val(summernote.events.getValue(form.steps[4].summernote.learningAchievement.object));
                form.steps[6].summernote.teaching.objectData.val(summernote.events.getValue(form.steps[6].summernote.teaching.object));
                form.steps[6].summernote.learning.objectData.val(summernote.events.getValue(form.steps[6].summernote.learning.object));
                form.steps[6].summernote.research.objectData.val(summernote.events.getValue(form.steps[6].summernote.research.object));
                form.steps[6].summernote.socialResponsability.objectData.val(summernote.events.getValue(form.steps[6].summernote.socialResponsability.object));
                form.steps[6].summernote.virutalTeaching.objectData.val(summernote.events.getValue(form.steps[6].summernote.virutalTeaching.object));
                form.steps[7].summernote.didacticMaterials.objectData.val(summernote.events.getValue(form.steps[7].summernote.didacticMaterials.object));
                form.steps[8].summernote.presentationDate.objectData.val(summernote.events.getValue(form.steps[8].summernote.presentationDate.object));
                form.steps[8].summernote.product.objectData.val(summernote.events.getValue(form.steps[8].summernote.product.object));
                form.steps[8].summernote.raiting.objectData.val(summernote.events.getValue(form.steps[8].summernote.raiting.object));
                form.steps[9].summernote.basic.objectData.val(summernote.events.getValue(form.steps[9].summernote.basic.object));
                form.steps[9].summernote.complementary.objectData.val(summernote.events.getValue(form.steps[9].summernote.complementary.object));
                form.steps[9].summernote.electronic.objectData.val(summernote.events.getValue(form.steps[9].summernote.electronic.object));
                form.steps[9].summernote.intellectualProduction.objectData.val(summernote.events.getValue(form.steps[9].summernote.intellectualProduction.object));

                var index = 0;
                $.each(form.steps[5].summernote.weeks.objects, function (i, value) {
                    $(`#CourseSyllabusWeek_PerformanceCriterion_${i}_Data`).val(summernote.events.getValue(value.criterion));
                    $(`#CourseSyllabusWeek_EssentialKnowledge_${i}_Data`).val(summernote.events.getValue(value.knowledge));
                    index++;
                })

                for (var i = 0; i < form.steps[1].input.teacher.quantity; i++) {
                    $(`#GeneralInformation_Teacher_Name_${i}_Data`).val($(`#GeneralInformation_Teachers_${i}__Name`).val());
                    $(`#GeneralInformation_Teacher_TeacherCondition_${i}_Data`).val($(`#GeneralInformation_Teachers_${i}__TeacherCondition`).val());
                    $(`#GeneralInformation_Teacher_TeacherSpeciality_${i}_Data`).val($(`#GeneralInformation_Teachers_${i}__TeacherSpeciality`).val());
                }
            }
        },
        validate: function () {
            form.object.validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.events.submit(formElement);
                }
            });
        },
        init: function () {
            this.steps.init();
            this.validate();
        }
    };

    var summernote = {
        defaultOptions: {
            height: 250,
            toolbar: [
                ['style', ['bold', 'italic', 'underline']],
                ['fontsize', ['fontsize']],
                ['color', ['color']],
                ['para', ['ul', 'ol', 'paragraph']],
                ['height', ['height']]
            ]
        },
        events: {
            getValue: function (summernoteObject) {
                return summernoteObject.summernote('code');
            },
            setValue: function (summernoteObject, value) {
                summernoteObject.summernote('code', value);
            }
        }
    };

    var datepicker = {
        init: function () {
            $(".input-datepicker").datepicker({
                clearBtn: false,
                orientation: "bottom",
                format: _app.constants.formats.datetimepicker
            });
        }
    };

    var events = {
        onSubmitForm: function () {
            $("#save_data").click(function () {
                form.object.submit();
            });
        },
        onBeforeUnload: function () {
            window.onbeforeunload = function (e) {
                if (form.events.hasChanges()) {
                    return false;
                }
                return;
            };
        },
        onEditDataPreview: {
            onConfirmLabel: function () {
                $(".temp_input").on("keyup", function (e) {
                    if (e.keyCode == 13) {
                        var $input = $(this);
                        var $label = $input.parent().parent().find(".label-toedit");
                        var $div = $input.parent();
                        var param = $input.data("param");
                        var value = $input.val();
                        $label.removeClass("d-none");
                        $div.addClass("d-none");

                        if (value === "" || value === null) {
                            $label.text("Haz click para editar");
                        } else {
                            $label.text(value);
                        }

                    }
                })
            },
            init: function () {
                this.onConfirmLabel();
            }
        },
        onPresentSyllabus: function () {
            $("#confirm_syllabus").click(function () {
                var id = $("#SyllabusTeacherRequest_Id").val();
                swal({
                    title: "¿Está seguro?",
                    text: "El sílabo será presentado.",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Sí, confirmar",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar",
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: `/admin/curso-silabo/confirmar-silabo?syllabusTeacherId=${id}`,
                                type: "POST"
                            })
                                .done(function (e) {
                                    window.location.reload();
                                })
                                .fail(function (e) {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                    });
                                });
                        });
                    }
                });
            });
        },
        onRevalidateSyllabus: function () {
            $("#revalidation_coursesyllabus").click(function () {
                swal({
                    title: "Presentar Sílabo",
                    text: "¿Las observaciones estan corregidas?.",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Sí, confirmar",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar",
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: `/admin/curso-silabo/solicitar-revalidacion-silabo?syllabusTeacherRequestId=${SyllabusTeacherRequestId}`,
                                type: "POST"
                            })
                                .done(function (e) {
                                    window.location.reload();
                                })
                                .fail(function (e) {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                    });
                                });
                        });
                    }
                });
            });
        },
        init: function () {
            this.onSubmitForm();
            this.onEditDataPreview.init();
            this.onBeforeUnload();
            this.onPresentSyllabus();
            this.onRevalidateSyllabus();
        }
    };

    var datatable = {
        observations: {
            object: null,
            options: {
                pageLength : 5,
                ajax: {
                    url: `/admin/curso-silabo/get-observaciones-silabo`,
                    data: function (data) {
                        data.courseSyllabusId = CourseSyllabusId
                    }
                },
                columns: [
                    {
                        data: 'description',
                        orderable : false,
                        title: "Descripción"
                    },
                    {
                        data: null,
                        title: "Estado",
                        orderable: false,
                        render: function (row) {
                            var tpm = ``;
                            if (row.completed) {
                                tpm += `<span class="m--font-primary m--font-boldest">Corregido</span><i class="m--font-boldest la la-check-circle m--font-primary"></i>`;
                            } else {
                                tpm += `<span class="m--font-warning m--font-boldest">Pendiente</span><i class="m--font-boldest la la-info-circle m--font-warning"></i>`;
                            }
                            return tpm;
                        }
                    }
                ]
            },
            reload: function () {
                datatable.observations.object.ajax.reload();
            },
            init: function () {
                datatable.observations.object = $("#table_coursesyllabus_observation").DataTable(datatable.observations.options);
            }
        },
        init: function () {
            datatable.observations.init();
        }
    }

    var modal = {
        observations: {
            object: $("#modal_coursesyllabus_observations"),
            form: {
                object: $("#form_coursesyllabus_observation").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        var $btn = modal.observations.object.find("button[type='submit']");
                        $btn.addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                        var formData = new FormData(formElement);
                        formData.append("CourseSyllabusId", CourseSyllabusId);
                        formData.append("SyllabusTeacherRequestId", SyllabusTeacherRequestId);

                        $.ajax({
                            url: "/admin/curso-silabo/agregar-observacion-silabo",
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function () {
                                toastr.success("Observación agregada con éxito", "Hecho");
                                modal.observations.form.object.resetForm();
                                datatable.observations.reload();
                            })
                            .fail(function (e) {
                                toastr.error("Error al agregar con éxito", "Error");
                            })
                            .always(function () {
                                $btn.removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                            });
                    }
                })
            },
            events: {
                onHidden: function () {
                    modal.observations.object.on('hidden.bs.modal', function (e) {

                    })
                },
                init: function () {
                    this.onHidden();
                }
            },
            init: function () {
                modal.observations.events.init();
            }
        },
        init: function () {
            modal.observations.init();
        }
    }

    return {
        init: function () {
            wizard.init();
            form.init();
            datepicker.init();
            events.init();
            modal.init();
            datatable.init();
        }
    };
}();

$(() => {
    index.init();
});