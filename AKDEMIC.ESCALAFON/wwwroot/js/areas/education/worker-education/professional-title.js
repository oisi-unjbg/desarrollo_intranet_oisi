
var professionalTitle = function () {

    var userId = $("#UserId").val();
    var baseUrl = `/educacion/usuarios/${userId}`;

    var private = {
        objects: {}
    };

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

    var options = getSimpleDataTableConfiguration({
        url: `${baseUrl}/titulos-profesionales/listar`,
        data: function (data) {
            data.search = "";
        },
        orderable: [5, 6],
        columns: [
            { data: "name" },
            { data: "specialty" },
            { data: "institution" },
            { data: "expeditionFormattedDate" },
            { data: "workerStudyModality" },
            {
                data: null,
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
                render: function (data) {
                    return `<div class="table-options-section">
                                <button data-id="${data.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail" title="${_app.sharedLocalizer.general.detail}"><i class="la la-eye"></i></button> 
                                <button data-id="${data.id}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit table-options-double-margin" title="${_app.sharedLocalizer.general.edit}"><i class="la la-edit"></i></button> 
                                <button data-id="${data.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="${_app.sharedLocalizer.general.delete}"><i class="la la-trash"></i></button>
                            </div>`;
                }
            }
        ]
    });

    var events = {
        init: function () {
            private.objects["tbl-professional-title"].on("click", ".btn-viewDocument",
                function () {
                    var url = $(this).data("url");
                    modal.pdfViewer.show(url);
                });

            private.objects["tbl-professional-title"].on("click", ".btn-detail",
                function () {
                    var id = $(this).data("id");
                    location.href = `${baseUrl}/titulos-profesionales/${id}/detalle`.proto().parseURL();
                });

            private.objects["tbl-professional-title"].on("click", ".btn-edit",
                function () {
                    var id = $(this).data("id");
                    location.href = `${baseUrl}/titulos-profesionales/${id}/editar`.proto().parseURL();
                });

            private.objects["tbl-professional-title"].on("click", ".btn-delete", function () {
                var id = $(this).data("id");
                showConfirmSwal({
                    text: _app.localizer.deleteMessage.deleteConfirmMessage,
                    promise: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                type: "POST",
                                url: `/educacion/usuarios/titulos-profesionales/${id}/eliminar`.proto().parseURL()
                            })
                                .always(function () {
                                    private.objects["tbl-professional-title"].draw();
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
            });
        }
    }

    var datatable = {
        init: function () {
            private.objects["tbl-professional-title"] = $("#tbl-professional-title").DataTable(options);
            events.init();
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
    professionalTitle.init();
});
