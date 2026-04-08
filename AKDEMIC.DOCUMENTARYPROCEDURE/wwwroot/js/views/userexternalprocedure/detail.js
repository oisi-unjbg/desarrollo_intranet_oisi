var userInternalProcedureDerivation = (function () {
	var private = {
		datatable: {
			objects: {},
			load: {
				get: function () {
					private.datatable.objects["user-internal-procedure-derivation-datatable-get"] = $("#user-internal-procedure-derivation-datatable-get").mDatatable({
						data: {
							source: {
								read: {
                                    method: "GET",
                                    url: `/dependencia/tramites/internos/usuarios/hojaruta/avanzado/get?id=${userInternalProcedureId}`
									//url: `${"/tramites/internos/tramites/externos/usuarios/".proto().parseURL()}${userExternalProcedureId}/hijos/get`,
								},
							},
						},
                        columns: [
                            {
                                field: "from",
                                title: "Remite",
                                template: function (row) {
                                    //if (row.from != null && row.from != undefined)
                                    //    return `${row.from} - ${row.fromdependency}`;
                                    //else
                                    return `${row.fromdependency}`;

                                }
                            },
                            {
                                field: "to",
                                title: "Para",
                                template: function (row) {
                                    //if (row.to != null && row.to != undefined)
                                    //    return `${row.to} - ${row.todependency}`;
                                    //else
                                    return `${row.todependency}`;

                                }
                            },
                            {
                                field: "documenttype",
                                title: "Tipo de Documento"
                            }, {
                                field: "date",
                                title: "Fecha Envío"
                            },
                            {
                                field: "observation",
                                title: "Observación"
                            },
                            //{
                            //    field: "status",
                            //    title: "Estado",
                            //    template: function (row) {
                            //        var template = "";
                            //        if (row == 12) {
                            //            template += "Finalizado";
                            //        } else {
                            //            template += "Pendiente";
                            //        }
                            //        return template;
                            //    }
                            //}
							//{
							//	field: "subject",
							//	title: "Asunto"
							//},
							//{
							//	field: "dependency.name",
							//	title: "Nombre de la Dependencia"
							//},
							//{
							//	field: "user.fullName",
							//	title: "Nombre del Encargado"
							//},
							//{
							//	field: "parsedCreatedAt",
							//	title: "Fecha de Derivación"
							//}
						]
					});
				}
			}
		}
	};

	return {
		datatable: {
			getObject: function (key) {
				return private.datatable.objects[key];
			}
		},
		init: function () {
			private.datatable.load.get();
		}
	};
})();

$(function () {
	userInternalProcedureDerivation.init();

	$(".nav-link.m-tabs__link").on("shown.bs.tab", function (event) {
		userInternalProcedureDerivation.datatable.getObject("user-internal-procedure-derivation-datatable-get").adjustCellsWidth();
	});
});
