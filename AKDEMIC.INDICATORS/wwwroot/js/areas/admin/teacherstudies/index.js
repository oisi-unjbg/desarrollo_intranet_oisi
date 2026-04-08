var InitApp = function () {
    var datatable = {
        studies_levels: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/admin/docentes-estudios/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.searchValue = $("#searchValue").val();
                        data.studylevel = $("#studyLevel").val()
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Usuario",
                        data: "username"
                    },
                    {
                        title: "Nombre Completo",
                        data: "fullname"
                    },
                    {
                        title: "Correo",
                        data: "email"
                    },
                    {
                        title: "Especialidad",
                        data: "specialty"
                    },
                    {
                        title: "Institución",
                        data: "institution"
                    },
                    {
                        title: "Tipo de Insitución",
                        data: "institutionType"
                    }
                ]
            },
            load: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            }
        },
        init: function () {
            this.studies_levels.init();
        }
    };

    var reportExcel = {
        init: function () {
            this.userTemplate.init();
        },
        userTemplate: {
            init: function () {
                this.events();
            },
            events: function () {
                $(".download-report").on("click", function () {
                    var $btn = $(this);
                    $btn.addLoader();
                    $.fileDownload(`/admin/docentes-estudios/reporte-excel`.proto().parseURL(), {
                        httpMethod: 'GET',
                        data: {
                            studylevel : $("#studyLevel").val()
                        },
                        successCallback: function (url) {
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                            $btn.removeLoader();
                        },
                        failCallback: function (responseHtml, url) {
                            toastr.error("No se pudo descargar el archivo", "Error");
                            $btn.removeLoader();
                        }
                    });
                });
            }
        }
    };

    var select2 = {
        init: function () {
            this.studies_levels.init();
        },
        studies_levels: {
            init: function () {
                $("#studyLevel").select2();
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/niveles-estudio/get`.proto().parseURL()
                }).then(function (data) {
                    $("#studyLevel").select2({
                        data: data
                    });

                    $("#studyLevel").val(6).trigger("change");//Trigger elementary School by Default
                });
            },
            events: function () {
                $("#studyLevel").on("change", function () {
                    datatable.studies_levels.load();
                });
            }
        }
    }

    return {
        init: function () {
            datatable.init();
            select2.init();
            reportExcel.init();
        }
    }
}();

$(function () {
    InitApp.init();
})


