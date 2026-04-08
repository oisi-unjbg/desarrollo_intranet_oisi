var userProcedureSearchFind = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        other: {
            userProcedures: [],
            userExternalProcedures: []
        },
        validate: {
            load: {
                find: function () {
                    private.validate.objects["user-procedure-search-find-form"] = $("#user-procedure-search-find-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();

                            mApp.block(".m-portlet");
                            userProcedureSearchFind.ajax.load.userProcedure(form, event);
                            userProcedureSearchFind.ajax.load.userExternalProcedure(form, event);

                            Promise.all([private.ajax.objects["user-procedure-search-find-ajax-user-external-procedure"], private.ajax.objects["user-procedure-search-find-ajax-user-procedure"]])
                                .finally(function () {
                                    mApp.unblock(".m-portlet");
                                })
                                .then(function (value) {
                                    var userExternalProcedures = value[0];
                                    var userProcedures = value[1];

                                    private.other.userExternalProcedures = userExternalProcedures;
                                    private.other.userProcedures = userProcedures;

                                    var resultTemplate = "";

                                    if (userExternalProcedures.length <= 0 && userProcedures.length <= 0) {
                                        resultTemplate += `
											<div class="m-alert m-alert--outline m-alert--outline-2x alert alert-dismissible fade show" role="alert">
												<div class="m-alert__text">
													No hay datos disponibles
												</div>
											</div>
										`;
                                    } else {
                                        resultTemplate += `
											<div class="m-section">
										`;

                                        if (userExternalProcedures.length > 0) {
                                            resultTemplate += `
													<h3 class="m-section__heading">Trámites Externos</h3>
													<span class="m-section__sub">
														Listado de Trámites Externos solicitados
													</span>
													<div class="m-section__content">
														<table id="user-procedure-search-result-content-datatable-user-external-procedure" class="table table-striped table-bordered"></table>
													</div>
											`;

                                            if (userProcedures.length > 0) {
                                                resultTemplate += `<div class="m-separator m-separator--dashed"></div>`;
                                            }
                                        }

                                        if (userProcedures.length > 0) {
                                            resultTemplate += `
													<h3 class="m-section__heading">Trámites TUPA</h3>
													<span class="m-section__sub">
														Listado de Trámites TUPA solicitados
													</span>
													<div class="m-section__content">
														<table id="user-procedure-search-result-content-datatable-user-procedure" class="table table-striped table-bordered"></table>
													</div>
											`;
                                        }

                                        resultTemplate += `
											</div>
										`;
                                    }

                                    document.getElementById("user-procedure-search-result-content").innerHTML = resultTemplate;

                                    if (userExternalProcedures.length > 0) {
                                        userProcedureSearchResult.datatable.load.userExternalProcedure();
                                    }

                                    if (userProcedures.length > 0) {
                                        userProcedureSearchResult.datatable.load.userProcedure();
                                    }
                                });
                        }
                    });
                }
            },
            objects: {}
        }
    };
    var event = {
        init: function () {

            $('input[type=radio][name=type]').change(function () {
                if (this.value == '1') {
                    $("#input-search").attr("placeholder", "Código del trámite...");
                    $("#span-search").text("Código del expediente del trámite");

                }
                else if (this.value == '2') {
                    $("#input-search").attr("placeholder", "DNI o RUC...");
                    $("#span-search").text("DNI o RUC asociado al trámite");
                }
            });
        }
    }

    return {
        ajax: {
            getObject: function (key) {
                return private.ajax.objects[key];
            },
            load: {
                userExternalProcedure: function (element, event) {
                    var formElements = element.elements;

                    private.ajax.objects["user-procedure-search-find-ajax-user-external-procedure"] = $.ajax({
                        type: "GET",
                        url: `/tramites/externos/usuarios/${formElements["SearchValue"].value}/get?type=${$('input[name=type]:checked').val()}`.proto().parseURL()
                    })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        });
                },
                userProcedure: function (element, event) {
                    var formElements = element.elements;

                    private.ajax.objects["user-procedure-search-find-ajax-user-procedure"] = $.ajax({
                        type: "GET",
                        url: `/tramites/usuarios/${formElements["SearchValue"].value}/get?type=${$('input[type=radio][name=type]').value}`.proto().parseURL()
                    })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        });
                }
            }
        },
        init: function () {
            private.validate.load.find();
            event.init();
        },
        other: {
            getUserExternalProcedures: function () {
                return private.other.userExternalProcedures;
            },
            getUserProcedures: function () {
                return private.other.userProcedures;
            }
        },
        validate: {
            getObject: function (key) {
                return private.validate.objects[key];
            }
        }
    };
})();

