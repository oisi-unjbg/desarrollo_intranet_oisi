var simulationExam = (function () {
	var private = {
		ajax: {
			objects: {}
		},
		validate: {
			load: {
				update: function () {
					private.validate.objects["simulation-exam-update-form"] = $("#simulation-exam-update-form").validate({
						submitHandler: function (form, event) {
							event.preventDefault();
							simulationExam.ajax.load.update(form, event);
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
				faculty: function () {
					var data = [];

					if (faculty != null) {
						data.push({
							id: facultyId,
							name: faculty.name
						});
					}

					$("#simulation-exam-update-form .faculty-select2").proto().htmlElement(function (element) {
						var jQueryElement = $(element);

						_app.modules.select.fill({
							data: data,
							element: element,
							nullable: false,
							selectedValue: facultyId
						});

						jQueryElement.select2();
					});

					private.ajax.objects["simulation-exam-ajax-faculty"] = $.ajax({
						type: "GET",
						url: "/admin/facultades/get".proto().parseURL()
					})
						.done(function (data, textStatus, jqXHR) {
							$("#simulation-exam-update-form .faculty-select2").proto().htmlElement(function (element) {
								var jQueryElement = $(element);
								var jQueryElementVal = jQueryElement.val();

								if (jQueryElement.hasClass("select2-hidden-accessible")) {
									jQueryElement.select2("destroy");
									jQueryElement.html("");
								}

								_app.modules.select.fill({
									data: data,
									element: element,
									nullable: false,
									selectedValue: jQueryElementVal
								});

								jQueryElement.select2();
							});
						})
						.fail(function (jqXHR, textStatus, errorThrown) {
							toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
						});
				},
				update: function (element, event) {
					var formElements = element.elements;

					mApp.block(".m-portlet");

					private.ajax.objects["simulation-exam-ajax-update"] = $.ajax({
						data: {
							Id: formElements["Id"].value,
							FacultyId: formElements["FacultyId"].value,
							Code: formElements["Code"].value,
							Name: formElements["Name"].value
						},
						type: element.method,
						url: element.action
					})
						.always(function (data, textStatus, jqXHR) {
							mApp.unblock(".m-portlet");
						})
						.done(function (data, textStatus, jqXHR) {
							toastr.success(_app.constants.toastr.message.success.update, _app.constants.toastr.title.success);
						})
						.fail(function (jqXHR, textStatus, errorThrown) {
							toastr.error(_app.constants.toastr.message.error.update, _app.constants.toastr.title.error);
						});
				}
			}
		},
		init: function () {
			private.validate.load.update();
			simulationExam.ajax.load.faculty();
		},
		validate: {
			getObject: function (key) {
				return private.validate.objects[key];
			}
		}
	};
})();

var simulationExamSubjectArea = (function () {
	var private = {
		ajax: {
			objects: {}
		},
		other: {
			simulationSubjects: null,
			simulationSubjectAreas: null,
		},
		select2: {
			load: {
				simulationSubject: function () {
					$("#simulation-exam-subject-area-create-form .simulation-subject-select2").on("select2:selecting", function (event) {
						var data = event.params.args.data;
						var tmpSimulationSubjectAreas = [];
						var simulationSubjectAreas = private.other.simulationSubjectAreas;

						for (var key in simulationSubjectAreas) {
							var simulationSubjectArea = simulationSubjectAreas[key];

							if (simulationSubjectArea.simulationSubjectId == data.id) {
								tmpSimulationSubjectAreas.push(simulationSubjectArea);
							}
						}

						$("#simulation-exam-subject-area-create-form .simulation-subject-area-select2").proto().htmlElement(function (element) {
							var jQueryElement = $(element);

							if (jQueryElement.hasClass("select2-hidden-accessible")) {
								jQueryElement.select2("destroy");
								jQueryElement.html("");
							}

							_app.modules.select.fill({
								data: tmpSimulationSubjectAreas,
								element: element,
								nullable: false
							});

							jQueryElement.select2();
						});
					});
				},
				score: function () {
					$(".score-select2").proto().htmlElement(function (element) {
						var jQueryElement = $(element);

						_app.modules.select.fill({
							data: procedureScores,
							element: element,
							selectedValue: score
						});

						jQueryElement.select2({
							placeholder: "Calificación del Trámite"
						});
					});
				}
			},
			objects: {}
		},
		validate: {
			load: {
				create: function () {
					private.validate.objects["simulation-exam-subject-area-create-form"] = $("#simulation-exam-subject-area-create-form").validate({
						submitHandler: function (form, event) {
							event.preventDefault();
							simulationExamSubjectArea.ajax.load.create(form, event);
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

					mApp.block(".m-portlet");

					private.ajax.objects["simulation-exam-subject-area-ajax-create"] = $.ajax({
						data: {
							SimulationExamId: formElements["SimulationExamId"].value,
							SimulationSubjectAreaId: formElements["SimulationSubjectAreaId"].value,
							Questions: formElements["Questions"].value
						},
						type: element.method,
						url: element.action
					})
						.always(function (data, textStatus, jqXHR) {
							mApp.unblock(".m-portlet");
						})
						.done(function (data, textStatus, jqXHR) {
							simulationExamSubjectArea.ajax.load.get();
							toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
						})
						.fail(function (jqXHR, textStatus, errorThrown) {
							var responseText = jqXHR.responseText;

							if (responseText != "" && jqXHR.status == 400) {
								toastr.error(responseText, _app.constants.toastr.title.error);
							} else {
								toastr.error(_app.constants.toastr.message.error.create, _app.constants.toastr.title.error);
							}
						});
				},
				delete: function (data) {
					data = data.proto().decode();

					private.ajax.objects["simulation-exam-subject-area-ajax-delete"] = $.ajax({
						data: {
							Id: data.id
						},
						type: "POST",
						url: `${"/admin/simulaciones/examenes".proto().parseURL()}/asignaturas/areas/eliminar/post`
					})
						.always(function (data, textStatus, jqXHR) {
							swal.close();
						})
						.done(function (data, textStatus, jqXHR) {
							simulationExamSubjectArea.ajax.load.get();
							toastr.success(_app.constants.toastr.message.success.delete, _app.constants.toastr.title.success);
						})
						.fail(function (jqXHR, textStatus, errorThrown) {
							toastr.error(_app.constants.toastr.message.error.delete, _app.constants.toastr.title.error);
						});
				},
				get: function () {
					private.ajax.objects["simulation-exam-subject-area-ajax-get"] = $.ajax({
						type: "GET",
						url: `${"/admin/simulaciones/examenes".proto().parseURL()}/${id}/asignaturas/areas/get`
					})
						.done(function (data, textStatus, jqXHR) {
							var dataLength = data.length;
							var simulationSubjectName = "";
							var subjectAreaTemplate = "";

							if (dataLength > 0) {
								for (var i = 0; i < dataLength; i++) {
									var dataRow = data[i];
									var tmpSimulationSubjectName = dataRow.simulationSubjectArea.simulationSubject.name;

									if (tmpSimulationSubjectName != simulationSubjectName) {
										simulationSubjectName = tmpSimulationSubjectName;

										if (i != 0) {
											subjectAreaTemplate += `
														</div>
													</div>
												</div>
											`;
										}

										subjectAreaTemplate += `
											<div class="m-portlet m-portlet--primary m-portlet--head-solid-bg m-portlet--bordered m-portlet--head-sm">
												<div class="m-portlet__head">
													<div class="m-portlet__head-caption">
														<div class="m-portlet__head-title">
															<span class="m-portlet__head-icon">
																<i class="flaticon-map"></i>
															</span>
															<h3 class="m-portlet__head-text">${simulationSubjectName}</h3>
														</div>
													</div>
												</div>
												<div class="m-portlet__body">
													<div class="row">
										`;
									}

									subjectAreaTemplate += `
										<div class="m-section__content col-lg-6">
											<div class="alert alert-info alert-dismissible fade show" role="alert">
												<button type="button" class="close" aria-label="Close" onclick="simulationExamSubjectArea.ajax.load.delete('${{
													id: dataRow.id
												}.proto().encode()}')"></button>
												${dataRow.simulationSubjectArea.name} - ${dataRow.questions} ${dataRow.questions != 1 ? "preguntas" : "pregunta"}
											</div>
										</div>
									`;
								}

								subjectAreaTemplate += `
											</div>
										</div>                       
									</div>
								`;
							} else {
								subjectAreaTemplate += `
									<div class="alert alert-dismissible fade show   m-alert m-alert--outline m-alert--air" role="alert">
										<div class="m-alert__text">
											No hay datos disponibles
										</div>
									</div>
								`;
							}

							document.getElementById("simulation-exam-subject-area-content").innerHTML = subjectAreaTemplate;
						})
						.fail(function (jqXHR, textStatus, errorThrown) {
							toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
						});
				},
				simulationSubject: function () {
					var data = [];

					private.ajax.objects["simulation-exam-subject-area-ajax-simulation-subject"] = $.ajax({
						type: "GET",
						url: "/admin/simulacion_asignatura/get".proto().parseURL()
					})
						.always(function (data, textStatus, jqXHR) {
							simulationExamSubjectArea.ajax.load.simulationSubjectArea();
						})
						.done(function (data, textStatus, jqXHR) {
							$("#simulation-exam-subject-area-create-form .simulation-subject-select2").proto().htmlElement(function (element) {
								var jQueryElement = $(element);
								var jQueryElementVal = jQueryElement.val();

								if (jQueryElement.hasClass("select2-hidden-accessible")) {
									jQueryElement.select2("destroy");
									jQueryElement.html("");
								}

								_app.modules.select.fill({
									data: data,
									element: element,
									nullable: false,
									selectedValue: jQueryElementVal
								});

								jQueryElement.select2();
							});
						})
						.fail(function (jqXHR, textStatus, errorThrown) {
							toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
						});
				},
				simulationSubjectArea: function () {
					var data = [];

					private.ajax.objects["simulation-exam-subject-area-ajax-simulation-subject-area"] = $.ajax({
						type: "GET",
						url: "/admin/simulacion_asignatura/areas/get".proto().parseURL()
					})
						.done(function (data, textStatus, jqXHR) {
							private.other.simulationSubjectAreas = data;

							$("#simulation-exam-subject-area-create-form .simulation-subject-select2").proto().htmlElement(function (element) {
								var jQueryElement = $(element);
								var jQueryElementVal = jQueryElement.val();
								var tmpSimulationSubjectAreas = [];
								var simulationSubjectAreas = simulationExamSubjectArea.other.getSimulationSubjectAreas();

								for (var key in simulationSubjectAreas) {
									var simulationSubjectArea = simulationSubjectAreas[key];

									if (simulationSubjectArea.simulationSubjectId == jQueryElementVal) {
										tmpSimulationSubjectAreas.push(simulationSubjectArea);
									}
								}

								$("#simulation-exam-subject-area-create-form .simulation-subject-area-select2").proto().htmlElement(function (element) {
									var jQueryElement = $(element);
									var jQueryElementVal = jQueryElement.val();

									if (jQueryElement.hasClass("select2-hidden-accessible")) {
										jQueryElement.select2("destroy");
										jQueryElement.html("");
									}

									_app.modules.select.fill({
										data: tmpSimulationSubjectAreas,
										element: element,
										nullable: false,
										selectedValue: jQueryElementVal
									});

									jQueryElement.select2();
								});
							});
						})
						.fail(function (jqXHR, textStatus, errorThrown) {
							toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
						});
				}
			}
		},
		init: function () {
			private.select2.load.simulationSubject();
			private.validate.load.create();
			simulationExamSubjectArea.ajax.load.get();
			simulationExamSubjectArea.ajax.load.simulationSubject();
		},
		other: {
			getSimulationSubjects: function () {
				return private.other.simulationSubjects;
			},
			getSimulationSubjectAreas: function () {
				return private.other.simulationSubjectAreas;
			}
		},
		validate: {
			getObject: function (key) {
				return private.validate.objects[key];
			}
		}
	};
})();

$(function () {
	simulationExam.init();
	simulationExamSubjectArea.init();
});
