var userInternalProcedureDerivationDerive = (function () {
	var private = {
		ajax: {
			objects: {}
		},
		datatable: {
			load: {
				dependency: function () {
					private.datatable.objects["user-internal-procedure-derivation-derive-form-datatable-dependency"] = $("#user-internal-procedure-derivation-derive-form-datatable-dependency").mDatatable({
						data: {
							source: {
								read: {
									method: "GET",
									url: "/dependencia/dependencias/get".proto().parseURL(),
								},
							},
						},
						columns: [
							{
								field: "name",
								title: "Nombre de la Dependencia"
							},
							{
								field: "select",
								title: "Seleccionar",
								template: function (row) {
									var template = `
										<span class="m-switch m-switch--outline m-switch--icon m-switch--primary">
											<label>
												<input type="checkbox" name="Dependency_${row.id}" onchange="userInternalProcedureDerivationDerive.checkbox.load.dependency(this, event, '${row.proto().encode()}')">
												<span></span>
											</label>
										</span>
									`;

									return template;
								}
							}
							/*{
								field: "requestAnswer",
								title: "Solicitar Respuesta",
								template: function (row) {
									var template = `
										<span class="m-switch m-switch--outline m-switch--icon m-switch--primary">
											<label>
												<input type="checkbox" name="DependencyRequestAnswer_${row.id}" onchange="userInternalProcedureDerivationDerive.checkbox.load.dependencyRequestAnswer(this, event, '${row.proto().encode()}')" checked disabled>
												<span></span>
											</label>
										</span>
									`;

									return template;
								}
							}*/
						]
					});
				},
				documentFiles: function () {
					private.datatable.objects["user-internal-procedure-derivation-derive-form-datatable-document-files"] = $("#user-internal-procedure-derivation-derive-form-datatable-document-files").DataTable({
						columns: [
							{
								data: "fileName",
								title: "Nombre del Archivo"
							},
							{
								data: "size",
								title: "Tamaño",
								render: function (data, type, row, meta) {
									var render = _app.modules.unit.bytesToSize(data);

									return render;
								}
							},
							{
								data: "options",
								title: "Opciones",
								render: function (data, type, row, meta) {
									var render = `
										<button type="button" class="btn btn-danger m-btn btn-sm m-btn--icon" onclick="userInternalProcedureDerivationDerive.swal.load.deleteDocumentFile(this, event, '${row.proto().encode()}')"><i class="la la-trash"></i></button>
									`;

									return render;
								}
							}
						],
						columnDefs: [
							{
								"orderable": false,
								"targets": [2]
							}
						],
						data: private.other.documentFiles,
						lengthChange: false,
						lengthMenu: [3],
						processing: false,
						serverSide: false
					});
				},
				reference: function () {
					private.datatable.objects["user-internal-procedure-derivation-derive-form-datatable-references"] = $("#user-internal-procedure-derivation-derive-form-datatable-references").DataTable({
						columns: [
							{
								data: "name",
								title: "Nombre de la Referencia"
							},
							{
								data: "options",
								title: "Opciones",
								render: function (data, type, row, meta) {
									var render = `
										<button type="button" class="btn btn-danger m-btn btn-sm m-btn--icon" onclick="userInternalProcedureDerivationDerive.swal.load.deleteReference(this, event, '${row.proto().encode()}')"><i class="la la-trash"></i></button>
									`;

									return render;
								}
							}
						],
						columnDefs: [
							{
								"orderable": false,
								"targets": [1]
							}
						],
						data: private.other.userInternalProcedureDerivationReferences,
						lengthChange: false,
						lengthMenu: [3],
						processing: false,
						serverSide: false
					});
				}
			},
			objects: {}
		},
		modal: {
			objects: {}
		},
		other: {
			documentFiles: [],
			userInternalProcedureDerivationReferences: [],
			userInternalProcedureDerivationDependencies: []
		},
		select2: {
			load: {
				priority: function () {
					$(".priority-select2").proto().htmlElement(function (element) {
						var jQueryElement = $(element);
						var jQueryElementVal = jQueryElement.val();

						_app.modules.select.fill({
							data: userInternalProcedurePrioritiesValues,
							element: element,
							selectedValue: jQueryElementVal
						});

						var jQueryElementModalParent = jQueryElement.parents(".modal");
						var select2Options = {
							placeholder: "Prioridades"
						};

						if (jQueryElementModalParent.length > 0) {
							select2Options.dropdownParent = jQueryElementModalParent;
						}

						jQueryElement.select2(select2Options);
					});
				}
			},
			objects: {}
		},
		summernote: {
			load: {
				content: function () {
					private.summernote.objects["user-internal-procedure-derivation-derive-form-content-summernote"] = $("#user-internal-procedure-derivation-derive-form .content-summernote").summernote({
						disableResizeEditor: true,
						height: 150,
						toolbar: [
							["style", ["bold", "italic", "underline", "clear"]],
							["font", ["strikethrough", "superscript", "subscript"]],
							["fontsize", ["fontsize"]],
							["color", ["color"]],
							["para", ["ul", "ol", "paragraph"]],
							["height", ["height"]]
						]
					});
				}
			},
			objects: {}
		},
		swal: {
			objects: {}
		},
		validate: {
			load: {
				createReference: function () {
					private.validate.objects["user-internal-procedure-derivation-modal-create-reference-form"] = $("#user-internal-procedure-derivation-modal-create-reference-form").validate({
						submitHandler: function (form, event) {
							var formElements = form.elements;

							event.preventDefault();
							private.other.userInternalProcedureDerivationReferences.push({
								name: formElements["Name"].value
							});

							_app.modules.form.reset({
								element: form
							});

							userInternalProcedureDerivationDerive.datatable.reset(userInternalProcedureDerivationDerive.datatable.getObject("user-internal-procedure-derivation-derive-form-datatable-references"), userInternalProcedureDerivationDerive.other.getUserInternalProcedureDerivationReferences());
							userInternalProcedureDerivationDerive.modal.getObject("user-internal-procedure-derivation-modal-create-reference").modal("hide");
						}
					});
				},
				derive: function () {
					private.validate.objects["user-internal-procedure-derivation-derive-form"] = $("#user-internal-procedure-derivation-derive-form").validate({
						submitHandler: function (form, event) {
							event.preventDefault();
							userInternalProcedureDerivationDerive.ajax.load.derive(form, event);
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
				derive: function (element, event) {
					var formElements = element.elements;
					var data = new FormData();
					var documentFiles = userInternalProcedureDerivationDerive.other.getDocumentFiles();
					var userInternalProcedureDerivationReferences = userInternalProcedureDerivationDerive.other.getUserInternalProcedureDerivationReferences();
					var userInternalProcedureDerivationDependencies = userInternalProcedureDerivationDerive.other.getUserInternalProcedureDerivationDependencies();

					if (userInternalProcedureDerivationDependencies.length <= 0) {
						toastr.error("No existe un destino válido seleccionado", _app.constants.toastr.title.error);
						return;
					}

					data.append("UserInternalProcedureId", formElements["UserInternalProcedureId"].value);
					data.append("Content", formElements["Content"].value);
					data.append("Pages", formElements["Pages"].value);
					data.append("Priority", formElements["Priority"].value);
					data.proto().appendArray(userInternalProcedureDerivationDependencies, "UserInternalProcedureDerivationDependencyViewModels");
					data.proto().appendArray(userInternalProcedureDerivationReferences, "UserInternalProcedureDerivationReferenceViewModels");
					data.proto().appendFiles(documentFiles, "DocumentFiles", "file");

					mApp.block(".m-portlet__body");

					private.ajax.objects["user-internal-procedure-derivation-derive-ajax-derive"] = $.ajax({
						contentType: false,
						data: data,
						processData: false,
						type: element.method,
						url: element.action,
						xhr: function () {
							var xhr = new window.XMLHttpRequest();

							if (documentFiles.length > 0) {
								$(formElements["DocumentFiles"]).parent().addProgressBar();

								xhr.upload.onprogress = function (event) {
									if (event.lengthComputable) {
										var completedPercentage = (event.loaded / event.total) * 100;

										$(element).find(".progress-bar").width(`${completedPercentage}%`);
									}
								}
							}

							return xhr;
						}
					})
						.always(function (data, textStatus, jqXHR) {
							mApp.unblock(".m-portlet__body");
							$(formElements["DocumentFiles"]).parent().removeProgressBar();
						})
						.done(function (data, textStatus, jqXHR) {
							toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
							window.location.href = "/dependencia/tramites/internos/usuarios".proto().parseURL();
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
		checkbox: {
			load: {
				dependencyRequestAnswer: function (element, event, data) {
					var userInternalProcedureDerivationDependencies = userInternalProcedureDerivationDerive.other.getUserInternalProcedureDerivationDependencies();
					data = data.proto().decode();

					for (var i = 0; i < userInternalProcedureDerivationDependencies.length; i++) {
						var userInternalProcedureDerivationDependency = userInternalProcedureDerivationDependencies[i];

						if (userInternalProcedureDerivationDependency.dependencyId == data.id) {
							userInternalProcedureDerivationDependency["hasRequestedAnswer"] = element.checked;

							break;
						}
					}
				},
				dependency: function (element, event, data) {
					//var userInternalProcedureDerivationCreateForm = document.getElementById("user-internal-procedure-derivation-derive-form");
					//var userInternalProcedureCreateDerivationFormElements = userInternalProcedureDerivationCreateForm.elements;
					data = data.proto().decode();

					if (element.checked) {
						//userInternalProcedureCreateDerivationFormElements[`DependencyRequestAnswer_${data.id}`].checked = true;
						//userInternalProcedureCreateDerivationFormElements[`DependencyRequestAnswer_${data.id}`].disabled = false;

						private.other.userInternalProcedureDerivationDependencies.push({
							dependencyId: data.id,
							hasRequestedAnswer: true
						});
					} else {
						var userInternalProcedureDerivationDependencies = userInternalProcedureDerivationDerive.other.getUserInternalProcedureDerivationDependencies();
						//userInternalProcedureCreateDerivationFormElements[`DependencyRequestAnswer_${data.id}`].disabled = true;

						for (var i = 0; i < userInternalProcedureDerivationDependencies.length; i++) {
							var userInternalProcedureDerivationDependency = userInternalProcedureDerivationDependencies[i];

							if (userInternalProcedureDerivationDependency.dependencyId == data.id) {
								userInternalProcedureDerivationDependencies.splice(i, 1);
							}
						}
					}
				}
			}
		},
		datatable: {
			getObject: function (key) {
				return private.datatable.objects[key];
			},
			reset: function (object, data) {
				object.clear();
				object.rows.add(data);
				object.draw();
			}
		},
		file: {
			load: {
				documentFiles: function (element, event) {
					var target = event.target || window.event.srcElement;
					var targetFiles = target.files;
					var targetFilesLength = targetFiles.length;
					private.other.documentFiles = [];

					if (FileReader && targetFiles && targetFilesLength > 0) {
						for (var i = 0; i < targetFilesLength; i++) {
							var targetFile = targetFiles[i];

							private.other.documentFiles.push({
								id: i,
								file: targetFile,
								fileName: targetFile.name,
								type: targetFile.type,
								size: targetFile.size
							})
						}

						element.value = null;
						element.nextElementSibling.innerHTML = `${targetFilesLength} archivo${targetFilesLength != 1 ? "s" : ""} seleccionado${targetFilesLength != 1 ? "s" : ""}`;
					}

					userInternalProcedureDerivationDerive.datatable.reset(userInternalProcedureDerivationDerive.datatable.getObject("user-internal-procedure-derivation-derive-form-datatable-document-files"), userInternalProcedureDerivationDerive.other.getDocumentFiles());
					event.stopImmediatePropagation();
				}
			}
		},
		init: function () {
			private.datatable.load.dependency();
			private.datatable.load.documentFiles();
			private.datatable.load.reference();
			private.select2.load.priority();
			private.summernote.load.content();
			private.validate.load.createReference();
			private.validate.load.derive();
		},
		modal: {
			getObject: function (key) {
				return private.modal.objects[key];
			},
			load: {
				createReference: function (element, event) {
					private.modal.objects["user-internal-procedure-derivation-modal-create-reference"] = $("#user-internal-procedure-derivation-modal-create-reference").modal("show");
				}
			}
		},
		other: {
			getDocumentFiles: function () {
				return private.other.documentFiles;
			},
			getUserInternalProcedureDerivationReferences: function () {
				return private.other.userInternalProcedureDerivationReferences;
			},
			getUserInternalProcedureDerivationDependencies: function () {
				return private.other.userInternalProcedureDerivationDependencies;
			}
		},
		select2: {
			getObject: function (key) {
				return private.select2.objects[key];
			}
		},
		summernote: {
			getObject: function (key) {
				return private.summernote.objects[key];
			}
		},
		swal: {
			getObject: function (key) {
				return private.swal.objects[key];
			},
			load: {
				deleteDocumentFile: function (element, event, data) {
					data = data.proto().decode();

					private.swal.objects["user-internal-procedure-derivation-derive-form-swal-delete-document-file"] = swal({
						preConfirm: function () {
							return new Promise(function (resolve, reject) {
								var documentFiles = userInternalProcedureDerivationDerive.other.getDocumentFiles();

								for (var i = 0; i < documentFiles.length; i++) {
									if (documentFiles[i].id == data.id) {
										private.other.documentFiles.splice(i, 1);
										break;
									}
								};

								var userInternalProcedureDerivationDeriveForm = document.getElementById("user-internal-procedure-derivation-derive-form");
								var documentFilesLength = documentFiles.length;

								if (documentFilesLength <= 0) {
									userInternalProcedureDerivationDeriveForm["DocumentFiles"].nextElementSibling.innerHTML = "Seleccione archivos";
								} else {
									userInternalProcedureDerivationDeriveForm["DocumentFiles"].nextElementSibling.innerHTML = `${documentFilesLength} archivo${documentFilesLength != 1 ? "s" : ""} seleccionado${documentFilesLength != 1 ? "s" : ""}`;
								}

								userInternalProcedureDerivationDerive.datatable.reset(userInternalProcedureDerivationDerive.datatable.getObject("user-internal-procedure-derivation-derive-form-datatable-document-files"), documentFiles);
								toastr.success(_app.constants.toastr.message.success.delete, _app.constants.toastr.title.success);
								swal.close();
							});
						},
						title: `¿Desea eliminar el archivo "${data.fileName}?"`,
						type: "warning",
						showCancelButton: true,
						showLoaderOnConfirm: true
					});
				},
				deleteReference: function (element, event, data) {
					data = data.proto().decode();

					private.swal.objects["user-internal-procedure-derivation-derive-form-swal-delete-reference"] = swal({
						preConfirm: function () {
							return new Promise(function (resolve, reject) {
								var references = userInternalProcedureDerivationDerive.other.getUserInternalProcedureDerivationReferences();

								for (var i = 0; i < references.length; i++) {
									if (references[i].id == data.id) {
										private.other.userInternalProcedureDerivationReferences.splice(i, 1);
										break;
									}
								};

								userInternalProcedureDerivationDerive.datatable.reset(userInternalProcedureDerivationDerive.datatable.getObject("user-internal-procedure-derivation-derive-form-datatable-references"), references);
								toastr.success(_app.constants.toastr.message.success.delete, _app.constants.toastr.title.success);
								swal.close();
							});
						},
						title: `¿Desea eliminar la referencia "${data.name}?"`,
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

var userInternalProcedureDerivationDetail = (function () {
	var private = {
		datatable: {
			load: {
				documentFiles: function () {
					private.datatable.objects["user-internal-procedure-derivation-detail-form-datatable-document-files"] = $("#user-internal-procedure-derivation-detail-form-datatable-document-files").mDatatable({
						data: {
							source: {
								read: {
									method: "GET",
									url: `/dependencia/tramites/internos/usuarios/derivaciones/archivos/${id}/get`.proto().parseURL(),
								},
							},
						},
						columns: [
							{
								field: "fileName",
								title: "Nombre del Archivo"
							},
							{
								field: "size",
								title: "Tamaño",
								template: function (row) {
									var template = _app.modules.unit.bytesToSize(row.size);

									return template;
								}
							},
							{
								field: "options",
								title: "Opciones",
								sortable: false,
								filterable: false,
								template: function (row) {
									var template = `
										<a href="${row.path}" class="btn btn-primary m-btn m-btn--icon m-btn--icon-only">
											<i class="la la-download"></i>
										</a>
									`;

									return template;
								}
							}
						]
					});
				},
				reference: function () {
					private.datatable.objects["user-internal-procedure-derivation-detail-form-datatable-reference"] = $("#user-internal-procedure-derivation-detail-form-datatable-reference").mDatatable({
						data: {
							source: {
								read: {
									method: "GET",
									url: `/dependencia/tramites/internos/usuarios/derivaciones/referencias/${id}/get`.proto().parseURL(),
								},
							},
						},
						columns: [
							{
								field: "name",
								title: "Nombre de la Referencia"
							}
						]
					});
				}
			},
			objects: {}
		},
		summernote: {
			load: {
				content: function () {
					private.summernote.objects["user-internal-procedure-derivation-detail-form-content-summernote"] = $("#user-internal-procedure-derivation-detail-form .content-summernote").summernote({
						disableResizeEditor: true,
						height: 150,
						toolbar: [
							["style", ["bold", "italic", "underline", "clear"]],
							["font", ["strikethrough", "superscript", "subscript"]],
							["fontsize", ["fontsize"]],
							["color", ["color"]],
							["para", ["ul", "ol", "paragraph"]],
							["height", ["height"]]
						]
					});

					userInternalProcedureDerivationDetail.summernote.getObject("user-internal-procedure-derivation-detail-form-content-summernote").summernote("disable");
				}
			},
			objects: {}
		}
	}

	return {
		datatable: {
			getObject: function (key) {
				return private.datatable.objects[key];
			},
			reset: function (object, data) {
				object.clear();
				object.rows.add(data);
				object.draw();
			}
		},
		init: function () {
			private.datatable.load.documentFiles();
			private.datatable.load.reference();
			private.summernote.load.content();
		},
		summernote: {
			getObject: function (key) {
				return private.summernote.objects[key];
			}
		}
	}
})();

$(function () {
	userInternalProcedureDerivationDerive.init();
	userInternalProcedureDerivationDetail.init();

	$(".nav-link.m-tabs__link").on("shown.bs.tab", function (event) {
		userInternalProcedureDerivationDerive.datatable.getObject("user-internal-procedure-derivation-derive-form-datatable-dependency").adjustCellsWidth();
		userInternalProcedureDerivationDetail.datatable.getObject("user-internal-procedure-derivation-detail-form-datatable-document-files").adjustCellsWidth();
		userInternalProcedureDerivationDetail.datatable.getObject("user-internal-procedure-derivation-detail-form-datatable-reference").adjustCellsWidth();
	});
});
