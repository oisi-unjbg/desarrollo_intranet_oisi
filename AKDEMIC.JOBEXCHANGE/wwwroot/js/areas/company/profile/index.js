var profileCompanyManagement = function () {

    var initCall = function () {
        $(document).on('change', '.custom-file-input', function (event) {
            var validator = $("#uploadImageFrm").data('validator');
            if (event.target.files[0] !== undefined) {
                if (validator.check('#Picture')) {
                    $("#Picture").valid();
                    $("#Picture").next('.custom-file-label').html(event.target.files[0].name);

                } else {
                    //cuando esta mal                        
                    $("#Picture").next('.custom-file-label').html(event.target.files[0].name);
                    $("#Picture").valid();

                }
            } else {
                $(this).next('.custom-file-label').val("Seleccione imagen");
            }


        });

    };

    Dropzone.autoDiscover = false;

    var dz = null;

    var findWithAttr = function (array, attr, value) {
        for (var i = 0; i < array.length; i += 1) {
            if (array[i][attr] === value) {
                return i;
            }
        }
    };

    var sectorId = $("#SectorIdInput").val();

    var ChannelTable = ` <table id='tableChannel' style="margin-left: 10px; border-spacing: 6px;  border-collapse: separate;"></table>`;

    var arrayTypeChannelList = [];

    var arrayOfficesList = [];

    var counterTypeChannel = 0;

    var counterOffice = 0;

    var initTypeChannelInformation = function () {
        $.ajax({
            type: 'GET',
            url: `/empresa/perfil/obtener-lista-canales-informacion`.proto().parseURL(),
            success: function (dataList) {
                $("#TypeChannelContent").html('');
                if (dataList.length === 0) {
                    $("#TypeChannelContent").append(`<label class="pull-left">Aún no ha agregado ningún canal de contacto </label>`);
                } else {
                    if ($('#TypeChannelContent').find('label').length) {
                        return false;
                    } else {
                        for (var i = 0; i < dataList.length; i++) {
                            arrayTypeChannelList.push({ id: i + 1, description: dataList[i].description, channel: parseInt(dataList[i].channel, 10) });

                            switch (parseInt(dataList[i].channel, 10)) {
                                //facebook
                                case 1:
                                    $("#TypeChannelContent").append(`<i class="fab fa-facebook"></i>&nbsp;&nbsp;<h7 style="padding-top: 15px; padding-left: 0px;">${dataList[i].description}</h7> <br>`);
                                    break;
                                //web
                                case 2:
                                    $("#TypeChannelContent").append(`<i class="fab fa-internet-explorer"></i>&nbsp;&nbsp;<h7 style="padding-top: 15px; padding-left: 0px;">${dataList[i].description}</h7><br>`);
                                    break;
                                //twitter
                                case 3:
                                    $("#TypeChannelContent").append(`<i class="fab fa-twitter"></i>&nbsp;&nbsp;<h7 style="padding-top: 15px; padding-left: 0px;">${dataList[i].description}</h7> <br>`);
                                    break;
                                //email
                                case 4:
                                    $("#TypeChannelContent").append(`<i class="fas fa-envelope-square"></i>&nbsp;&nbsp;<h7 style="padding-top: 15px; padding-left: 0px;">${dataList[i].description}</h7> <br>`);
                                    break;
                                //linkedin
                                case 5:
                                    $("#TypeChannelContent").append(`<i class="fab fa-linkedin"></i>&nbsp;&nbsp;<h7 style="padding-top: 15px; padding-left: 0px;">${dataList[i].description}</h7> <br>`);
                                    break;

                            }
                            counterTypeChannel++;

                        }

                    }
                }
            }

        });
    };

    var initOfficeInformation = function () {
        $.ajax({
            type: 'GET',
            url: `/empresa/perfil/obtener-lista-sedes`.proto().parseURL(),
            success: function (dataList) {
                $("#OfficeContent").html('');
                if (dataList.length === 0) {
                    $("#OfficeContent").append(`<label style="margin-left:15px;" class="pull-left">Aún no ha agregado ninguna sede </label>`);
                } else {
                    if ($('#OfficeContent').find('label').length) {
                        return false;
                    } else {
                        for (var i = 0; i < dataList.length; i++) {
                            arrayOfficesList.push({ id: i + 1, description: dataList[i].description, address: dataList[i].address, department: dataList[i].department, province: dataList[i].province, district: dataList[i].district });
                            //arreglar html
                            $('#OfficeContent').append(`                                
                                                         <div class="col-4" style="text-align:center; margin-bottom: 20px;">    
                                                               <span>
                                                                    <i class="fas fa-map-marker-alt"> </i>
                                                                   <span style="display:flex;flex-wrap:wrap; overflow:hidden">
                                                                       <span style="width: 100%;  padding-bottom: 3px; color: #0763ab !important;">${dataList[i].description}</span>
                                                                       <span style="width: 100%;  overflow: hidden;  text-overflow: ellipsis;  color: #acb7bf; word-wrap: break-word;">${dataList[i].department} ${dataList[i].province}</span>
                                                                       <span style="width: 100%;  overflow: hidden;  text-overflow: ellipsis;  color: #acb7bf; word-wrap: break-word;">${dataList[i].district}, Perú</span>
                                                                       <span style="width: 100%;  overflow: hidden;  text-overflow: ellipsis;  color: #acb7bf; word-wrap: break-word;">${dataList[i].address} </span>
                                                                   </span>
                                                               </span>
                                                         </div>                                                      
                                                    `);
                            counterTypeChannel++;

                        }

                    }
                }
            }

        });
    };

    var initImageCompanyInformation = function () {
        $.ajax({
            type: 'GET',
            url: `/empresa/perfil/obtener-lista-imagenes-empresa`.proto().parseURL(),
            success: function (data) {
                if (data.length === 0 || data === null || data === undefined) {
                    $('#ImageContent').append(`<label class= "pull-left" > Aún no ha agregado ninguna imagen </label>`);
                    return false;
                }

                for (var i = 0; i < data.length; i++) {
                    $('#ImageContent').append(`
                    <div data-container='${data[i].id}' style="display: inline-block;border:2px solid #acb7bf; margin: 15px 20px 15px 20px; position: relative;">
                     <button data-todelete='${data[i].id}' style="cursor: pointer; border: 2px solid #acb7bf; border-radius: 25px; color: #acb7bf; position: absolute;float: right;top: -10px; right: -10px;background-color: white;" class="imgToDelete">
                        X
                      </button>
                     <img style="vertical-align: middle;max-width: 120px; max-height: 100px;background-color: #acb7bf;" src="${data[i].src}">
                     </div>
                `);
                }

            }
        });
    };

    var select2 = {
        sectors: {
            init: function () {
                $.ajax({
                    url: `/empresa/perfil/listar-sectores`.proto().parseURL()
                }).done(function (data) {
                    $("#SectorId").select2({
                        placeholder: "Sectores",
                        minimumInputLength: 0,
                        data: data
                    });
                });
            }
        },
        departments: {
            init: function () {
                $.ajax({
                    type: 'GET',
                    url: `/departamentos/get`.proto().parseURL()

                }).done(function (data) {
                    $("#DepartmentId").select2({
                        placeholder: "Departamentos",
                        minimumInputLength: 0,
                        data: data
                    });
                    $("#DepartmentId").trigger('change');
                });
            }

        },
        provinces: {
            init: function () {
                $("#DepartmentId").on('change', function () {
                    var departmentId = $(this).val();
                    $.ajax({
                        type: 'GET',
                        url: `/departamentos/${departmentId}/provincias/get`.proto().parseURL()
                    }).done(function (data) {
                        $("#ProvinceId").empty();
                        $("#ProvinceId").select2({
                            placeholder: "Provincias",
                            minimumInputLength: 0,
                            data: data
                        });
                        $("#ProvinceId").trigger('change');
                    });
                });

            }
        },
        districts: {
            init: function () {
                $("#ProvinceId").on('change', function () {
                    var provinceId = $(this).val();
                    $.ajax({
                        type: 'GET',
                        url: `/departamentos/provincias/${provinceId}/distritos/get`.proto().parseURL()
                    }).done(function (data) {
                        $("#DistrictId").empty();
                        $("#DistrictId").select2({
                            placeholder: "Distritos",
                            minimumInputLength: 0,
                            data: data
                        });

                    });
                });
            }
        }
    };

    var datepicker = {
        init: function () {
            this.formationTime.init();
        },
        formationTime: {
            init: function () {
                $("#FormationTime").datepicker({
                    format: _app.constants.formats.datepicker
                });
            }
        }
    };

    var extension = {
        select2: function () {
            $.ajax({
                url: `/listar-tipos-empresas`.proto().parseURL()
            }).done(function (data) {
                $("#EditProfile select[name='EnterpriseTypeId']").select2({
                    minimumInputLength: 0,
                    placeholder: "Tipos de Empresa",
                    data: data
                });
            });
            $.ajax({
                url: `/listar-tamano-empresas`.proto().parseURL()
            }).done(function (data) {
                $("#EditProfile select[name='EnterpriseSizeId").select2({
                    placeholder: "Tamaños de empresa",
                    minimumInputLength: 0,
                    data: data
                });
            });

            $.ajax({
                url: `/actividades-economicas-por-clase/get`.proto().parseURL()
            }).done(function (data) {
                $("#EditProfile select[name='EconomicActivityId']").select2({
                    placeholder: "Actividades económicas",
                    data: data
                });
            });
     

            $.ajax({
                url: `/listar-sectores`.proto().parseURL()
            }).done(function (data) {
                $("#EditProfile select[name='SectorId']").select2({
                    placeholder: "Sectores",
                    minimumInputLength: 0,
                    data: data
                });
 
            });
        }
        ,
        loadSector: function () {

            $.ajax({
                type: 'GET',
                url: `/empresa/perfil/obtener-informacion-basica`.proto().parseURL(),
                success: function (data) {
                    $("#EditProfile input[name='FullName']").val(data.fullName);
                    $("#EditProfile input[name='FormationTime']").val(data.formationTime);
                    $("#EditProfile input[name='RUC']").val(data.ruc);
                    $("#EditProfile input[name='Phone']").val(data.phone);
                    $("#EditProfile select[name='EnterpriseTypeId']").val(data.enterpriseTypeId).trigger('change');
                    $("#EditProfile select[name='EnterpriseSizeId']").val(data.enterpriseSizeId).trigger('change');
                    $("#EditProfile select[name='EconomicActivityId']").val(data.economicActivityId).trigger('change');
                    $("#EditProfile select[name='SectorId']").val(data.sectorId).trigger('change');
                }

            });
            $("#SectorId").val(sectorId).trigger('change');



        }

    };

    var saveImage = function () {
        $("#uploadImageFrm").validate({
            submitHandler: function (form) {
                $(form).find('button[type="submit"]').addLoader();
                var formData = new FormData($(form).get(0));
                event.preventDefault();
                $("#uploadImageFrm .ladda-button").addLoader();
                $.ajax({
                    type: 'POST',
                    url: `/empresa/perfil/cambiar-imagen`.proto().parseURL(),
                    data: formData,
                    contentType: false,
                    processData: false,
                    success: function (data) {
                        $("#fotoperfil").modal('hide');
                        $("#currentPicture").attr('src', `${data}`);
                        $("#uploadImageFrm .ladda-button").removeLoader();
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    },
                    error: function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                    },
                    complete: function () {
                        $(form).find('button[type="submit"]').removeLoader();
                    }
                });

            }

        });
    };

    var modal = {
        open: function () {
            $("#modelEditProfile").on('click', function () {
                $("#EditProfile").modal('show');
            });
            $("#modelEditProfileDescription").on('click', function () {
                $("#EditDescriptionCompany").modal('show');
            });
            $("#modelEditChannelTypes").on('click', function () {
                $("#EditChannelTypes").modal('show');
            });
            $("#modelEditOffices").on('click', function () {
                $("#EditOffices").modal('show');
            });
            $("#modelEditImages").on('click', function () {
                $("#EditImages").modal('show');
            });
            $("#modelEditPassword").on('click', function () {
                $("#EditPassword").modal('show');
                $("#form-edit-password").validate().resetForm();
            });

        },
        basic_information: function () {
            extension.select2();
            $("#EditProfile").on('shown.bs.modal', function () {
                extension.loadSector();
            });
            $("#EditDescriptionCompany").on('shown.bs.modal', function () {
                $.ajax({
                    type: 'GET',
                    url: `/empresa/perfil/obtener-descripcion`.proto().parseURL(),
                    success: function (data) {
                        $("#edit-profile-description textarea[name='Description']").text(`${data}`);
                    }

                });
            });
        },
        type_channel: function () {

            $("#EditChannelTypes").on('shown.bs.modal', function () {
                $.ajax({
                    type: 'GET',
                    url: `/empresa/perfil/obtener-lista-canales-informacion`.proto().parseURL(),
                    success: function (dataList) {
                        $('#contenedorCanales').html('');
                        if (dataList.length === 0) {
                            $("#contenedorCanales").append(`<label style="margin-left: 15px;" class= "pull-left" > Aún no ha agregado ningún canal de contacto</label>`);
                        } else {
                            arrayTypeChannelList = [];


                            for (var i = 0; i < dataList.length; i++) {
                                arrayTypeChannelList.push({ id: i + 1, description: dataList[i].description, channel: parseInt(dataList[i].channel, 10) });

                                if (!$('#contenedorCanales').find('table').length) {
                                    $("#contenedorCanales").append(ChannelTable);
                                }
                                var tableChannelAdd = $("#tableChannel");

                                switch (parseInt(dataList[i].channel, 10)) {
                                    //facebook
                                    case 1:
                                        tableChannelAdd.append(`<tr id='${counterTypeChannel + 1}'> <td style="word-break: break-all;"><i class="fab fa-facebook"></i>&nbsp;&nbsp;<h7 style="padding-top: 15px; padding-left: 0px;">${dataList[i].description}&nbsp</h7></div> </td> <td><button type='button' style="line-height: 8px;"  data-todelete=${counterTypeChannel + 1}  class="btn btn-danger btn-sm deleteTypeChannel">&#10006;</button>  </td> </tr>`);
                                        break;
                                    //web
                                    case 2:
                                        tableChannelAdd.append(`<tr id='${counterTypeChannel + 1}'> <td style="word-break: break-all;"><i class="fab fa-internet-explorer"></i>&nbsp;&nbsp;<h7 style="padding-top: 15px; padding-left: 0px;">${dataList[i].description}&nbsp</h7></div> </td> <td><button type='button' style="line-height: 8px;"  data-todelete=${counterTypeChannel + 1}  class="btn btn-danger btn-sm deleteTypeChannel">&#10006;</button>  </td> </tr>`);
                                        break;
                                    //twitter
                                    case 3:
                                        tableChannelAdd.append(`<tr id='${counterTypeChannel + 1}'> <td style="word-break: break-all;"><i class="fab fa-twitter"></i>&nbsp;&nbsp;<h7 style="padding-top: 15px; padding-left: 0px;">${dataList[i].description}&nbsp</h7></div> </td> <td><button type='button' style="line-height: 8px;"  data-todelete=${counterTypeChannel + 1}  class="btn btn-danger btn-sm deleteTypeChannel">&#10006;</button>  </td> </tr>`);
                                        break;
                                    //email
                                    case 4:
                                        tableChannelAdd.append(`<tr id='${counterTypeChannel + 1}'> <td style="word-break: break-all;"><i class="fas fa-envelope-square"></i>&nbsp;&nbsp;<h7 style="padding-top: 15px; padding-left: 0px;">${dataList[i].description}&nbsp</h7></div> </td> <td><button type='button' style="line-height: 8px;"  data-todelete=${counterTypeChannel + 1}  class="btn btn-danger btn-sm deleteTypeChannel">&#10006;</button>  </td> </tr>`);
                                        break;
                                    //linkedin
                                    case 5:
                                        tableChannelAdd.append(`<tr id='${counterTypeChannel + 1}'> <td style="word-break: break-all;"><i class="fab fa-linkedin"></i>&nbsp;&nbsp;<h7 style="padding-top: 15px; padding-left: 0px;">${dataList[i].description}&nbsp</h7></div> </td> <td><button type='button' style="line-height: 8px;"  data-todelete=${counterTypeChannel + 1}  class="btn btn-danger btn-sm deleteTypeChannel">&#10006;</button>  </td> </tr>`);
                                        break;

                                }
                                counterTypeChannel++;

                            }
                        }
                    }

                });
            });

        },
        office: function () {

            $("#EditOffices").on('shown.bs.modal', function () {
                $.ajax({
                    type: 'GET',
                    url: `/empresa/perfil/obtener-lista-sedes`.proto().parseURL(),
                    success: function (dataList) {
                        $('#lstOfficeServer').html('');
                        if (dataList.length === 0) {
                            $("#lstOfficeServer").append(`<label class= "pull-left" > Aún no ha agregado ninguna sede</label>`);
                        } else {
                            arrayOfficesList = [];
                            //lstOfficeServer

                            for (var i = 0; i < dataList.length; i++) {
                                arrayOfficesList.push({ id: counterOffice + 1, description: dataList[i].description, address: dataList[i].address, department: dataList[i].department, province: dataList[i].province, district: dataList[i].district, districtid: dataList[i].districtId });

                                $('#lstOfficeServer').append(`
                                            <div data-container="${counterOffice + 1}" style = "float: left; width: 40%; border: 2px solid #acb7bf; padding: 15px 15px 15px 15px;  margin: 15px 20px 15px 20px; position: relative;">
                                                    <button class="deleteOffice" data-todelete=${counterOffice + 1} style="border: 2px solid #acb7bf; border-radius: 25px; color: #acb7bf;  position: absolute; float: right;  top: -10px;   right: -10px;   background-color: white" >X</button>
                                                    <div class="sede-wrapper-content">
                                                          <span>
                                                              <span style="display:flex;flex:auto;flex-wrap:wrap; overflow:hidden">
                                                                  <span style="padding-bottom: 3px; color: #0763ab !important;">${dataList[i].description}</span>
                                                                  <span style="width: 100%;  overflow: hidden;  text-overflow: ellipsis;  color: #acb7bf; word-wrap: break-word;">${dataList[i].department} ${dataList[i].province}</span>
                                                                  <span style="width: 100%;  overflow: hidden;  text-overflow: ellipsis;  color: #acb7bf; word-wrap: break-word;">${dataList[i].district}, Perú</span>
                                                                  <span style="width: 100%;  overflow: hidden;  text-overflow: ellipsis;  color: #acb7bf; word-wrap: break-word;">${dataList[i].address} </span>
                                                              </span>
                                                          </span>
                                                    </div>
                                            </div>
                                    `);
                                counterOffice++;

                            }
                        }
                    }

                });
            });

        }

    };

    var validate = {
        basic_information: function () {
            $("#editBasicInformationForm").validate({
                rules: {
                    "RUC": {
                        maxlength: 11,
                        minlength: 11,
                        number: true
                    },
                    "Phone": {
                        number: true,
                        maxlength: 9,
                        minlength: 7
                    }
                },
                submitHandler: function (form) {
                    event.preventDefault();
                    $.ajax({
                        type: 'POST',
                        url: `/empresa/perfil/guardar-informacion-basica`.proto().parseURL(),
                        data: $(form).serialize(),
                        success: function (data) {
                            $("#currentFullName").html(`<b>${data.fullName.toUpperCase()}</b>`);
                            $("#s-fullname").html(`${data.fullName}`);
                            $("#s-ruc").html(`${data.ruc}`);
                            $("#s-formation-time").html(`${data.formationTime}`);
                            $("#s-phone").html(`${data.phone}`);
                            $("#s-enterprise-size").html(`${data.enterpriseSize}`);
                            $("#s-enterprise-type").html(`${data.enterpriseType}`);
                            $("#s-sector").html(`${data.sector}`);
                            $("#s-economic-activity").html(`${data.economicActivity}`);

                            $("#EditProfile").modal('hide');
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        }
                    });

                }

            });
        },
        description_company: function () {
            $("#edit-profile-description").validate({
                submitHandler: function (form) {
                    event.preventDefault();
                    $.ajax({
                        type: 'POST',
                        url: `/empresa/perfil/cambiar-descripcion`.proto().parseURL(),
                        data: $(form).serialize(),
                        success: function (data) {
                            $("#EditDescriptionCompany").modal('hide');
                            $("#descriptionChanged").html(data);
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        }
                    });

                }

            });
        },
        change_password: function () {
            $("#form-edit-password").validate({
                submitHandler: function (form) {
                    event.preventDefault();
                    $.ajax({
                        type: 'POST',
                        url: `/empresa/perfil/editar-contrasena`.proto().parseURL(),
                        data: $(form).serialize(),
                        success: function () {
                            $("#EditPassword").modal('hide');
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        }
                    });

                }

            });
        }
    };

    var type_channel = {
        button: $("#AddChannelType"),
        events: {
            add: function (Description, Channel) {

                if ($('#contenedorCanales').find('label').length) {
                    $('#contenedorCanales').html('');
                }
                arrayTypeChannelList.push({ id: counterTypeChannel + 1, description: Description, channel: parseInt(Channel, 10) });
                if (!$('#contenedorCanales').find('table').length) {
                    $('#contenedorCanales').append(ChannelTable);
                }
                var tableChannelAdd = $("#tableChannel");

                switch (parseInt(Channel, 10)) {
                    //facebook
                    case 1:
                        tableChannelAdd.append(`<tr id='${counterTypeChannel + 1}'> <td style="word-break: break-all;"><i class="fab fa-facebook"></i>&nbsp;&nbsp;<h7 style="padding-top: 15px; padding-left: 0px;">${Description}&nbsp</h7></div> </td> <td><button type='button' style="line-height: 8px;"  data-todelete=${counterTypeChannel + 1}  class="btn btn-danger btn-sm deleteTypeChannel">&#10006;</button>  </td> </tr>`);
                        break;
                    //web
                    case 2:
                        tableChannelAdd.append(`<tr id='${counterTypeChannel + 1}'> <td style="word-break: break-all;"><i class="fab fa-internet-explorer"></i>&nbsp;&nbsp;<h7 style="padding-top: 15px; padding-left: 0px;">${Description}&nbsp</h7></div> </td> <td><button type='button' style="line-height: 8px;"  data-todelete=${counterTypeChannel + 1}  class="btn btn-danger btn-sm deleteTypeChannel">&#10006;</button>  </td> </tr>`);
                        break;
                    //twitter
                    case 3:
                        tableChannelAdd.append(`<tr id='${counterTypeChannel + 1}'> <td style="word-break: break-all;"><i class="fab fa-twitter"></i>&nbsp;&nbsp;<h7 style="padding-top: 15px; padding-left: 0px;">${Description}&nbsp</h7></div> </td> <td><button type='button' style="line-height: 8px;"  data-todelete=${counterTypeChannel + 1}  class="btn btn-danger btn-sm deleteTypeChannel">&#10006;</button>  </td> </tr>`);
                        break;
                    //email
                    case 4:
                        tableChannelAdd.append(`<tr id='${counterTypeChannel + 1}'> <td style="word-break: break-all;"><i class="fas fa-envelope-square"></i>&nbsp;&nbsp;<h7 style="padding-top: 15px; padding-left: 0px;">${Description}&nbsp</h7></div> </td> <td><button type='button' style="line-height: 8px;"  data-todelete=${counterTypeChannel + 1}  class="btn btn-danger btn-sm deleteTypeChannel">&#10006;</button>  </td> </tr>`);
                        break;
                    //linkedin
                    case 5:
                        tableChannelAdd.append(`<tr id='${counterTypeChannel + 1}'> <td style="word-break: break-all;"><i class="fab fa-linkedin"></i>&nbsp;&nbsp;<h7 style="padding-top: 15px; padding-left: 0px;">${Description}&nbsp</h7></div> </td> <td><button type='button' style="line-height: 8px;"  data-todelete=${counterTypeChannel + 1}  class="btn btn-danger btn-sm deleteTypeChannel">&#10006;</button>  </td> </tr>`);
                        break;

                }
                counterTypeChannel++;

            },
            delete: function (counter) {
                console.log(`ANTES arreglo habilidad: ${arrayTypeChannelList}`);
                //var item = arrayTypeChannelList.find(x => x.id === counter).type;
                var index = findWithAttr(arrayTypeChannelList, "id", counter);

                arrayTypeChannelList.splice(index, 1);
                console.log(`LUEGO arreglo habilidad: ${arrayTypeChannelList}`);

                var rowToDeleteTypeChannel = $(`#tableChannel tr[id='${counter}']`);
                rowToDeleteTypeChannel.remove();
                if (!$(`#tableChannel`).find('tr').length) {
                    $(`#tableChannel`).remove();
                    $("#contenedorCanales").append(`<label style="margin-left: 15px;" class= "pull-left" > Aún no ha agregado ningún canal de contacto</label>`);
                }
            }
        },
        actions: function () {
            type_channel.button.on('click', function (e) {
                e.preventDefault();
                var dataChannelDescription = $("#ChannelDescription");
                var booldataChannelDescription = dataChannelDescription.valid();
                if (booldataChannelDescription) {
                    type_channel.events.add(dataChannelDescription.val(), $("#TypeChannel").val());
                }

            });

            $('#contenedorCanales').on('click', '.deleteTypeChannel', function (e) {
                e.preventDefault();
                var dataCounter = $(this).data('todelete');
                type_channel.events.delete(dataCounter);
            });
            $('#SendChannelTypeList').on('click', function (e) {
                e.stopPropagation();
                var objectList = new FormData();
                //console.log(arrayAcademicList);
                //return false;
                for (var i = 0; i < arrayTypeChannelList.length; i++) {
                    objectList.append(`ListRendered[${i}].Channel`, arrayTypeChannelList[i].channel);
                    objectList.append(`ListRendered[${i}].Description`, arrayTypeChannelList[i].description);
                }
                $.ajax({
                    type: 'POST',
                    url: `/empresa/perfil/guardar-lista-canales-informacion`.proto().parseURL(),
                    processData: false,
                    contentType: false,
                    data: objectList,
                    success: function (dataListTypeChannel) {
                        $("#EditChannelTypes").modal('hide');
                        $("#TypeChannelContent").html('');
                        if (dataListTypeChannel.length === 0) {
                            $("#TypeChannelContent").append(`<label class= "pull-left" > Aún no ha agregado ningún canal de contacto</label>`);
                        } else {
                            if ($('#TypeChannelContent').find('label').length) {
                                $("#TypeChannelContent").append(`<label class= "pull-left" > Aún no ha agregado ningún canal de contacto</label>`);
                            } else {
                                for (var i = 0; i < dataListTypeChannel.length; i++) {
                                    switch (parseInt(dataListTypeChannel[i].channel, 10)) {
                                        //facebook
                                        case 1:
                                            $("#TypeChannelContent").append(`<i class="fab fa-facebook"></i>&nbsp;&nbsp;<h7 style="padding-top: 15px; padding-left: 0px;">${dataListTypeChannel[i].description}</h7> <br>`);
                                            break;
                                        //web
                                        case 2:
                                            $("#TypeChannelContent").append(`<i class="fab fa-internet-explorer"></i>&nbsp;&nbsp;<h7 style="padding-top: 15px; padding-left: 0px;">${dataListTypeChannel[i].description}</h7><br>`);
                                            break;
                                        //twitter
                                        case 3:
                                            $("#TypeChannelContent").append(`<i class="fab fa-twitter"></i>&nbsp;&nbsp;<h7 style="padding-top: 15px; padding-left: 0px;">${dataListTypeChannel[i].description}</h7> <br>`);
                                            break;
                                        //email
                                        case 4:
                                            $("#TypeChannelContent").append(`<i class="fas fa-envelope-square"></i>&nbsp;&nbsp;<h7 style="padding-top: 15px; padding-left: 0px;">${dataListTypeChannel[i].description}</h7> <br>`);
                                            break;
                                        //linkedin
                                        case 5:
                                            $("#TypeChannelContent").append(`<i class="fab fa-linkedin"></i>&nbsp;&nbsp;<h7 style="padding-top: 15px; padding-left: 0px;">${dataListTypeChannel[i].description}</h7> <br>`);
                                            break;

                                    }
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

    var office = {
        button: $("#AddOffice"),
        events: {
            add: function (Description, Address, Department, Province, District, DistrictId) {

                if ($('#lstOfficeServer').find('label').length) {
                    $('#lstOfficeServer').html('');
                }
                arrayOfficesList.push({ id: counterOffice + 1, description: Description, address: Address, department: Department, province: Province, district: District, districtid: DistrictId });
                $('#lstOfficeServer').append(`
                        <div data-container="${counterOffice + 1}" style = "float: left; width: 40%; border: 2px solid #acb7bf; padding: 15px 15px 15px 15px;  margin: 15px 20px 15px 20px; position: relative;">
                                <button class="deleteOffice" data-todelete=${counterOffice + 1} style="border: 2px solid #acb7bf; border-radius: 25px; color: #acb7bf;  position: absolute; float: right;  top: -10px;   right: -10px;   background-color: white" >X</button>
                                <div class="sede-wrapper-content">
                                      <span>
                                          <span style="display:flex;flex:auto;flex-wrap:wrap; overflow:hidden">
                                              <span style="padding-bottom: 3px; color: #0763ab !important;">${Description}</span>
                                              <span style="width: 100%;  overflow: hidden;  text-overflow: ellipsis;  color: #acb7bf; word-wrap: break-word;">${Department} ${Province}</span>
                                              <span style="width: 100%;  overflow: hidden;  text-overflow: ellipsis;  color: #acb7bf; word-wrap: break-word;">${District}, Perú</span>
                                              <span style="width: 100%;  overflow: hidden;  text-overflow: ellipsis;  color: #acb7bf; word-wrap: break-word;">${Address} </span>
                                          </span>
                                      </span>
                                </div>
                        </div>
                `);
                counterOffice++;

            },
            delete: function (counter) {
                console.log(`ANTES: ${arrayOfficesList}`);
                var index = findWithAttr(arrayOfficesList, "id", counter);
                arrayOfficesList.splice(index, 1);
                console.log(`LUEGO: ${arrayOfficesList}`);
                $(`#lstOfficeServer div[data-container="${counter}"]`).remove();
                if (!$('#lstOfficeServer').find('label').length && arrayOfficesList.length === 0) {
                    $('#lstOfficeServer').append(`<label style="margin-left:15px;" class="pull-left">Aún no ha agregado ninguna sede </label>`);
                }
            }
        },
        actions: function () {
            office.button.on('click', function (e) {
                e.preventDefault();
                var dataOfficeDescription = $("#OfficeName");
                var dataOfficeAddress = $("#AddressOffice");
                var dataDepartment = $("#DepartmentId :selected").text();
                var dataProvince = $("#ProvinceId :selected").text();
                var dataDistrict = $("#DistrictId :selected").text();
                var booldataOfficeDescription = dataOfficeDescription.valid();
                var booldataOfficeAddress = dataOfficeAddress.valid();
                if (booldataOfficeDescription && booldataOfficeAddress) {
                    office.events.add(dataOfficeDescription.val(), dataOfficeAddress.val(), dataDepartment, dataProvince, dataDistrict, $("#DistrictId").val());
                }

            });

            $('#lstOfficeServer').on('click', '.deleteOffice', function (e) {
                e.preventDefault();
                var dataCounter = $(this).data('todelete');
                office.events.delete(dataCounter);
            });
            $('#SendOfficeList').on('click', function () {
                $('#SendOfficeList').addLoader();
                var objectList = new FormData();
                //console.log(arrayAcademicList);
                //return false;
                for (var i = 0; i < arrayOfficesList.length; i++) {
                    objectList.append(`ListRendered[${i}].DistrictId`, arrayOfficesList[i].districtid);
                    objectList.append(`ListRendered[${i}].Description`, arrayOfficesList[i].description);
                    objectList.append(`ListRendered[${i}].Address`, arrayOfficesList[i].address);
                }
                $.ajax({
                    type: 'POST',
                    url: `/empresa/perfil/guardar-sedes`.proto().parseURL(),
                    processData: false,
                    contentType: false,
                    data: objectList,
                    success: function (dataListOffices) {
                        $("#EditOffices").modal('hide');
                        $("#OfficeContent").html('');
                        if (dataListOffices.length === 0) {
                            $("#OfficeContent").append(`<label class= "pull-left" style="margin-left:15px;" > Aún no ha agregado ningún canal de contacto</label>`);
                        } else {
                            if ($('#OfficeContent').find('label').length) {
                                $("#OfficeContent").append(`<label class= "pull-left" style="margin-left:15px;" > Aún no ha agregado ningún canal de contacto</label>`);
                            } else {

                                for (var i = 0; i < dataListOffices.length; i++) {
                                    //var Content = $('#OfficeContent').find('.row');
                                    $('#OfficeContent').append(`                                                     
                                                         
                                                         <div class="col-4" style="text-align:center;  margin-bottom: 20px;">
                                                               <span>
                                                                   <i class="fas fa-map-marker-alt"> </i>
                                                                   <span style="display:flex;flex-wrap:wrap; overflow:hidden">
                                                                       <span style="width: 100%; padding-bottom: 3px; color: #0763ab !important;">${dataListOffices[i].description}</span>
                                                                       <span style="width: 100%;  overflow: hidden;  text-overflow: ellipsis;  color: #acb7bf; word-wrap: break-word;">${dataListOffices[i].department} ${dataListOffices[i].province}</span>
                                                                       <span style="width: 100%;  overflow: hidden;  text-overflow: ellipsis;  color: #acb7bf; word-wrap: break-word;">${dataListOffices[i].district}, Perú</span>
                                                                       <span style="width: 100%;  overflow: hidden;  text-overflow: ellipsis;  color: #acb7bf; word-wrap: break-word;">${dataListOffices[i].address} </span>
                                                                   </span>
                                                               </span>
                                                         </div>
                                                      
                                                    `);
                                }

                            }

                        }
                        $('#SendOfficeList').removeLoader();
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    },
                    error: function () {
                        $('#SendOfficeList').removeLoader();
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    }

                });
            });
        }
    };

    var imageCompany = {
        events: {
            delete: function (id) {
                $.ajax({
                    type: 'POST',
                    url: `/empresa/perfil/eliminar-imagen-empresa/${id}`.proto().parseURL(),
                    success: function () {
                        $(`#ImageContent > div[data-container='${id}']`).remove();
                        if (!$('#ImageContent').find('div').length) {
                            $('#ImageContent').append(`<label class= "pull-left" > Aún no ha agregado ninguna imagen </label>`);
                        }

                    },
                    error: function (error) {

                    }
                });
            },
            actions: function () {
                $("#ImageContent").on('click', '.imgToDelete', function (e) {
                    e.preventDefault();
                    var dataCounter = $(this).data('todelete');
                    imageCompany.events.delete(dataCounter);
                });

            }

        }


    };

    var avoidSubmit = function () {
        $('#edit-channel-type-modal-form').on('keyup keypress', function (e) {
            var keyCode = e.keyCode || e.which;
            if (keyCode === 13) {
                e.preventDefault();
                return false;
            }
        });
    };

    var dropZoneConfiguration = function () {

        $("#mydropzone").dropzone({
            autoProcessQueue: false,
            parallelUploads: 25,
            maxFiles: 25,
            paramName: "lstImages",
            acceptedFiles: ".jpeg,.png,.jpg",
            uploadMultiple: true,
            addRemoveLinks: true,
            init: function () {
                $("#uploadbutton").click(function () {
                    $(this).addLoader();
                    Dropzone.forElement(".dropzone").processQueue();
                    $('.dz-remove').css('display', 'none');
                });
                this.on("success", function (file, response) {
                    if (this.getUploadingFiles().length === 0 && this.getQueuedFiles().length === 0) {
                        $('#ImageContent').html('');
                        if (response.length === 0) {
                            $('#ImageContent').append(`<label class= "pull-left" > Aún no ha agregado ninguna imagen </label>`);
                        } else {
                            for (var i = 0; i < response.length; i++) {
                                $('#ImageContent').append(`
                                    <div data-container='${response[i].id}' style="display: inline-block;border:2px solid #acb7bf; margin: 15px 20px 15px 20px; position: relative;">
                                     <button data-todelete='${response[i].id}' style="cursor: pointer; border: 2px solid #acb7bf; border-radius: 25px; color: #acb7bf; position: absolute;float: right;top: -10px; right: -10px;background-color: white;" class="imgToDelete">
                                        X
                                      </button>
                                     <img style="vertical-align: middle;max-width: 120px; max-height: 100px;background-color: #acb7bf;" src="${response[i].src}">
                                     </div>
                             `);
                            }
                        }
                    }

                });
                this.on("complete", function (file) {
                    $("#uploadbutton").removeLoader();
                    this.removeAllFiles(true);
                    $("#EditImages").modal('hide');
                });
            },
            dictDefaultMessage: "Arrastra los archivos aquí para subir",
            dictRemoveFile: "Deshacer",
            dictInvalidFileType: "Formato inválido de archivo"
        });
    };

    return {
        init: function () {
            initTypeChannelInformation();
            initOfficeInformation();
            initImageCompanyInformation();
            select2.sectors.init();
            select2.departments.init();
            select2.provinces.init();
            select2.districts.init();
            datepicker.init();
            modal.open();
            modal.basic_information();
            modal.type_channel();
            modal.office();
            validate.basic_information();
            validate.description_company();
            validate.change_password();
            type_channel.actions();
            office.actions();
            imageCompany.events.actions();
            saveImage();
            avoidSubmit();
            dropZoneConfiguration();
            initCall();
        }
    };
}();

$(function () {
    profileCompanyManagement.init();
});