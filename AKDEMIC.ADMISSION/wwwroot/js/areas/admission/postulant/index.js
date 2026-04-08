var InitApp = function () {

    var datatable = {
        postulants: {
            object: null,
            options: {
                ajax: {
                    url: `/admision/postulantes/get`.proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;

                        data.applicationTermId = $("#select_term").val();
                        data.discapacity = $("#select_discapacity").val();
                        data.photo = $("#select_photo").val();

                        //data.careerId = $("#career_list").val();
                        data.admissionTypeId = $("#select_admissiontype").val();
                        data.careerId = $("#select_career").val();
                        data.search = $("#search").val();

                    }
                },
                columnDefs: [
                    { targets: 'no-sort', orderable: false }
                ],
                columns: [
                    {
                        data: "dni",
                        title: "Documento",
                        width: "70px"
                    },
                    {
                        data: "code",
                        title: "Código",
                        width: "70px"
                    },
                    {
                        data: "name",
                        title: "Postulante"
                    },
                    {
                        data: "career",
                        title: "Escuela Profesional"
                    },
                    {
                        data: "admissionType",
                        title: "Modalidad"
                    },
                    {
                        data: null,
                        title: "Verificado",
                        className: "text-center",
                        render: function (data) {
                            var btn = `<button data-obj='${data.proto().encode()}' class='btn btn-info btn-sm m-btn btn-sm m-btn--icon m-btn--icon-only btn-verify'><i class="la la-check"></i></button>`;

                            var btnRequirements = `<button data-obj='${data.proto().encode()}' class='btn btn-brand btn-sm m-btn btn-sm m-btn--icon m-btn--icon-only btn-requirements'><i class="la la-eye"></i></button>`;


                            return (data.verified) ? `Sí ${btnRequirements}` : `${btn} ${btnRequirements}`;
                        }
                    },
                    {
                        data: null,
                        title: "Pagado",
                        className: "text-center",
                        render: function (data) {
                            return (data.paidadmission) ? "Sí" : "No";
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        width: "220px",
                        render: function (data) {
                            var template = "";
                            var declarationUrl = `/inscripcion/declaracion-jurada/${data.id}`.proto().parseURL();
                            var editUrl = `/admision/postulantes/${data.id}/editar`.proto().parseURL();

                            var format1Url = `/admision/postulantes/descargar-formato/1/${data.id}`.proto().parseURL();
                            var format2Url = `/admision/postulantes/descargar-formato/2/${data.id}`.proto().parseURL();
                            var format3Url = `/admision/postulantes/descargar-formato/3/${data.id}`.proto().parseURL();
                            var format4Url = `/admision/postulantes/descargar-formato/4/${data.id}`.proto().parseURL();

                            template += `<a href='${editUrl}' class='btn btn-info btn-sm m-btn m-btn--icon btn-edit'><span><i class='la la-edit'></i><span>Editar</span></span></a> `;
                            template += `<a href='${declarationUrl}' class='btn btn-brand btn-sm m-btn m-btn--icon m-btn--icon-only' target="_blank" title="Declaración Jurada"><i class='la la-print'></i></a> `;
                            //template += `<button data-id="${data.id}" class="btn btn-brand btn-sm m-btn m-btn--icon btn-inscription"><span><i class="fa fa-file-pdf" title="Ficha de Inscripción"></i><span>Ficha</span></span></button> `;
                            template += `<button data-obj='${data.proto().encode()}' class='btn btn-danger btn-sm m-btn btn-sm m-btn--icon m-btn--icon-only btn-delete'><i class="la la-trash"></i></button> `;

                            template += `<div class="dropdown" style="display: inline-block;">
						 	<button class="btn btn-brand dropdown-toggle btn-sm m-btn m-btn--icon m-btn--icon-only" type="button" data-toggle="dropdown" title="Formatos">
						    	<i class="la la-file"></i>
						  	</button>
						  	<div class="dropdown-menu dropdown-menu-right">
						    	<a class="dropdown-item" href="${format1Url}" target="_blank">Formato 1</a>
						    	<a class="dropdown-item" href="${format2Url}" target="_blank">Formato 2</a>
						    	<a class="dropdown-item" href="${format3Url}" target="_blank">Formato 3</a>
						    	<a class="dropdown-item" href="${format4Url}" target="_blank">Formato 4</a>
						  	</div>
						</div>`;
                            return template;
                        }
                    }
                ]
            },
            init: function () {

                this.object = $("#data-table").DataTable(this.options);

                this.object.on("click", ".btn-delete", function () {
                    var obj = $(this).data("obj");
                    obj = obj.proto().decode();
                    var fullName = `${obj.name}`;

                    swal({
                        title: "¿Está seguro?",
                        text: `El postulante ${fullName} será eliminado`,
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
                                    url: ("/admision/postulantes/eliminar/post").proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        id: obj.id
                                    },
                                    success: function () {
                                        datatable.postulants.reload();

                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "El postulante ha sido eliminado con éxito",
                                            confirmButtonText: "Excelente"
                                        });
                                    },
                                    error: function () {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: "Al parecer el postulante tiene información relacionada"
                                        });
                                    }
                                });
                            });
                        }
                    });
                });

                this.object.on("click", ".btn-pay", function () {
                    var obj = $(this).data("obj");
                    obj = obj.proto().decode();
                    var fullName = `${obj.name}`;
                    swal({
                        title: "Realizar el pago del postulante",
                        text: `Se realizará el pago del postulante ${fullName}. Ingresar datos adicionales:`,
                        input: 'text',
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Pagar",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar",
                        showLoaderOnConfirm: true,
                        allowOutsideClick: () => !swal.isLoading(),
                        preConfirm: (data) => {

                            return new Promise(() => {
                                $.ajax({
                                    url: "/admision/postulantes/pagar/post".proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        id: obj.id,
                                        text: data
                                    },
                                    success: function () {
                                        datatable.postulants.reload();

                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "El pago del postulante se registró con éxito.",
                                            confirmButtonText: "Excelente"
                                        });
                                    },
                                    error: function () {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: "Al parecer el postulante tiene información relacionada"
                                        });
                                    }
                                });
                            });
                        }
                    });
                });

                this.object.on("click", ".btn-verify", function () {
                    var obj = $(this).data("obj");
                    obj = obj.proto().decode();
                    var fullName = `${obj.name}`;
                    swal({
                        title: "Verificar al postulante",
                        text: `Se verificará al postulante ${fullName} indicando que cumple con los requisitos y documentos necesarios para postular a la escuela seleccionada.`,
                        //input: 'text',
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Validar",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar",
                        showLoaderOnConfirm: true,
                        allowOutsideClick: () => !swal.isLoading(),
                        preConfirm: (data) => {

                            //console.log(data);

                            return new Promise(() => {
                                $.ajax({
                                    url: "/admision/postulantes/verificar".proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        id: obj.id,
                                        text: data
                                    },
                                    success: function (result) {
                                        var text = "Se verificó al postulante con éxito.";
                                        var type = "success";

                                        console.log(result);
                                        if (result != null && result != "") {
                                            text = result;
                                            type = "warning"
                                        }

                                        swal({
                                            type: type,
                                            title: "Completado",
                                            text: text,
                                            confirmButtonText: "Excelente"
                                        });

                                        datatable.postulants.reload();
                                    },
                                    error: function (result) {
                                        var text = "Ocurrió un problema al procesar la información";

                                        if (result.responseText !== null && result.responseText !== "")
                                            text = result.responseText;

                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: text
                                        });
                                    }
                                });
                            });
                        }
                    });
                });

                this.object.on("click", ".btn-requirements", function () {
                    var obj = $(this).data("obj");
                    obj = obj.proto().decode();
                    var id = obj.id;

                    $("#postulantId").val(id);
                    $("#inscription-date").html(`Inscrito: ${obj.inscriptionDate}`);
                    if (obj.verified) {
                        var verifiedBy = `Verificado por: ${obj.verifiedBy} ${obj.verifiedDate}`;
                        $("#verified-by").html(verifiedBy);
                    }

                    //$("#requirements-modal").modal("toggle");
                    //datatable.requirements.reload();

                    var name = `${obj.dni} - ${obj.name}`;
                    events.loadPostulantRequirements(id, name, obj.photoPath, obj.reniecPicture);

                });
            },
            reload: function () {
                this.object.ajax.reload();
            },
            reloadPage: function () {
                this.object.ajax.reload(null, false);
            }
        },
        requirements: {
            object: null,
            options: {
                serverSide: false,
                ajax: {
                    url: `/admision/postulantes/requisitos/get`.proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        data.postulantId = $("#postulantId").val();
                    }
                },
                columns: [
                    {
                        data: null,
                        title: " ",
                        orderable: false,
                        className: "text-center",
                        render: function (data) {

                            if (data.isChecked)
                                return `<input type='checkbox' class='requirements-checks' name='Requirements[]' value='${data.id}' checked/>`;
                            else
                                return `<input type='checkbox' class='requirements-checks' name='Requirements[]' value='${data.id}'/>`;
                        }
                    },
                    {
                        data: "name",
                        title: "Requisito"
                    },
                    {
                        data: null,
                        title: "Documento",
                        render: function (data) {
                            if (data.file == null || data.file == "") {
                                return "---";
                            }
                            return `<div class="table-options-section">
                                <a href="/documentos/${data.file}" class ="btn btn-sm m-btn m-btn--icon" title="Descargar Archivo" download style="display: inline-block;"><img src="/images/demo/pdf.svg" class ="custom--document-image" style="height: 25px;"/></a>
                            </div>`;
                        }
                    }

                ]
            },
            init: function () {
                this.object = $("#requirements-table").DataTable(this.options);
                $("#requirements-table").on("click", ".requirements-checks", function (e) {
                    if ($(this).is(":checked")) {
                        $(this).prop("checked", false);
                    } else {
                        $(this).prop("checked", true);
                    }
                });
                $("#requirements-table tbody").on('click', 'tr', function () {
                    var idx = datatable.requirements.object
                        .row(this)
                        .index();

                    var data = datatable.requirements.object
                        .row(idx).data();
                    $(".requirements-checks").each(function (index, value) {
                        if (value.defaultValue == data.id) {
                            if ($(this).is(":checked")) {
                                $(this).prop("checked", false);
                            } else {
                                $(this).prop("checked", true);
                            }
                        }
                    });
                });
            },
            reload: function () {
                if (this.object === null) {
                    datatable.requirements.init();
                } else this.object.ajax.reload();
            }
        }
    };
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.postulants.reload();
            });
        }
    };
    var select = {
        init: function () {
            this.terms.init();
            this.type.init();
            this.career.init();
            this.discapacity.init();
            this.photo.init();
        },
        terms: {
            init: function () {
                $.ajax({
                    url: "/periodos-admision/get"
                }).done(function (result) {

                    $("#select_term").select2({
                        minimumResultsForSearch: -1,
                        data: result.items
                    });

                    if (result.selected) {
                        $("#select_term").val(result.selected).trigger("change");
                        select.type.load($("#select_term").val());
                        select.career.load($("#select_term").val());
                        datatable.postulants.init();
                    }

                    $("#select_term").on("change", function () {
                        $("#select_admissiontype").empty();
                        select.type.load($("#select_term").val());
                        select.career.load($("#select_term").val());
                        datatable.postulants.reload();
                    });
                });
            }
        },
        type: {
            init: function () {
                $("#select_admissiontype").select2({
                    placeholder: "Seleccione un tipo"
                });

                $("#select_admissiontype").on("change", function () {
                    datatable.postulants.reload();
                });
            },
            load: function (applicationTermId) {
                $.ajax({
                    url: `/periodo-admision/${applicationTermId}/modalidades/get`.proto().parseURL()
                }).done(function (data) {
                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $("#select_admissiontype").empty();
                    $("#select_admissiontype").select2({
                        placeholder: "Seleccione un tipo",
                        data: data.items,
                        minimumResultsForSearch: 10,
                        disabled: false
                    });
                });
            },
        },
        discapacity: {
            init: function () {
                $("#select_discapacity").select2({
                    minimumResultsForSearch: -1
                });


                $("#select_discapacity").on("change", function () {
                    datatable.postulants.reload();
                });
            }
        },
        photo: {
            init: function () {
                $("#select_photo").select2({
                    minimumResultsForSearch: -1
                });


                $("#select_photo").on("change", function () {
                    datatable.postulants.reload();
                });
            }
        },
        career: {
            init: function () {
                $("#select_career").select2({
                    placeholder: "Seleccione una escuela"
                });

                $("#select_career").on("change", function () {
                    datatable.postulants.reload();
                });
            },
            load: function (applicationTermId) {
                $.ajax({
                    url: `/periodo-admision/${applicationTermId}/carreras/get`.proto().parseURL()
                }).done(function (data) {
                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $("#select_career").empty();
                    $("#select_career").select2({
                        placeholder: "Seleccione un tipo",
                        data: data.items,
                        minimumResultsForSearch: 10,
                        disabled: false
                    });
                });
            },
        },
    };

    var form = {
        init: function () {
            $("#requirements-form").validate({
                submitHandler: function (e) {
                    mApp.block("#requirements-modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        //datatable.types.reload();
                        //form.create.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#createAlertText").html(error.responseText);
                        else $("#createAlertText").html(_app.constants.ajax.message.error);

                        $("#createAlert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#requirements-modal .modal-content");
                        datatable.postulants.reload();
                    });
                }
            });
        }
    };

    var events = {
        loadPostulantRequirements: function (id, text, image, reniecPicture) {
            mApp.block("#postulant-requirements-modal .modal-content");

            $.ajax({
                url: "/admision/postulantes/requisitos/get".proto().parseURL(),
                type: "GET",
                data: {
                    postulantId: id
                }
            })
                .done(function (result) {
                    var navHtml = ""
                    var filesHtml = "";

                    var photoActiveCss = '';
                    if (result.length == 0) {
                        photoActiveCss = "active show";
                    }

                    navHtml += `<li class="nav-item m-tabs__item">
                                    <a class="nav-link m-tabs__link file-tab-photo modal-nav ${photoActiveCss}" data-toggle="tab" href="#file-tab-photo" role="tab" title="Foto">
                                        <i class="flaticon-user"></i> Foto
                                    </a>
                                </li>`;

                    var photoContainer = `El postulante no ha subido una foto`;

                    if (image != null && image != '') {
                        photoContainer = `<img src="/documentos/${image}" alt="Foto" style="max-height: 500px; margin: auto; display: block;">`
                    }

                    if (image != null && image != '' && reniecPicture != null && reniecPicture != '') {
                        photoContainer = `<div class="row">`;
                        photoContainer += `<div class="col-6">`;
                        photoContainer += `<img src="/documentos/${image}" alt="Foto" style="max-height: 500px; margin: auto; display: block;">`
                        photoContainer += `</div>`;
                        photoContainer += `<div class="col-6 d-flex">`;
                        photoContainer += `<img src="/documentos/${reniecPicture}" alt="Foto" style="max-height: 500px; margin: auto; display: block;">`
                        photoContainer += `</div>`;
                        photoContainer += `</div>`;
                    }

                    filesHtml += `<div class="tab-pane modal-nav ${photoActiveCss}" id="file-tab-photo" role="tabpanel">
                                    <div style="float: right;" id="buttons-container-photo">
                                        <button class="btn btn-info btn-sm m-btn m-btn--icon btn-replace" data-index="photo">
                                            <span><i class='la la-undo'></i><span>Reemplazar</span></span>
                                        </button>
                                    </div>
                                    <h5>Foto de postulante</h5><br>
                                    <div class="row mb-4 m--hide" id="replace-container-photo" style="animation: fadeIn 0.5s">
                                        <div class="col-6 col-md-4">
                                            <div class="custom-file">
                                                <input type="file" class="custom-file-input" id="custom-file-photo">
                                                <label class="custom-file-label" for="custom-file-photo">Seleccione un archivo...</label>
                                            </div>
                                        </div>
                                        <div class="col" style="padding: 0;">
                                            <button class="btn btn-info m-btn m-btn--icon btn-upload" data-id="${id}" data-index="photo">
                                                <span><i class='la la-upload'></i><span>Subir</span></span>
                                            </button>
                                        </div>
                                    </div>
                                        ${photoContainer}
                                    </div>`;

                    $.each(result, function (i, item) {
                        var activeCss = "";
                        if (i == 0) {
                            activeCss = "active show";
                        }

                        navHtml += `<li class="nav-item m-tabs__item">
                                    <a class="nav-link m-tabs__link file-tab-${i} modal-nav ${activeCss}" data-toggle="tab" href="#file-tab-${i}" role="tab" title="${item.name}">
                                        <i class="flaticon-list-3"></i> R${i + 1}
                                    </a>
                                </li>`;

                        var fileContainerHtml = "";

                        switch (item.fileType) {

                            case "pdf":
                                fileContainerHtml = `<object width="100%" height="500" hspace="0" vspace="0" src="/documentos/${item.file}">
                                                <embed width="100%" height="500" hspace="0" vspace="0" src="/documentos/${item.file}"></embed>
                                            </object>`;
                                break;
                            case "image":
                                fileContainerHtml = `<img src="/documentos/${item.file}" alt="${item.name}" style="max-height: 500px; margin: auto; display: block;">`;
                                break;

                            case "file":
                                fileContainerHtml = `<a href="/documentos/${item.file}" class ="btn btn-info btn-sm m-btn m-btn--icon" title="Descargar Archivo" download style="display: inline-block;">
                                                    <span><i class='la la-file-pdf-o'></i><span>Descargar Archivo</span></span>
                                                </a>`;
                                break;

                            default:
                                fileContainerHtml = `El postulante no ha subido un documento`;
                                break;
                        }

                        var validateHtml = `<button class="btn btn-info btn-sm m-btn m-btn--icon btn-replace" data-index="${i}">
                                                    <span><i class='la la-undo'></i><span>Reemplazar</span></span>
                                                </button>`;
                        if (item.validated) {
                            validateHtml += ` <div class="btn btn-success btn-sm m-btn m-btn--icon">
                                                    <span><i class='fa fa-check-circle'></i><span>Validado</span></span>
                                                </div> <button class="btn btn-danger btn-sm m-btn m-btn--icon m-btn--icon-only btn-unvalidate" data-index="${i}" data-id="${item.admissionRequirementId}">
                                                    <i class='la la-times-circle'></i>
                                                </button>`;
                        }
                        else {
                            validateHtml += ` <button class="btn btn-primary btn-sm m-btn m-btn--icon btn-validate" data-index="${i}" data-id="${item.admissionRequirementId}">
                                                    <span><i class='fa fa-check'></i><span>Validar</span></span>
                                                </button>`;
                        }

                        filesHtml += `<div class="tab-pane modal-nav ${activeCss}" id="file-tab-${i}" role="tabpanel">
                                    <div style="float: right;" id="buttons-container-${item.admissionRequirementId}">${validateHtml}</div>
                                    <h5>${item.name}</h5><br>
<div class="row mb-4 m--hide" id="replace-container-${i}" style="animation: fadeIn 0.5s">
<div class="col-6 col-md-4">
    <div class="custom-file">
        <input type="file" class="custom-file-input" id="custom-file-${i}">
        <label class="custom-file-label" for="custom-file-${i}">Seleccione un archivo...</label>
    </div>
</div>
<div class="col" style="padding: 0;">
    <button class="btn btn-info m-btn m-btn--icon btn-upload" data-id="${item.admissionRequirementId}" data-index="${i}">
        <span><i class='la la-upload'></i><span>Subir</span></span>
    </button>
</div>
</div>

                                   ${fileContainerHtml}
                                </div>`;
                    });

                    $("#files-nav").html(navHtml);
                    $("#files-container").html(filesHtml);
                    $("#postulant-requirements-modal-title").html(text);

                    $("#postulant-requirements-modal").modal("toggle");
                })
                .fail(function () {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                })
                .always(function () {
                    mApp.unblock("#postulant-requirements-modal .modal-content");
                });
        },
        validateRequirement: function () {
            $("#postulant-requirements-modal").on("click", ".btn-validate", function () {
                var requirementId = $(this).data("id");
                var i = $(this).data("index");
                var btn = $(this);
                btn.addLoader();

                $.ajax({
                    url: "/admision/postulantes/requisitos/validar".proto().parseURL(),
                    type: "POST",
                    data: {
                        postulantId: $("#postulantId").val(),
                        requirementId: requirementId
                    }
                })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        var validateHtml = `<button class="btn btn-info btn-sm m-btn m-btn--icon btn-replace" data-index="${i}">
                                                    <span><i class='la la-undo'></i><span>Reemplazar</span></span>
                                                </button>`;

                        validateHtml += ` <div class="btn btn-success btn-sm m-btn m-btn--icon">
                                                    <span><i class='fa fa-check-circle'></i><span>Validado</span></span>
                                                </div> <button class="btn btn-danger btn-sm m-btn m-btn--icon m-btn--icon-only btn-unvalidate" data-index="${i}" data-id="${requirementId}">
                                                    <i class='la la-times-circle'></i>
                                                </button>`;

                        $(`#buttons-container-${requirementId}`).html(validateHtml);
                        datatable.postulants.reloadPage();
                    })
                    .fail(function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    })
                    .always(function () {
                        btn.removeLoader();
                    });
            });


            $("#postulant-requirements-modal").on("click", ".btn-unvalidate", function () {
                var requirementId = $(this).data("id");
                var index = $(this).data("index");
                var btn = $(this);
                btn.addLoader();

                $.ajax({
                    url: "/admision/postulantes/requisitos/invalidar".proto().parseURL(),
                    type: "POST",
                    data: {
                        postulantId: $("#postulantId").val(),
                        requirementId: requirementId
                    }
                })
                    .done(function (result) {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        datatable.postulants.reloadPage();

                        var validateHtml = `<button class="btn btn-info btn-sm m-btn m-btn--icon btn-replace" data-index="${index}">
                                                    <span><i class='la la-undo'></i><span>Reemplazar</span></span>
                                                </button>`;
                        validateHtml += ` <button class="btn btn-primary btn-sm m-btn m-btn--icon btn-validate" data-index="${index}" data-id="${requirementId}">
                                                    <span><i class='fa fa-check'></i><span>Validar</span></span>
                                                </button>`;

                        var fileHtml = `<div style="float: right;" id="buttons-container-${requirementId}">${validateHtml}</div>
                                            <h5>${result.name}</h5><br>
                                        <div class="row mb-4 m--hide" id="replace-container-${index}" style="animation: fadeIn 0.5s">
                                        <div class="col-6 col-md-4">
                                        <div class="custom-file">
                                            <input type="file" class="custom-file-input" id="custom-file-${index}">
                                            <label class="custom-file-label" for="custom-file-${index}">Seleccione un archivo...</label>
                                        </div>
                                    </div>
                                    <div class="col" style="padding: 0;">
                                        <button class="btn btn-info m-btn m-btn--icon btn-upload" data-id="${requirementId}" data-index="${index}">
                                            <span><i class='la la-upload'></i><span>Subir</span></span>
                                        </button>
                                    </div></div>
                                   El postulante no ha subido un documento`;

                        $(`#file-tab-${index}`).html(fileHtml);
                    })
                    .fail(function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    })
                    .always(function () {
                        btn.removeLoader();
                    });
            });

            $("#postulant-requirements-modal").on("click", ".btn-replace", function () {
                var index = $(this).data("index");
                if ($(`#replace-container-${index}`).hasClass("m--hide")) {
                    $(`#replace-container-${index}`).removeClass("m--hide");
                }
                else {
                    $(`#replace-container-${index}`).addClass("m--hide");
                }
            });

            $("#postulant-requirements-modal").on("change", ".custom-file-input", function (event) {
                $(this).next('.custom-file-label').html(event.target.files[0].name);
            });

            $("#postulant-requirements-modal").on("click", ".btn-upload", function () {
                var index = $(this).data("index");
                if ($(`#custom-file-${index}`).val() == null || $(`#custom-file-${index}`).val() == "") {
                    toastr.error("Debe seleccionar un archivo", _app.constants.toastr.title.error);
                    return false;
                }

                if (index == 'photo') {
                    var postulantId = $(this).data("id");

                    var file = $(`#custom-file-${index}`)["0"].files[0];
                    var formData = new FormData();
                    formData.append(`File`, file);
                    formData.append(`PostulantId`, postulantId);

                    var btn = $(this);
                    btn.addLoader();

                    $.ajax({
                        url: "/admision/postulantes/foto/subir".proto().parseURL(),
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (result) {
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                            datatable.postulants.reloadPage();

                            var validateHtml = `<button class="btn btn-info btn-sm m-btn m-btn--icon btn-replace" data-index="${index}">
                                                    <span><i class='la la-undo'></i><span>Reemplazar</span></span>
                                                </button>`;

                            var fileHtml = `<div style="float: right;" id="buttons-container-photo">${validateHtml}</div>
                                            <h5>Foto de postulante</h5><br>
                                            <div class="row mb-4 m--hide" id="replace-container-photo" style="animation: fadeIn 0.5s">
                                                <div class="col-6 col-md-4">
                                                    <div class="custom-file">
                                                        <input type="file" class="custom-file-input" id="custom-file-photo">
                                                        <label class="custom-file-label" for="custom-file-photo">Seleccione un archivo...</label>
                                                    </div>
                                                </div>
                                                <div class="col" style="padding: 0;">
                                                    <button class="btn btn-info m-btn m-btn--icon btn-upload" data-id="${postulantId}" data-index="photo">
                                                        <span><i class='la la-upload'></i><span>Subir</span></span>
                                                    </button>
                                                </div>
                                            </div>
                                            <img src="/documentos/${result.file}" alt="Foto" style="max-height: 500px; margin: auto; display: block;">`;

                            $(`#file-tab-photo`).html(fileHtml);
                        })
                        .fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") {
                                toastr.error(error.responseText, _app.constants.toastr.title.error);
                            }
                            else {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        })
                        .always(function () {
                            btn.removeLoader();
                        });
                }
                else {

                    var requirementId = $(this).data("id");

                    var file = $(`#custom-file-${index}`)["0"].files[0];
                    var formData = new FormData();
                    formData.append(`File`, file);
                    formData.append(`PostulantId`, $("#postulantId").val());
                    formData.append(`RequirementId`, requirementId);

                    var btn = $(this);
                    btn.addLoader();

                    $.ajax({
                        url: "/admision/postulantes/requisitos/subir".proto().parseURL(),
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (result) {
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                            var validateHtml = `<button class="btn btn-info btn-sm m-btn m-btn--icon btn-replace" data-index="${index}">
                                                    <span><i class='la la-undo'></i><span>Reemplazar</span></span>
                                                </button>`;

                            validateHtml += ` <div class="btn btn-success btn-sm m-btn m-btn--icon">
                                                    <span><i class='fa fa-check-circle'></i><span>Validado</span></span>
                                                </div> <button class="btn btn-danger btn-sm m-btn m-btn--icon m-btn--icon-only btn-unvalidate" data-index="${index}" data-id="${requirementId}">
                                                    <i class='la la-times-circle'></i>
                                                </button>`;

                            //$(`#buttons-container-${requirementId}`).html(validateHtml);
                            datatable.postulants.reloadPage();

                            var fileContainerHtml = "";

                            switch (result.fileType) {

                                case "pdf":
                                    fileContainerHtml = `<object width="100%" height="500" hspace="0" vspace="0" src="/documentos/${result.file}">
                                                <embed width="100%" height="500" hspace="0" vspace="0" src="/documentos/${result.file}"></embed>
                                            </object>`;
                                    break;
                                case "image":
                                    fileContainerHtml = `<img src="/documentos/${result.file}" alt="${result.name}" style="max-height: 500px; margin: auto; display: block;">`;
                                    break;

                                case "file":
                                    fileContainerHtml = `<a href="/documentos/${result.file}" class ="btn btn-info btn-sm m-btn m-btn--icon" title="Descargar Archivo" download style="display: inline-block;">
                                                    <span><i class='la la-file-pdf-o'></i><span>Descargar Archivo</span></span>
                                                </a>`;
                                    break;

                                default:
                                    fileContainerHtml = `El postulante no ha subido un documento`;
                                    break;
                            }

                            var fileHtml = `<div style="float: right;" id="buttons-container-${requirementId}">${validateHtml}</div>
                                            <h5>${result.name}</h5><br>
                                        <div class="row mb-4 m--hide" id="replace-container-${index}" style="animation: fadeIn 0.5s">
                                        <div class="col-6 col-md-4">
                                        <div class="custom-file">
                                            <input type="file" class="custom-file-input" id="custom-file-${index}">
                                            <label class="custom-file-label" for="custom-file-${index}">Seleccione un archivo...</label>
                                        </div>
                                    </div>
                                    <div class="col" style="padding: 0;">
                                        <button class="btn btn-info m-btn m-btn--icon btn-upload" data-id="${requirementId}" data-index="${index}">
                                            <span><i class='la la-upload'></i><span>Subir</span></span>
                                        </button>
                                    </div></div>
                                   ${fileContainerHtml}`;

                            $(`#file-tab-${index}`).html(fileHtml);
                        })
                        .fail(function () {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        })
                        .always(function () {
                            btn.removeLoader();
                        });
                }
            });
        },
        onDownloadMassiveCarne: function () {
            $("#massive_carne_download").on("click", function () {
                var route = `/admision/postulantes/generar-carne?applicationTermId=${$("#select_term").val()}&discapacity=${$("#select_discapacity").val()}&photo=${$("#select_photo").val()}&search=${$("#search").val()}`;
                window.open(route, "_blank");
            });
        },
        onDownloadConsolidated: function () {
            $("#download_consolidated").on("click", function () {
                var route = `/admision/postulantes/consolidado?applicationTermId=${$("#select_term").val()}`;
                window.open(route, "_blank");
            })
        },
        onDownloadExcel1: function () {
            $("#download_excel1").on("click", function () {
                var route = `/admision/postulantes/get-excel?applicationTermId=${$("#select_term").val()}`;
                window.open(route, "_blank");
            })
        },
        init: function () {
            this.onDownloadMassiveCarne();
            this.validateRequirement();
            this.onDownloadConsolidated();
            this.onDownloadExcel1();
        }
    }

    return {
        init: function () {
            select.init();
            search.init();
            form.init();
            events.init();
        }
    };
}();

$(function () {
    InitApp.init();
});