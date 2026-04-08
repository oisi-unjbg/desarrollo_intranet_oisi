var profileStudentManagement = function () {
    var id = $("#UserId").val();
    var PrimaryTable = ` <table id='tablePrimary' style="margin-left: 10px;"></table>`;
    var SecondaryTable = `<table id='tableSecondary' style="margin-left: 10px;"></table>`;
    var SuperiorTable = ` <table id='tableSuperior' style="margin-left: 10px;"></table>`;

    var arrayAcademicList = [];
    var arrayDegreeList = [];
    var abilityList = [];
    var languageList = [];
    var counter = 0;
    var counterDegree = 0;
    var counteAbility = 0;
    var counteLanguage = 0;
    var sectionData = {
        init: function () {
            this.workShop.init();
        },
        workShop: {
            init: function () {
                this.load();
            },
            clear: function () {
                $("#CoursesContent").html("");
                $("#CongressContent").html("");
                $("#WorkShopContent").html("");
                $("#ConferenceContent").html("");
            },
            load: function () {
                this.clear();
                $.ajax({
                    type: 'GET',
                    url: `/estudiante/perfil/estudios-complementarios/lista`.proto().parseURL(),
                    success: function (result) {
                        if (result.length > 0) {
                            for (var i = 0; i < result.length; i++) {
                                //Curso
                                if (result[i].type === 1) {
                                    $("#CoursesContent").append(
                                        `<div style="display:flex; justify-content: space-between; margin: 5px 0px 5px 0px;">
                                            <label style="margin-top:6px; margin-right:10px;" class="pull-left">${result[i].institution}
                                                <i style="margin-left: 10px;" class="fa fa-calendar-alt"></i> ${result[i].startDate}  -  ${result[i].endDate}
                                            </label>
                                            <button type='button' data-id=${result[i].id}  class="btn btn-danger btn-sm btn-deleteComplementaryStudy"><i class="fa fa-trash"></i></button>
                                        </div>`);
                                }
                                //Congreso
                                else if (result[i].type === 2) {
                                    $("#CongressContent").append(
                                        `<div style="display:flex; justify-content: space-between; margin: 5px 0px 5px 0px;">
                                            <label style="margin-top:6px; margin-right:10px;" class="pull-left">${result[i].institution}
                                                <i style="margin-left: 10px;" class="fa fa-calendar-alt"></i> ${result[i].startDate}  -  ${result[i].endDate}
                                            </label>
                                            <button type='button' data-id=${result[i].id}  class="btn btn-danger btn-sm btn-deleteComplementaryStudy"><i class="fa fa-trash"></i></button>
                                        </div>`);
                                }
                                //Taller
                                else if (result[i].type === 3) {
                                    $("#WorkShopContent").append(
                                        `<div style="display:flex; justify-content: space-between; margin: 5px 0px 5px 0px;">
                                            <label style="margin-top:6px; margin-right:10px;" class="pull-left">${result[i].institution}
                                                <i style="margin-left: 10px;" class="fa fa-calendar-alt"></i> ${result[i].startDate}  -  ${result[i].endDate}
                                            </label>
                                            <button type='button' data-id=${result[i].id}  class="btn btn-danger btn-sm btn-deleteComplementaryStudy"><i class="fa fa-trash"></i></button>
                                        </div>`);
                                }
                                //Conferencia
                                else if (result[i].type === 4) {
                                    $("#ConferenceContent").append(
                                        `<div style="display:flex; justify-content: space-between; margin: 5px 0px 5px 0px;">
                                            <label style="margin-top:6px; margin-right:10px;" class="pull-left">${result[i].institution}
                                                <i style="margin-left: 10px;" class="fa fa-calendar-alt"></i> ${result[i].startDate}  -  ${result[i].endDate}
                                            </label>
                                            <button type='button' data-id=${result[i].id}  class="btn btn-danger btn-sm btn-deleteComplementaryStudy"><i class="fa fa-trash"></i></button>
                                        </div>`);
                                }
                            }

                            sectionData.workShop.events();

                        }


                        if ($("#CoursesContent").find('button').length == 0) {
                            $("#CoursesContent").append(
                                '<label class="pull-left">Aún no ha agregado ningún curso</label>'
                            );
                        }

                        if ($("#CongressContent").find('button').length == 0) {
                            $("#CongressContent").append(
                                '<label class="pull-left">Aún no ha agregado ningún congreso</label>'
                            );
                        }

                        if ($("#WorkShopContent").find('button').length == 0) {
                            $("#WorkShopContent").append(
                                '<label class="pull-left">Aún no ha agregado ningún taller</label>'
                            );
                        }

                        if ($("#ConferenceContent").find('button').length == 0) {
                            $("#ConferenceContent").append(
                                '<label class="pull-left">Aún no ha agregado ninguna conferencia</label>'
                            );
                        }
                    }

                });
            },
            events: function () {
                $("#complementaryStudyContainer .btn-deleteComplementaryStudy").on("click", function () {
                    var id = $(this).data("id");
                    swal({
                        title: "¿Está seguro?",
                        text: "El estudio complementario será eliminado",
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
                                    url: ("/estudiante/perfil/estudios-complementarios/eliminar").proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        id: id
                                    },
                                    success: function () {
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "El estudio complementario ha sido eliminada con éxito",
                                            confirmButtonText: "Excelente"
                                        }).then(sectionData.workShop.load());
                                    },
                                    error: function () {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: "El estudio complementario, tiene data relacionada"
                                        });
                                    }
                                });
                            });
                        }
                    });
                });
            }
        }
    };

    var initFormationAcademic = function () {
        $.ajax({
            type: 'GET',
            url: `/estudiante/perfil/obtener-lista-formación-academica/${id}`.proto().parseURL(),
            success: function (dataList) {
                if (dataList.length > 0) {
                    $("#PrimaryContent").append('<label id="defPrim" class="pull-left">Aún no ha agregado estudios en este nivel</label>');
                    $("#SecondaryContent").append('<label id="defSec" class="pull-left">Aún no ha agregado estudios en este nivel</label>');
                    $("#SuperiorContent").append('<label id="defSup" class="pull-left">Aún no ha agregado estudios en este nivel</label>');
                    for (var i = 0; i < dataList.length; i++) {
                        arrayAcademicList.push({ id: i + 1, description: dataList[i].description, type: dataList[i].type, startYear: dataList[i].startYear, endYear: dataList[i].endYear, isStudying: dataList[i].isStudying });
                        if (dataList[i].type === 1) {
                            if (dataList[i].isStudying === true) {
                                $("#PrimaryContent").append(
                                    `<div style="display:flex;">
                                <label style="margin-top:6px; margin-right:10px;" class="pull-left">${dataList[i].description}
                                <i style="margin-left: 10px;" class="fa fa-calendar-alt"></i> ${dataList[i].startYear}  -  ${dataList[i].endYear}
                                </label>
                                </div>`);
                            } else {
                                $("#PrimaryContent").append(
                                    `<div style="display:flex;">
                                <label style="margin-top:6px; margin-right:10px;" class="pull-left">${dataList[i].description}
                                <i style="margin-left: 10px;" class="fa fa-calendar-alt"></i> ${dataList[i].startYear}  - Hasta la actualidad
                                </label>
                                </div>`);
                            }

                            if ($("#defPrim").length) {
                                $("#defPrim").remove();
                            }
                        }
                        if (dataList[i].type === 2) {
                            if (dataList[i].isStudying === true) {
                                $("#SecondaryContent").append(
                                    `<div style="display:flex;">
                                <label style="margin-top:6px; margin-right:10px;" class="pull-left">${dataList[i].description}
                                <i style="margin-left: 10px;" class="fa fa-calendar-alt"></i> ${dataList[i].startYear}  -  ${dataList[i].endYear}
                                </label>
                                </div>`);
                            } else {
                                $("#SecondaryContent").append(
                                    `<div style="display:flex;">
                                <label style="margin-top:6px; margin-right:10px;" class="pull-left">${dataList[i].description}
                                <i style="margin-left: 10px;" class="fa fa-calendar-alt"></i> ${dataList[i].startYear}  -  Hasta la actualidad
                                </label>
                                </div>`);
                            }

                            if ($("#defSec").length) {
                                $("#defSec").remove();
                            }
                        }
                        if (dataList[i].type === 3) {
                            if (dataList[i].isStudying === true) {
                                $("#SuperiorContent").append(
                                    `<div style="display:flex;">
                                <label style="margin-top:6px; margin-right:10px;" class="pull-left">${dataList[i].description}
                                <i style="margin-left: 10px;" class="fa fa-calendar-alt"></i> ${dataList[i].startYear}  -  ${dataList[i].endYear}
                                </label>
                                </div>`);
                            } else {
                                $("#SuperiorContent").append(
                                    `<div style="display:flex;">
                                <label style="margin-top:6px; margin-right:10px;" class="pull-left">${dataList[i].description}
                                <i style="margin-left: 10px;" class="fa fa-calendar-alt"></i> ${dataList[i].startYear}  -  Hasta la actualidad
                                </label>
                                </div>`);
                            }

                            if ($("#defSup").length) {
                                $("#defSup").remove();
                            }
                        }
                    }
                    counter = arrayAcademicList.length + 1;
                    comefromServer = true;




                }
                else {
                    $("#PrimaryContent").append('<label id="defPrim" class="pull-left">Aún no ha agregado estudios en este nivel</label>');
                    $("#SecondaryContent").append('<label id="defSec" class="pull-left">Aún no ha agregado estudios en este nivel</label>');
                    $("#SuperiorContent").append('<label id="defSup" class="pull-left">Aún no ha agregado estudios en este nivel</label>');
                    comefromServer = false;
                }


            }

        });

    };
    var initDegreeInformation = function () {
        $.ajax({
            type: 'GET',
            url: `/estudiante/perfil/obtener-lista-formación-grados/${id}`.proto().parseURL(),
            success: function (dataList) {
                var dataListDegrees = dataList.listFormationDegree;
                var dataListCertificates = dataList.listCertificates;
                if (dataListDegrees.length === 0 && dataListCertificates.length === 0) {
                    $("#DegreeContent").append(`
                        <label class= "pull-left" > Aún no ha agregado ningún grado o título</label >              
                    `);
                } else {
                    if ($('#DegreeContent').find('label').length) {
                        return false;
                    }
                    for (var i = 0; i < dataListDegrees.length; i++) {
                        arrayDegreeList.push({ id: i + 1, description: dataListDegrees[i].description, institution: dataListDegrees[i].institution, toSend: false });
                        $("#DegreeContent").append(`
                                <div style="margin-bottom:10px;">
                                    <i class="fa fa-graduation-cap m--font-primary"></i>       
                                    <text class="m--font-primary" style="font-weight:bolder; font-size:15px;">${dataListDegrees[i].description}</text>
                                    <br>
                                    <text >Dictado por ${dataListDegrees[i].institution}</text>
                                    <br>
                                </div>`);

                    }
                    counterDegree = dataListDegrees.length;

                    for (var j = 0; j < dataListCertificates.length; j++) {
                        arrayDegreeList.push({ id: counterDegree + 1, description: dataListCertificates[j].description, institution: dataListCertificates[j].institution, toSend: true });
                        $("#DegreeContent").append(`
                                <div style="margin-bottom:10px;">
                                    <i class="fa fa-graduation-cap m--font-primary"></i>       
                                    <text class="m--font-primary" style="font-weight:bolder; font-size:15px;">${dataListCertificates[j].description}</text>
                                    <br>
                                    <text >Dictado por ${dataListCertificates[j].institution}</text>
                                    <br>                                    
                                </div>`);
                        counterDegree++;
                    }
                }
            }

        });
    };
    var initAbilityInformation = function () {
        $.ajax({
            type: 'GET',
            url: `/estudiante/perfil/obtener-lista-habilidades-conocimientos/${id}`.proto().parseURL(),
            success: function (dataList) {
                $("#AbilityContent").html('');
                if (dataList.length === 0) {
                    $("#AbilityContent").append(`<label class="pull-left">Aún no ha agregado ninguna habilidad o conocimiento</label>`);
                } else {
                    if ($('#AbilityContent').find('label').length) {
                        return false;
                    } else {
                        for (var i = 0; i < dataList.length; i++) {
                            var numberObtain = parseInt(dataList[i].levelExperienceId, 10);
                            var percentaje = `${numberObtain * 25}%`;
                            $("#AbilityContent").append(`
                                    <h7 style="padding-top: 15px; padding-left: 0px;">${dataList[i].abilityDescription} &nbsp;&nbsp;&nbsp;&nbsp;<strong>${percentaje}</strong></h7>
                                    <div class="progress">
                                    <div class="progress-bar progress-bar-striped progress-bar-animated " role="progressbar" aria-valuenow='${numberObtain * 25}' aria-valuemax="100" style="width: ${numberObtain * 25}%"></div>
                                    </div>
                                    <br>
                                `);
                        }

                    }
                }
            }

        });
    };
    var initLanguageInformation = function () {
        $.ajax({
            type: 'GET',
            url: `/estudiante/perfil/obtener-lista-idiomas/${id}`.proto().parseURL(),
            success: function (dataList) {
                $("LanguageContent").html('');
                if (dataList.length === 0) {
                    $("#LanguageContent").append(`<label class="pull-left">Aún no ha agregado ningun idioma</label>`);
                } else {
                    if ($('#LanguageContent').find('label').length) {
                        return false;
                    } else {
                        for (var i = 0; i < dataList.length; i++) {
                            var numberObtain = parseInt(dataList[i].levelExperienceId, 10);
                            var percentaje = `${numberObtain * 25}%`;
                            $("#LanguageContent").append(`
                                    <h7 style="padding-top: 15px; padding-left: 0px;">${dataList[i].languageDescription} &nbsp;&nbsp;&nbsp;&nbsp;<strong>${percentaje}</strong></h7>
                                    <div class="progress">
                                    <div class="progress-bar progress-bar-striped progress-bar-animated " role="progressbar" aria-valuenow='${numberObtain * 25}' aria-valuemax="100" style="width: ${numberObtain * 25}%"></div>
                                    </div>
                                    <br>
                                `);
                        }

                    }
                }
            }

        });
    };
    var initCurrentStudentSituation = function () {
        $.ajax({
            type: 'GET',
            url: `/estudiante/perfil/obtener-estado-actual/${id}`.proto().parseURL(),
            success: function (data) {
                $("#CurrentAverageProm").html(`${data.currentAverageProm}`);
                $("#CurrentSituation").html(`${data.currentSituation}`);
            }


        });
    };
    var findWithAttr = function (array, attr, value) {
        for (var i = 0; i < array.length; i += 1) {
            if (array[i][attr] === value) {
                return i;
            }
        }
    };

    var basicInformation = function () {
        $("#edit-profile").validate({
            rules: {
                Phone: {
                    number: true,
                    minlength: 7,
                    maxlength: 9
                }
            },
            submitHandler: function (form) {
                $("#btnEditProfile").addLoader();
                $.ajax({
                    type: 'POST',
                    url: `/estudiante/perfil/guardar_informacion`.proto().parseURL(),
                    data: $(form).serialize(),
                    success: function (data) {
                        $("#EditProfile").modal('hide');
                        $("#s-birthday").html(`${data.birthday}`);
                        $("#s-phone").html(`${data.phone}`);
                        $("#s-civil-status").html(`${data.civilStatus}`);
                        $("#s-email").html(`${data.email}`);
                        $("#s-address").html(data.address);
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        $("#btnEditProfile").removeLoader();
                    },
                    error: function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                        $("#btnEditProfile").removeLoader();
                    }
                });

            }

        });
    };

    var saveImage = function () {
        $("#uploadImageFrm").validate({
            submitHandler: function (form) {
                var formData = new FormData($(form).get(0));
                event.preventDefault();
                $("#btnSaveImage").addLoader();
                $.ajax({
                    type: 'POST',
                    url: `/estudiante/perfil/cambiar-imagen`.proto().parseURL(),
                    data: formData,
                    contentType: false,
                    processData: false,
                    success: function (data) {
                        $("#fotoperfil").modal('hide');
                        $("#currentPicture").attr('src', `${data}`);
                        $("#btnSaveImage").removeLoader();
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    },
                    error: function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                    },
                    complete: function () {
                        $("#btnSaveImage").removeLoader();
                    }
                });

            }

        });
    };

    var academic_level = {
        button: $("#Send"),
        events: {
            add: function (OrganizationName, AcademicLevel, DateInit, DateEnd, IsStudying) {


                if (arrayAcademicList.find(x => x.startYear === DateInit && x.endYear === DateEnd) !== undefined) {
                    toastr.info("No se puede repetir el rango de fechas", _app.constants.toastr.title.info);
                    return false;
                }

                arrayAcademicList.push({ id: counter + 1, description: OrganizationName, type: AcademicLevel, startYear: DateInit, endYear: DateEnd, isStudying: IsStudying });

                switch (parseInt(AcademicLevel, 10)) {
                    case 1:
                        if ($('#contenedorPrimaria').find('label').length) {
                            $('#contenedorPrimaria').find('label').remove();
                        }
                        if (!$('#contenedorPrimaria').find('table').length) {
                            $('#contenedorPrimaria').append(PrimaryTable);
                        }
                        var tablePrimaryAdd = $("#tablePrimary");
                        if (IsStudying) {
                            tablePrimaryAdd.append(`<tr id='${counter + 1}'> <td style="word-break: break-all;">${OrganizationName} ( ${DateInit} - ${DateEnd} )</td> <td><button type='button'  data-todelete=${counter + 1}  class="btn btn-danger btn-sm deleteFormationLevel"><i class="fa fa-trash"></i></button>  </td> </tr>`);
                        } else {
                            tablePrimaryAdd.append(`<tr id='${counter + 1}'> <td style="word-break: break-all;">${OrganizationName} ( ${DateInit} - Hasta la actualidad )</td> <td><button type='button' data-todelete=${counter + 1}  class="btn btn-danger btn-sm deleteFormationLevel"><i class="fa fa-trash"></i></button>  </td> </tr>`);
                        }
                        break;
                    case 2:
                        if ($('#contenedorSecundaria').find('label').length) {
                            $('#contenedorSecundaria').find('label').remove();
                        }
                        if (!$('#contenedorSecundaria').find('table').length) {
                            $('#contenedorSecundaria').append(SecondaryTable);
                        }
                        var tableSecondaryAdd = $("#tableSecondary");
                        if (IsStudying) {
                            tableSecondaryAdd.append(`<tr id='${counter + 1}'> <td style="word-break: break-all;">${OrganizationName} ( ${DateInit} - ${DateEnd} )</td> <td><button type='button'  data-todelete=${counter + 1}  class="btn btn-danger btn-sm deleteFormationLevel"><i class="fa fa-trash"></i></button>  </td> </tr>`);
                        } else {
                            tableSecondaryAdd.append(`<tr id='${counter + 1}'> <td style="word-break: break-all;">${OrganizationName} ( ${DateInit} - Hasta la actualidad )</td> <td><button type='button' data-todelete=${counter + 1}  class="btn btn-danger btn-sm deleteFormationLevel"><i class="fa fa-trash"></i></button>  </td> </tr>`);
                        }
                        break;
                    case 3:
                        if ($('#contenedorSuperior').find('label').length) {
                            $('#contenedorSuperior').find('label').remove();
                        }
                        if (!$('#contenedorSuperior').find('table').length) {
                            $('#contenedorSuperior').append(SuperiorTable);
                        }
                        var tableSuperiorAdd = $("#tableSuperior");
                        if (IsStudying) {
                            tableSuperiorAdd.append(`<tr id='${counter + 1}'> <td style="word-break: break-all;">${OrganizationName} ( ${DateInit} - ${DateEnd} )</td> <td><button type='button'  data-todelete=${counter + 1}  class="btn btn-danger btn-sm deleteFormationLevel"><i class="fa fa-trash"></i></button>  </td> </tr>`);
                        } else {
                            tableSuperiorAdd.append(`<tr id='${counter + 1}'> <td style="word-break: break-all;">${OrganizationName} ( ${DateInit} - Hasta la actualidad )</td> <td><button type='button' data-todelete=${counter + 1}  class="btn btn-danger btn-sm deleteFormationLevel"><i class="fa fa-trash"></i></button>  </td> </tr>`);
                        }
                        break;
                }
                counter++;



            },
            delete: function (counter) {
                var item = arrayAcademicList.find(x => x.id === counter).type;
                var index = findWithAttr(arrayAcademicList, "id", counter);
                arrayAcademicList.splice(index, 1);

                switch (parseInt(item, 10)) {
                    case 1:
                        var rowToDeletePrimary = $(`#tablePrimary tr[id='${counter}']`);
                        rowToDeletePrimary.remove();
                        if (!$(`#tablePrimary`).find('tr').length) {
                            $(`#tablePrimary`).remove();
                            $('#contenedorPrimaria').append(`<label style="margin-left: 15px;" class="pull-left"> Aún no ha agregado estudios en este nivel.</label>`);
                        }
                        break;
                    case 2:
                        var rowToDeleteSecondary = $(`#tableSecondary tr[id='${counter}']`);
                        rowToDeleteSecondary.remove();
                        if (!$(`#tableSecondary`).find('tr').length) {
                            $(`#tableSecondary`).remove();
                            $('#contenedorSecundaria').append(`<label style="margin-left: 15px;" class="pull-left"> Aún no ha agregado estudios en este nivel.</label>`);
                        }
                        break;
                    case 3:
                        var rowToDeleteSuperior = $(`#tableSuperior tr[id='${counter}']`);
                        rowToDeleteSuperior.remove();
                        if (!$(`#tableSuperior`).find('tr').length) {
                            $(`#tableSuperior`).remove();
                            $('#contenedorSuperior').append(`<label style="margin-left: 15px;" class="pull-left"> Aún no ha agregado estudios en este nivel.</label>`);
                        }
                        break;
                }

            }

        },
        actions: function () {
            academic_level.button.on('click', function (e) {
                e.preventDefault();
                var dataOrganizationName = $("#OrganizationName");
                var dataAcademicLevel = $("#AcademicLevel");
                var dataDateInit = $("#DateInit");
                var dataDateEnd = $("#DateEnd");
                var dataIsStudying = $("#IsStudying");
                var boolOrganizationName = dataOrganizationName.valid();
                var boolAcademicLevel = dataAcademicLevel.valid();
                var boolDateInit = dataDateInit.valid();
                var boolIsStudying = dataIsStudying['0'].checked;

                if (boolIsStudying) {
                    dataDateEnd.attr("required", "true");
                    var boolDateEnd = dataDateEnd.valid();
                    if (boolOrganizationName === false || boolAcademicLevel === false || boolDateInit === false || boolDateEnd === false) {
                        return false;
                    } else {
                        dataDateEnd.attr("required", "false");
                        academic_level.events.add(dataOrganizationName.val(), dataAcademicLevel.val(), dataDateInit.val(), dataDateEnd.val(), true);
                    }


                } else {
                    dataDateEnd.attr("required", "false");
                    if (boolOrganizationName === false || boolAcademicLevel === false || boolDateInit === false) {
                        return false;
                    } else {
                        academic_level.events.add(dataOrganizationName.val(), dataAcademicLevel.val(), dataDateInit.val(), dataDateEnd.val(), false);
                    }
                }
                dataOrganizationName.val("");
                dataDateInit.val("");
                dataDateEnd.val("");
                dataIsStudying.prop("checked", false);

            });
            $('#contenedorPrimaria').on('click', '.deleteFormationLevel', function (e) {
                e.preventDefault();
                var dataCounter = $(this).data('todelete');
                academic_level.events.delete(dataCounter);
            });
            $('#contenedorSecundaria').on('click', '.deleteFormationLevel', function (e) {
                e.preventDefault();
                var dataCounter = $(this).data('todelete');
                academic_level.events.delete(dataCounter);
            });
            $('#contenedorSuperior').on('click', '.deleteFormationLevel', function (e) {
                e.preventDefault();
                var dataCounter = $(this).data('todelete');
                academic_level.events.delete(dataCounter);
            });
            $('#SendList').on('click', function () {
                var objectList = new FormData();

                for (var i = 0; i < arrayAcademicList.length; i++) {
                    objectList.append(`ListRendered[${i}].OrganizationName`, arrayAcademicList[i].description);
                    objectList.append(`ListRendered[${i}].AcademicLevel`, arrayAcademicList[i].type);
                    objectList.append(`ListRendered[${i}].DateInit`, arrayAcademicList[i].startYear);
                    objectList.append(`ListRendered[${i}].DateEnd`, arrayAcademicList[i].endYear);
                    objectList.append(`ListRendered[${i}].IsStudying`, arrayAcademicList[i].isStudying);
                }

                $.ajax({
                    type: 'POST',
                    url: `/estudiante/perfil/guardar_formacion_academica/${id}`.proto().parseURL(),
                    processData: false,
                    contentType: false,
                    data: objectList,
                    success: function (dataListR) {
                        $("#EditAcademicFormation").modal('hide');
                        if (dataListR.length > 0) {
                            $("#PrimaryContent").html('');
                            $("#SecondaryContent").html('');
                            $("#SuperiorContent").html('');
                            $("#PrimaryContent").append('<label id="defPrim" class="pull-left">Aún no ha agregado estudios en este nivel</label>');
                            $("#SecondaryContent").append('<label id="defSec" class="pull-left">Aún no ha agregado estudios en este nivel</label>');
                            $("#SuperiorContent").append('<label id="defSup" class="pull-left">Aún no ha agregado estudios en este nivel</label>');
                            for (var i = 0; i < dataListR.length; i++) {
                                if (dataListR[i].type === 1) {
                                    if (dataListR[i].isStudying === true) {
                                        $("#PrimaryContent").append(
                                            `<div style="display:flex;">
                                <label style="margin-top:6px; margin-right:10px;" class="pull-left">${dataListR[i].description}
                                <i style="margin-left: 10px;" class="fa fa-calendar-alt"></i> ${dataListR[i].startYear}  -  ${dataListR[i].endYear}
                                </label>
                                </div>`);
                                    } else {
                                        $("#PrimaryContent").append(
                                            `<div style="display:flex;">
                                <label style="margin-top:6px; margin-right:10px;" class="pull-left">${dataListR[i].description}
                                <i style="margin-left: 10px;" class="fa fa-calendar-alt"></i> ${dataListR[i].startYear}  - Hasta la actualidad </label>
                                </div>`);
                                    }

                                    if ($("#defPrim").length) {
                                        $("#defPrim").remove();
                                    }
                                }
                                if (dataListR[i].type === 2) {
                                    if (dataListR[i].isStudying === true) {
                                        $("#SecondaryContent").append(
                                            `<div style="display:flex;">
                                <label style="margin-top:6px; margin-right:10px;" class="pull-left">${dataListR[i].description}
                                <i style="margin-left: 10px;" class="fa fa-calendar-alt"></i> ${dataListR[i].startYear}  -  ${dataListR[i].endYear}
                                </label>
                                </div>`);
                                    } else {
                                        $("#SecondaryContent").append(
                                            `<div style="display:flex;">
                                <label style="margin-top:6px; margin-right:10px;" class="pull-left">${dataListR[i].description}
                                <i style="margin-left: 10px;" class="fa fa-calendar-alt"></i> ${dataListR[i].startYear}  -  Hasta la actualidad
                                </label>
                                </div>`);
                                    }

                                    if ($("#defSec").length) {
                                        $("#defSec").remove();
                                    }
                                }
                                if (dataListR[i].type === 3) {
                                    if (dataListR[i].isStudying === true) {
                                        $("#SuperiorContent").append(
                                            `<div style="display:flex;">
                                <label style="margin-top:6px; margin-right:10px;" class="pull-left">${dataListR[i].description}
                                <i style="margin-left: 10px;" class="fa fa-calendar-alt"></i> ${dataListR[i].startYear}  -  ${dataListR[i].endYear}
                                </label>
                                </div>`);
                                    } else {
                                        $("#SuperiorContent").append(
                                            `<div style="display:flex;">
                                <label style="margin-top:6px; margin-right:10px;" class="pull-left">${dataListR[i].description}
                                <i style="margin-left: 10px;" class="fa fa-calendar-alt"></i> ${dataListR[i].startYear}  -  Hasta la actualidad
                                </label>
                                </div>`);
                                    }

                                    if ($("#defSup").length) {
                                        $("#defSup").remove();
                                    }
                                }
                            }

                        }
                        else {
                            $("#PrimaryContent").html('');
                            $("#SecondaryContent").html('');
                            $("#SuperiorContent").html('');
                            $("#PrimaryContent").append('<label id="defPrim" class="pull-left">Aún no ha agregado estudios en este nivel</label>');
                            $("#SecondaryContent").append('<label id="defSec" class="pull-left">Aún no ha agregado estudios en este nivel</label>');
                            $("#SuperiorContent").append('<label id="defSup" class="pull-left">Aún no ha agregado estudios en este nivel</label>');

                        }

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    },
                    error: function (error) {

                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);

                    }

                });
            });
        }
    };

    var degree = {
        button: $("#AddDegree"),
        events: {
            add: function (Description, Institution, ToSend) {

                if ($('#contenedorGrados').find('label').length) {
                    $('#contenedorGrados').html('');
                }
                arrayDegreeList.push({ id: counterDegree + 1, description: Description, institution: Institution, toSend: ToSend });
                $('#contenedorGrados').append(`
                            <div data-container=${counterDegree + 1} class="padding-bottom-15 col-lg-12 col-md-12 col-sm-12 col-xl-12 col-xs-12 padding-left-0" style="max-width:438px;">
                                                <div style="display:inline-block; max-width:358px;"><text style="font-weight:bolder; font-size:15px; word-break: break-word" class="padding-left-0">${Description}</text>
                                                <br>
                                                <text class="padding-left-0" style="word-break: break-word">Dictado por ${Institution}</text></div>                                                
                                                <button type='button' style="margin-bottom: 25px; margin-left: 10px;" data-todelete=${counterDegree + 1}  class="btn btn-danger btn-sm deleteDegreeInformation"><i class="fa fa-trash"></i></button>                            
                            </div>                            
                        `);

                counterDegree++;

            },
            delete: function (counterDegree) {

                var index = findWithAttr(arrayDegreeList, "id", counterDegree);
                arrayDegreeList.splice(index, 1);

                $(`#contenedorGrados div[data-container="${counterDegree}"]`).remove();
                if (!$('#contenedorGrados').find('label').length && arrayDegreeList.length === 0) {
                    $('#contenedorGrados').append(`<label style="margin-left: 15px;" class= "pull-left" > Aún no ha agregado ningún grado o título</label >`);
                }


            }
        },
        actions: function () {
            degree.button.on('click', function (e) {
                e.preventDefault();
                var dataDescriptionDegree = $("#DescriptionDegree");
                var dataInstitutionDegree = $("#InstitutionDegree");
                var boolDescriptionDegree = dataDescriptionDegree.valid();
                var boolInstitutionDegree = dataInstitutionDegree.valid();

                if (boolDescriptionDegree === false || boolInstitutionDegree === false) {
                    return false;
                }
                else {
                    degree.events.add(dataDescriptionDegree.val(), dataInstitutionDegree.val(), true);
                    dataDescriptionDegree.val("");
                    dataInstitutionDegree.val("");
                }

            });

            $('#contenedorGrados').on('click', '.deleteDegreeInformation', function (e) {
                e.preventDefault();
                var dataCounter = $(this).data('todelete');
                degree.events.delete(dataCounter);
            });
            $('#SendDegreeList').on('click', function () {
                var objectList = new FormData();

                for (var i = 0; i < arrayDegreeList.length; i++) {

                    objectList.append(`ListRendered[${i}].DescriptionDegree`, arrayDegreeList[i].description);
                    objectList.append(`ListRendered[${i}].InstitutionDegree`, arrayDegreeList[i].institution);
                    objectList.append(`ListRendered[${i}].ToSend`, arrayDegreeList[i].toSend);
                }
                $.ajax({
                    type: 'POST',
                    url: `/estudiante/perfil/guardar_grados_titulos/${id}`.proto().parseURL(),
                    processData: false,
                    contentType: false,
                    dataType: "json",
                    data: objectList,
                    success: function (dataListDegree) {
                        $("#EditDegree").modal('hide');
                        if (dataListDegree.length > 0) {
                            $("#DegreeContent").html('');
                            for (var i = 0; i < dataListDegree.length; i++) {
                                $("#DegreeContent").append(`
                                <div style="margin-bottom:10px;">
                                    <i class="fa fa-graduation-cap m--font-primary"></i>       
                                    <text class="m--font-primary" style="font-weight:bolder; font-size:15px;">${dataListDegree[i].description}</text>
                                    <br>
                                    <text >Dictado por ${dataListDegree[i].institution}</text>
                                    <br>
                                </div>                          
                        `);
                            }

                        } else {
                            $("#DegreeContent").html('');
                            $("#DegreeContent").append(`
                                <div id="DegreeDefault"><label class= "pull-left" > Aún no ha agregado ningún grado o título</label ></div>                        
                            `);
                        }

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    },
                    error: function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    }

                });
            });
        }
    };

    var ability = {
        button: $("#AddAbility"),
        events: {
            add: function (AbilityDescription, LevelExperience, AbilityId, LevelExperienceId) {
                if (AbilityId === undefined || AbilityId === null || AbilityDescription === undefined || AbilityDescription === null) {
                    return false;
                }
                if ($('#lstAbilitiesServer').find('label').length) {
                    $('#lstAbilitiesServer').html('');
                }
                var existDiv = false;
                var objectReference = null;

                var List = $("#lstAbilitiesServer");
                var dataAbilityDescription = $("#AbilityId");
                if (abilityList.length === 0) {
                    abilityList.push({ id: counteAbility + 1, abilityDescription: AbilityDescription, levelExperience: LevelExperience, abilityid: AbilityId, levelexperienceid: LevelExperienceId });
                    $('#lstAbilitiesServer').append(`
                            <div style="display: inline-block;" data-ability='${dataAbilityDescription.val()}' data-container='${counteAbility + 1}'>
                            <span style="margin-right: 5px; display: inline-block !important; margin-bottom: 5px; background-color: #EEEEEE; border-color: #EEEEEE; border: 1px solid transparent; border-radius: .25rem; padding: 7px 16px; line-height: 1.7;">
                            ${AbilityDescription} | ${LevelExperience}
                            <button data-id='${counteAbility + 1}' class="deleteAbility"  style="border-color: transparent; background-color: transparent; margin: 0px; padding: 0px; margin-left: 8px;cursor:pointer;"> x </button></span>                           
                            </div>
                        `);
                    counteAbility++;
                }
                else {
                    for (var p = 0; p <= List[0].childElementCount - 1; p++) {
                        if (List.children()[p].dataset.ability === AbilityId) {
                            objectReference = List.children(p)[p];
                            existDiv = true;
                        }
                    }
                    if (existDiv) {

                        var index = findWithAttr(abilityList, "abilityid", objectReference.dataset.ability);
                        abilityList[index].abilityDescription = AbilityDescription;
                        abilityList[index].levelExperience = LevelExperience;
                        abilityList[index].levelexperienceid = LevelExperienceId;
                        objectReference.innerHTML = `
                            <span style="margin-right: 5px; display: inline-block !important; margin-bottom: 5px; background-color: #EEEEEE; border-color: #EEEEEE; border: 1px solid transparent; border-radius: .25rem; padding: 7px 16px; line-height: 1.7;">
                            ${AbilityDescription} | ${LevelExperience}
                            <button data-id='${abilityList[index].id}' class="deleteAbility"  style="border-color: transparent; background-color: transparent; margin: 0px; padding: 0px; margin-left: 8px;cursor:pointer;"> x </button></span>                           
                        `;


                    } else {
                        abilityList.push({ id: counteAbility + 1, abilityDescription: AbilityDescription, levelExperience: LevelExperience, abilityid: AbilityId, levelexperienceid: LevelExperienceId });
                        $('#lstAbilitiesServer').append(`
                            <div style="display: inline-block;" data-ability='${dataAbilityDescription.val()}' data-container='${counteAbility + 1}'>
                            <span style="margin-right: 5px; display: inline-block !important; margin-bottom: 5px; background-color: #EEEEEE; border-color: #EEEEEE; border: 1px solid transparent; border-radius: .25rem; padding: 7px 16px; line-height: 1.7;">
                            ${AbilityDescription} | ${LevelExperience}
                            <button data-id='${counteAbility + 1}' class="deleteAbility"  style="border-color: transparent; background-color: transparent; margin: 0px; padding: 0px; margin-left: 8px;cursor:pointer;"> x </button></span>                           
                            </div>
                        `);
                        counteAbility++;
                    }
                    existDiv = false;
                }



            },
            delete: function (counteAbility) {

                var index = findWithAttr(abilityList, "id", counteAbility);
                abilityList.splice(index, 1);

                $(`#lstAbilitiesServer div[data-container="${counteAbility}"]`).remove();
                if (!$('#lstAbilitiesServer').find('label').length && abilityList.length === 0) {
                    $('#lstAbilitiesServer').append(`<label class="pull-left">Aún no ha agregado ninguna habilidad o conocimiento</label>`);
                }

            }
        },
        actions: function () {
            ability.button.on('click', function (e) {
                e.preventDefault();
                ability.events.add($("#AbilityId option:selected").html(), $("#LevelExperience option:selected").html(), $("#AbilityId").val(), $("#LevelExperience").val());
            });

            $('#lstAbilitiesServer').on('click', '.deleteAbility', function (e) {
                e.preventDefault();
                var dataCounter = $(this).data('id');
                ability.events.delete(dataCounter);
            });
            $('#SendAbilityList').on('click', function () {
                var objectList = new FormData();

                for (var i = 0; i < abilityList.length; i++) {
                    objectList.append(`ListRendered[${i}].AbilityId`, abilityList[i].abilityid);
                    objectList.append(`ListRendered[${i}].LevelExperienceId`, abilityList[i].levelexperienceid);
                }
                $.ajax({
                    type: 'POST',
                    url: `/estudiante/perfil/guardar_habilidades/${id}`.proto().parseURL(),
                    processData: false,
                    contentType: false,
                    data: objectList,
                    success: function (dataListAbilities) {
                        $("#EditAbilityInformation").modal('hide');
                        $("#AbilityContent").html('');
                        if (dataListAbilities.length === 0) {
                            $("#AbilityContent").append(`<label class="pull-left">Aún no ha agregado ninguna habilidad o conocimiento</label>`);
                        } else {
                            if ($('#AbilityContent').find('label').length) {
                                $("#AbilityContent").append(`<label class="pull-left">Aún no ha agregado ninguna habilidad o conocimiento</label>`);
                            } else {
                                for (var i = 0; i < dataListAbilities.length; i++) {
                                    var numberObtain = parseInt(dataListAbilities[i].levelExperienceId, 10);
                                    var percentaje = `${numberObtain * 25}%`;
                                    $("#AbilityContent").append(`
                                    <h7 style="padding-top: 15px; padding-left: 0px;">${dataListAbilities[i].abilityDescription} &nbsp;&nbsp;&nbsp;&nbsp;<strong>${percentaje}</strong></h7>
                                    <div class="progress">
                                    <div class="progress-bar progress-bar-striped progress-bar-animated " role="progressbar" aria-valuenow='${numberObtain * 25}' aria-valuemax="100" style="width: ${numberObtain * 25}%"></div>
                                    </div>
                                    <br>
                                `);
                                }

                            }

                        }

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    },
                    error: function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    }

                });
            });
        }
    };

    var language = {
        button: $("#AddLanguage"),
        events: {
            add: function (LanguageDescription, LevelExperience, LanguageId, LevelExperienceId) {
                if (LanguageId === undefined || LanguageId === null || LanguageDescription === undefined || LanguageDescription === null) {
                    return false;
                }
                if ($('#lstLanguagesServer').find('label').length) {
                    $('#lstLanguagesServer').html('');
                }
                var existDiv = false;
                var objectReference = null;

                var List = $("#lstLanguagesServer");
                var dataLanguageDescription = $("#LanguageId");
                if (languageList.length === 0) {
                    languageList.push({ id: counteLanguage + 1, languageDescription: LanguageDescription, levelExperience: LevelExperience, languageid: LanguageId, levelexperienceid: LevelExperienceId });
                    $('#lstLanguagesServer').append(`
                            <div style="display: inline-block;" data-language='${dataLanguageDescription.val()}' data-container='${counteLanguage + 1}'>
                            <span style="margin-right: 5px; display: inline-block !important; margin-bottom: 5px; background-color: #EEEEEE; border-color: #EEEEEE; border: 1px solid transparent; border-radius: .25rem; padding: 7px 16px; line-height: 1.7;">
                            ${LanguageDescription} | ${LevelExperience}
                            <button data-id='${counteLanguage + 1}' class="deleteAbility"  style="border-color: transparent; background-color: transparent; margin: 0px; padding: 0px; margin-left: 8px;cursor:pointer;"> x </button></span>                           
                            </div>
                        `);
                    counteLanguage++;
                }
                else {
                    for (var p = 0; p <= List[0].childElementCount - 1; p++) {
                        if (List.children()[p].dataset.language === LanguageId) {
                            objectReference = List.children(p)[p];
                            existDiv = true;
                        }
                    }
                    if (existDiv) {

                        var index = findWithAttr(languageList, "languageid", objectReference.dataset.language);
                        languageList[index].languageDescription = LanguageDescription;
                        languageList[index].levelExperience = LevelExperience;
                        languageList[index].levelexperienceid = LevelExperienceId;
                        objectReference.innerHTML = `
                            <span style="margin-right: 5px; display: inline-block !important; margin-bottom: 5px; background-color: #EEEEEE; border-color: #EEEEEE; border: 1px solid transparent; border-radius: .25rem; padding: 7px 16px; line-height: 1.7;">
                            ${LanguageDescription} | ${LevelExperience}
                            <button data-id='${languageList[index].id}' class="deleteLanguage"  style="border-color: transparent; background-color: transparent; margin: 0px; padding: 0px; margin-left: 8px;cursor:pointer;"> x </button></span>                           
                        `;


                    } else {
                        languageList.push({ id: counteLanguage + 1, languageDescription: LanguageDescription, levelExperience: LevelExperience, languageid: LanguageId, levelexperienceid: LevelExperienceId });
                        $('#lstLanguagesServer').append(`
                            <div style="display: inline-block;" data-language='${dataLanguageDescription.val()}' data-container='${counteLanguage + 1}'>
                            <span style="margin-right: 5px; display: inline-block !important; margin-bottom: 5px; background-color: #EEEEEE; border-color: #EEEEEE; border: 1px solid transparent; border-radius: .25rem; padding: 7px 16px; line-height: 1.7;">
                            ${LanguageDescription} | ${LevelExperience}
                            <button data-id='${counteLanguage + 1}' class="deleteLanguage"  style="border-color: transparent; background-color: transparent; margin: 0px; padding: 0px; margin-left: 8px;cursor:pointer;"> x </button></span>                           
                            </div>
                        `);
                        counteLanguage++;
                    }
                    existDiv = false;
                }


            },
            delete: function (counteLanguage) {

                var index = findWithAttr(languageList, "id", counteLanguage);
                languageList.splice(index, 1);

                $(`#lstLanguagesServer div[data-container="${counteLanguage}"]`).remove();
                if (!$('#lstLanguagesServer').find('label').length && languageList.length === 0) {
                    $('#lstLanguagesServer').append(`<label class="pull-left">Aún no ha agregado ningun idioma</label>`);
                }

            }
        },
        actions: function () {
            language.button.on('click', function (e) {
                e.preventDefault();
                language.events.add($("#LanguageId option:selected").html(), $("#LevelExperienceLanguage option:selected").html(), $("#LanguageId").val(), $("#LevelExperienceLanguage").val());
            });

            $('#lstLanguagesServer').on('click', '.deleteLanguage', function (e) {
                e.preventDefault();
                var dataCounter = $(this).data('id');
                language.events.delete(dataCounter);
            });
            $('#SendLanguageList').on('click', function () {
                var objectList = new FormData();

                for (var i = 0; i < languageList.length; i++) {
                    objectList.append(`ListRendered[${i}].LanguageId`, languageList[i].languageid);
                    objectList.append(`ListRendered[${i}].LevelExperienceLanguageId`, languageList[i].levelexperienceid);
                }
                $.ajax({
                    type: 'POST',
                    url: `/estudiante/perfil/guardar_idiomas/${id}`.proto().parseURL(),
                    processData: false,
                    contentType: false,
                    data: objectList,
                    success: function (dataListLanguages) {
                        $("#EditLanguageInformation").modal('hide');
                        $("#LanguageContent").html('');
                        if (dataListLanguages.length === 0) {
                            $("#LanguageContent").append(`<label class="pull-left">Aún no ha agregado ningun idioma</label>`);
                        } else {
                            if ($('#LanguageContent').find('label').length) {
                                $("#LanguageContent").append(`<label class="pull-left">Aún no ha agregado ningun idioma</label>`);
                            } else {
                                for (var i = 0; i < dataListLanguages.length; i++) {
                                    var numberObtain = parseInt(dataListLanguages[i].levelExperienceId, 10);
                                    var percentaje = `${numberObtain * 25}%`;
                                    $("#LanguageContent").append(`
                                    <h7 style="padding-top: 15px; padding-left: 0px;">${dataListLanguages[i].languageDescription} &nbsp;&nbsp;&nbsp;&nbsp;<strong>${percentaje}</strong></h7>
                                    <div class="progress">
                                    <div class="progress-bar progress-bar-striped progress-bar-animated " role="progressbar" aria-valuenow='${numberObtain * 25}' aria-valuemax="100" style="width: ${numberObtain * 25}%"></div>
                                    </div>
                                    <br>
                                `);
                                }

                            }

                        }

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    },
                    error: function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    }

                });
            });
        }
    };

    var modal = {
        init: function () {
            this.studentComplementaryStudy.init();
        },
        studentComplementaryStudy: {
            init: function () {
                this.events();
            },
            create: {
                object: $("#edit-complementary-study-form").validate({
                    submitHandler: function (formElement, e) {
                        $("#btnEditComplementaryStudy").addLoader();
                        e.preventDefault();
                        $.ajax({
                            url: $(formElement).attr("action"),
                            type: "POST",
                            data: $(formElement).serialize()
                        }).done(function () {
                            $(".modal").modal("hide");
                            $(".m-alert").addClass("m--hide");
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            modal.studentComplementaryStudy.create.clear();
                            sectionData.workShop.load();
                        }).fail(function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                            $("#btnEditComplementaryStudy").removeLoader();
                        }).always(function () {

                        });
                    }
                }),
                clear: function () {
                    $("#btnEditComplementaryStudy").removeLoader();
                    modal.studentComplementaryStudy.create.object.resetForm();
                    $("#edit-complementary-study-form select[name=Type]").val(0).trigger("change");
                }
            },
            events: function () {
                $("#EditComplementaryStudyModal").on("hidden.bs.modal", function () {
                    modal.studentComplementaryStudy.create.clear();
                });
            }
        },
        academic_level: function () {
            $("#EditAcademicFormation").on('shown.bs.modal', function () {

                $.ajax({
                    type: 'GET',
                    url: `/estudiante/perfil/obtener-lista-formación-academica/${id}`.proto().parseURL(),
                    success: function (dataList) {
                        $('#contenedorPrimaria').html('');
                        $('#contenedorSecundaria').html('');
                        $('#contenedorSuperior').html('');

                        if (dataList.length === 0) {
                            $("#contenedorPrimaria").append(`<label style="margin-left: 15px;" class= "pull-left" > Aún no ha agregado estudios en este nivel.</label>`);
                            $("#contenedorSecundaria").append(`<label  style="margin-left: 15px;" class= "pull-left" > Aún no ha agregado estudios en este nivel.</label>`);
                            $("#contenedorSuperior").append(`<label style="margin-left: 15px;" class= "pull-left" > Aún no ha agregado estudios en este nivel.</label>`);
                            return false;
                        }


                        arrayAcademicList = [];


                        for (var i = 0; i < dataList.length; i++) {
                            arrayAcademicList.push({ id: counter + 1, description: dataList[i].description, type: dataList[i].type, startYear: dataList[i].startYear, endYear: dataList[i].endYear, isStudying: dataList[i].isStudying });
                            switch (parseInt(dataList[i]["type"], 10)) {
                                case 1:
                                    if (!$('#contenedorPrimaria').find('table').length) {
                                        $("#contenedorPrimaria").append(PrimaryTable);
                                    }
                                    var tablePrimary = $("#tablePrimary");
                                    if (dataList[i].isStudying === true) {
                                        tablePrimary.append(`<tr id='${counter + 1}'> <td style="word-break: break-all;">${dataList[i].description} ( ${dataList[i].startYear} - ${dataList[i].endYear} )</td> <td><button type='button'  data-todelete=${counter + 1}  class="btn btn-danger btn-sm deleteFormationLevel"><i class="fa fa-trash"></i></button>  </td> </tr>`);
                                    } else {
                                        tablePrimary.append(`<tr id='${counter + 1}'> <td style="word-break: break-all;">${dataList[i].description} ( ${dataList[i].startYear} - Hasta la actualidad )</td> <td><button type='button' data-todelete=${counter + 1}  class="btn btn-danger btn-sm deleteFormationLevel"><i class="fa fa-trash"></i></button>  </td> </tr>`);
                                    }

                                    break;
                                case 2:
                                    if (!$('#contenedorSecundaria').find('table').length) {
                                        $("#contenedorSecundaria").append(SecondaryTable);
                                    }
                                    var tableSecondary = $("#tableSecondary");
                                    if (dataList[i].isStudying === true) {
                                        tableSecondary.append(`<tr id='${counter + 1}'> <td style="word-break: break-all;">${dataList[i].description} ( ${dataList[i].startYear} - ${dataList[i].endYear} )</td> <td><button type='button'  data-todelete=${counter + 1}  class="btn btn-danger btn-sm deleteFormationLevel"><i class="fa fa-trash"></i></button>  </td> </tr>`);
                                    } else {
                                        tableSecondary.append(`<tr id='${counter + 1}'> <td style="word-break: break-all;">${dataList[i].description} ( ${dataList[i].startYear} - Hasta la actualidad )</td> <td><button type='button' data-todelete=${counter + 1}  class="btn btn-danger btn-sm deleteFormationLevel"><i class="fa fa-trash"></i></button>  </td> </tr>`);
                                    }

                                    break;
                                case 3:
                                    if (!$('#contenedorSuperior').find('table').length) {
                                        $("#contenedorSuperior").append(SuperiorTable);
                                    }
                                    var tableSuperior = $("#tableSuperior");
                                    if (dataList[i].isStudying === true) {
                                        tableSuperior.append(`<tr id='${counter + 1}'> <td style="word-break: break-all;">${dataList[i].description} ( ${dataList[i].startYear} - ${dataList[i].endYear} )</td> <td><button type='button'  data-todelete=${counter + 1}  class="btn btn-danger btn-sm deleteFormationLevel"><i class="fa fa-trash"></i></button>  </td> </tr>`);
                                    } else {
                                        tableSuperior.append(`<tr id='${counter + 1}'> <td style="word-break: break-all;">${dataList[i].description} ( ${dataList[i].startYear} - Hasta la actualidad )</td> <td><button type='button' data-todelete=${counter + 1}  class="btn btn-danger btn-sm deleteFormationLevel"><i class="fa fa-trash"></i></button>  </td> </tr>`);
                                    }
                                    break;

                            }
                            counter++;
                        }
                        if (!$('#contenedorPrimaria').find("table").length) {
                            $("#contenedorPrimaria").append(`<label id="d1" style="margin-left: 15px;" class= "pull-left" > Aún no ha agregado estudios en este nivel.</label>`);
                        }
                        if (!$('#contenedorSecundaria').find("table").length) {
                            $("#contenedorSecundaria").append(`<label id="d2" style="margin-left: 15px;" class= "pull-left" > Aún no ha agregado estudios en este nivel.</label>`);
                        }
                        if (!$('#contenedorSuperior').find("table").length) {
                            $("#contenedorSuperior").append(`<label id="d3" style="margin-left: 15px;" class= "pull-left" > Aún no ha agregado estudios en este nivel.</label>`);
                        }



                    }

                });


            });

            $("#EditAcademicFormation").on('hidden.bs.modal', function () {
                $("#edit-profile-modal-form").validate().resetForm();
            });


        },
        degree: function () {
            $("#EditDegree").on('shown.bs.modal', function () {

                $.ajax({
                    type: 'GET',
                    url: `/estudiante/perfil/obtener-lista-formación-grados/${id}`.proto().parseURL(),
                    success: function (dataList) {
                        $('#contenedorGrados').html('');
                        var dataListDegrees = dataList.listFormationDegree;
                        var dataListCertificates = dataList.listCertificates;
                        if (dataListDegrees.length === 0 && dataListCertificates.length === 0) {
                            $("#contenedorGrados").append(`<label style="margin-left: 15px;" class= "pull-left" > Aún no ha agregado ningún grado o título</label>`);
                        } else {
                            arrayDegreeList = [];
                            for (var i = 0; i < dataListDegrees.length; i++) {
                                arrayDegreeList.push({ id: i + 1, description: dataListDegrees[i].description, institution: dataListDegrees[i].institution, toSend: false });
                                $('#contenedorGrados').append(`
                                    <div data-container=${counterDegree + 1} class="padding-bottom-15 col-lg-12 col-md-12 col-sm-12 col-xl-12 col-xs-12 padding-left-0" style="max-width:438px;">
                                                        <div style="display:inline-block; max-width:358px;"><text style="font-weight:bolder; font-size:15px; word-break: break-word" class="padding-left-0">${dataListDegrees[i].description}</text>
                                                        <br>
                                                        <text class="padding-left-0" style="word-break: break-word">Dictado por ${dataListDegrees[i].institution}</text></div>                                                                                                        
                                    </div>                            
                                `);

                            }
                            counterDegree = dataListDegrees.length;

                            for (var j = 0; j < dataListCertificates.length; j++) {
                                arrayDegreeList.push({ id: counterDegree + 1, description: dataListCertificates[j].description, institution: dataListCertificates[j].institution, toSend: true });
                                $('#contenedorGrados').append(`
                                    <div data-container=${counterDegree + 1} class="padding-bottom-15 col-lg-12 col-md-12 col-sm-12 col-xl-12 col-xs-12 padding-left-0" style="max-width:438px;">
                                                        <div style="display:inline-block; max-width:358px;"><text style="font-weight:bolder; font-size:15px; word-break: break-word" class="padding-left-0">${dataListCertificates[j].description}</text>
                                                        <br>
                                                        <text class="padding-left-0" style="word-break: break-word">Dictado por ${dataListCertificates[j].institution}</text></div>                                                
                                                        <button type='button' style="margin-bottom: 25px; margin-left: 10px;" data-todelete=${counterDegree + 1}  class="btn btn-danger btn-sm deleteDegreeInformation"><i class="fa fa-trash"></i></button>                            
                                    </div>                            
                                `);
                                counterDegree++;
                            }
                        }
                    }

                });

            });
            $("#EditDegree").on('hidden.bs.modal', function () {
                $("#edit-profile-modal-form-2").validate().resetForm();
            });
        },
        ability: function () {
            $("#EditAbilityInformation").on('shown.bs.modal', function () {

                $.ajax({
                    type: 'GET',
                    url: `/estudiante/perfil/obtener-lista-habilidades-conocimientos/${id}`.proto().parseURL(),
                    success: function (dataList) {
                        $("#lstAbilitiesServer").html('');
                        if (dataList.length === 0) {
                            $("#lstAbilitiesServer").append(`<label class="pull-left">Aún no ha agregado ninguna habilidad o conocimiento</label>`);
                        } else {
                            if ($('#AbilityContent').find('label').length) {
                                return false;
                            } else {
                                abilityList = [];
                                for (var i = 0; i < dataList.length; i++) {
                                    abilityList.push({ id: counteAbility + 1, abilityDescription: dataList[i].abilityDescription, levelExperience: dataList[i].levelExperience, abilityid: dataList[i].abilityId, levelexperienceid: dataList[i].levelExperienceId });
                                    $('#lstAbilitiesServer').append(`
                                            <div style="display: inline-block;" data-ability='${dataList[i].abilityId}' data-container='${counteAbility + 1}'>
                                            <span style="margin-right: 5px; display: inline-block !important; margin-bottom: 5px; background-color: #EEEEEE; border-color: #EEEEEE; border: 1px solid transparent; border-radius: .25rem; padding: 7px 16px; line-height: 1.7;">
                                            ${dataList[i].abilityDescription} | ${dataList[i].levelExperience}
                                            <button data-id='${counteAbility + 1}' class="deleteAbility"  style="border-color: transparent; background-color: transparent; margin: 0px; padding: 0px; margin-left: 8px;cursor:pointer;"> x </button></span>                           
                                            </div>
                                        `);
                                    counteAbility++;
                                }

                            }
                        }
                    }

                });
            });

            $("#EditAbilityInformation").on('hidden.bs.modal', function () {
                $("#edit-profile-modal-form-3").validate().resetForm();
            });
        },
        language: function () {
            $("#EditLanguageInformation").on('shown.bs.modal', function () {

                $.ajax({
                    type: 'GET',
                    url: `/estudiante/perfil/obtener-lista-idiomas/${id}`.proto().parseURL(),
                    success: function (dataList) {
                        $("#lstLanguagesServer").html('');
                        if (dataList.length === 0) {
                            $("#lstLanguagesServer").append(`<label class="pull-left">Aún no ha agregado ningun idioma</label>`);
                        } else {
                            if ($('#LanguageContent').find('label').length) {
                                return false;
                            } else {
                                languageList = [];
                                for (var i = 0; i < dataList.length; i++) {
                                    languageList.push({ id: counteLanguage + 1, LanguageDescription: dataList[i].languageDescription, levelExperience: dataList[i].levelExperience, languageid: dataList[i].languageId, levelexperienceid: dataList[i].levelExperienceId });
                                    $('#lstLanguagesServer').append(`
                                            <div style="display: inline-block;" data-language='${dataList[i].languageId}' data-container='${counteLanguage + 1}'>
                                            <span style="margin-right: 5px; display: inline-block !important; margin-bottom: 5px; background-color: #EEEEEE; border-color: #EEEEEE; border: 1px solid transparent; border-radius: .25rem; padding: 7px 16px; line-height: 1.7;">
                                            ${dataList[i].languageDescription} | ${dataList[i].levelExperience}
                                            <button data-id='${counteLanguage + 1}' class="deleteLanguage"  style="border-color: transparent; background-color: transparent; margin: 0px; padding: 0px; margin-left: 8px;cursor:pointer;"> x </button></span>                           
                                            </div>
                                        `);
                                    counteLanguage++;
                                }

                            }
                        }
                    }

                });
            });

            $("#EditLanguageInformation").on('hidden.bs.modal', function () {
                $("#edit-profile-modal-form-4").validate().resetForm();
            });
        }
    };

    var datePickers = {
        init: function () {
            $(".datepickerCustom").datepicker({
                format: "yyyy",
                viewMode: "years",
                minViewMode: "years"
            });
            $(".datepickerCustom").on('change', function () {
                $(this).valid();
            });
            $("#Birthday").datepicker();
            $('#IsStudying').change(function () {
                if ($(this).is(":checked")) {
                    $(this).next().val(1);
                    $("#DateEnd").prop("disabled", false);
                } else {
                    $(this).next().val(0);
                    $("#DateEnd").val('');
                    $("#DateEnd").prop("disabled", true);
                }
            });

            $("#edit-complementary-study-form input[name=StartDate]").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            });

            $("#edit-complementary-study-form input[name=EndDate]").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            })
        }
    }


    var select = {
        init: function () {
            this.ability.init();
            this.language.init();
            this.complementaryStudyType.init();
        },
        complementaryStudyType: {
            init: function () {
                $("#edit-complementary-study-form select[name=Type]").select2();
            }
        },
        ability: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    type: 'GET',
                    url: `/estudiante/perfil/obtener-lista-habilidades`.proto().parseURL(),
                    success: function (dataList) {
                        $("#AbilityId").select2({
                            data: dataList
                        });
                    }
                });

                $.ajax({
                    type: 'GET',
                    url: `/estudiante/perfil/obtener-lista-niveles-de-experiencia`.proto().parseURL(),
                    success: function (dataList) {
                        $("#LevelExperience").select2({
                            data: dataList
                        });
                    }
                });
            }
        },
        language: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    type: 'GET',
                    url: `/estudiante/perfil/obtener-lista-idiomas-generales`.proto().parseURL(),
                    success: function (dataList) {
                        $("#LanguageId").select2({
                            data: dataList
                        });
                    }
                });

                $.ajax({
                    type: 'GET',
                    url: `/estudiante/perfil/obtener-lista-niveles-de-experiencia`.proto().parseURL(),
                    success: function (dataList) {
                        $("#LevelExperienceLanguage").select2({
                            data: dataList
                        });
                    }
                });
            }
        },
    };


    return {
        init: function () {
            sectionData.init();
            saveImage();
            basicInformation();
            initFormationAcademic();
            initDegreeInformation();
            initAbilityInformation();
            initLanguageInformation();
            initCurrentStudentSituation();
            modal.init();
            modal.academic_level();
            modal.degree();
            modal.ability();
            modal.language();
            academic_level.actions();
            degree.actions();
            ability.actions();
            language.actions();
            datePickers.init();
            select.init();

        }
    };
}();

$(function () {
    profileStudentManagement.init();
});