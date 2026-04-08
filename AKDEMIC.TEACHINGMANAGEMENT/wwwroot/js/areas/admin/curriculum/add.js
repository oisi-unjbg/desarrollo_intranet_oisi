var CurriculumAdd = function () {
    var form = {
        object: $(".m-form").validate({
            rules: {
                ResolutionFile: {
                    required: true
                }
            },
            submitHandler: function (e) {
                $(".btn-submit").addLoader();

                var formData = new FormData($(e)[0]);

                $.ajax({
                    url: $(e).attr("action"),
                    type: "POST",
                    data: formData,
                    contentType: false,
                    processData: false
                }).done(function (e) {
                    window.location.href = `/admin/plan-estudios/editar/${e}`;
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                }).fail(function (e) {
                    swal({
                        type: "error",
                        title: "Error",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        confirmButtonText: "Entendido",
                        text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                    });
                }).always(function () {
                    $(".btn-submit").removeLoader();
                });

                return false;
            }
        }),
        reset: function () {
            form.object.resetForm();
        }
    };

    var select = {
        init: function () {
            select.studyRegime.init();

            select.faculty.init();
            select.career.init();
            select.academicProgram.init();
            select.competencies.init();
        },
        competencies: {
            load: function () {
                $("#GeneralCompetencies").select2({
                    ajax: {
                        delay: 1000,
                        url: `/get-competencias`,
                        data: function (params) {
                            var query = {
                                search: params.term,
                                type: 1,
                                page: params.page || 1
                            };
                            return query;
                        }
                    },
                    allowClear: true,
                    minimumInputLength: 0,
                    placeholder: "Seleccione competencias"
                });

                $("#SpecificCompetencies").select2({
                    ajax: {
                        delay: 1000,
                        url: `/get-competencias`,
                        data: function (params) {
                            var query = {
                                search: params.term,
                                type: 2,
                                page: params.page || 1
                            };
                            return query;
                        }
                    },
                    allowClear: true,
                    minimumInputLength: 0,
                    placeholder: "Seleccione competencias"
                });
            },
            init: function () {
                this.load();
            }
        },
        faculty: {
            init: function () {
                $.ajax({
                    url: "/facultades/v3/get".proto().parseURL()
                }).done(function (data) {
                    $("#faculty").select2({
                        data: data.items,
                        placeholder: "Seleccione una facultad"
                    });

                    select.faculty.events();
                });
            },
            events: function () {
                $("#faculty").on("change", function () {
                    $(this).valid();

                    var facultyId = $("#faculty").val();

                    select.career.load(facultyId);
                });
            }
        },
        career: {
            init: function () {
                $("#career").select2({
                    placeholder: "Seleccione una Escuela",
                    disabled: true
                });

                select.career.events();
            },
            load: function (faculty) {
                $.ajax({
                    url: `/facultades/${faculty}/carreras/get`.proto().parseURL()
                }).done(function (data) {

                    $("#career").empty();

                    $("#career").select2({
                        placeholder: "Seleccione una Escuela",
                        data: data.items,
                        disabled: false
                    });

                    $("#career").trigger("change");
                });
            },
            events: function () {
                $("#career").on("change", function () {
                    $(this).valid();

                    var careerId = $("#career").val();

                    select.academicProgram.load(careerId);
                });
            }
        },
        academicProgram: {
            init: function () {
                $("#academicProgram").select2({
                    placeholder: "Seleccione un Programa",
                    disabled: true
                });

                select.academicProgram.events();
            },
            load: function (careerId) {
                $.ajax({
                    url: `/carrera/${careerId}/programas-academicos/get`.proto().parseURL()
                }).done(function (data) {

                    $("#academicProgram").empty();

                    $("#academicProgram").select2({
                        placeholder: "Seleccione un programa",
                        data: data.items,
                        disabled: false,
                        allowClear: true
                    });
                });
            },
            events: function () {
                $("#academicProgram").on("change", function () {
                    $(this).valid();
                });
            }
        },
        studyRegime: {
            init: function () {
                $("#regime").select2({
                    placeholder: "Seleccione un régimen",
                    minimumResultsForSearch: -1
                });
            }
        }
    };

    var datepicker = {
        init: function () {
            $("#ValidityStart").datepicker().on("changeDate", function (e) {
                $("#ValidityEnd").datepicker("setStartDate", e.date);
            });

            $("#ValidityEnd").datepicker().on("changeDate", function (e) {
                $("#ValidityStart").datepicker("setEndDate", e.date);
            });

            $("#CreationResolutionDate").datepicker({
                endDate: "0d"
            });

            $("#AprobeResolutionDate").datepicker({
                endDate: "0d"
            });

            $("#UniversityAssemblyResolutionDate").datepicker({
                endDate: "0d"
            });
        }
    }


    return {
        init: function () {
            select.init();
            datepicker.init();
        },
        resetForm: function () {
            form.reset();
        }
    }
}();

$(function () {
    CurriculumAdd.init();
})