var userProcedureSearchResult = (function () {
    var private = {
        datatable: {
            objects: {}
        }
    };

    return {
        datatable: {
            getObject: function (key) {
                return private.datatable.objects[key];
            },
            load: {
                userExternalProcedure: function () {
                    private.datatable.objects["user-procedure-search-result-content-datatable-user-external-procedure"] = $("#user-procedure-search-result-content-datatable-user-external-procedure").DataTable({
                        //columns: [
                        //	{
                        //		data: "externalProcedure.name",
                        //		title: "Nombre del Trámite"
                        //	},
                        //	{
                        //		data: "dependency.name",
                        //		title: "Nombre de la Dependencia",
                        //		render: function (data, type, row, meta) {
                        //			var render = "";

                        //			if (row.dependency != null) {
                        //				render += row.dependency.name;
                        //			} else {
                        //				render += "---";
                        //			}

                        //			return render;
                        //		}
                        //	},
                        //	{
                        //		data: "status",
                        //		title: "Estado",
                        //		render: function (data, type, row, meta) {
                        //			var render = "";
                        //			render += userExternalProcedureStatusValues[row.status];

                        //			return render;
                        //		}
                        //	},
                        //	{
                        //		orderable: false,
                        //		render: function (data, type, row, meta) {
                        //			var render = `
                        //				<a class="btn btn-primary btn-sm m-btn m-btn--icon" href="${"/tramites/externos/usuarios/detalle".proto().parseURL()}/${row.id}"><span><i class=\"la la-eye\"></i><span> Detalle </span></span></a>
                        //			`;

                        //			return render;
                        //		},
                        //		title: "Opciones"
                        //	}
                        //                  ],
                        columns: [
                            {
                                data: "externalProcedureName",
                                title: "Nombre del Trámite"
                            },
                            {
                                data: "dependencyName",
                                title: "Nombre de la Dependencia",
                                render: function (data, type, row, meta) {
                                    var render = "";

                                    if (row.dependencyName != null) {
                                        render += row.dependencyName;
                                    } else {
                                        render += "---";
                                    }

                                    return render;
                                }
                            },
                            {
                                data: "statusInternal",
                                title: "Estado",
                                render: function (data, type, row, meta) {
                                    var render = "";
                                    render += userInternalProcedureStatusValues[row.statusInternal];

                                    return render;
                                }
                            },
                            {
                                orderable: false,
                                render: function (data, type, row, meta) {
                                    var render = `
										<a class="btn btn-primary btn-sm m-btn m-btn--icon" href="${"/tramites/externos/usuarios/detalle".proto().parseURL()}/${row.id}"><span><i class=\"la la-eye\"></i><span> Detalle </span></span></a>
									`;

                                    return render;
                                },
                                title: "Opciones"
                            }
                        ],
                        data: userProcedureSearchFind.other.getUserExternalProcedures(),
                        lengthChange: false,
                        lengthMenu: [3],
                        processing: false,
                        serverSide: false
                    });
                },
                userProcedure: function () {
                    private.datatable.objects["user-procedure-search-result-content-datatable-user-procedure"] = $("#user-procedure-search-result-content-datatable-user-procedure").DataTable({
                        columns: [
                            {
                                data: "procedure.name",
                                title: "Nombre del Trámite"
                            },
                            {
                                data: "dependency.name",
                                title: "Nombre de la Dependencia",
                                render: function (data, type, row, meta) {
                                    var render = "";

                                    if (row.dependency != null) {
                                        render += row.dependency.name;
                                    } else {
                                        render += "---";
                                    }

                                    return render;
                                }
                            },
                            {
                                data: "procedure.duration",
                                title: "Duración",
                                render: function (data, type, row, meta) {
                                    var render = "";
                                    render += row.procedure.duration;
                                    render += row.procedure.duration !== 1 ? " días" : " día";

                                    return render;
                                }
                            },
                            {
                                data: "status",
                                title: "Estado",
                                render: function (data, type, row, meta) {
                                    var render = "";
                                    render += userProcedureStatusValues[row.status];

                                    return render;
                                }
                            },
                            {
                                orderable: false,
                                render: function (data, type, row, meta) {
                                    var render = `
										<a class="btn btn-primary btn-sm m-btn m-btn--icon" href="${"/tramites/usuarios/detalle".proto().parseURL()}/${row.id}"><span><i class=\"la la-eye\"></i><span> Detalle </span></span></a>
									`;

                                    return render;
                                },
                                title: "Opciones"
                            }
                        ],
                        data: userProcedureSearchFind.other.getUserProcedures(),
                        lengthChange: false,
                        lengthMenu: [3],
                        processing: false,
                        serverSide: false
                    });
                }
            },
            reset: function (object, data) {
                object.clear();
                object.rows.add(data);
                object.draw();
            }
        }
    };
})();

$(function () {
    userProcedureSearchFind.init();
});
