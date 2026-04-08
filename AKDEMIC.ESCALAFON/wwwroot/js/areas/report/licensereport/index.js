var InitApp = function () {
    var datatable = {
        licenses: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/reportes/licencias/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.searchValue = $("#search").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    { 
                        title: "Resolución",
                        data: "resolutionNumber" 
                    },
                    { 
                        title: "Nombre Completo",
                        data: "user.fullName" 
                    },
                    { 
                        title: "Fecha de Expedición",
                        data: "expeditionFormattedDate" 
                    },
                    {
                        title: "Documento",
                        orderable: false,
                        data: null,
                        render: function (data) {
                            return `<div class="table-options-section">
                                    <a href="/documentos/${data.resolutionDocument}" class ="btn btn-sm m-btn m-btn--icon" title="${_app.sharedLocalizer.general.download}" download><img src="${_app.constants.imagesPath.pdf}" class ="custom--document-image" /></a>
                                </div>`;
                        }
                    }
                ]
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            }
        },
        init: function () {
            this.licenses.init();
        }
    };
    var select2 = {
        init: function () {
            this.faculties.init();
        },
        faculties: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/facultades/v2/get`.proto().parseURL()
                }).then(function (result) {
                    $("#faculties").select2({
                        data: result
                    });
                });
            },
            events: function () {
                $("#faculties").on("change", function () {
                    $("#btn-download").prop("disabled", false);
                })
            }
        }
    }
    var events = {
        init: function () {
            $("#btn-download").prop("disabled", true);
            $("#btn-download").click(function () {
                if ($("#faculties").val() != null) {
                    var $btn = $(this);
                    $btn.addLoader();
                    $.fileDownload("/reportes/licencias/descargar/reporte".proto().parseURL(), {
                        httpMethod: "GET",
                        data: {
                            facultyId: $("#faculties").val()
                        },
                        successCallback: function () {
                            $btn.removeLoader();
                            showToastrSuccess();
                        },
                        failCallback: function () {
                            showToastrFail();
                        }
                    });
                }
            });
        }
    };
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.licenses.reload();
            });
        }
    };
    return {
        init: function () {
            datatable.init();
            search.init();
            events.init();
            select2.init();
        }
    }
}();

$(function () {
    InitApp.init();
})