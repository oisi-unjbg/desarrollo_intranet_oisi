var procedure = (function () {
	var private = {
		ajax: {
			objects: {}
		},
		datatable: {
			load: {
				get: function () {
					private.datatable.objects["procedure-datatable-get"] = $("#procedure-datatable-get").mDatatable({
						data: {
							source: {
								read: {
									method: "GET",
									url: "/dependencia/tramites/get".proto().parseURL()
								}
							}
						},
						columns: [
							{
								field: "name",
								title: "Nombre del Trámite"
							},
							{
								field: "duration",
								title: "Duración",
								template: function (row) {
									var template = "";
									template += row.duration;
									template += row.duration !== 1 ? " días" : " día";

									return template;
								}
							},
							{
								field: "procedureRequirementsCostSum",
								title: "Costo",
								template: function (row) {
									var template = "";
									template += "S/. ";
									template += row.procedureRequirementsCostSum.toFixed(2);

									return template;
								}
							},
							{
								field: "uit",
								title: "UITs",
								template: function (row) {
									var template = "";

									if (uit != null) {
										template += (row.procedureRequirementsCostSum / uit.value).toFixed(2);
										template += " UITs";
									} else {
										template += "---";
									}

									return template;
								}
							},
							{
								field: "options",
								title: "Opciones",
								sortable: false,
								filterable: false,
								template: function (row) {
									var template = "";
									template += "<button class=\"btn btn-primary btn-sm m-btn m-btn--icon\" onclick=\"procedure.modal.load.request(this, event, '";
									template += row.proto().encode();
									template += "')\"><span><i class=\"la la-book\"></i><span> Solicitar </span></span></button> ";

									return template;
								}
							}
						]
					});
				}
			},
			objects: {}
		},
		modal: {
			objects: {}
		},
		select2: {
			load: {
				user: function () {
					$("#procedure-modal-request .user-select2").select2({
						ajax: {
							data: function (params) {
								var data = {
									term: params.term,
									q: params.q,
									_type: params._type,
									page: params.page
								};

								return data;
							},
							url: "/dependencia/usuarios/select2/get".proto().parseURL()
						},
						dropdownParent: $("#procedure-modal-request"),
						minimumInputLength: 2,
						placeholder: "Búsqueda de Usuarios",
						processResults: function (data, params) {
							var result = {
								results: data.items
							};

							return result;
						}
					});

					$("#procedure-modal-request .user-select2").on("select2:select", function (event) {
						var data = $(this).select2('data')[0];
						var procedureModalRequestForm = document.getElementById("procedure-modal-request-form");

						procedureModalRequestForm.elements["UserName"].value = data.text;
					});
				}
			},
			objects: {}
		},
		swal: {
			load: {
				request: function (element, event) {
					var formElements = element.elements;

					private.swal.objects["procedure-swal-request"] = swal({
						preConfirm: function () {
							return new Promise(function (resolve, reject) {
								procedure.ajax.load.request(element, event);
							});
						},
						title: "¿Desea asignar el trámite \"" + formElements["ProcedureName"].value + "\" al usuario \"" + formElements["UserName"].value + "\"?",
						type: "warning",
						showCancelButton: true,
						showLoaderOnConfirm: true
					});
				}
			},
			objects: {}
		},
		validate: {
			load: {
				request: function () {
					private.validate.objects["procedure-modal-request-form"] = $("#procedure-modal-request-form").validate({
						submitHandler: function (form, event) {
							event.preventDefault();
							private.swal.load.request(form, event);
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
				request: function (element, event) {
					var formElements = element.elements;

					mApp.block(".modal-content");

					private.ajax.objects["procedure-ajax-request"] = $.ajax({
						data: {
							ProcedureId: formElements["ProcedureId"].value,
							UserId: formElements["UserId"].value
						},
						type: element.method,
						url: element.action
					})
						.always(function (data, textStatus, jqXHR) {
							swal.close();
							mApp.unblock(".modal-content");
						})
						.done(function (data, textStatus, jqXHR) {
							_app.modules.form.reset({
								element: element
							});

							$("#procedure-modal-request-form .select2-hidden-accessible").val(null).trigger("change");
							activeUserProcedure.datatable.getObject("active-user-procedure-datatable-get").reload();
							procedure.modal.getObject("procedure-modal-request").modal("hide");
							toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
						})
						.fail(function (jqXHR, textStatus, errorThrown) {
							toastr.error(_app.constants.toastr.message.error.create, _app.constants.toastr.title.error);
						});
				}
			}
		},
		datatable: {
			getObject: function (key) {
				return private.datatable.objects[key];
			}
		},
		init: function () {
			private.datatable.load.get();
			private.select2.load.user();
			private.validate.load.request();
		},
		modal: {
			getObject: function (key) {
				return private.modal.objects[key];
			},
			load: {
				request: function (element, event, data) {
					var procedureModalRequestForm = document.getElementById("procedure-modal-request-form");
					data = data.proto().decode();

					_app.modules.form.reset({
						element: procedureModalRequestForm
					});

					_app.modules.form.fill({
						element: procedureModalRequestForm,
						data: {
							ProcedureId: data.id,
							ProcedureName: data.name
						}
					});

					private.modal.objects["procedure-modal-request"] = $("#procedure-modal-request").modal("show");
				}
			}
		},
		select2: {
			getObject: function (key) {
				return private.select2.objects[key];
			}
		},
		swal: {
			getObject: function (key) {
				return private.swal.objects[key];
			}
		},
		validate: {
			getObject: function (key) {
				return private.validate.objects[key];
			}
		}
	};
})();

var activeUserProcedure = (function () {
	var private = {
		ajax: {
			objects: {}
		},
		datatable: {
			load: {
				documentFiles: function () {
					private.datatable.objects["active-user-procedure-modal-derive-form-datatable-document-files"] = $("#active-user-procedure-modal-derive-form-datatable-document-files").DataTable({
						data: private.other.documentFiles,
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
								orderable: false,
								render: function (data, type, row, meta) {
									var render = `
										<button type="button" class="btn btn-danger m-btn btn-sm m-btn--icon" onclick="activeUserProcedure.swal.load.deleteDocumentFile(this, event, '${row.proto().encode()}')"><i class="la la-trash"></i></button>
									`;

									return render;
								},
								title: "Opciones"
							}
						],
						lengthChange: false,
						lengthMenu: [3],
						processing: false,
						serverSide: false
					});
				},
				get: function () {

					$("#search-1").doneTyping(function () {
						activeUserProcedure.datatable.getObject("active-user-procedure-datatable-get").draw();
                    });


                    $("#status-select").select2({
                        minimumResultsForSearch: 10
                    });

                    $("#status-select").on("change", function () {
                        activeUserProcedure.datatable.getObject("active-user-procedure-datatable-get").ajax.reload();
                    });

					private.datatable.objects["active-user-procedure-datatable-get"] = $("#active-user-procedure-datatable-get").DataTable({		
						ajax: {
							data: function (data, settings) {
								data["searchValue"] = $("#search-1").val();
                                data["status"] = $("#status-select").val();
							},
							url: "/dependencia/tramites/usuarios/activos/get".proto().parseURL(),
							type: "GET",
						},
						order: [[6, 'desc']],
						columns: [
							{
								data: "generatedId",
								title: "#",
								width: 40
							},
							{
								data: "producreName",
								title: "Nombre del Trámite"
							},
							{
								data: "nameUser",
								title: "Nombre del Solicitante"
							},
							{
								data: "dependencyName",
								title: "Nombre de la Dependencia",
								render: function (data, type, row, meta) {
									var template = "";

									if (row.dependency != null) {
										template += row.dependencyName;
									} else {
										template += "---";
									}

									return template;
								}
							},
							{
								data: "duration",
								title: "Duración",
								render: function (data, type, row, meta) {
									var template = "";
									template += row.duration;
									template += row.duration !== 1 ? " días" : " día";

									return template;
								}
							},
							{
								data: "status",
								title: "Estado",

							},
							{
								data: "parsedCreatedAt",
								title: "Fecha de Solicitud",
								render: function (data, type, row, meta) {
									var createdAtDate = new Date(row.createdAt);
									var createdAtDuration = createdAtDate.proto().addDays(row.duration);
									var createdAtDurationDate = createdAtDuration.proto().toDate();
									var date = new Date().proto().toDate();
									var template = "";
									template = "<span class=\"m--font-"

									if (createdAtDurationDate < date) {
										template += "danger";
									} else if (createdAtDurationDate.valueOf() == date.valueOf()) {
										template += "warning";
									} else {
										template += "success";
									}

									template += "\">";
									template += row.parsedCreatedAt;
									template += "</span>";

									return template;
								}
							},
							{
								data: "options",
								title: "Opciones",
								sortable: false,
								filterable: false,
								overflow: "visible",
								render: function (data, type, row, meta) {
									var template = "";
									//template += "<span class=\"dropdown\"><a href=\"#\" class=\"btn m-btn m-btn--hover-brand m-btn--icon m-btn--icon-only m-btn--pill\" data-toggle=\"dropdown\" aria-expanded=\"true\"><i class=\"la la-ellipsis-h\"></i></a><div class=\"dropdown-menu dropdown-menu-right\">";
									//template += "<a class=\"dropdown-item\" href=\"#\" onclick=\"activeUserProcedure.modal.load.comment(this, event, '";
									//template += row.proto().encode();
									//template += "')\"><span><i class=\"la la-sticky-note\"></i><span> Sustento </span></span></a>";

									//if (row.status == userProcedureStatusIndices["IN_PROCESS"]) {
									//	template += "<a class=\"dropdown-item\" href=\"#\" onclick=\"activeUserProcedure.modal.load.derive(this, event, '";
									//	template += "/dependencia/tramites/usuarios/derivar/post".proto().parseURL();
									//	template += "', '";
									//	template += row.proto().encode();
									//	template += "')\"><span><i class=\"la la-send\"></i><span> Derivar </span></span></a>";
									//	template += "<a class=\"dropdown-item\" href=\"#\" onclick=\"activeUserProcedure.modal.load.accept(this, event, '";
									//	template += "/dependencia/tramites/usuarios/aceptar/post".proto().parseURL();
									//	template += "', '";
									//	template += row.proto().encode();
									//	template += "')\"><span><i class=\"la la-check\"></i><span> Aceptar </span></span></a>";
									//	template += "<a class=\"dropdown-item\" href=\"#\" onclick=\"activeUserProcedure.modal.load.archive(this, event, '";
									//	template += "/dependencia/tramites/usuarios/archivar/post".proto().parseURL();
									//	template += "', '";
									//	template += row.proto().encode();
									//	template += "')\"><span><i class=\"la la-archive\"></i><span> Archivar </span></span></a>";
									//}

									//if (row.status != userProcedureStatusIndices["ACCEPTED"] && row.status != userProcedureStatusIndices["NOT_APPLICABLE"]) {
									//	template += "<a class=\"dropdown-item\" href=\"#\" onclick=\"activeUserProcedure.modal.load.deny(this, event, '";
									//	template += "/dependencia/tramites/usuarios/denegar/post".proto().parseURL();
									//	template += "', '";
									//	template += row.proto().encode();
									//	template += "')\"><span><i class=\"la la-close\"></i><span> Denegar </span></span></a>";
									//}

									template += "</div></span>";
									template += "<a href=\"";
									template += "/dependencia/tramites/usuarios/detalle".proto().parseURL();
									template += "/";
									template += row.id;
									template += "\" class=\"m-portlet__nav-link btn m-btn m-btn--hover-brand m-btn--icon m-btn--icon-only m-btn--pill btn-ref-detail\" title=\"Detalle\"><i class=\"la la-eye\"></i></a>";

									return template;
								}
							}
						],
						search: {
							input: $("#search-1")
						}
					});
				}
			},
			objects: {}
		},
		modal: {
			objects: {}
		},
		other: {
			dependencyNames: null,
			documentFiles: null,
			filteredProcedureDependencies: null,
			procedureDependencies: null,
			procedureId: null
		},
		select2: {
			load: {
				user: function () {
					$("#active-user-procedure-header-form .user-select2").on("select2:select", function (event) {
						var data = $(this).select2('data')[0];
						var activeUserProcedureDatatableGet = activeUserProcedure.datatable.getObject("active-user-procedure-datatable-get");

						activeUserProcedureDatatableGet.setDataSourceParam("userId", data.id);
						activeUserProcedureDatatableGet.load();
					});
				}
			}
		},
		swal: {
			objects: {}
		},
		validate: {
			load: {
				accept: function () {
					private.validate.objects["active-user-procedure-modal-accept-form"] = $("#active-user-procedure-modal-accept-form").validate({
						submitHandler: function (form, event) {
							event.preventDefault();
							activeUserProcedure.swal.load.accept(form, event);
						}
					});
				},
				archive: function () {
					private.validate.objects["active-user-procedure-modal-archive-form"] = $("#active-user-procedure-modal-archive-form").validate({
						submitHandler: function (form, event) {
							event.preventDefault();
							activeUserProcedure.swal.load.archive(form, event);
						}
					});
				},
				deny: function () {
					private.validate.objects["active-user-procedure-modal-deny-form"] = $("#active-user-procedure-modal-deny-form").validate({
						submitHandler: function (form, event) {
							event.preventDefault();
							activeUserProcedure.swal.load.deny(form, event);
						}
					});
				},
				derive: function () {
					private.validate.objects["active-user-procedure-modal-derive-form"] = $("#active-user-procedure-modal-derive-form").validate({
						submitHandler: function (form, event) {
							event.preventDefault();
							activeUserProcedure.swal.load.derive(form, event);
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

					mApp.block(".modal-content");

					private.ajax.objects["active-user-procedure-ajax-accept"] = $.ajax({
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
							activeUserProcedure.datatable.getObject("active-user-procedure-datatable-get").reload();
							historicUserProcedure.datatable.getObject("historic-user-procedure-datatable-get").reload();
							activeUserProcedure.modal.getObject("active-user-procedure-modal-accept").modal("hide");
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
				},
				archive: function (element, event) {
					var formElements = element.elements;

					mApp.block(".modal-content");

					private.ajax.objects["active-user-procedure-ajax-archive"] = $.ajax({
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
							activeUserProcedure.datatable.getObject("active-user-procedure-datatable-get").reload();
							historicUserProcedure.datatable.getObject("historic-user-procedure-datatable-get").reload();
							activeUserProcedure.modal.getObject("active-user-procedure-modal-archive").modal("hide");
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
				},
				deny: function (element, event) {
					var formElements = element.elements;

					mApp.block(".modal-content");

					private.ajax.objects["active-user-procedure-ajax-deny"] = $.ajax({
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
							activeUserProcedure.datatable.getObject("active-user-procedure-datatable-get").reload();
							historicUserProcedure.datatable.getObject("historic-user-procedure-datatable-get").reload();
							activeUserProcedure.modal.getObject("active-user-procedure-modal-deny").modal("hide");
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
				},
				derive: function (element, event) {
					var formElements = element.elements;
					var data = new FormData();
					var documentFiles = activeUserProcedure.other.getDocumentFiles();

					data.append("DependencyId", formElements["DependencyId"].value);
					data.append("UserProcedureId", formElements["UserProcedureId"].value);
					data.append("Observation", formElements["Observation"].value);
					data.proto().appendFiles(documentFiles, "DocumentFiles", "file");
					mApp.block(".modal-content");

					private.ajax.objects["active-user-procedure-ajax-derive"] = $.ajax({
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
							mApp.unblock(".modal-content");
							swal.close();
							$(formElements["DocumentFiles"]).parent().removeProgressBar();
						})
						.done(function (data, textStatus, jqXHR) {
							activeUserProcedure.datatable.getObject("active-user-procedure-datatable-get").reload();
							activeUserProcedure.modal.getObject("active-user-procedure-modal-derive").modal("hide");
							historicUserProcedure.datatable.getObject("historic-user-procedure-datatable-get").reload();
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
				},
				procedureDependency: function () {
					private.ajax.objects["active-user-procedure-ajax-procedure-dependency"] = $.ajax({
						type: "GET",
						url: "/dependencia/tramites/dependencias/activos/get".proto().parseURL()
					})
						.done(function (data, textStatus, jqXHR) {
							private.other.procedureDependencies = data;

							activeUserProcedure.select2.load.dependency();
						})
						.fail(function (jqXHR, textStatus, errorThrown) {
							toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
						});
				},
				user: function () {
					var userSelect2 = $("active-user-procedure-header-form .user-select2, #historic-user-procedure-header-form .user-select2");

					userSelect2.proto().htmlElement(function (element) {
						_app.modules.select.fill({
							element: element,
							nullable: true
						});
					});

					userSelect2.select2();

					private.ajax.objects["active-user-procedure-ajax-user"] = $.ajax({
						type: "GET",
						url: "/dependencia/usuarios/get".proto().parseURL()
					})
						.done(function (data, textStatus, jqXHR) {
							$("#active-user-procedure-header-form .user-select2, #historic-user-procedure-header-form .user-select2").proto().htmlElement(function (element) {
								var jQueryElement = $(element);
								var jQueryElementVal = jQueryElement.val();

								if (jQueryElement.hasClass("select2-hidden-accessible")) {
									jQueryElement.select2("destroy");
									jQueryElement.html("");
								}

								_app.modules.select.fill({
									data: data,
									element: element,
									name: "fullName",
									nullable: true
								});

								var jQueryElementModalParent = jQueryElement.parents(".modal");
								var select2Options = {};

								if (jQueryElementModalParent.length > 0) {
									select2Options.dropdownParent = jQueryElementModalParent;
								}

								jQueryElement.select2(select2Options);
							});
						})
						.fail(function (jqXHR, textStatus, errorThrown) {
							toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
						});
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

					activeUserProcedure.datatable.reset(activeUserProcedure.datatable.getObject("active-user-procedure-modal-derive-form-datatable-document-files"), activeUserProcedure.other.getDocumentFiles());
					event.stopImmediatePropagation();
				}
			}
		},
		init: function () {
			private.datatable.load.documentFiles();
			private.datatable.load.get();
			private.select2.load.user();
			private.validate.load.accept();
			private.validate.load.archive();
			private.validate.load.deny();
			private.validate.load.derive();
			activeUserProcedure.ajax.load.procedureDependency();
			activeUserProcedure.ajax.load.user();
		},
		modal: {
			getObject: function (key) {
				return private.modal.objects[key];
			},
			load: {
				accept: function (element, event, url, data) {
					var activeUserProcedureModalAcceptForm = document.getElementById("active-user-procedure-modal-accept-form");
					data = data.proto().decode();

					_app.modules.form.reset({
						element: activeUserProcedureModalAcceptForm
					});

					_app.modules.form.fill({
						element: activeUserProcedureModalAcceptForm,
						data: {
							Id: data.id,
							ProcedureName: data.procedure.name
						}
					});

					private.modal.objects["active-user-procedure-modal-accept"] = $("#active-user-procedure-modal-accept").modal("show");
				},
				archive: function (element, event, url, data) {
					var activeUserProcedureModalArchiveForm = document.getElementById("active-user-procedure-modal-archive-form");
					data = data.proto().decode();

					_app.modules.form.reset({
						element: activeUserProcedureModalArchiveForm
					});

					_app.modules.form.fill({
						element: activeUserProcedureModalArchiveForm,
						data: {
							Id: data.id,
							ProcedureName: data.procedure.name
						}
					});

					private.modal.objects["active-user-procedure-modal-archive"] = $("#active-user-procedure-modal-archive").modal("show");
				},
				comment: function (element, event, data) {
					var commentTemplate = "";
					data = data.proto().decode();

					commentTemplate += "<p>";
					commentTemplate += data.comment != null ? data.comment : "No hay datos disponibles.";
					commentTemplate += "</p>";

					document.getElementById("active-user-procedure-modal-comment-content").innerHTML = commentTemplate;
					private.modal.objects["active-user-procedure-modal-comment"] = $("#active-user-procedure-modal-comment").modal("show");
				},
				deny: function (element, event, url, data) {
					var activeUserProcedureModalDenyForm = document.getElementById("active-user-procedure-modal-deny-form");
					data = data.proto().decode();

					_app.modules.form.reset({
						element: activeUserProcedureModalDenyForm
					});

					_app.modules.form.fill({
						element: activeUserProcedureModalDenyForm,
						data: {
							Id: data.id,
							ProcedureName: data.procedure.name
						}
					});

					private.modal.objects["active-user-procedure-modal-deny"] = $("#active-user-procedure-modal-deny").modal("show");
				},
				derive: function (element, event, url, data) {
					data = data.proto().decode();
					private.other.documentFiles = [];
					private.other.procedureId = data.procedureId;

					activeUserProcedure.datatable.reset(activeUserProcedure.datatable.getObject("active-user-procedure-modal-derive-form-datatable-document-files"), activeUserProcedure.other.getDocumentFiles());
					activeUserProcedure.select2.load.dependency();

					var activeUserProcedureModalDeriveForm = document.getElementById("active-user-procedure-modal-derive-form");

					_app.modules.form.reset({
						element: activeUserProcedureModalDeriveForm
					});

					_app.modules.form.fill({
						element: activeUserProcedureModalDeriveForm,
						data: {
							UserProcedureId: data.id,
							UserProcedureProcedureName: data.procedure.name
						}
					});

					var activeUserProcedureModalDeriveFormElements = activeUserProcedureModalDeriveForm.elements;
					activeUserProcedureModalDeriveFormElements["DocumentFiles"].nextElementSibling.innerHTML = "Seleccione archivos";

					var dependencyNames = activeUserProcedure.other.getDependencyNames();
					var dependencyNamesLength = dependencyNames.length;
					var dependencyFormHelpContent = "Dependencias sugeridas: ";

					if (dependencyNamesLength > 0) {
						for (var i = 0; i < dependencyNamesLength; i++) {
							if (i < dependencyNamesLength - 1) {
								dependencyFormHelpContent += `${dependencyNames[i]}, `;
							} else {
								dependencyFormHelpContent += dependencyNames[i];
							}
						}

						$(activeUserProcedureModalDeriveFormElements["DependencyId"]).removeFormHelp();
						$(activeUserProcedureModalDeriveFormElements["DependencyId"]).addFormHelp(dependencyFormHelpContent);
					}

					private.modal.objects["active-user-procedure-modal-derive"] = $("#active-user-procedure-modal-derive").modal("show");
				}
			}
		},
		other: {
			getDependencyNames: function () {
				return private.other.dependencyNames;
			},
			getDocumentFiles: function () {
				return private.other.documentFiles;
			},
			getFilteredProcedureDependencies: function () {
				return private.other.filteredProcedureDependencies;
			},
			getProcedureDependencies: function () {
				return private.other.procedureDependencies;
			},
			getProcedureId: function () {
				return private.other.procedureId;
			},
			generateProcedureDependenciesValues: function () {
				private.other.dependencyNames = [];
				private.other.filteredProcedureDependencies = [];

				if (private.other.procedureDependencies != null) {
					for (var i = 0; i < private.other.procedureDependencies.length; i++) {
						var procedureDependency = private.other.procedureDependencies[i];

						if (procedureDependency.procedureId == private.other.procedureId) {
							if (procedureDependency.dependency.isProcedureDependency) {
								private.other.dependencyNames.push(procedureDependency.dependency.name);
							}

							private.other.filteredProcedureDependencies.push(procedureDependency);
						}
					}
				}
			}
		},
		select2: {
			getObject: function (key) {
				return private.select2.objects[key];
			},
			load: {
				dependency: function () {
					$("#active-user-procedure-modal-derive .dependency-select2").proto().htmlElement(function (element) {
						var jQueryElement = $(element);
						var jQueryElementVal = jQueryElement.val();

						activeUserProcedure.other.generateProcedureDependenciesValues();

						if (jQueryElement.hasClass("select2-hidden-accessible")) {
							jQueryElement.select2("destroy");
							jQueryElement.html("");
						}

						var filteredProcedureDependencies = activeUserProcedure.other.getFilteredProcedureDependencies();

						_app.modules.select.fill({
							data: filteredProcedureDependencies,
							element: element,
							name: "dependency.name",
							selectedValue: jQueryElementVal,
							value: "dependencyId"
						});

						var jQueryElementModalParent = jQueryElement.parents(".modal");
						var select2Options = {};

						if (jQueryElementModalParent.length > 0) {
							select2Options.dropdownParent = jQueryElementModalParent;
						}

						jQueryElement.select2(select2Options);
					});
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

					private.swal.objects["active-user-procedure-swal-accept"] = swal({
						preConfirm: function () {
							return new Promise(function (resolve, reject) {
								activeUserProcedure.ajax.load.accept(element, event);
							});
						},
						title: `¿Desea finalizar y aceptar el trámite "${formElements["ProcedureName"].value}?"`,
						type: "warning",
						showCancelButton: true,
						showLoaderOnConfirm: true
					});
				},
				archive: function (element, event) {
					var formElements = element.elements;

					private.swal.objects["active-user-procedure-swal-archive"] = swal({
						preConfirm: function () {
							return new Promise(function (resolve, reject) {
								activeUserProcedure.ajax.load.archive(element, event);
							});
						},
						title: `¿Desea archivar el trámite "${formElements["ProcedureName"].value}?"`,
						type: "warning",
						showCancelButton: true,
						showLoaderOnConfirm: true
					});
				},
				deleteDocumentFile: function (element, event, data) {
					data = data.proto().decode();

					private.swal.objects["active-user-procedure-modal-derive-form-swal-delete-document-file"] = swal({
						preConfirm: function () {
							return new Promise(function (resolve, reject) {
								var documentFiles = activeUserProcedure.other.getDocumentFiles();

								for (var i = 0; i < documentFiles.length; i++) {
									if (documentFiles[i].id == data.id) {
										private.other.documentFiles.splice(i, 1);
										break;
									}
								};

								var activeUserProcedureModalDeriveForm = document.getElementById("active-user-procedure-modal-derive-form");
								var documentFilesLength = documentFiles.length;

								if (documentFilesLength <= 0) {
									activeUserProcedureModalDeriveForm["DocumentFiles"].nextElementSibling.innerHTML = "Seleccione archivos";
								} else {
									activeUserProcedureModalDeriveForm["DocumentFiles"].nextElementSibling.innerHTML = `${documentFilesLength} archivo${documentFilesLength != 1 ? "s" : ""} seleccionado${documentFilesLength != 1 ? "s" : ""}`;
								}

								activeUserProcedure.datatable.reset(activeUserProcedure.datatable.getObject("active-user-procedure-modal-derive-form-datatable-document-files"), documentFiles);
								toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
								swal.close();
							});
						},
						title: `¿Desea eliminar el archivo "${data.fileName}?"`,
						type: "warning",
						showCancelButton: true,
						showLoaderOnConfirm: true
					});
				},
				deny: function (element, event) {
					var formElements = element.elements;

					private.swal.objects["active-user-procedure-swal-deny"] = swal({
						preConfirm: function () {
							return new Promise(function (resolve, reject) {
								activeUserProcedure.ajax.load.deny(element, event);
							});
						},
						title: `¿Desea finalizar y denegar el trámite "${formElements["ProcedureName"].value}?"`,
						type: "warning",
						showCancelButton: true,
						showLoaderOnConfirm: true
					});
				},
				derive: function (element, event) {
					var formElements = element.elements;
					var dependencyId = formElements["DependencyId"];

					private.swal.objects["active-user-procedure-swal-derive"] = swal({
						preConfirm: function () {
							return new Promise(function (resolve, reject) {
								activeUserProcedure.ajax.load.derive(element, event);
							});
						},
						title: `¿Está seguro de derivar el trámite "${formElements["UserProcedureProcedureName"].value}" a la dependencia "${dependencyId.options[dependencyId.selectedIndex].text}"?`,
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

var historicUserProcedure = (function () {
	var private = {
		ajax: {
			objects: {}
		},
		datatable: {
			load: {
				get: function () {
					$("#search-2").doneTyping(function () {
						historicUserProcedure.datatable.getObject("historic-user-procedure-datatable-get").draw();
					});

					private.datatable.objects["historic-user-procedure-datatable-get"] = $("#historic-user-procedure-datatable-get").DataTable({
						ajax: {
							data: function (data, settings) {
								data["searchValue"] = $("#search-2").val();
							},
							url: "/dependencia/tramites/usuarios/historicos/get".proto().parseURL(),
							type: "GET"
						},
						order: [[6, 'desc']],
						columns: [
							{
								data: "generatedId",
								title: "#",
								width: 40
							},
							{
								data: "producreName",
								title: "Nombre del Trámite"
							},
							{
								data: "nameUser",
								title: "Nombre del Solicitante"
							},
							{
								data: "dependencyName",
								title: "Nombre de la Dependencia",
								render: function (data, type, row, meta) {
									var template = "";

									if (row.dependency != null) {
										template += row.dependencyName;
									} else {
										template += "---";
									}

									return template;
								}
							},
							{
								data: "status",
								title: "Estado",

							},
							{
								data: "parsedCreatedAt",
								title: "Fecha de Solicitud",
								render: function (data, type, row, meta) {
									var createdAtDate = new Date(row.createdAt);
									var createdAtDuration = createdAtDate.proto().addDays(row.duration);
									var createdAtDurationDate = createdAtDuration.proto().toDate();
									var date = new Date().proto().toDate();
									var template = "";
									template = "<span class=\"m--font-"

									if (createdAtDurationDate < date) {
										template += "danger";
									} else if (createdAtDurationDate.valueOf() == date.valueOf()) {
										template += "warning";
									} else {
										template += "success";
									}

									template += "\">";
									template += row.parsedCreatedAt;
									template += "</span>";

									return template;
								}
							},
							{
								data: "parsedUpdatedAt",
								title: "Fecha de Finalización"
							},
							{
								data: "options",
								title: "Opciones",
								sortable: false,
								filterable: false,
								overflow: "visible",
								render: function (data, type, row, meta) {
									var template = "";
									template += "<span class=\"dropdown\"><a href=\"#\" class=\"btn m-btn m-btn--hover-brand m-btn--icon m-btn--icon-only m-btn--pill\" data-toggle=\"dropdown\" aria-expanded=\"true\"><i class=\"la la-ellipsis-h\"></i></a><div class=\"dropdown-menu dropdown-menu-right\">";
									template += "<a class=\"dropdown-item\" href=\"#\" onclick=\"historicUserProcedure.modal.load.comment(this, event, '";
									template += row.proto().encode();
									template += "')\"><span><i class=\"la la-sticky-note\"></i><span> Sustento </span></span></a>";
									template += "<a class=\"dropdown-item\" href=\"#\" onclick=\"historicUserProcedure.modal.load.observation(this, event, '";
									template += row.proto().encode();
									template += "')\"><span><i class=\"la la-comment\"></i><span> Observación </span></span></a>";

									if (row.status == userProcedureStatusIndices["ARCHIVED"]) {
										template += "<a class=\"dropdown-item\" href=\"#\" onclick=\"historicUserProcedure.swal.load.restore(this, event, '";
										template += "/dependencia/tramites/usuarios/restaurar/post".proto().parseURL();
										template += "', '";
										template += row.proto().encode();
										template += "')\"><span><i class=\"la la-undo\"></i><span> Restaurar </span></span></a>";
									}

									template += "</div></span>";
									template += "<a href=\"";
									template += "/dependencia/tramites/usuarios/detalle".proto().parseURL();
									template += "/";
									template += row.id;
                                    template += "\" class=\"m-portlet__nav-link btn m-btn m-btn--hover-brand m-btn--icon m-btn--icon-only m-btn--pill btn-ref-detail\" title=\"Detalle\"><i class=\"la la-eye\"></i></a>";

									return template;
								}
							}
						],
						search: {
							input: $("#search-2")
						}
					});
				}
			},
			objects: {}
		},
		modal: {
			objects: {}
		},
		select2: {
			load: {
				user: function () {
					$("#historic-user-procedure-header-form .user-select2").on("select2:select", function (event) {
						var data = $(this).select2('data')[0];
						var historicUserProcedureDatatableGet = historicUserProcedure.datatable.getObject("historic-user-procedure-datatable-get");

						historicUserProcedureDatatableGet.setDataSourceParam("userId", data.id);
						historicUserProcedureDatatableGet.load();
					});
				}
			}
		},
		swal: {
			objects: {}
		}
	};

	return {
		ajax: {
			getObject: function (key) {
				return private.ajax.objects[key];
			},
			load: {
				restore: function (data, url) {
					private.ajax.objects["historic-user-procedure-ajax-restore"] = $.ajax({
						data: {
							Id: data.id
						},
						type: "POST",
						url: url
					})
						.always(function (data, textStatus, jqXHR) {
							swal.close();
						})
						.done(function (data, textStatus, jqXHR) {
							activeUserProcedure.datatable.getObject("active-user-procedure-datatable-get").reload();
                            historicUserProcedure.datatable.getObject("historic-user-procedure-datatable-get").reload();
                            derivationUserProcedure.datatable.getObject("derivation-user-procedure-datatable-get").reload();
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
		datatable: {
			getObject: function (key) {
				return private.datatable.objects[key];
			}
		},
		init: function () {
			private.datatable.load.get();
			private.select2.load.user();
		},
		modal: {
			getObject: function (key) {
				return private.modal.objects[key];
			},
			load: {
				comment: function (element, event, data) {
					var commentTemplate = "";
					data = data.proto().decode();

					commentTemplate += "<p>";
					commentTemplate += data.comment != null ? data.comment : "No hay datos disponibles.";
					commentTemplate += "</p>";

					document.getElementById("historic-user-procedure-modal-comment-content").innerHTML = commentTemplate;
					private.modal.objects["historic-user-procedure-modal-comment"] = $("#historic-user-procedure-modal-comment").modal("show");
				},
				observation: function (element, event, data) {
					var observationTemplate = "";
					data = data.proto().decode();

					observationTemplate += "<p>";
					observationTemplate += data.observation != null ? data.observation : "No hay datos disponibles.";
					observationTemplate += "</p>";

					document.getElementById("historic-user-procedure-modal-observation-content").innerHTML = observationTemplate;
					private.modal.objects["historic-user-procedure-modal-observation"] = $("#historic-user-procedure-modal-observation").modal("show");
				}
			}
		},
		select2: {
			getObject: function (key) {
				return private.select2.objects[key];
			}
		},
		swal: {
			getObject: function (key) {
				return private.swal.objects[key];
			},
			load: {
				restore: function (element, event, url, data) {
					data = data.proto().decode();

					private.swal.objects["historic-user-procedure-swal-restore"] = swal({
						preConfirm: function () {
							return new Promise(function (resolve, reject) {
								historicUserProcedure.ajax.load.restore(data, url);
							});
						},
						title: `¿Desea restaurar el trámite "${data.procedure.name}"?`,
						type: "warning",
						showCancelButton: true,
						showLoaderOnConfirm: true
					});
				}
			}
		}
	}
})();


var derivationUserProcedure = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        datatable: {
            load: {
                get: function () {
                    $("#search-3").doneTyping(function () {
                        derivationUserProcedure.datatable.getObject("derivation-user-procedure-datatable-get").draw();
                    });

                    private.datatable.objects["derivation-user-procedure-datatable-get"] = $("#derivation-user-procedure-datatable-get").DataTable({
                        ajax: {
                            data: function (data, settings) {
                                data["searchValue"] = $("#search-3").val();
                            },
                            url: "/dependencia/tramites/usuarios/derivation/get".proto().parseURL(),
                            type: "GET"
                        },
                        order: [[6, 'desc']],
                        columns: [
                            {
                                data: "generatedId",
                                title: "#",
                                width: 40
                            },
                            {
                                data: "producreName",
                                title: "Nombre del Trámite"
                            },
                            {
                                data: "nameUser",
                                title: "Nombre del Solicitante"
                            },
                            {
                                data: "dependencyName",
                                title: "Derviado a la Dependencia",
                                render: function (data, type, row, meta) {
                                    var template = "";

                                    if (row.dependency != null) {
                                        template += row.dependencyName;
                                    } else {
                                        template += "---";
                                    }

                                    return template;
                                }
                            },
                            {
                                data: "duration",
                                title: "Duración",
                                render: function (data, type, row, meta) {
                                    var template = "";
                                    template += row.duration;
                                    template += row.duration !== 1 ? " días" : " día";

                                    return template;
                                }
                            },
                            {
                                data: "status",
                                title: "Estado",

                            },
                            {
                                data: "parsedCreatedAt",
                                title: "Fecha de Solicitud",
                                render: function (data, type, row, meta) {
                                    var createdAtDate = new Date(row.createdAt);
                                    var createdAtDuration = createdAtDate.proto().addDays(row.duration);
                                    var createdAtDurationDate = createdAtDuration.proto().toDate();
                                    var date = new Date().proto().toDate();
                                    var template = "";
                                    template = "<span class=\"m--font-"

                                    if (createdAtDurationDate < date) {
                                        template += "danger";
                                    } else if (createdAtDurationDate.valueOf() == date.valueOf()) {
                                        template += "warning";
                                    } else {
                                        template += "success";
                                    }

                                    template += "\">";
                                    template += row.parsedCreatedAt;
                                    template += "</span>";

                                    return template;
                                }
                            },
                            {
                                data: "options",
                                title: "Opciones",
                                sortable: false,
                                filterable: false,
                                overflow: "visible",
                                render: function (data, type, row, meta) {
                                    var template = "";
                                    template += "</div></span>";
                                    template += "<a href=\"";
                                    template += "/dependencia/tramites/usuarios/detalle".proto().parseURL();
                                    template += "/";
                                    template += row.userProcedurId;
                                    template += "\" class=\"m-portlet__nav-link btn m-btn m-btn--hover-brand m-btn--icon m-btn--icon-only m-btn--pill btn-ref-detail\" title=\"Detalle\"><i class=\"la la-eye\"></i></a>";

                                    return template;
                                }
                            }
                        ],
                        search: {
                            input: $("#search-3")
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
            }
        },
        datatable: {
            getObject: function (key) {
                return private.datatable.objects[key];
            }
        },
        init: function () {
            private.datatable.load.get();
        }
    }
})();

$(function () {
	//procedure.init();
    activeUserProcedure.init();
    historicUserProcedure.init();
    derivationUserProcedure.init();

    $(".m-portlet--tabs").on("click", ".btn-ref-detail", function () {
        mApp.block("body", {
            message: "Cargando información..."
        });
    })

	$(".nav-link.m-tabs__link").on("shown.bs.tab", function (event) {
		//procedure.datatable.getObject("procedure-datatable-get").adjustCellsWidth();
		//activeUserProcedure.datatable.getObject("active-user-procedure-datatable-get").adjustCellsWidth();
		//historicUserProcedure.datatable.getObject("historic-user-procedure-datatable-get").adjustCellsWidth();
	});
});
