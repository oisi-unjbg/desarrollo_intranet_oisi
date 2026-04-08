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
	userInternalProcedureDerivationDetail.init();

	$(".nav-link.m-tabs__link").on("shown.bs.tab", function (event) {
		userInternalProcedureDerivationDetail.datatable.getObject("user-internal-procedure-derivation-detail-form-datatable-document-files").adjustCellsWidth();
		userInternalProcedureDerivationDetail.datatable.getObject("user-internal-procedure-derivation-detail-form-datatable-reference").adjustCellsWidth();
	});
});
