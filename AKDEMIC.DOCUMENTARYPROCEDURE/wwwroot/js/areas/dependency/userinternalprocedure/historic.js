var historicUserInternalProcedure = (function () {
	var private = {
		ajax: {
			objects: {}
		},
		htmlData: function () {
			var id = $("#OriginalId").val();
			var htmlDiv = "#Historic_Internal_Procedures";
			$.ajax({
				url: (`/dependencia/tramites/internos/usuarios/${id}/historico/get`).proto().parseURL()
			}).done(function (data) {
				if (data.length > 0) {
                    for (var i = 0; i < data.length; i++) {
                        var html = `<div class="m-portlet m-portlet--bordered m-portlet--bottom-fit m-portlet--rounded m-portlet--unair m-portlet--primary m-portlet--head-solid-bg" m-portlet="true">
							<div class="m-portlet__head">
								<div class="m-portlet__head-caption">
									<div class="m-portlet__head-title">
										<h3 class="m-portlet__head-text">
										${data[i].code}
						</div>
								</div>
								<div class="m-portlet__head-tools">
									<div class="m-portlet__nav">
										<span class="m-portlet__nav-item">
											<span class ="m-portlet__head-text m--font-boldest m--font-transform-u">Prioridad: <span class ="m--font-bold">${data[i].priority == 1 ? "Normal" : data[i].priority == 2 ? "Medio" : "Alto"}</span></span>
										</span>
									</div>
								</div>
							</div>
							<div class="m-portlet__body">
								<form class="m-form m-form--label-align-right">
									<div class="m-portlet__body m-portlet__body--no-left-padding m-portlet__body--no-right-padding m-portlet__body--no-top-padding">
										<div class="form-group m-form__group row">
											<div class="col-lg-6 m-form__group-sub pb-2 pb-lg-0">
												<div class="input-group m-input-group m-input-group--solid">
													<div class="input-group-prepend"><span class="input-group-text">De Dependencia</span></div>
													<input type="text" class ="form-control m-input" value="${data[i].dependency.name}" disabled="" readonly="">
												</div>
											</div>
											<div class="col-lg-6 m-form__group-sub">
												<div class="input-group m-input-group m-input-group--solid">
													<div class="input-group-prepend"><span class="input-group-text">De Usuario</span></div>
													<input type="text" class ="form-control m-input" value="${data[i].user.fullName}" disabled="" readonly="">
												</div>
											</div>
										</div>
										<div class="form-group m-form__group row">
											<div class="col-lg-6 m-form__group-sub pb-2 pb-lg-0">
												<div class="input-group m-input-group m-input-group--solid">
													<div class="input-group-prepend"><span class="input-group-text">Asunto</span></div>
													<input type="text" class ="form-control m-input" value="${data[i].subject}" disabled="" readonly="">
												</div>
											</div>
											<div class="col-lg-6 m-form__group-sub">
												<div class="input-group m-input-group m-input-group--solid">
													<div class="input-group-prepend"><span class="input-group-text">Fecha</span></div>
													<input type="text" class ="form-control m-input" value="${data[i].parsedCreatedAt}" disabled="" readonly="">
												</div>
											</div>
										</div>
									</div>
								</form>
								<div class="m-portlet m-portlet--bordered m-portlet--unair">
									<div class="m-portlet__body">
										<div class="m-scrollable m-scroller ps ps--active-y" data-scrollbar-shown="true" data-scrollable="true" data-height="300" style="overflow-y: auto !important; height: 200px;">
											${data[i].content ? data[i].content : "---"}
										</div>
									</div>
								</div>`;

                        if (data[i].hasFiles || data[i].hasReferences) {
                            html += `
							<div id="internal-procedure-${data[i].id}-content-more">
								<div class="m-portlet m-portlet--bottom-fit m-portlet--unair" m-portlet="true">
									<div class="m-portlet__body m-portlet__body--no-padding">
										<a href="#" class="btn btn-primary btn-sm m-btn m-btn--icon m-btn--pill" onclick="userInternalProcedure.ajax.load.internalProcedureDocumentFiles(this, event, '${data[i].proto().encode()}'); userInternalProcedure.ajax.load.internalProcedureReferences(this, event, '${data[i].proto().encode()}');">
											<span>
												<i class="la la-ellipsis-h"></i>
												<span>Ver más</span>
											</span>
										</a>
									</div>
								</div>
							</div>
							<div id="internal-procedure-${data[i].id}-content-document-files"></div>
							<div id="internal-procedure-${data[i].id}-content-references"></div>
						`;
                        }
                        html += `</div>
						</div>`;

						$(htmlDiv)
                            .append(html);
					}
				} else {
					$("#m_portlet_tab_1_2").remove();
					$(".optional").remove();
				}
			});
		}
	};

	return {
		init: function () {
            private.htmlData()

            $(".m-content").on("click", ".historic-file-link", function () {
                var file = $(this).data("path");
                var url = $(this).data("url");
                var name = $(this).data("name");

                $("#pdf-viewer-modal-title").html(name);
                $("#pdf-viewer-path").val(file);
                $("#pdf-viewer-name").val(name);
                PDFObject.embed(url, "#pdf-viewer2");

                $("#pdf-viewer-modal").modal("toggle");
            });
		}
	}
})();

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

    return {
        init: function () {
            form.init();
        }
    }
})();

$(function () {
    historicUserInternalProcedure.init();
    signedDocumentForm.init();

})