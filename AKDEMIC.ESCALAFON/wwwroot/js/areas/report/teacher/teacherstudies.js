var InitApp = function () {
    var beforeExpeditionDate = "";
    var datatable = {
        studies_levels: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/reportes/docentes/por-estudios/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.searchValue = $("#searchValue").val();
                        data.studylevel = $("#studyLevel").val();
                        data.countryId = $("#countryId").val();
                        data.institutionId = $("#institutionId").val();
                        data.expeditionDate = $("#expeditionDate").val();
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
                        title: "Fecha de Expedición",
                        data: "expeditionDate"
                    },
                    {
                        title: "País",
                        data: "country"
                    },
                    {
                        title: "Institución",
                        data: "institution"
                    },
                    {
                        title: "Tipo de Insitución",
                        data: "institutionType"
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'pdfHtml5',
                        title: 'Reporte de Estudios de Docentes',
                        exportOptions: {
                            columns: [0 ,1 ,3 ,4 ,5 ,6 ,7]
                        }
                    },
                ]
            },
            load: function () {
                if (this.object == null) {
                    this.object = $("#data-table").DataTable(this.options);
                } else {
                    this.object.ajax.reload();
                }
            }
        }
    };

    function formatCountry(state) {
        if (!state.flag) {
            return state.text;
        }
        var baseUrl = "http://www.geonames.org/flags/s";
        var $state = $(
            "<span><img src='" + baseUrl + "/" + state.flag.toLowerCase() + ".png' class='img-flag' /> " + state.text + "</span>"
        );
        return $state;
    };

    var datepicker = {
        init: function () {
            $("#expeditionDate").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            }).on("changeDate", function (e) {
                beforeExpeditionDate = $("#expeditionDate").val();
                datatable.studies_levels.load();
            });


            $("#expeditionDate").datepicker().on("hide", function () {
                var actualDate = $("#expeditionDate").val();

                if (actualDate != beforeExpeditionDate) {
                    datatable.studies_levels.load();
                    beforeExpeditionDate = actualDate;
                }

            });
        }
    };

    var search = {
        init: function () {
            $("#searchValue").doneTyping(function () {
                datatable.studies_levels.load();
            });
        }
    };

    var select2 = {
        init: function () {
            this.studies_levels.init();
            this.countries.init();
            this.institutions.init();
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
        },
        institutions: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: ("/instituciones/get").proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#institutionId").select2({
                        data: result
                    });
                });
            },
            events: function () {
                $("#institutionId").on("change", function () {
                    datatable.studies_levels.load();
                });
            }
        },
        countries: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: ("/paises/get").proto().parseURL()
                }).done(function (result) {
                    $("#countryId").select2({
                        data: result.items,
                        templateResult: formatCountry,
                        templateSelection: formatCountry
                    });
                });
            },
            events: function () {
                $("#countryId").on("change", function () {
                    datatable.studies_levels.load();
                });
            }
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
                    $.fileDownload(`/reportes/docentes/por-estudios/reporte-excel`.proto().parseURL(), {
                        httpMethod: 'GET',
                        data: {
                            studylevel: $("#studyLevel").val()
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

    return {
        init: function () {
            select2.init();
            datepicker.init();
            reportExcel.init();
            search.init();
        }
    }
}();

$(function () {
    InitApp.init();
})


