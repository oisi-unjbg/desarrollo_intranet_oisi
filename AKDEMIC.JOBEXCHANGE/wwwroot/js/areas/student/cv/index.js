var CurriculumVitae = function () {
    var curriculumVitaeId = $("#CurriculumVitaeId").val();
    var modal = {
        curriculumvitae: {
            load: function () {
                $.ajax({
                    url: `/estudiante/curriculum/obtener-detalle-cv/${curriculumVitaeId}`,
                    type: "GET",
                }).done(function (result) {
                    $("#edit-description-cv-form input[name=DriverLicenseCode]").val(result.driverLicenseCode);
                    $("#edit-description-cv-form input[name=DriverLicenseCategory]").val(result.driverLicenseCategory);
                    $("#edit-description-cv-form select[name=TiutionStatus]").val(result.tiutionStatus).trigger("change");
                    $("#edit-description-cv-form input[name=TiutionNumber]").val(result.tiutionNumber);
                    $("#edit-description-cv-form input[name=PhoneNumber]").val(result.phoneNumber);
                    $("#edit-description-cv-form textarea[name=Description]").val(result.description);
                    $("#edit-description-cv-form input[name=Linkedin]").val(result.linkedin);

                    if (result.description == null) {
                        $("#description-cv").html(`No se ha agregado una descripción.`);
                    } else {
                        $("#description-cv").html(`${result.description}`);
                    }

                    if (result.linkedin == null) {
                        $("#linkedin-cv").html(`No se ha agregado un perfil de LinkedIn.`);
                    } else {
                        $("#linkedin-cv").html(`${result.linkedin}`);
                    }
                }).fail(function (error) {

                }).always(function () {

                });
            }
        },
        init: function () {
            this.curriculumvitae.load();
        }
    }
    
    var datepickers = function () {
        $("#StartDate").datepicker();
        $("#EndDate").datepicker();
        $("#StartDateEdit").datepicker();
        $("#EndDateEdit").datepicker();

        $("#StartDate").on('change', function () {
            $(this).valid();
        });
        $("#EndDate").on('change', function () {
            $(this).valid();
        });
        $("#StartDateEdit").on('change', function () {
            $(this).valid();
        });
        $("#EndDateEdit").on('change', function () {
            $(this).valid();
        });


        $("#StartDate").datepicker({
            clearBtn: true,
            orientation: "bottom",
            format: _app.constants.formats.datepicker
        }).on("changeDate", function (e) {
            $("#EndDate").datepicker("setStartDate", moment(e.date).toDate());
        });

        $("#EndDate").datepicker({
            clearBtn: true,
            orientation: "bottom",
            format: _app.constants.formats.datepicker
        }).on("changeDate", function (e) {
            $("#StartDate").datepicker("setEndDate", e.date);
            
        });


        $("#StartDateEdit").datepicker({
            clearBtn: true,
            orientation: "bottom",
            format: _app.constants.formats.datepicker
        }).on("changeDate", function (e) {
            $("#EndDateEdit").datepicker("setStartDate", moment(e.date).toDate());            
        });

        $("#EndDate").datepicker({
            clearBtn: true,
            orientation: "bottom",
            format: _app.constants.formats.datepicker
        }).on("changeDate", function (e) {
            $("#StartDateEdit").datepicker("setEndDate", e.date);
        });


    };

    var select = {
        init: function () {
            this.cv_select2();
            this.tiutionstatus.init();
        },
        tiutionstatus: {
            init: function () {
                $("#TiutionStatus").select2();
            }
        },
        cv_select2: function () {
            $.ajax({
                type: 'GET',
                url: `/estudiante/curriculum/obtener-empresas`.proto().parseURL(),
                success: function (dataList) { 

                    var object = new Option("Otra empresa", "0");
                    object.selected = true;
                    //var object = { id: , text: "" };                    
                    //dataList.unshift(object);
                    $("select[name = 'enterprise']").select2({
                        data: dataList,
                        placeholder: "Seleccione una opción",
                    }).prepend(object);
                    //$("#id")
                    //$("#id")
                }
            });

            $("#enterprise").on('change', function () {
                var current = $(this).val();
                if (current === "0") {
                    $("#OtherCompany").prop("disabled", false);
                
                } else {
                    $("#OtherCompany").val('');
                    $("#OtherCompany").prop("disabled", true);
                  
                }
                
            });

            $("#enterpriseEdit").on('change', function () {
                var current = $(this).val();
                if (current === "0") {
                    $("#OtherCompanyEdit").prop("disabled", false);
                   
                } else {
                    $("#OtherCompanyEdit").val('');
                    $("#OtherCompanyEdit").prop("disabled", true);
                  
                }

            });

            $("#btnDownloaduploadImageFrm").on('click', function () {
                var $btn = $(this);
                //$btn.addLoader();
                var id = $btn.data('id');                
                window.open(`/estudiante/curriculum/descargar-cv-subido/${id}`.proto().parseURL(), '_blank');
                //$.fileDownload(
                //    `)
                //    .always(function () {
                //        $btn.removeLoader();
                //    }).done(function () {
                //        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                //    }).fail(function () {
                //        toastr.error("No se pudo descargar el archivo", "Error");
                //    });
               
            });
        }
    };

    var validate = function () {
        $("#experience-form").validate({
            submitHandler: function (form) {
                $("#btnAddExperience").addLoader();
                $.ajax({
                    type: 'POST',
                    url: `/estudiante/curriculum/guardar-experiencia-laboral`.proto().parseURL(),
                    data: $(form).serialize(),
                    success: function (data) {
                        $("#addExperience").modal('hide');
                        pagination();
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    },
                    error: function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                    },
                    complete: function () {
                        $("#btnAddExperience").removeLoader();
                    }
                });

            }

        });
        $("#edit-experience-form").validate({
           
            submitHandler: function (form) {
                $("#btnEditExperience").addLoader();
                $.ajax({
                    type: 'POST',
                    url: `/estudiante/curriculum/editar-experiencia-laboral`.proto().parseURL(),
                    data: $(form).serialize(),
                    success: function (data) {
                        $("#editExperience").modal('hide');
                        pagination();
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    },
                    error: function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                    },
                    complete: function () {
                        $("#btnEditExperience").removeLoader();
                    }
                });

            }

        });
        $("#edit-description-cv-form").validate({
            submitHandler: function (form , e) {               
                $("#btnEditCv").addLoader();
                e.preventDefault();
                let formData = new FormData(form);
                $.ajax({
                    url: $(form).attr("action"),
                    type: "POST",
                    data: formData,
                    contentType: false,
                    processData: false,
                }).done(function () {
                    $("#editDescriptionCV").modal('hide');
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    $("#btnEditCv").removeLoader();
                    modal.curriculumvitae.load();
                }).fail(function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                    $("#btnEditCv").removeLoader();
                }).always(function () {

                });
            }

        });
        $("#uploadImageFrm").validate({
            submitHandler: function (form) {
                var formData = new FormData($(form).get(0));
                var btn = $("#btnuploadImageFrm");
                btn.addLoader();
                event.preventDefault();
                $.ajax({
                    type: 'POST',
                    url: `/estudiante/curriculum/guardar-cv`.proto().parseURL(),
                    data: formData,
                    contentType: false,
                    processData: false,
                    success: function (id) {
                        $("#btnDownloaduploadImageFrm").remove();
                        $("#footer-cv-download").append(
                            ` <button type="button" id="btnDownloaduploadImageFrm" data-id=${id} class="btn btn-success ladda-button" data-style="slide-down">
                                    <span class="ladda-label">Descargar</span>
                              </button>
                            `
                        );
                        $("#btnDownloaduploadImageFrm").on('click', function () {
                            var $btn = $(this);
                            //$btn.addLoader();
                            var id = $btn.data('id');
                            window.open(`/estudiante/curriculum/descargar-cv-subido/${id}`.proto().parseURL(), '_blank');
                            //$.fileDownload(
                            //    `)
                            //    .always(function () {
                            //        $btn.removeLoader();
                            //    }).done(function () {
                            //        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                            //    }).fail(function () {
                            //        toastr.error("No se pudo descargar el archivo", "Error");
                            //    });

                        }); toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    },
                    error: function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                    },
                    complete: function () {
                        btn.removeLoader();
                    }
                });

            }

        });
    };

    var extension = function () {
        $('#CurrentWork').change(function () {
            if ($(this).is(":checked")) {
                $(this).next().val(1);
                $("#EndDate").val('');
                $("#EndDate").prop("disabled", true);
            } else {
                $(this).next().val(0);
                $("#EndDate").prop("disabled", false);     
            }            
        });

        $('#CurrentWorkEdit').change(function () {
            if ($(this).is(":checked")) {
                $(this).next().val(1);
                $("#EndDateEdit").val('');
                $("#EndDateEdit").prop("disabled", true);
            } else {
                $(this).next().val(0);
                $("#EndDateEdit").prop("disabled", false);
            }
        });     

        $(document).on('change', '#Document', function (event) {
            $("#Document").valid();
            $(this).next('.custom-file-label').html(event.target.files[0].name);
        });
        
    };

    var events = function () {
        $("#addExperienceButton").on("click", function () {
            $("#enterprise").val(0).trigger("change");
            $("#EndDate").prop("disabled", false);
            $("#experience-form").resetForm();
            $("#addExperience").modal("show");
        });
        $(".col-4 img").on('click', function () {
            $(".col-4 img").removeClass('seleccionado');
            $(this).addClass('seleccionado');
            $("#generateCV").attr('disabled', false);
        });
        $(".btn-delete").on('click', function () {
                var dataId = $(this).data("id");
                swal({
                    title: "¿Está seguro?",
                    text: "El registro será eliminado",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Sí, eliminarlo",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar",
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise(() => {
                            $.ajax({
                                url: `/estudiante/curriculum/eliminar-experiencia-laboral`.proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: dataId
                                },
                                success: function () {
                                    pagination();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "El registro ha sido eliminado con éxito",
                                        confirmButtonText: "Excelente"
                                    });
                                },
                                error: function () {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: "Al parecer el registro tiene información relacionada"
                                    });
                                }
                            });
                        });
                    }
                });
            });
        $(".btn-edit").on('click', function () {
            var dataId = $(this).data("id");
            $("#editExperience").modal('show');
            $.ajax({
                type: 'GET',
                url: `/estudiante/curriculum/obtener-experiencia-laboral/${dataId}`.proto().parseURL(),
                success: function (experienceInfo) {
                    $("#edit-experience-form input[name='Id']").val(experienceInfo.id);
                    if (experienceInfo.enterprise !== null) {
                        $("#edit-experience-form select[name='enterprise']").val(experienceInfo.enterprise).trigger('change');
                 
                    } else {
                        $("#edit-experience-form select[name='enterprise']").val(0).trigger('change');
                         
                    }                    
                    $("#edit-experience-form input[name='OtherCompany']").val(experienceInfo.companyName);
                    $("#edit-experience-form input[name='Position']").val(experienceInfo.position);
                    $("#edit-experience-form input[name='Area']").val(experienceInfo.area);
                    $("#edit-experience-form textarea[name='Description']").val(experienceInfo.description);
                    $("#edit-experience-form input[name='StartDate']").val(experienceInfo.startDate);
                    $("#edit-experience-form input[name='EndDate']").val(experienceInfo.endDate);
                    if (experienceInfo.currentWork === true) {
                        $("#edit-experience-form input[id='CurrentWorkEdit']")[0].checked = true;
                        $("#edit-experience-form input[id='CurrentWorkEdit']").trigger('change');
                    }
                    else {
                        $("#edit-experience-form input[id='CurrentWorkEdit']")[0].checked = false;
                        $("#edit-experience-form input[id='CurrentWorkEdit']").trigger('change');
                    }
                    if (experienceInfo.isPrivate) {
                        $("#edit-experience-form input[id='option1']")[0].checked = true;
                        $("#edit-experience-form input[id='option2']")[0].checked = false;
                    } else {
                        $("#edit-experience-form input[id='option1']")[0].checked = false;
                        $("#edit-experience-form input[id='option2']")[0].checked = true;
                    }
                }
            });
        });
    };

    var pagination = function () {        
        var container = $("#pagination");
        var options = {
            dataSource: function (done) {
                $.ajax({
                    type: 'GET',
                    url: `/estudiante/curriculum/obtener-estudiantes-experiencias-laborales`.proto().parseURL(),
                    success: function (dataList) {
                        done(dataList);
                    }
                });
            },
            pageSize: 5,
            className: 'paginationjs-theme-blue',
            callback: function (response, pagination) {
                if (response.length > 0) {
                    var dataHTML = '';
                    $.each(response, function (index, item) {
                        dataHTML += `
                    <div class="col-xl-12 col-lg-12 col-md-12 col-sm-12 col-xs-12 margin-bottom-40" style="display:flex;">

                    <div class="col-lg-3 hidden-md-down" style="height: 230px; display: flex;">
                            <img src="${item.image}" style="min-width: 80%; max-width: 100%; max-height: 100%; object-fit: contain; margin: auto;">
                    </div>
                    <div class="col-lg-9 col-md-12 col-sm-12 col-xs-12" style="margin-top: 65px;">
                        <div style="display:relative">
                            <div class="" style="display: inline-block; align-items: baseline">
                                <div class="experience-title">${item.companyName}</div>                                        
                            </div>
                            <button data-id='${item.id}' style="display: inline-block; position: absolute;  right: 56px;  bottom: 140px;" class="btn btn-info btn-sm btn-edit"><i class="fa fa-edit"></i></button>
                            <button data-id='${item.id}' style="display: inline-block; position: absolute;  right: 13px;  bottom: 140px;" class="btn btn-danger btn-sm btn-delete"><i class="fa fa-trash"></i></button>
                        </div>
                        <hr class="experience-hr">
                        <div class="row">
                            <div class="col-lg-4 col-md-4 col-sm-5">
                                <b>Tiempo laboral:</b>
                                    <p>${item.startDate} - ${item.currentWork ? `Actualidad` : item.endDate}  </p>
                                <b>Area de trabajo:</b>
                                <p style="word-break:break-word; white-space:pre-line">${item.area}</p>
                        
                            </div>
                            <div class="col-lg-8 col-md-8 col-sm-7">
                                <b>Tareas desarrolladas:</b>
                                <p style="word-break:break-word">${item.description}</p>
                            </div>
                        </div>
                
                        </div>
                     </div>`;

                    });
                    $("#lstDataSource").html(dataHTML);
                } else {
                    $("#lstDataSource").html('No existe datos');
                }
                events();
            }

        };
        container.pagination(options);          

    };

    var generationCV = function () {
        $("#generateCV").on('click', function (e) {
            e.preventDefault();
            $(this).addLoader();
            var cv_type = $(".col-4 img.seleccionado").data('cv');
            window.open(`/estudiante/curriculum/generar-cv/${cv_type}`.proto().parseURL());
            $(this).removeLoader();            
        });
    };
    return {
        init: function () {
            modal.init();
            pagination();
            datepickers();
            select.init();
            validate();
            extension();
            generationCV();
            events();
        }
    };
}();

$(function () {
    CurriculumVitae.init();
});