
var isTrueSet = (documentReceptionVirtual == 'True') || (documentReceptionVirtual == 'true');

var userInternalProcedure = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        html: {
            load: {
                internalProcedure: function (data, current) {
                    var internalProcedureHtml = "";
                    current = current || false;

                    if (current) {
                        internalProcedureHtml += `<div class="m-portlet m-portlet--bordered m-portlet--bottom-fit m-portlet--rounded m-portlet--unair m-portlet--primary m-portlet--head-solid-bg" m-portlet="true">`;
                    } else {
                        internalProcedureHtml += `<div class="m-portlet m-portlet--bordered m-portlet--bottom-fit m-portlet--rounded m-portlet--unair" m-portlet="true">`;
                    }

                    internalProcedureHtml += `
							<div class="m-portlet__head">
								<div class="m-portlet__head-caption">
									<div class="m-portlet__head-title">
										<h3 class="m-portlet__head-text">
											${data.code ?? data.legacyCode}
										</h3>
									</div>
								</div>
								<div class="m-portlet__head-tools">
									<div class="m-portlet__nav">
					`;

                    if (current) {
                        if (status == userInternalProcedureStatusIndices["ACCEPTED"]) {
                            internalProcedureHtml += `
								<div class="m-portlet__nav-item">
									<a href="#" class="m-portlet__nav-link m-portlet__nav-link--icon" onclick="userInternalProcedure.modal.load.archive(this, event, '${"/dependencia/tramites/internos/usuarios/archivar/post".proto().parseURL()}', '${data.proto().encode()}')"><i class="la la-archive"></i></a>	
								</div>
							`;
                        } else if (status == userInternalProcedureStatusIndices["ARCHIVED"]) {
                            internalProcedureHtml += `
								<div class="m-portlet__nav-item">
									<a href="#" class="m-portlet__nav-link m-portlet__nav-link--icon" onclick="userInternalProcedure.modal.load.restore(this, event, '${"/dependencia/tramites/internos/usuarios/restaurar/post".proto().parseURL()}', '${data.proto().encode()}')"><i class="la la-undo"></i></a>	
								</div>
							`;
                        }
                    }

                    internalProcedureHtml += `
										<span class="m-portlet__nav-item">
											<span class="m-portlet__head-text m--font-boldest m--font-transform-u">Prioridad: <span class="m--font-bold">${data.priority != null ? internalProcedurePriorityValues[data.priority] : "--" }</span></span>
										</span>
									</div>

                                    <div class="m-portlet__nav">
                                        <div class="m-portlet__nav-item">
                                            <a href="#" class="m-portlet__nav-link m-portlet__nav-link--icon")"><i class="la la-file"></i></a>	
								        </div>	
										<span class="m-portlet__nav-item">
											<span class="m-portlet__head-text m--font-boldest m--font-transform-u">Nro Folio(s): <span class="m--font-bold">${data.pages}</span></span>
										</span>
								    </div>

								</div>
							</div>
							<div class="m-portlet__body">
								<form class="m-form m-form--label-align-right">
									<div class="m-portlet__body m-portlet__body--no-left-padding m-portlet__body--no-right-padding m-portlet__body--no-top-padding" style="padding-bottom: 8px;">
										<div class="form-group m-form__group row">
											<div class="col-lg-6 m-form__group-sub pb-2 pb-lg-0">
												<div class="input-group m-input-group m-input-group--solid">
													<div class="input-group-prepend"><span class="input-group-text">De Dependencia</span></div>
													<input type="text" class="form-control m-input" value="${data.dependency.name}" disabled readonly>
												</div>
											</div>
											<div class="col-lg-6 m-form__group-sub">
												<div class="input-group m-input-group m-input-group--solid">
													<div class="input-group-prepend"><span class="input-group-text">De Usuario</span></div>
													<input type="text" class="form-control m-input" value="${data.user.fullName}" disabled readonly>
												</div>
											</div>
										</div>
										<div class="form-group m-form__group row">
											<div class="col-lg-6 m-form__group-sub pb-2 pb-lg-0">
												<div class="input-group m-input-group m-input-group--solid">
													<div class="input-group-prepend"><span class="input-group-text">Asunto</span></div>
													<input type="text" class="form-control m-input" value="${data.subject}" disabled readonly>
												</div>
											</div>
											<div class="col-lg-6 m-form__group-sub">
												<div class="input-group m-input-group m-input-group--solid">
													<div class="input-group-prepend"><span class="input-group-text">Fecha</span></div>
													<input type="text" class="form-control m-input" value="${data.parsedCreatedAt}" disabled readonly>
												</div>
											</div>
										</div>
									</div>
								</form>
								<div class="m-portlet m-portlet--bordered m-portlet--unair">
									<div class="m-portlet__body">
										<div class="m-scrollable m-scroller ps ps--active-y" data-scrollbar-shown="true" data-scrollable="true" data-height="300" style="overflow-y: auto !important; height: 200px;">
											${data.content != null ? data.content : "---"}
										</div>
									</div>
								</div>
					`;

                    if (data.hasFiles || data.hasReferences) {
                        internalProcedureHtml += `
							<div id="internal-procedure-${data.id}-content-more">
								<div class="m-portlet m-portlet--bottom-fit m-portlet--unair" m-portlet="true">
									<div class="m-portlet__body m-portlet__body--no-padding">
										<a href="#" class="btn btn-primary btn-sm m-btn m-btn--icon m-btn--pill" onclick="userInternalProcedure.ajax.load.internalProcedureDocumentFiles(this, event, '${data.proto().encode()}'); userInternalProcedure.ajax.load.internalProcedureReferences(this, event, '${data.proto().encode()}');">
											<span>
												<i class="la la-ellipsis-h"></i>
												<span>Ver más</span>
											</span>
										</a>
									</div>
								</div>
							</div>
							<div id="internal-procedure-${data.id}-content-document-files"></div>
							<div id="internal-procedure-${data.id}-content-references"></div>
						`;
                    }

                    internalProcedureHtml += `
							</div>
						</div>
					`;

                    return internalProcedureHtml;
                },
                externalProcedure: function (data, current) {
                    var externalProcedureHtml = "";
                    current = current || false;

                    if (current) {
                        externalProcedureHtml += `<div class="m-portlet m-portlet--bordered m-portlet--bottom-fit m-portlet--rounded m-portlet--unair m-portlet--primary m-portlet--head-solid-bg" m-portlet="true">`;
                    } else {
                        externalProcedureHtml += `<div class="m-portlet m-portlet--bordered m-portlet--bottom-fit m-portlet--rounded m-portlet--unair" m-portlet="true">`;
                    }

                    externalProcedureHtml += `
							<div class="m-portlet__head" style="background-color:#ce9923;">
								<div class="m-portlet__head-caption">
									<div class="m-portlet__head-title">
										<h3 class="m-portlet__head-text">
											Información del Solicitante 
										</h3>
									</div>
								</div>
								<div class="m-portlet__head-tools">
									<div class="m-portlet__nav">
					`;

                    externalProcedureHtml += `
                                    ${isTrueSet ? `
										<span class="m-portlet__nav-item">
											<span class="m-portlet__head-text m--font-boldest m--font-transform-u">Prioridad: <span class="m--font-bold">${data.priority}</span></span>
										</span>
                                     ` : " "} 
									</div>
								</div>
							</div>
							<div class="m-portlet__body">
								<form class="m-form m-form--label-align-right">
									<div class="m-portlet__body m-portlet__body--no-left-padding m-portlet__body--no-right-padding m-portlet__body--no-top-padding" style="padding-bottom: 8px;">
										<div class="form-group m-form__group row">
											<div class="col-lg-6 m-form__group-sub pb-2 pb-lg-0">
												<div class="input-group m-input-group m-input-group--solid">
													<div class="input-group-prepend"><span class="input-group-text">Documento</span></div>
													<input type="text" class="form-control m-input" value="${data.dni != null ? data.dni : "---"}" disabled readonly>
												</div>
											</div>
											<div class="col-lg-6 m-form__group-sub">
												<div class="input-group m-input-group m-input-group--solid">
													<div class="input-group-prepend"><span class="input-group-text">Nombre Completo</span></div>
													<input type="text" class="form-control m-input" value="${data.fullName != null ? data.fullName : "---"}" disabled readonly>
												</div>
											</div>
										</div>
										<div class="form-group m-form__group row">
											<div class="col-lg-6 m-form__group-sub pb-2 pb-lg-0">
												<div class="input-group m-input-group m-input-group--solid">
													<div class="input-group-prepend"><span class="input-group-text">Teléfono</span></div>
													<input type="text" class="form-control m-input" value="${data.phone != null ? data.phone : "---"}" disabled readonly>
												</div>
											</div>
											<div class="col-lg-6 m-form__group-sub pb-2 pb-lg-0">
												<div class="input-group m-input-group m-input-group--solid">
													<div class="input-group-prepend"><span class="input-group-text">Tipo de Trámite</span></div>
													<input type="text" class="form-control m-input" value="${data.externalProcedure != null ? data.externalProcedure : "---"}" disabled readonly>
												</div>
											</div>
										</div>
                                        ${isTrueSet ? `<div class="form - group m - form__group row">
                                                                        <div class="col-lg-6 m-form__group-sub" >
                                                                            <div class="input-group m-input-group m-input-group--solid">
                                                                                <div class="input-group-prepend"><span class="input-group-text">Domicilio</span></div>
                                                                                <input type="text" class="form-control m-input" value="${data.address != null ? data.address : "---"}" disabled readonly>
						                                                						</div>
                                                                            </div>
                                                                            <div class="col-lg-3 m-form__group-sub">
                                                                                <div class="input-group m-input-group m-input-group--solid">
                                                                                    <div class="input-group-prepend"><span class="input-group-text">Costo</span></div>
                                                                                    <input type="text" class="form-control m-input" value="${data.costExternalProcedure != null ? data.costExternalProcedure : "---"}" disabled readonly>
						                                                						</div>
                                                                                </div>
                                                                                <div class="col-lg-3 m-form__group-sub">
                                                                                    <div class="input-group m-input-group m-input-group--solid">
                                                                                        <div class="input-group-prepend"><span class="input-group-text">Nro de Recibo</span></div>
                                                                                        <input type="text" class="form-control m-input" value="${data.receipt != null ? data.receipt : "---"}" disabled readonly>
						                                                						</div>
                                                                                    </div>
                                                                            </div> `
                                        : " "}

									</div>
								</form>
								<div class="m-portlet m-portlet--bordered m-portlet--unair">
									<div class="m-portlet__body">
										<div class="m-scrollable m-scroller ps ps--active-y" data-scrollbar-shown="true" data-scrollable="true" data-height="300" style="overflow-y: auto !important; height: 200px;">
											${data.content != null ? data.content : "---"}
										</div>
									</div>
								</div>
					`;

                    if (data.hasFiles) {
                        externalProcedureHtml += `
							<div id="external-procedure-${data.id}-content-more">
								<div class="m-portlet m-portlet--bottom-fit m-portlet--unair" m-portlet="true">
									<div class="m-portlet__body m-portlet__body--no-padding">
										<a href="#" class="btn btn-primary btn-sm m-btn m-btn--icon m-btn--pill" onclick="userInternalProcedure.ajax.load.externalProcedureDocumentFiles(this, event, '${data.proto().encode()}');">
											<span>
												<i class="la la-ellipsis-h"></i>
												<span>Ver más</span>
											</span>
										</a>
									</div>
								</div>
							</div>
							<div id="external-procedure-${data.id}-content-document-files"></div>
							<div id="external-procedure-${data.id}-content-references"></div>
						`;
                    }

                    externalProcedureHtml += `
							</div>
						</div>
					`;

                    return externalProcedureHtml;
                },
            }
        },
        modal: {
            objects: {}
        },
        swal: {
            objects: {}
        },
        validate: {
            load: {
                archive: function () {
                    private.validate.objects["user-internal-procedure-modal-archive-form-2"] = $("#user-internal-procedure-modal-archive-form-2").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            userInternalProcedure.swal.load.archive(form, event);
                        }
                    });
                },
                restore: function () {
                    private.validate.objects["user-internal-procedure-modal-restore-form"] = $("#user-internal-procedure-modal-restore-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            userInternalProcedure.swal.load.restore(form, event);
                        }
                    });
                },
                finish: function () {
                    private.validate.objects["user-internal-procedure-modal-finish-form"] = $("#user-internal-procedure-modal-finish-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            userInternalProcedure.swal.load.finish(form, event);
                        }
                    });
                },
            },
            objects: {}
        }
    };

    return {
        ajax: {
            getObject: function (key) {
                return private.ajax.objects[key];
            },
            load: {
                archive: function (element, event) {
                    var formElements = element.elements;

                    mApp.block(".modal-content");

                    private.ajax.objects["user-internal-procedure-ajax-archive-2"] = $.ajax({
                        data: {
                            Id: id,
                            Observation: formElements["Observation"].value,
                            FolderId: formElements["FolderId"].value
                        },
                        type: element.method,
                        url: element.action
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".modal-content");
                            swal.close();
                        })
                        .done(function (data, textStatus, jqXHR) {
                            _app.modules.form.reset({
                                element: element
                            });

                            $("#user-internal-procedure-modal-archive-2").modal("hide");
                            //userInternalProcedure.ajax.load.previewInternalProcedures();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            window.location.reload();
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            var responseText = jqXHR.responseText;

                            if (responseText != "" && jqXHR.status == 400) {
                                toastr.error(responseText, _app.constants.toastr.title.error);
                            } else {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                },
                finish: function (element, event) {
                    var formElements = element.elements;

                    mApp.block(".modal-content");

                    private.ajax.objects["user-internal-procedure-ajax-finish"] = $.ajax({
                        data: {
                            Id: id,
                            Observation: formElements["Observation"].value,
                            FolderId: formElements["FolderId"].value,
                        },
                        type: element.method,
                        url: element.action
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".modal-content");
                            swal.close();
                        })
                        .done(function (data, textStatus, jqXHR) {
                            _app.modules.form.reset({
                                element: element
                            });

                            $("#user-internal-procedure-modal-finish").modal("hide");
                            //userInternalProcedure.ajax.load.previewInternalProcedures();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            window.location.reload();
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            var responseText = jqXHR.responseText;

                            if (responseText != "" && jqXHR.status == 400) {
                                toastr.error(responseText, _app.constants.toastr.title.error);
                            } else {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                },
                internalProcedureDocumentFiles: function (element, event, data) {
                    data = data.proto().decode();
                    var id = data.id;

                    mApp.block(`#internal-procedure-${id}-content-more`);

                    private.ajax.objects["user-internal-procedure-ajax-internal-procedure-document-files"] = $.ajax({
                        type: "GET",
                        url: `/dependencia/tramites/internos/archivos/${id}/get`.proto().parseURL()
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(`#internal-procedure-${id}-content-more`);
                        })
                        .done(function (data, textStatus, jqXHR) {
                            var dataLength = data.length;
                            var internalProcedureDocumentFilesHtml = "";

                            if (dataLength > 0) {
                                internalProcedureDocumentFilesHtml += `
									<div class="m-portlet m-portlet--head-sm m-portlet--bordered m-portlet--unair m-portlet--info m-portlet--head-solid-bg" m-portlet="true">
										<div class="m-portlet__head">
											<div class="m-portlet__head-caption">
												<div class="m-portlet__head-title">
													<span class="m-portlet__head-icon">
														<i class="flaticon-attachment"></i>
													</span>
													<h3 class="m-portlet__head-text">
														${dataLength} archivo${dataLength != 1 ? "s" : ""} adjunto${dataLength != 1 ? "s" : ""}
													</h3>
												</div>			
											</div>
										</div>
										<div class="m-portlet__body">
											<div class="m-widget28">
												<div class="m-widget28__container">
													<div class="m-widget28__nav-items nav nav-pills nav-fill" style="display: initial; position: initial; margin: 0; transform: none;">
														<div class="m-scrollable m-scroller ps ps--active-y" data-scrollbar-shown="true" data-scrollable="true" data-height="100" style="overflow-y: auto !important; height: 100px">
								`;

                                for (var i = 0; i < dataLength; i++) {
                                    var dataRow = data[i];
                                    internalProcedureDocumentFilesHtml += `
										<div class="m-widget28__nav-item nav-item btn-secondary" style="display: initial; float: left; margin: 5px;">
											<a href="javascript:void(0);" class="nav-link btn btn-secondary file-link" data-url="/pdf/${dataRow.path}?name=${dataRow.fileName}" data-path="${dataRow.path}" data-name="${dataRow.fileName}" style="width: 100px; border: 1px solid #a4a6ae" ><span><i class="fa flaticon-file-1" style="color: #a4a6ae;"></i></span><span style="color: #a4a6ae;font-size: 9px;" title="${dataRow.fileName}">${dataRow.fileName.substring(0, 15) + '.....'}</span></a>
										</div>
									`;
                                }

                                internalProcedureDocumentFilesHtml += `
														</div>
													</div>
												</div>
											</div>
										</div>
									</div>
								`;
                            }

                            document.getElementById(`internal-procedure-${id}-content-document-files`).innerHTML = internalProcedureDocumentFilesHtml;

                            var internalProcedureContentMore = document.getElementById(`internal-procedure-${id}-content-more`);

                            if (internalProcedureContentMore != null) {
                                internalProcedureContentMore.remove();
                            }
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        });
                },
                externalProcedureDocumentFiles: function (element, event, data) {
                    data = data.proto().decode();
                    var id = data.id;

                    mApp.block(`#external-procedure-${id}-content-more`);

                    private.ajax.objects["user-internal-procedure-ajax-external-procedure-document-files"] = $.ajax({
                        type: "GET",
                        url: `/dependencia/tramites/internos/usuarios/archivos/${id}/get`.proto().parseURL()
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(`#external-procedure-${id}-content-more`);
                        })
                        .done(function (data, textStatus, jqXHR) {

                            var dataLength = data.length;
                            var externalProcedureDocumentFilesHtml = "";

                            if (dataLength > 0) {
                                externalProcedureDocumentFilesHtml += `
									<div class="m-portlet m-portlet--head-sm m-portlet--bordered m-portlet--unair m-portlet--info m-portlet--head-solid-bg" m-portlet="true">
										<div class="m-portlet__head"  style="background-color:#ce9923;">
											<div class="m-portlet__head-caption">
												<div class="m-portlet__head-title">
													<span class="m-portlet__head-icon">
														<i class="flaticon-attachment"></i>
													</span>
													<h3 class="m-portlet__head-text">
														${dataLength} archivo${dataLength != 1 ? "s" : ""} adjunto${dataLength != 1 ? "s" : ""}
													</h3>
												</div>			
											</div>
										</div>
										<div class="m-portlet__body">
											<div class="m-widget28">
												<div class="m-widget28__container">
													<div class="m-widget28__nav-items nav nav-pills nav-fill" style="display: initial; position: initial; margin: 0; transform: none;">
														<div class="m-scrollable m-scroller ps ps--active-y" data-scrollbar-shown="true" data-scrollable="true" data-height="100" style="overflow-y: auto !important; height: 100px">
								`;

                                for (var i = 0; i < dataLength; i++) {
                                    var dataRow = data[i];
                                    var path = dataRow.path;
                                    var filename = dataRow.fileName;
                                    if (dataRow.documentBytesSize != null) {
                                        path = dataRow.documentUrl;
                                        filename = dataRow.name;
                                    }
                                    externalProcedureDocumentFilesHtml += `
										<div class="m-widget28__nav-item nav-item btn-secondary" style="display: initial; float: left; margin: 5px;">
											<a class="nav-link btn btn-secondary" href="/pdf/${path}?name=${filename}" target="_blank" style="width: 100px; border: 1px solid #a4a6ae" ><span><i class="fa flaticon-file-1" style="color: #a4a6ae;"></i></span><span style="color: #a4a6ae; font-size: 9px;" title="${filename}">${filename.substring(0, 15) + '.....'}</span></a>
										</div>
									`;
                                }

                                externalProcedureDocumentFilesHtml += `
														</div>
													</div>
												</div>
											</div>
										</div>
									</div>
								`;
                            }

                            document.getElementById(`external-procedure-${id}-content-document-files`).innerHTML = externalProcedureDocumentFilesHtml;

                            var externalProcedureContentMore = document.getElementById(`external-procedure-${id}-content-more`);

                            if (externalProcedureContentMore != null) {
                                externalProcedureContentMore.remove();
                            }
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        });
                },
                internalProcedureReferences: function (element, event, data) {
                    data = data.proto().decode();
                    var id = data.id;

                    mApp.block(`#internal-procedure-${id}-content-more`);

                    private.ajax.objects["user-internal-procedure-ajax-internal-procedure-references"] = $.ajax({
                        type: "GET",
                        url: `/dependencia/tramites/internos/referencias2/${id}/get`.proto().parseURL()
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(`#internal-procedure-${id}-content-more`);
                        })
                        .done(function (data, textStatus, jqXHR) {
                            var dataLength = data.items ? data.items.length : 0;
                            var internalProcedureReferencesHtml = "";

                            console.log(data);
                            console.log(dataLength);
                            if (dataLength > 0) {
                                internalProcedureReferencesHtml += `
									<div class="m-portlet m-portlet--head-sm m-portlet--bordered m-portlet--unair m-portlet--info m-portlet--head-solid-bg" m-portlet="true">
										<div class="m-portlet__head">
											<div class="m-portlet__head-caption">
												<div class="m-portlet__head-title">
													<span class="m-portlet__head-icon">
														<i class="flaticon-notes"></i>
													</span>
													<h3 class="m-portlet__head-text">
														${dataLength} referencia${dataLength != 1 ? "s" : ""}
													</h3>
												</div>			
											</div>
										</div>
										<div class="m-portlet__body">
											<div class="m-scrollable m-scroller ps ps--active-y" data-scrollbar-shown="true" data-scrollable="true" data-height="100" style="overflow-y: auto !important; height: 100px;">
								`;

                                for (var i = 0; i < dataLength; i++) {
                                    if (i != 0) {
                                        internalProcedureReferencesHtml += `
											<div class="m-separator m-separator--space m-separator--dashed"></div>
										`;
                                    }

                                    internalProcedureReferencesHtml += `
										${data.items[i].reference}
									`;
                                }

                                internalProcedureReferencesHtml += `
											</div>
										</div>
									</div>
								`;
                            }
                            console.log("test");
                            console.log(internalProcedureReferencesHtml);
                            document.getElementById(`internal-procedure-${id}-content-references`).innerHTML = internalProcedureReferencesHtml;

                            var internalProcedureContentMore = document.getElementById(`internal-procedure-${id}-content-more`);

                            if (internalProcedureContentMore != null) {
                                internalProcedureContentMore.remove();
                            }
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        });
                },
                previewInternalProcedures: function () {
                    mApp.block(".m-portlet__body");

                    private.ajax.objects["user-internal-procedure-ajax-preview-internal-procedures"] = $.ajax({
                        data: {
                            Id: internalProcedureId
                        },
                        type: "GET",
                        url: "/dependencia/tramites/internos/previsualizaciones/get".proto().parseURL()
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".m-portlet__body");
                        })
                        .done(function (data, textStatus, jqXHR) {
                            var remainingInternalProceduresCount = internalProceduresCount - data.length;
                            var internalProcedurePreviewHtml = "";

                            if (data[0] != null) {
                                internalProcedurePreviewHtml += private.html.load.internalProcedure(data[0], true);
                                internalProcedurePreviewHtml += `<div class="m-separator m-separator--space"></div>`;
                            }

                            document.getElementById("internal-procedure-preview-content").innerHTML = internalProcedurePreviewHtml;

                            $(".m-content").on("click", ".file-link", function () {
                                var file = $(this).data("path");
                                var url = $(this).data("url");
                                var name = $(this).data("name");
                                $("#pdf-viewer-modal-title").html(name);
                                $("#pdf-viewer-path").val(file);
                                $("#pdf-viewer-name").val(name);
                                PDFObject.embed(url, "#pdf-viewer");

                                $("#pdf-viewer-link-download").attr("href", `/pdf/${file}`);

                                $("#pdf-viewer-modal").modal("toggle");
                            });

                            if (remainingInternalProceduresCount > 0) {
                                var internalProcedureRemainingHtml = "";
                                internalProcedureRemainingHtml += `
									<div class="m-portlet m-portlet--head-sm m-portlet--bordered m-portlet--bottom-fit m-portlet--bordered-semi m-portlet--rounded m-portlet--unair m-portlet--primary m-portlet--head-solid-bg">
										<div class="m-portlet__head">
											<div class="m-portlet__head-caption">
												<div class="m-portlet__head-title">
													<span class="m-portlet__head-icon">
														<i class="flaticon-add-circular-button"></i>
													</span>
													<h3 class="m-portlet__head-text">
														${remainingInternalProceduresCount > 10 ? "+10" : remainingInternalProceduresCount} trámite${remainingInternalProceduresCount != 1 ? "s" : ""} restante${remainingInternalProceduresCount != 1 ? "s" : ""}
													</h3>
												</div>			
											</div>
											<div class="m-portlet__head-tools">
												<div class="m-portlet__nav">
													<div class="m-portlet__nav-item">
														<a href="#" class="btn btn-secondary m-btn m-btn--icon m-btn--pill" onclick="userInternalProcedure.ajax.load.remainingInternalProcedures(this, event)">
															<span>
																<i class="la la-refresh"></i>
																<span>Mostrar</span>
															</span>
														</a>
													</div>
												</div>
											</div>
										</div>
									</div>
									<div class="m-separator m-separator--space"></div>
								`;

                                document.getElementById("internal-procedure-remaining-content").innerHTML = internalProcedureRemainingHtml;
                            }

                            var internalProcedurePreview2Html = "";

                            if (data[1] != null) {
                                internalProcedurePreview2Html += private.html.load.internalProcedure(data[1]);
                                internalProcedurePreview2Html += `<div class="m-separator m-separator--space"></div>`;
                            }


                            if (data[2] != null) {
                                internalProcedurePreview2Html += private.html.load.internalProcedure(data[2], true);
                            }

                            document.getElementById("internal-procedure-preview-2-content").innerHTML = internalProcedurePreview2Html;
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        });
                },
                previewExternalProcedures: function () {
                    mApp.block(".m-portlet__body");

                    private.ajax.objects["user-internal-procedure-ajax-preview-external-procedures"] = $.ajax({
                        data: {
                            Id: internalProcedureId
                        },
                        type: "GET",
                        url: "/dependencia/tramites/internos/usuarios/previsualizaciones/get-externo".proto().parseURL()
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".m-portlet__body");
                        })
                        .done(function (data, textStatus, jqXHR) {
                            var internalProcedurePreviewHtml = "";

                            if (data != null) {
                                internalProcedurePreviewHtml += private.html.load.externalProcedure(data, true);
                                internalProcedurePreviewHtml += `<div class="m-separator m-separator--space"></div>`;
                            }

                            document.getElementById("external-procedure-preview-content").innerHTML = internalProcedurePreviewHtml;
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        });
                },
                remainingInternalProcedures: function (element, event) {
                    mApp.block("#internal-procedure-remaining-content");

                    private.ajax.objects["user-internal-procedure-ajax-remaining-internal-procedures"] = $.ajax({
                        data: {
                            Id: internalProcedureId
                        },
                        type: "GET",
                        url: "/dependencia/tramites/internos/restantes/get".proto().parseURL()
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock("#internal-procedure-remaining-content");
                        })
                        .done(function (data, textStatus, jqXHR) {
                            var dataLength = data.length;
                            var internalProcedureRemainingHtml = "";

                            for (var i = 0; i <= dataLength - 1; i++) {
                                internalProcedureRemainingHtml += private.html.load.internalProcedure(data[i]);
                                internalProcedureRemainingHtml += `<div class="m-separator m-separator--space"></div>`;
                            }

                            document.getElementById("internal-procedure-remaining-content").innerHTML = internalProcedureRemainingHtml;
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        });
                },
                restore: function (element, event) {
                    var formElements = element.elements;

                    mApp.block(".modal-content");

                    private.ajax.objects["user-internal-procedure-ajax-restore"] = $.ajax({
                        data: {
                            Id: formElements["Id"].value,
                            Observation: formElements["Observation"].value
                        },
                        type: element.method,
                        url: element.action
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".modal-content");
                            swal.close();
                        })
                        .done(function (data, textStatus, jqXHR) {
                            _app.modules.form.reset({
                                element: element
                            });

                            userInternalProcedure.modal.getObject("user-internal-procedure-modal-restore").modal("hide");
                            userInternalProcedure.ajax.load.previewInternalProcedures();
                            window.location.reload();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            var responseText = jqXHR.responseText;

                            if (responseText != "" && jqXHR.status == 400) {
                                toastr.error(responseText, _app.constants.toastr.title.error);
                            } else {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                }
            }
        },
        init: function () {
            private.validate.load.archive();
            private.validate.load.restore();
            private.validate.load.finish();
            userInternalProcedure.ajax.load.previewInternalProcedures();
            //userInternalProcedure.ajax.load.previewExternalProcedures();
        },
        modal: {
            getObject: function (key) {
                return private.modal.objects[key];
            },
            load: {
                archive: function (element, event, url, data) {
                    var userInternalProcedureModalArchiveForm = document.getElementById("user-internal-procedure-modal-archive-form-2");
                    data = data.proto().decode();

                    _app.modules.form.reset({
                        element: userInternalProcedureModalArchiveForm
                    });

                    _app.modules.form.fill({
                        element: userInternalProcedureModalArchiveForm,
                        data: {
                            Id: id,
                            "InternalProcedureViewModel.Subject": data.subject
                        }
                    });

                    private.modal.objects["user-internal-procedure-modal-archive"] = $("#user-internal-procedure-modal-archive").modal("show");
                },
                restore: function (element, event, url, data) {
                    var userInternalProcedureModalRestoreForm = document.getElementById("user-internal-procedure-modal-restore-form");
                    data = data.proto().decode();

                    _app.modules.form.reset({
                        element: userInternalProcedureModalRestoreForm
                    });

                    _app.modules.form.fill({
                        element: userInternalProcedureModalRestoreForm,
                        data: {
                            Id: id,
                            "InternalProcedureViewModel.Subject": data.subject
                        }
                    });

                    private.modal.objects["user-internal-procedure-modal-restore"] = $("#user-internal-procedure-modal-restore").modal("show");
                }
            }
        },
        swal: {
            getObject: function (key) {
                return private.swal.objects[key];
            },
            load: {
                archive: function (element, event) {
                    var formElements = element.elements;

                    //private.swal.objects["user-internal-procedure-swal-archive"] = swal({
                    //    preConfirm: function () {
                            return new Promise(function (resolve, reject) {
                                userInternalProcedure.ajax.load.archive(element, event);
                            });
                        //},
                        //title: `¿Desea archivar el trámite con asunto "${formElements["Observation"].value}?"`,
                        //type: "warning",
                        //showCancelButton: true,
                        //showLoaderOnConfirm: true
                    //});
                },
                restore: function (element, event) {
                    var formElements = element.elements;

                    private.swal.objects["user-internal-procedure-swal-restore"] = swal({
                        preConfirm: function () {
                            return new Promise(function (resolve, reject) {
                                userInternalProcedure.ajax.load.restore(element, event);
                            });
                        },
                        title: `¿Desea restaurar el trámite con asunto "${formElements["InternalProcedureViewModel.Subject"].value}?"`,
                        type: "warning",
                        showCancelButton: true,
                        showLoaderOnConfirm: true
                    });
                },
                finish: function (element, event) {
                    var formElements = element.elements;

                   // private.swal.objects["user-internal-procedure-swal-restore"] = swal({
                   //     preConfirm: function () {
                            return new Promise(function (resolve, reject) {
                                userInternalProcedure.ajax.load.finish(element, event);
                            });
                   //    },
                   //    title: `¿Desea finalizar el trámite con asunto "${formElements["Observation"].value}?"`,
                   //    type: "warning",
                   //    showCancelButton: true,
                   //    showLoaderOnConfirm: true
                   //});
                }
            }
        }
    }
})();

var internalProcedure = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        modal: {
            objects: {}
        },
        select2: {
            load: {
                externalUsers: {
                    init: function () {
                        this.ajax();
                        this.onChange();
                    },
                    ajax: function () {
                        $("#ExternalUserId").select2({
                            allowClear: true,
                            placeholder: "Buscar por Apellidos o DNI de Usuario",
                            ajax: {
                                url: ("/dependencia/usuarios/externos2/get").proto().parseURL(),
                                delay: 1000,
                                data: function (params) {
                                    return {
                                        term: params.term
                                    };
                                },
                                processResults: function (result) {
                                    return {
                                        results: $.map(result.results, function (item) {
                                            return {
                                                text: item.text,
                                                id: item.id
                                            }
                                        })
                                    };
                                }
                            },
                            escapeMarkup: function (markup) {
                                return markup;
                            },
                            minimumInputLength: 0
                        });
                    },
                    onChange: function () {
                        $("#ExternalUserId").on("change", function (e) {

                            if ($("#ExternalUserId").val()) {
                                $("#div-user-external-procedure").show();
                            } else {
                                $("#div-user-external-procedure").hide();
                            }
                            $("#UserExternalProcedureId").val(null).trigger("change");
                        });
                    }
                },

                externalProcedures: {
                    init: function () {
                        this.ajax();
                    },
                    ajax: function () {
                        $("#ExternalProcedureId").select2({
                            allowClear: true,
                            placeholder: "Buscar por Código o Nombre de Trámite",
                            ajax: {
                                url: ("/mesa-partes/expedientes-externos/tramites-externos/buscar").proto().parseURL(),
                                delay: 1000,
                                data: function (params) {
                                    return {
                                        searchValue: params.term
                                    };
                                },
                                processResults: function (result) {
                                    private.dependencyNames = {};

                                    return {
                                        results: $.map(result,
                                            function (item) {
                                                private.dependencyNames[item.id] = item.dependencyName;

                                                return {
                                                    text: item.text,
                                                    id: item.id
                                                }
                                            })
                                    };
                                }
                            },
                            escapeMarkup: function (markup) {
                                return markup;
                            },
                            minimumInputLength: 0
                        });

                        $("#ExternalProcedureId").on("select2:select", function (event) {
                            var data = $(this).select2('data')[0];
                            var suggestedDependence = private.dependencyNames[data.id];

                            $("#DependencyId").removeFormHelp();
                            $("#DependencyId").addFormHelp("Dependencia sugerida: " + suggestedDependence);
                        });
                    }
                },
                userDependencies: function () {
                    private.ajax.objects["internal-procedure-dependency-select2-load"] = $.ajax({
                        url: "/dependencia/dependencias/usuarios/usuarios/select2/get".proto().parseURL()
                    }).done(function (result) {
                        $(".dependency-select2").each(function (i, e) {
                            $(e).select2({
                                data: result.items,
                                dropdownParent: $(e).closest(".modal-body")
                            });
                        }).on("change", function () {
                            var form = $(this).closest("form");
                            var formElements = $(form).get(0).elements;
                            $(form).blockLoader()
                            $.ajax({
                                url: `/dependencia/tramites/internos/codigos/ultimo/get?dependencyId=${this.value}&documentTypeId=${formElements["DocumentTypeId"].value}`.proto().parseURL()
                            }).always(function () {
                                $(form).unblock();
                            }).done(function (result) {
                                formElements["Code"].value = result.code;
                            });
                        });
                    });
                },
                documentTypes: function () {
                    private.ajax.objects["internal-procedure-document-type-select2-load"] = $.ajax({
                        url: "/dependencia/documentos/tipos/select2/2/get".proto().parseURL()
                    }).done(function (result) {
                        $(".document-type-select2").each(function (i, e) {
                            $(e).select2({
                                data: result.items,
                                dropdownParent: $(e).closest(".modal-body")
                            });
                        }).on("change", function () {
                            var form = $(this).closest("form");
                            var formElements = $(form).get(0).elements;
                            $(form).blockLoader()
                            $.ajax({
                                url: `/dependencia/tramites/internos/codigos/ultimo/get?dependencyId=${formElements["DependencyId"].value}&documentTypeId=${this.value}`.proto().parseURL()
                            }).always(function () {
                                $(form).unblock();
                            }).done(function (result) {
                                formElements["Code"].value = result.code;
                            });
                        });
                    });
                },
                procedureType: function () {

                    if ($("#ProcedureType").val() == 1) {
                        $("#ExternalUserId").prop('required', false);
                        $("#ExternalProcedureId").prop('required', false);
                        $(".externo").hide();
                    }
                    if ($("#ProcedureType").val() == 2) {
                        $("#ExternalUserId").prop('required', true);
                        $("#ExternalProcedureId").prop('required', true);
                        $(".externo").show();
                    }

                    $("#ProcedureType").each(function (i, e) {
                        $(e).select2({
                        });
                    }).on("change", function () {

                        if ($("#ProcedureType").val() == 1) {
                            $("#ExternalUserId").prop('required', false);
                            $("#ExternalProcedureId").prop('required', false);
                            $(".externo").hide();
                        } else {
                            $("#ExternalUserId").prop('required', true);
                            $("#ExternalProcedureId").prop('required', true);
                            $(".externo").show();
                        }
                    });
                }
            }
        },
        validate: {
            load: {
                create: function () {
                    private.validate.objects["internal-procedure-modal-create-form"] = $("#internal-procedure-modal-create-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            internalProcedure.ajax.load.create(form, event);
                        }
                    });
                },
                reply: function () {
                    private.validate.objects["internal-procedure-modal-reply-form"] = $("#internal-procedure-modal-reply-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            internalProcedure.ajax.load.reply(form, event);
                        }
                    });
                },
                resend: function () {
                    private.validate.objects["internal-procedure-modal-resend-form"] = $("#internal-procedure-modal-resend-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            internalProcedure.ajax.load.resend(form, event);
                        }
                    });
                }
            },
            objects: {}
        }
    };

    return {
        ajax: {
            getObject: function (key) {
                return private.ajax.objects[key];
            },
            load: {
                create: function (element, event) {
                    var formElements = element.elements;

                    mApp.block(".modal-content");

                    private.ajax.objects["internal-procedure-recieved-ajax-create"] = $.ajax({
                        data: {
                            DependencyId: formElements["DependencyId"].value,
                            DocumentTypeId: formElements["DocumentTypeId"].value,
                            Subject: formElements["Subject"].value
                        },
                        type: element.method,
                        url: element.action
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".modal-content");
                        })
                        .done(function (data, textStatus, jqXHR) {
                            _app.modules.form.reset({
                                element: element
                            });
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            window.location.href = `/dependencia/tramites/internos/usuarios/editar/${data.id}`.proto().parseURL();
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            var responseText = jqXHR.responseText;

                            if (responseText != "" && jqXHR.status == 400) {
                                toastr.error(responseText, _app.constants.toastr.title.error);
                            } else {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                },
                archive: function (element, event) {
                    var formElements = element.elements;

                    mApp.block(".modal-content");

                    private.ajax.objects["user-internal-procedure-ajax-archive-2"] = $.ajax({
                        data: {
                            Id: id,
                            Observation: formElements["Observation"].value
                        },
                        type: element.method,
                        url: element.action
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".modal-content");
                           // swal.close();
                        })
                        .done(function (data, textStatus, jqXHR) {
                            toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            var responseText = jqXHR.responseText;

                            if (responseText != "" && jqXHR.status == 400) {
                                toastr.error(responseText, _app.constants.toastr.title.error);
                            } else {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                },
                reply: function (element, event) {
                    var formElements = element.elements;

                    mApp.block(".modal-content");

                    private.ajax.objects["internal-procedure-ajax-reply"] = $.ajax({
                        data: {

                            Subject: formElements["Subject"].value,
                            DocumentTypeId: formElements["DocumentTypeId"].value,
                            UserInternalProcedureId: id
                        },
                        type: element.method,
                        url: element.action
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".modal-content");
                            swal.close();
                        })
                        .done(function (data, textStatus, jqXHR) {
                            _app.modules.form.reset({
                                element: element
                            });
                            var userId = $("#IPUserId").val();
                            var dependencyId = $("#IPDependencyId").val();
                            toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                            window.location.href = `/dependencia/tramites/internos/usuarios/editar/${data.id}?userId=${userId}&dependencyId=${dependencyId}`.proto().parseURL();
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            var responseText = jqXHR.responseText;

                            if (responseText != "" && jqXHR.status == 400) {
                                toastr.error(responseText, _app.constants.toastr.title.error);
                            } else {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                },
                resend: function (element, event) {
                    var formElements = element.elements;

                    mApp.block(".modal-content");

                    private.ajax.objects["user-internal-procedure-ajax-reply"] = $.ajax({
                        data: {
                            Content: formElements["Content"].value,
                            Subject: formElements["Subject"].value,
                            DocumentTypeId: formElements["DocumentTypeId"].value,
                            UserInternalProcedureId: id
                        },
                        type: element.method,
                        url: element.action
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".modal-content");
                            swal.close();
                        })
                        .done(function (data, textStatus, jqXHR) {
                            _app.modules.form.reset({
                                element: element
                            });
                            toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                            window.location.href = `/dependencia/tramites/internos/usuarios/editar/${data.id}`.proto().parseURL();
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            var responseText = jqXHR.responseText;

                            if (responseText != "" && jqXHR.status == 400) {
                                toastr.error(responseText, _app.constants.toastr.title.error);
                            } else {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                }
            }
        },
        init: function () {
            private.validate.load.create();
            private.validate.load.resend();
            private.validate.load.reply();
            private.select2.load.documentTypes();
            private.select2.load.userDependencies();
            private.select2.load.procedureType();
            private.select2.load.externalUsers.init();
            private.select2.load.externalProcedures.init();
        },
        modal: {
            getObject: function (key) {
                return private.modal.objects[key];
            },
            load: {
                create: function (element, event) {
                    var createInternalProcedureForm = document.getElementById("internal-procedure-modal-create-form");

                    _app.modules.form.reset({
                        element: createInternalProcedureForm
                    });

                    var dependencyId = $("#internal-procedure-modal-create-form .dependency-select2")
                        .val($("#internal-procedure-modal-create-form .dependency-select2 option:first-child").val())
                        .trigger("change.select2").val();
                    var documentTypeId = $("#internal-procedure-modal-create-form .document-type-select2")
                        .val($("#internal-procedure-modal-create-form .document-type-select2 option:first-child").val())
                        .trigger("change.select2").val();
                    var documentTypeId = $("#internal-procedure-modal-create-form .document-type-select2")
                        .val($("#internal-procedure-modal-create-form .document-type-select2 option:first-child").val())
                        .trigger("change.select2").val();

                    $.ajax({
                        url: `/dependencia/tramites/internos/codigos/ultimo/get?dependencyId=${dependencyId}&documentTypeId=${documentTypeId}`.proto().parseURL()
                    }).done(function (result) {
                        $("#internal-procedure-modal-create-form [name = 'Code']").val(result.code);
                        private.modal.objects["internal-procedure-modal-create"] = $("#internal-procedure-modal-create").modal("show");
                    });
                },
                reply: function (element, event, url, data) {
                    var internalProcedureModalReplyForm = document.getElementById("internal-procedure-modal-reply-form");
                    data = data.proto().decode();

                    _app.modules.form.reset({
                        element: internalProcedureModalReplyForm
                    });

                    _app.modules.form.fill({
                        element: internalProcedureModalReplyForm,
                        data: {
                            DependencyId: data.dependencyId,
                            IPDependencyId: data.internalProcedure.dependencyId,
                            IPUserId: data.internalProcedure.userId,
                            InternalProcedureParentId: data.internalProcedureId,
                            UserInternalProcedureId: data.id
                        }
                    });

                    var dependencyId = $("#internal-procedure-modal-reply-form #DependencyId").val();
                    var documentTypeId = $("#internal-procedure-modal-reply-form .document-type-select2")
                        .val($("#internal-procedure-modal-reply-form .document-type-select2 option:first-child").val())
                        .trigger("change.select2").val();

                    $.ajax({
                        url: `/dependencia/tramites/internos/codigos/ultimo/get?dependencyId=${dependencyId}&documentTypeId=${documentTypeId}`.proto().parseURL()
                    }).done(function (result) {
                        $("#internal-procedure-modal-reply-form [name = 'Code']").val(result.code);
                        private.modal.objects["internal-procedure-modal-reply"] = $("#internal-procedure-modal-reply").modal("show");
                    });
                },
                resend: function (element, event, url, data) {
                    var internalProcedureModalResendForm = document.getElementById("internal-procedure-modal-resend-form");
                    data = data.proto().decode();

                    _app.modules.form.reset({
                        element: internalProcedureModalResendForm
                    });

                    _app.modules.form.fill({
                        element: internalProcedureModalResendForm,
                        data: {
                            Content: data.internalProcedure.content,
                            InternalProcedureParentId: data.internalProcedureId,
                            UserInternalProcedureId: data.id
                        }
                    });

                    var dependencyId = $("#internal-procedure-modal-resend-form .dependency-select2")
                        .val($("#internal-procedure-modal-resend-form .dependency-select2 option:first-child").val())
                        .trigger("change.select2").val();
                    var documentTypeId = $("#internal-procedure-modal-resend-form .document-type-select2")
                        .val($("#internal-procedure-modal-resend-form .document-type-select2 option:first-child").val())
                        .trigger("change.select2").val();

                    $.ajax({
                        url: `/dependencia/tramites/internos/codigos/ultimo/get?dependencyId=${dependencyId}&documentTypeId=${documentTypeId}`.proto().parseURL()
                    }).done(function (result) {
                        $("#internal-procedure-modal-resend-form [name = 'Code']").val(result.code);
                        private.modal.objects["internal-procedure-modal-resend"] = $("#internal-procedure-modal-resend").modal("show");
                    });
                },
            }
        },
        validate: {
            getObject: function (key) {
                return private.validate.objects[key];
            }
        }
    };
}());

var userInternalProcedure2 = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        modal: {
            objects: {}
        },
        swal: {
            objects: {}
        },
        validate: {
            load: {
                accept: function () {
                    private.validate.objects["user-internal-procedure-modal-accept-form"] = $("#user-internal-procedure-modal-accept-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            userInternalProcedure2.ajax.load.accept(form, event);
                        }
                    });
                },
                archive: function () {
                    private.validate.objects["user-internal-procedure-modal-archive-form"] = $("#user-internal-procedure-modal-archive-form-2").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            userInternalProcedure2.ajax.load.archive(form, event);
                        }
                    });
                },
                deny: function () {
                    private.validate.objects["user-internal-procedure-modal-deny-form"] = $("#user-internal-procedure-modal-deny-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            userInternalProcedure2.ajax.load.deny(form, event);
                        }
                    });
                },
                restore: function () {
                    private.validate.objects["user-internal-procedure-modal-restore-form"] = $("#user-internal-procedure-modal-restore-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            userInternalProcedure2.ajax.load.restore(form, event);
                        }
                    });
                }
            },
            objects: {}
        }
    };

    return {
        ajax: {
            getObject: function (key) {
                return private.ajax.objects[key];
            },
            load: {
                accept: function (element, event) {
                    var formElements = element.elements;
                    var increasedDuration = formElements["IncreasedDuration"].value * 1;
                    //duration += increasedDuration != null ? increasedDuration : 0;

                    mApp.block(".modal-content");

                    private.ajax.objects["user-internal-procedure-ajax-accept"] = $.ajax({
                        data: {
                            Id: id,
                            Observation: formElements["Observation"].value,
                            "IncreasedDuration": increasedDuration
                        },
                        type: element.method,
                        url: element.action
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".modal-content");
                            swal.close();
                        })
                        .done(function (data, textStatus, jqXHR) {
                            _app.modules.form.reset({
                                element: element
                            });

                            $("#user-internal-procedure-modal-accept").modal("hide");
                            toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                            location.reload();
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            var responseText = jqXHR.responseText;

                            if (responseText != "" && jqXHR.status == 400) {
                                toastr.error(responseText, _app.constants.toastr.title.error);
                            } else {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                },
                archive: function (element, event) {
                    var formElements = element.elements;

                    mApp.block(".modal-content");

                    private.ajax.objects["user-internal-procedure-ajax-archive-2"] = $.ajax({
                        data: {
                            Id: id,
                            Observation: formElements["Observation"].value,
                            FolderId: formElements["FolderId"].value,
                        },
                        type: element.method,
                        url: element.action
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".modal-content");
                            swal.close();
                        })
                        .done(function (data, textStatus, jqXHR) {
                            $("#user-internal-procedure-modal-archive").modal("hide");
                            toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                            location.reload();
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            var responseText = jqXHR.responseText;

                            if (responseText != "" && jqXHR.status == 400) {
                                toastr.error(responseText, _app.constants.toastr.title.error);
                            } else {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                },
                deny: function (element, event) {
                    var formElements = element.elements;

                    mApp.block(".modal-content");

                    private.ajax.objects["user-internal-procedure-ajax-deny"] = $.ajax({
                        data: {
                            Id: id,
                            Observation: formElements["Observation"].value
                        },
                        type: element.method,
                        url: element.action
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".modal-content");
                            swal.close();
                        })
                        .done(function (data, textStatus, jqXHR) {
                            $("#user-internal-procedure-modal-deny").modal("hide");
                            toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                            location.reload();
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            var responseText = jqXHR.responseText;

                            if (responseText != "" && jqXHR.status == 400) {
                                toastr.error(responseText, _app.constants.toastr.title.error);
                            } else {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                },
                restore: function (element, event) {
                    var formElements = element.elements;

                    mApp.block(".modal-content");

                    private.ajax.objects["user-internal-procedure-ajax-restore"] = $.ajax({
                        data: {
                            Id: id,
                            Observation: formElements["Observation"].value
                        },
                        type: element.method,
                        url: element.action
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".modal-content");
                            swal.close();
                        })
                        .done(function (data, textStatus, jqXHR) {
                            $("#user-internal-procedure-modal-restore").modal("hide");
                            toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                            location.reload();
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            var responseText = jqXHR.responseText;

                            if (responseText != "" && jqXHR.status == 400) {
                                toastr.error(responseText, _app.constants.toastr.title.error);
                            } else {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                }
            }
        },
        init: function () {
            private.validate.load.accept();
            private.validate.load.archive();
            private.validate.load.deny();
            private.validate.load.restore();
        },
        modal: {
            getObject: function (key) {
                return private.modal.objects[key];
            },
            load: {
                accept: function (element, event, url, data) {
                    var userInternalProcedureModalAcceptForm = document.getElementById("user-internal-procedure-modal-accept-form");
                    data = data.proto().decode();

                    _app.modules.form.reset({
                        element: userInternalProcedureModalAcceptForm
                    });

                    _app.modules.form.fill({
                        element: userInternalProcedureModalAcceptForm,
                        data: {
                            Id: data.id,
                            "InternalProcedureViewModel.Duration": data.internalProcedure.duration
                        }
                    });

                    private.modal.objects["user-internal-procedure-modal-accept"] = $("#user-internal-procedure-modal-accept").modal("show");
                },
                archive: function (element, event, url, data) {
                    var userInternalProcedureModalArchiveForm = document.getElementById("user-internal-procedure-modal-archive-form-2");
                    data = data.proto().decode();

                    _app.modules.form.reset({
                        element: userInternalProcedureModalArchiveForm
                    });

                    _app.modules.form.fill({
                        element: userInternalProcedureModalArchiveForm,
                        data: {
                            Id: data.id
                        }
                    });

                    private.modal.objects["user-internal-procedure-modal-archive"] = $("#user-internal-procedure-modal-archive").modal("show");
                },
                deny: function (element, event, url, data) {
                    var userInternalProcedureModalDenyForm = document.getElementById("user-internal-procedure-modal-deny-form");
                    data = data.proto().decode();

                    _app.modules.form.reset({
                        element: userInternalProcedureModalDenyForm
                    });

                    _app.modules.form.fill({
                        element: userInternalProcedureModalDenyForm,
                        data: {
                            Id: data.id
                        }
                    });

                    private.modal.objects["user-internal-procedure-modal-deny"] = $("#user-internal-procedure-modal-deny").modal("show");
                },
                restore: function (element, event, url, data) {
                    var userInternalProcedureModalRestoreForm = document.getElementById("user-internal-procedure-modal-restore-form");
                    data = data.proto().decode();

                    _app.modules.form.reset({
                        element: userInternalProcedureModalRestoreForm
                    });

                    _app.modules.form.fill({
                        element: userInternalProcedureModalRestoreForm,
                        data: {
                            Id: data.id
                        }
                    });

                    private.modal.objects["user-internal-procedure-modal-restore"] = $("#user-internal-procedure-modal-restore").modal("show");
                }
            }
        },
        swal: {
            getObject: function (key) {
                return private.swal.objects[key];
            },
            load: {
                accept: function (element, event) {
                    var formElements = element.elements;

                    private.swal.objects["user-internal-procedure-swal-accept"] = swal({
                        preConfirm: function () {
                            return new Promise(function (resolve, reject) {
                                userInternalProcedure2.ajax.load.accept(element, event);
                            });
                        },
                        title: `¿Desea aceptar el trámite "${formElements["Subject"].value}?"`,
                        type: "warning",
                        showCancelButton: true,
                        showLoaderOnConfirm: true
                    });
                },
                archive: function (element, event) {
                    //var formElements = element.elements;

                    //private.swal.objects["user-internal-procedure-swal-archive"] = swal({
                    //    preConfirm: function () {
                    //        return new Promise(function (resolve, reject) {
                    //            userInternalProcedure2.ajax.load.archive(element, event);
                    //        });
                    //    },
                    //    title: `¿Desea archivar el trámite "${formElements["Subject"].value}?"`,
                    //    type: "warning",
                    //    showCancelButton: true,
                    //    showLoaderOnConfirm: true
                    //});
                },
                finish: function (element, event) {
                    //var formElements = element.elements;

                    //private.swal.objects["user-internal-procedure-swal-finish"] = swal({
                    //    preConfirm: function () {
                    //        return new Promise(function (resolve, reject) {
                    //            userInternalProcedure2.ajax.load.archive(element, event);
                    //        });
                    //    },
                    //    title: `¿Desea finalizar el trámite "${formElements["Subject"].value}?"`,
                    //    type: "warning",
                    //    showCancelButton: true,
                    //    showLoaderOnConfirm: true
                    //});
                },
                deny: function (element, event) {
                    var formElements = element.elements;

                    private.swal.objects["user-internal-procedure-swal-deny"] = swal({
                        preConfirm: function () {
                            return new Promise(function (resolve, reject) {
                                userInternalProcedure2.ajax.load.deny(element, event);
                            });
                        },
                        title: `¿Desea denegar el trámite "${formElements["Subject"].value}?"`,
                        type: "warning",
                        showCancelButton: true,
                        showLoaderOnConfirm: true
                    });
                },
                restore: function (element, event) {
                    var formElements = element.elements;

                    private.swal.objects["user-internal-procedure-swal-restore"] = swal({
                        preConfirm: function () {
                            return new Promise(function (resolve, reject) {
                                userInternalProcedure2.ajax.load.restore(element, event);
                            });
                        },
                        title: `¿Desea restaurar el trámite "${formElements["Subject"].value}?"`,
                        type: "warning",
                        showCancelButton: true,
                        showLoaderOnConfirm: true
                    });
                }
            }
        },
        validate: {
            getObject: function (key) {
                return private.validate.objects[key];
            }
        }
    };
})();


function acceptModal(element, event) {

	/*_app.modules.form.reset({
		element: $("#user-internal-procedure-modal-create-form")[0]
	});*/

    $("#user-internal-procedure-modal-accept").modal("show");
}

function denyModal(element, event) {

	/*_app.modules.form.reset({
		element: $("#user-internal-procedure-modal-create-form")[0]
	});*/

    $("#user-internal-procedure-modal-deny").modal("show");
}


function archiveModal(element, event) {

	/*_app.modules.form.reset({
		element: $("#user-internal-procedure-modal-create-form")[0]
	});*/

    $("#user-internal-procedure-modal-archive-2").modal("show");
}

function finishModal(element, event) {

	/*_app.modules.form.reset({
		element: $("#user-internal-procedure-modal-create-form")[0]
	});*/

    $("#user-internal-procedure-modal-finish").modal("show");
}

function replyModal(element, event) {

	/*_app.modules.form.reset({
		element: $("#user-internal-procedure-modal-create-form")[0]
	});*/


    var dependencyId = $("#internal-procedure-modal-resend-form .dependency-select2")
        .val($("#internal-procedure-modal-resend-form .dependency-select2 option:first-child").val())
        .trigger("change.select2").val();
    var documentTypeId = $("#internal-procedure-modal-resend-form .document-type-select2")
        .val($("#internal-procedure-modal-resend-form .document-type-select2 option:first-child").val())
        .trigger("change.select2").val();
    $.ajax({
        url: `/dependencia/tramites/internos/codigos/ultimo/get?dependencyId=${dependencyId}&documentTypeId=${documentTypeId}`.proto().parseURL()
    }).done(function (result) {
        $("#internal-procedure-modal-reply-form [name = 'Code']").val(result.code);
    });
    $("#internal-procedure-modal-reply").modal("show");
}

function resendModal(element, event) {

	/*_app.modules.form.reset({
		element: $("#user-internal-procedure-modal-create-form")[0]
	});*/

    var dependencyId = $("#internal-procedure-modal-resend-form .dependency-select2")
        .val($("#internal-procedure-modal-resend-form .dependency-select2 option:first-child").val())
        .trigger("change.select2").val();
    var documentTypeId = $("#internal-procedure-modal-resend-form .document-type-select2")
        .val($("#internal-procedure-modal-resend-form .document-type-select2 option:first-child").val())
        .trigger("change.select2").val();

    $.ajax({
        url: `/dependencia/tramites/internos/codigos/ultimo/get?dependencyId=${dependencyId}&documentTypeId=${documentTypeId}`.proto().parseURL()
    }).done(function (result) {
        $("#internal-procedure-modal-resend-form [name = 'Code']").val(result.code);
    });
    $("#internal-procedure-modal-resend").modal("show");
}

var signedDocumentForm = (function () {

    var form = {
        init: function () {
            $("#signed-document-form").validate({
                submitHandler: function (e) {
                    mApp.block("#pdf-viewer-modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        //$(".m-alert").addClass("m--hide");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    }).fail(function (error) {
                        //if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                        //else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                        //$("#add_form_msg").removeClass("m--hide").show();
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    }).always(function () {
                        mApp.unblock("#pdf-viewer-modal .modal-content");
                    });
                }
            });
        }
    };

    var select = {
        init: function () {
            $.ajax({
                url: "/dependencia/tramites/internos/usuarios/archivadores/get".proto().parseURL()
            }).done(function (result) {
                $("#folder_archive").select2({
                    data: result,
                    dropdownParent: $("#user-internal-procedure-modal-archive-2")
                });

                $("#folder-select-finished").select2({
                    data: result,
                    dropdownParent: $("#user-internal-procedure-modal-finish")
                });
            });
        }
    }

    return {
        init: function () {
            form.init();
            select.init();
        }
    }
})();

$(function () {
    userInternalProcedure.init();
    internalProcedure.init();
    userInternalProcedure2.init();
    signedDocumentForm.init();

    $(".input-summernote").summernote({
        height: 250,
        toolbar: [
            ['style', ['bold', 'italic', 'underline']],
            ['fontsize', ['fontsize']],
            ['color', ['color']],
            ['para', ['ul', 'ol', 'paragraph']],
            ['height', ['height']]
        ]
    });
})