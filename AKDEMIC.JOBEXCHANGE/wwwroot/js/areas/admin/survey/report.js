var InitApp = function () {
    var datatable = {
        bossSurvey: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/admin/encuestas/jefe-directo/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.searchValue = $("#search").val();
                        data.careerId = $(".select2-careers").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Nombre",
                        data: "title"
                    },
                    {
                        title: "Escuela Profesional",
                        data: "career"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            var detailUrl = `/admin/encuestas/jefe-directo/${data.id}/detalle`.proto().parseURL();
                            if (data.statusId == _app.constants.survey_states.notsent) {
                                //Detail
                                template += `<a href="${detailUrl}"  `;
                                template += "class='btn btn-secondary btn-detail ";
                                template += "m-btn btn-sm m-btn--icon' ";
                                template += " data-id='" + data.id + "'>";
                                template += "<span><i class='la la-edit'></i><span>Detalle</span></span></a> ";
                                //Edit Modal
                                template += "<button ";
                                template += "class='btn btn-secondary btn-edit ";
                                template += "m-btn btn-sm m-btn--icon' ";
                                template += " data-id='" + data.id + "'>";
                                template += "<span><i class='la la-eye'></i><span>Editar</span></span></a> ";
                                //Delete Swal
                                template += " <button ";
                                template += "class='btn btn-danger btn-delete ";
                                template += "m-btn btn-sm  m-btn--icon-only' ";
                                template += " data-id='" + data.id + "'>";
                                template += "<i class='la la-trash'></i></button> ";
                            } else if (data.statusId == _app.constants.survey_states.sent) {
                                //Detail
                                template += `<a href="${detailUrl}"  `;
                                template += "class='btn btn-secondary btn-detail ";
                                template += "m-btn btn-sm m-btn--icon' ";
                                template += " data-id='" + data.id + "'>";
                                template += "<span><i class='la la-edit'></i><span>Detalle</span></span></a> ";
                            }
                            //Send Modal
                            if (data.hasQuestions) {
                                template += `<button data-id="${data.id}" `;
                                template += "class='btn btn-dark btn-sm m-btn--icon btn-send'";
                                template += "title='Enviar'><i class='la la-envelope'></i></button>";
                            }
                            return template;
                        }
                    }
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
                this.events();
            },
            events: function () {
                $("#data-table").on('click', '.btn-delete', function (e) {
                    var id = $(this).data('id');
                    survey.delete(id);
                });
                $("#data-table").on('click', '.btn-edit', function (e) {
                    var id = $(this).data('id');
                    survey.load(id);
                    $('#edit_modal').modal('show');
                });
                $("#data-table").on('click', '.btn-send', function (e) {
                    var id = $(this).data('id');
                    $("#send-survey-form input:hidden[name=SurveyId]").val(id);
                    $('#send_modal').modal('show');
                });
            }
        },
        init: function () {
            this.bossSurvey.init();
        }
    };
    var survey = {
        delete: function (id) {
            swal({
                title: "¿Está seguro?",
                text: "La encuesta será eliminada",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí, eliminarla",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar",
                showLoaderOnConfirm: true,
                allowOutsideClick: () => !swal.isLoading(),
                preConfirm: () => {
                    return new Promise(() => {
                        $.ajax({
                            url: ("/admin/encuestas/eliminar/post").proto().parseURL(),
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function () {
                                datatable.bossSurvey.reload();
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "La encuesta ha sido eliminada con éxito",
                                    confirmButtonText: "Excelente"
                                });
                            },
                            error: function () {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: "Error al eliminar la encuesta"
                                });
                            }
                        });
                    });
                }
            });
        },
        load: function (id) {
            $.ajax({
                url: `/admin/encuestas/jefe-directo/${id}/get`.proto().parseURL()
            }).done(function (result) {
                $("#edit-survey-form input:hidden[name=SurveyId]").val(result.id);
                $("#edit-survey-form textarea[name=Name]").val(result.name);
                $("#edit-survey-form input[name=Code]").val(result.code);
                if (result.careerId == null) {
                    $("#edit-survey-form select[name=CareerId]").val(0).trigger("change");
                } else {
                    $("#edit-survey-form select[name=CareerId]").val(result.careerId).trigger("change");
                }
            }).fail(function (error) {
                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            });
        }
    };

    var select2 = {
        init: function () { 
            this.careers.init();
            this.companies.init();
            this.students.init();
        },
        careers: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: ("/carreras/v2/get").proto().parseURL(),
                    type: "GET"
                }).done(function (data) {
                    $(".select2-careers").select2({
                        data: data.items
                    });
                    $("#add-survey-form .careers-modal-select").select2({
                        dropdownParent: $("#add_modal"),
                        data: data.items
                    });
                    $("#edit-survey-form .careers-modal-select").select2({
                        dropdownParent: $("#edit_modal"),
                        data: data.items
                    });
                });
            },
            events: function () {
                $(".select2-careers").on("change", function () {
                    datatable.bossSurvey.reload();
                });
            }
        },
        companies: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: ("/empresas/get").proto().parseURL(),
                    type: "GET"
                }).done(function (data) {
                    $(".select2-companies").select2({
                        data: data.items
                    });
                });
            },
            events: function () {
                $(".select2-companies").on("change", function (e, state) {
                    //Si estado es True , estamos haciendo el cambio por codigo , estamos inicializando
                    if (typeof state != 'undefined' && state) {
                        return false;
                    }
                    select2.students.load();
                });
            }
        },
        students: {
            init: function () {
                $(".select2-students").select2();
                $('.select2-students').prop("disabled", true);
            },
            clear: function () {
                $(".select2-students").empty();
                $(".select2-students").html('<option value="0" selected disabled>Seleccione un Practicante</option>');
                $('.select2-students').prop("disabled", true);
            },
            load: function () {
                select2.students.clear();
                $('.select2-students').prop("disabled", false);
                $.ajax({
                    url: `/practicantes/${$(".select2-companies").val()}/${$("#send-survey-form input:hidden[name=SurveyId]").val()}/get`
                }).done(function (data) {
                    $(".select2-students").select2({
                        data: data.items
                    });
                });
            }
        }
    };

    var modal = {
        init: function () {
            this.events();
            this.add.init();
            this.edit.init();
            this.send.init();
        },
        events: function () {
            $("#add").on("click", function () {
                $('#add_modal').modal('show');
            });

            $('#add_modal').on('hidden.bs.modal', function () {
                modal.add.clear();
            });

            $('#edit_modal').on('hidden.bs.modal', function () {
                modal.edit.clear();
            });

            $('#send_modal').on('hidden.bs.modal', function () {
                modal.send.clear();
            });
        },
        add:{
            init: function () {
                $("#add-survey-form").validate({
                    submitHandler: function (form, e) {
                        e.preventDefault();
                        $("#btnCreate").addLoader();
                        $.ajax({
                            url: $(form).attr("action"),
                            type: "POST",
                            data: $(form).serialize()
                        }).always(function () {
                            $("#btnCreate").removeLoader();
                        }).done(function () {
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            datatable.bossSurvey.reload();
                            $("#add_modal").modal("toggle");
                        }).fail(function (e) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            if (e.responseText != null) $("#add_form_msg_txt").html(e.responseText);
                            else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                            $("#add_form_msg").removeClass("m--hide").show();
                        });
                    }
                });
            },
            clear: function () {
                $("#add-survey-form").validate().resetForm();
                $("#add-survey-form select[name=CareerId]").val(0).trigger("change");
                $("#add_form_msg").hide();
            }
        },
        edit: {
            init: function () {
                $("#edit-survey-form").validate({
                    submitHandler: function (form, e) {
                        e.preventDefault();
                        $("#btnEdit").addLoader();
                        $.ajax({
                            url: $(form).attr("action"),
                            type: "POST",
                            data: $(form).serialize()
                        }).always(function () {
                            $("#btnEdit").removeLoader();
                        }).done(function () {
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            datatable.bossSurvey.reload();
                            $("#edit_modal").modal("toggle");
                        }).fail(function (e) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            if (e.responseText != null) $("#edit_form_msg_txt").html(e.responseText);
                            else $("#edit_form_msg_txt").html(_app.constants.ajax.message.error);
                            $("#edit_form_msg").removeClass("m--hide").show();
                        });
                    }
                })
            },
            clear: function () {
                $("#edit-survey-form").validate().resetForm();
                $("#edit-survey-form select[name=CareerId]").val(0).trigger("change");
                $("#edit_form_msg").hide();
            }
        },
        send: {
            init: function () {
                $("#send-survey-form").validate({
                    submitHandler: function (form, e) {
                        e.preventDefault();
                        $("#btnSend").addLoader();
                        $.ajax({
                            url: $(form).attr("action"),
                            type: "POST",
                            data: $(form).serialize()
                        }).always(function () {
                            $("#btnSend").removeLoader();
                        }).done(function () {
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        }).fail(function (e) {
                            if (e.responseText != null && e.responseText != "") {
                                toastr.error(e.responseText, _app.constants.toastr.title.error);
                            } else
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        });
                    }
                });  
            },
            clear: function () {
                $("#send-survey-form").validate().resetForm();
                //Resetear los select
                $("#CompanyId").val(0).trigger("change", [true]);
                select2.students.clear();
                $("#send-form_msg").hide();
            },
        }
    }

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.bossSurvey.reload();
            });
        }
    };

    return {
        init: function () {
            select2.init();
            search.init();
            modal.init();
            datatable.init();
        }
    }
}();

$(function () {
    InitApp.init();
});
