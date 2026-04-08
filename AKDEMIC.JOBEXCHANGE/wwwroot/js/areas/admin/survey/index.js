var InitApp = function () {
    var beforeStartDate = "";
    var beforeEndDate = "";
    var modalCreateId = "#add_modal";
    var formCreateId = "#add-survey-form";
    var formCreateValidate;
    var datatable = {
        surveys: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: `/admin/encuestas/general/get`.proto().parseURL(),
                data: function (data) {
                    data.careerId = $("#careerFilter").val();
                    data.searchValue = $("#search").val();
                    data.startSearchDate = $("#startSearchDate").val();
                    data.endSearchDate = $("#endSearchDate").val();
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Título",
                        data: "title"
                    },
                    {
                        title: "Escuela Profesional",
                        data: "career"
                    },
                    {
                        title: "Respuestas",
                        data: "answers"
                    },
                    {
                        title: "Estado",
                        data: "status"
                    },
                    {
                        title: "Fecha de Publicación",
                        data: "publishDate"
                    },
                    {
                        title: "Fecha de Fin",
                        data: "finishDate"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            var detailUrl = `/admin/encuestas/detalle/${data.id}`.proto().parseURL();
                            var answersUrl = `/admin/encuestas/respuestas/${data.id}`.proto().parseURL();
                            var reportUrl = `/admin/encuestas/general/reporte/${data.id}`.proto().parseURL();
                            var excelUrl = `/admin/encuestas/general/${data.id}/reporte-excel`.proto().parseURL();
                                //Detail
                                template += `<a href="${detailUrl}"  `;
                                template += "class='btn btn-secondary ";
                                template += "m-btn btn-sm m-btn--icon' ";
                                template += " data-id='" + data.id + "'>";
                                template += "<span><i class='la la-edit'></i><span>Detalle</span></span></a> ";
                                //Answers
                                template += `<a href="${answersUrl}"  `;
                                template += "class='btn btn-secondary ";
                                template += "m-btn btn-sm m-btn--icon' ";
                                template += " data-id='" + data.id + "'>";
                                template += "<span><i class='la la-eye'></i><span>Respuestas</span></span></a> ";
                                if (data.statusId == _app.constants.survey_states.sent) {
                                    //Reporte
                                    template += `<a href="${reportUrl}"  `;
                                    template += "class='btn btn-info ";
                                    template += "m-btn btn-sm m-btn--icon' ";
                                    template += " data-id='" + data.id + "'>";
                                    template += "<span><i class='m-menu__link-icon flaticon-statistics'></i></a> ";
                                }
                                if (data.statusId == _app.constants.survey_states.notsent) {
                                    //Delete
                                    template += "<button ";
                                    template += "class='btn btn-danger btn-delete ";
                                    template += "m-btn btn-sm  m-btn--icon-only' ";
                                    template += " data-id='" + data.id + "'>";
                                    template += "<i class='la la-trash'></i></button>";
                                    template += " ";
                                }
                                //Excel
                                template += `<a href="${excelUrl}"  `;
                                template += "class='btn btn-success ";
                                template += "m-btn btn-sm m-btn--icon' ";
                                template += " data-id='" + data.id + "'>";
                                template += "<span><i class='flaticon-file'></i></a> ";
                            return template;
                        }
                    }

                ]
            }),
            init: function () {
                datatable.surveys.object = $("#data-table").DataTable(datatable.surveys.options);
            },
            reload: function () {
                datatable.surveys.object.ajax.reload();
            }
        },
        init: function () {
            datatable.surveys.init();
        }

    };
    var events = {
        init: function () {
            datatable.surveys.object.on('click', ".btn-success", function () {

            });
            $("*#dates").show();
            datatable.surveys.object.on('click',".btn-delete", function () {
                var dataId = $(this).data("id");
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
                                    id: dataId
                                },
                                success: function () {
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "La encuesta ha sido eliminada con éxito",
                                        confirmButtonText: "Excelente"
                                    }).then(datatable.surveys.reload());
                                },
                                error: function () {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: "No se ha podido eliminar la encuesta, tiene data relacionada"
                                    });
                                }
                            });
                        });
                    }
                });
            });
            $("#add").on("click", function () {
                $('#add_modal').modal('show');
                $("#btnCreate").removeLoader();
                $("#Add_Type").val(_app.constants.type_survey.general);
            });
            $('#add_modal').on('hidden.bs.modal', function () {
                Form.form.reset.create();
                $("#Add_PublishStringDate").datepicker('update', '');
                $("#Add_FinishStringDate").datepicker('update', '');
                $("#Add_PublishStringDate").datepicker("setStartDate", moment().toDate());
                $("#Add_PublishStringDate").datepicker("setEndDate", false);
                $("#Add_FinishStringDate").datepicker("setStartDate", moment().add(1, 'd').toDate());
                $("#Add_FinishStringDate").datepicker("setEndDate", false);
                $("textarea").val("");
            });
            $("*#careers").show();
            
        }
    };
    var Form = {
        events : {
            init: function () {
                $("#Add_PublishStringDate").datepicker("setStartDate", moment().toDate());
                $("#Add_FinishStringDate").datepicker("setStartDate", moment().add(1, 'd').toDate());

                $("#Add_PublishStringDate").datepicker({
                    clearBtn: true,
                    orientation: "bottom",
                    format: _app.constants.formats.datepicker
                }).on("changeDate", function (e) {
                    $("#Add_FinishStringDate").datepicker("setStartDate", moment(e.date).add(1, 'd').toDate());
                });

                $("#Add_FinishStringDate").datepicker({
                    clearBtn: true,
                    orientation: "bottom",
                    format: _app.constants.formats.datepicker
                }).on("changeDate", function (e) {
                    $("#Add_PublishStringDate").datepicker("setEndDate", e.date);
                });

                $("#startSearchDate").datepicker({
                    clearBtn: true,
                    orientation: "bottom",
                    format: _app.constants.formats.datepicker
                }).on("changeDate", function (e) {
                    $("#endSearchDate").datepicker("setStartDate", moment(e.date).toDate());
                    beforeStartDate = $("#startSearchDate").val();
                    datatable.surveys.reload();
                });

                $("#endSearchDate").datepicker({
                    clearBtn: true,
                    orientation: "bottom",
                    format: _app.constants.formats.datepicker
                }).on("changeDate", function (e) {
                    $("#startSearchDate").datepicker("setEndDate", e.date);
                    beforeEndDate = $("#endSearchDate").val();
                    datatable.surveys.reload();
                });

                $("#startSearchDate").datepicker().on("hide", function () {
                    var actualDate = $("#startSearchDate").val();

                    var testStart = $("#startSearchDate").datepicker('getDate');

                    if (testStart == null) {
                        $("#endSearchDate").datepicker("setStartDate", -Infinity);
                    }


                    if (actualDate != beforeStartDate) {
                        datatable.surveys.reload();
                        beforeStartDate = actualDate;
                    }

                });

                $("#endSearchDate").datepicker().on("hide", function (e) {
                    var actualDate = $("#endSearchDate").val();
                    var testEnd = $("#endSearchDate").datepicker('getDate');

                    if (testEnd == null) {
                        $("#startSearchDate").datepicker("setEndDate", Infinity);
                    }

                    if (actualDate != beforeEndDate) {
                        datatable.surveys.reload();
                        beforeEndDate = actualDate;
                    }
                });
            }
        },

        form : {
            submit: {
                create: function (formElements) {
                    var data = $(formElements).serialize();
                    var form = $("#add-survey-form").serializeArray();
                    $("#btnCreate").addLoader();
                    $.ajax({
                        url: $(formElements).attr("action"),
                        type: "POST",
                        data: $.param(form)
                    }).always(function () {
                        $("#btnCreate").removeLoader();
                    }).done(function (data) {
                        window.location.href = `/admin/encuestas/detalle/${data}`;
                    }).fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#add_form_msg_txt").html(e.responseText);
                        else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                        $("#add_form_msg").removeClass("m--hide").show();
                    });
                },
            },
            reset: {
                create: function () {
                    $("#add_form_msg").addClass("m--hide").hide();
                    formCreateValidate.resetForm();
                }
            },
        },
        validateRules : {
            Add_Name: {
                required: true,
                maxlength: 100
            },
            Add_PublishStringDate: {
                required: true
            },
            Add_FinishStringDate: {
                required: true
            },
        },
        validate : {
            init: function () {
                formCreateValidate = $(formCreateId).validate({
                    rules: Form.validateRules,
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        Form.form.submit.create(formElement);
                    }
                });
            }
        },
        init: function(){
            Form.events.init();
            Form.validate.init();
        }
    };
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.surveys.object.ajax.reload();
            });
        }
    };

    var select = {
        init: function () {
            this.careers.init();            
        },
        careers: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/carreras/v2/get`.proto().parseURL(),
                    data: {
                        facultyId: null
                    },
                }).then(function (data) {
                    $(".careers-modal-select").select2({
                        dropdownParent: $("#add_modal"),
                        data: data.items
                    });
                    $("#careerFilter").select2({
                        data: data.items
                    });
                });
            },
            events: function () {
                $("#careerFilter").on("change", function () {
                    datatable.surveys.reload();
                });
            }
        }
    };
    return {
        init: function () {
            select.init();
            datatable.init();
            search.init();
            Form.init();
            events.init();
        }
    };
}();

$(function () {
    InitApp.init();
});