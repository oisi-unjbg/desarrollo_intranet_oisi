var training = function () {
    var userId = $("#UserId").val();

    var modal = {
        pdfViewer: {
            show: function (url) {
                var template = `<object width="100%" height="500" hspace="0" vspace="0" src="/documentos/${url}">
                                     <embed width="100%" height="500" hspace="0" vspace="0" src="/documentos/${url}">
                                </object>`;

                $("#file-container").html(template);
                $("#pdfViewerModal").modal("toggle");
            },
            events: function () {

            },
            init: function () {
                this.events();
            }
        },
        init: function () {
            this.pdfViewer.init();
        }
    };


    var datatable = {
        object: null,
        options: {
            ajax: {
                type: "GET",
                url: `/educacion/usuarios/${userId}/capacitaciones/listar`
            },
            columns: [
                { data: "institution" },
                { data: "startDate" },
                { data: "endDate" },
                { data: "type" },
                { data: "totalHours" },
                { data: "workerStudyModality" },
                {
                    data: null,
                    orderable: false,
                    render: function (data) {
                        let template = "";
                        if (data.studyDocument != "") {
                            template = `<button type="button" data-url="${data.studyDocument}" class="btn btn-primary btn-viewDocument m-btn btn-sm  m-btn--icon-only">
                                        <i class='la la-eye'></i>
                                    </button>`;
                        }
                        return template;
                    }
                },
                {
                    data: null,
                    orderable: false,
                    render: function (data) {
                        return `<div class="table-options-section">
                                <button data-id="${data.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail" title="${_app.sharedLocalizer.general.detail}"><i class="la la-eye"></i></button> 
                                <button data-id="${data.id}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit table-options-double-margin" title="${_app.sharedLocalizer.general.edit}"><i class="la la-edit"></i></button> 
                                <button data-id="${data.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="${_app.sharedLocalizer.general.delete}"><i class="la la-trash"></i></button>
                            </div>`;
                    }
                }
            ]
        },
        events: {
            onPdfView: function () {
                datatable.object.on("click", ".btn-viewDocument", function () {
                    var url = $(this).data("url");
                    modal.pdfViewer.show(url);
                })
            },
            onEdit: function () {
                datatable.object.on("click",".btn-detail" ,function () {
                    var id = $(this).data("id");
                    location.href = `/educacion/usuarios/${userId}/capacitaciones/${id}/detalle`.proto().parseURL();
                })
            },
            onDetails: function () {
                datatable.object.on("click", ".btn-edit", function () {
                    var id = $(this).data("id");
                    location.href = `/educacion/usuarios/${userId}/capacitaciones/${id}/editar`.proto().parseURL();
                })
            },
            onDelete: function () {
                datatable.object.on("click", ".btn-delete", function () {
                    var id = $(this).data("id");
                    showConfirmSwal({
                        text: _app.localizer.deleteMessage.deleteConfirmMessage,
                        promise: () => {
                            return new Promise((resolve) => {
                                $.ajax({
                                    type: "POST",
                                    url: `/educacion/usuarios/capacitaciones/${id}/eliminar`.proto().parseURL()
                                })
                                    .always(function () {
                                        datatable.object.draw();
                                    })
                                    .done(function (result) {
                                        showSuccessSwal();
                                    })
                                    .fail(function (e) {
                                        showErrorSwal(e.responseText);
                                    });
                            });
                        }
                    });
                })
            },
            init: function () {
                this.onPdfView();
                this.onDelete();
                this.onEdit();
                this.onDetails();
            }
        },
        init: function () {
            datatable.object = $("#tbl-trainings").DataTable(datatable.options);
            datatable.events.init();
        }
    }

    return {
        init: function () {
            datatable.init();
            modal.init();
        }
    }
}();

$(function () {
    training.init();
});
