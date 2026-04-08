var initApp = function () {

    const datatableElement = $("#data-table");

    var datatable = {
        students: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/actividades-extracurriculares-alumnos/get",
                    type: "GET",
                    data: function (data) {
                        //data.termId = $("#termId").val();
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "term",
                        title: "Periodo"
                    },
                    {
                        data: "code",
                        title: "Código"
                    },
                    {
                        data: "name",
                        title: "Estudiante"
                    },
                    {
                        data: "activityCode",
                        title: "Código Actividad"
                    },
                    {
                        data: "activity",
                        title: "Actividad"
                    },
                    {
                        data: "credits",
                        title: "Créditos"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            template += `<button data-object="${data.proto().encode()}" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit" title=""><i class="la la-edit"></i> Editar</button> `;
                            template += `<button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only btn-delete" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                            return template;
                        }
                    }
                ],
            },
            init: function () {
                this.object = datatableElement.DataTable(this.options);

                datatableElement.on('click', '.btn-edit', function (e) {
                    var object = $(this).data("object");
                    object = object.proto().decode();
                    form.edit.load(object);
                });

                datatableElement.on('click', '.btn-delete', function (e) {
                    var id = $(this).data("id");
                    form.delete.load(id);
                });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    const modalCreateId = "#create-modal";
    const formCreateId = "#create-form";

    const modalEditId = "#edit-modal";
    const formEditId = "#edit-form";

    const modalUploadId = "#upload_modal";
    const formUploadId = "#upload-form";

    var form = {
        create: {
            object: $(formCreateId).validate({
                submitHandler: function (e) {
                    mApp.block(`${modalCreateId} .modal-content`);

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    })
                        .done(function () {
                            $(".modal").modal("hide");
                            $(".m-alert").addClass("m--hide");

                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                            datatable.students.reload();
                            form.create.clear();
                        })
                        .fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "")
                                $("#create-form-alert-txt").html(error.responseText);
                            else
                                $("#create-form-alert-txt").html(_app.constants.ajax.message.error);

                            $("#create-form-alert").removeClass("m--hide").show();
                        })
                        .always(function () {
                            mApp.unblock("#create-modal .modal-content");
                        });
                }
            }),
            clear: function () {
                form.create.object.resetForm();
                $("#Add_StudentId").val(null).trigger("change");
                $("#Add_ExtracurricularActivityId").val(null).trigger("change");
            }
        },
        edit: {
            object: $(formEditId).validate({
                submitHandler: function (e) {
                    mApp.block(`${modalEditId} .modal-content`);

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.students.reload();
                        form.edit.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#edit-form-alert-txt").html(error.responseText);
                        else $("#edit-form-alert-txt").html(_app.constants.ajax.message.error);

                        $("#edit-form-alert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#edit-modal .modal-content");
                    });
                }
            }),
            load: function (object) {
                $("#Edit_Id").val(object.id);

                var $newOption = $("<option selected='selected'></option>").val(object.studentId).text(`${object.code} - ${object.name}`);
                $("#Edit_StudentId").append($newOption).trigger('change');
                //$("#Edit_StudentId").val(object.studentId).trigger("change");

                $("#Edit_ExtracurricularActivityId").val(object.activityId).trigger("change");
                $("#Edit_TermId").val(object.termId).trigger("change");

                $("#Edit_Grade").val(object.grade);
                $("#Edit_Resolution").val(object.resolution);
                $("#Edit_EvaluationReportDate").val(object.date);

                $(modalEditId).modal("toggle");
            },
            clear: function () {
                form.edit.object.resetForm();
            }
        },
        delete: {
            load: function (id) {
                swal({
                    title: "¿Está seguro?",
                    text: "La actividad extracurricular del estudiante será eliminada",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si, eliminarla",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            url: "/admin/actividades-extracurriculares-alumnos/eliminar",
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function () {
                                datatable.students.reload();
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            },
                            error: function () {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                    }
                });
            }
        },
        upload: {
            object: $(formUploadId).validate({
                submitHandler: function (formElement, e) {
                    mApp.block(`${modalUploadId} .modal-content`);

                    var formData = new FormData($(formElement).get(0));
                    $.ajax({
                        url: $(formElement).attr("action"),
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (result) {
                            datatable.students.reload();
                            $("#upload-form-alert-txt").html(result);

                            $("#upload-form-alert").removeClass("alert-danger").addClass("alert-success");
                            $("#upload-form-alert").removeClass("m--hide").show();
                        })
                        .fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "")
                                $("#upload-form-alert-txt").html(error.responseText);
                            else
                                $("#upload-form-alert-txt").html(_app.constants.ajax.message.error);

                            $("#upload-form-alert").removeClass("alert-success").addClass("alert-danger");
                            $("#upload-form-alert").removeClass("m--hide").show();
                        })
                        .always(function () {
                            mApp.unblock(`${modalUploadId} .modal-content`);
                        });
                }
            }),
            clear: function () {
                form.create.object.resetForm();
            }
        },
    };

    var select = {
        students: {
            init: function () {
                $("#Add_StudentId").select2({
                    placeholder: "Seleccione un estudiante",
                    dropdownParent: $(modalCreateId),
                    ajax: {
                        url: "/academico/alumnos/buscar".proto().parseURL(),
                        dataType: "json",
                        data: function (params) {
                            return {
                                term: params.term,
                                page: params.page
                            };
                        },
                        processResults: function (data, params) {
                            return {
                                results: data.items
                            };
                        },
                        cache: true
                    },
                    escapeMarkup: function (markup) {
                        return markup;
                    },
                    minimumInputLength: 3
                });

                $("#Edit_StudentId").select2({
                    width: "100%",
                    placeholder: "Seleccione un estudiante",
                    dropdownParent: $(modalEditId),
                    ajax: {
                        url: "/academico/alumnos/buscar".proto().parseURL(),
                        dataType: "json",
                        data: function (params) {
                            return {
                                term: params.term,
                                page: params.page
                            };
                        },
                        processResults: function (data, params) {
                            return {
                                results: data.items
                            };
                        },
                        cache: true
                    },
                    escapeMarkup: function (markup) {
                        return markup;
                    },
                    minimumInputLength: 3
                });
            }
        },
        activities: {
            init: function () {
                $.ajax({
                    url: (`/extracurricular-activities/get`).proto().parseURL()
                }).done(function (data) {

                    $("#Add_ExtracurricularActivityId").select2({
                        placeholder: "Seleccione una actividad",
                        dropdownParent: $(modalCreateId),
                        minimumResultsForSearch: 1,
                        data: data.items
                    });

                    $("#Edit_ExtracurricularActivityId").select2({
                        placeholder: "Seleccione una actividad",
                        dropdownParent: $(modalEditId),
                        minimumResultsForSearch: 1,
                        data: data.items
                    });
                });
            }
        },
        terms: {
            init: function () {
                $.ajax({
                    url: "/periodos/pendientes/get".proto().parseURL()
                })
                    .done(function (data) {
                        $("#Add_TermId").select2({
                            placeholder: "Seleccione un periodo",
                            dropdownParent: $(modalCreateId),
                            data: data.items
                        });

                        $("#Edit_TermId").select2({
                            placeholder: "Seleccione un periodo",
                            dropdownParent: $(modalEditId),
                            data: data.items
                        });

                        if (data.selected !== null) {
                            $("#Add_TermId").val(data.selected);
                            $("#Add_TermId").trigger("change.select2");

                            $("#Edit_TermId").val(data.selected);
                            $("#Edit_TermId").trigger("change.select2");
                        }
                    });
            }
        },
        init: function () {
            this.students.init();
            this.terms.init();
            this.activities.init();
        }
    };

    var events = {
        init: function () {

            $(modalCreateId).on("hidden.bs.modal", function (e) {
                form.create.clear();
            });

            $(modalEditId).on("hidden.bs.modal", function (e) {
                form.edit.clear();
            });

            $(modalUploadId).on("hidden.bs.modal", function (e) {
                $("#upload-form-alert").removeClass("alert-success").addClass("alert-danger");
                $(".m-alert").addClass("m--hide");
            });

            $(".input-datepicker").datepicker();

            $(".input-datepicker").on('change', function (event) {
                $(this).valid();
            });

            $(".m-select2").on('change', function (event) {
                $(this).valid();
            });

            $("#search").doneTyping(function () {
                datatable.students.reload();
            })
        }
    };

    return {
        init: function () {
            datatable.students.init();
            select.init();
            events.init();
        }
    }
}();

$(function () {
    //ActivitiesTable.init();
    //Form.init();

    initApp.init();
});