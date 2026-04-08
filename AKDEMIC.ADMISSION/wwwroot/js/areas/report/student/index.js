var InitApp = function () {

    var datatable = {
        students: {
            object: null,
            options: {
                info: true,
                ajax: {
                    url: "/reporte/estudiantes-ingresantes/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;
                        data.termId = $("#select_term").val();
                        data.careerId = $("#select_career").val();
                        data.facultyId = $("#select_faculty").val();
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "document",
                        title: "Documento"
                    },
                    {
                        data: "name",
                        title: "Nombre completo"
                    },
                    {
                        data: "faculty",
                        title: "Facultad"
                    },
                    {
                        data: "career",
                        title: "Escuela Profesional"
                    },
                    {
                        data: "admissionType",
                        title: "Modalidad"
                    },
                    {
                        data: "code",
                        title: "Código"
                    },
                    {
                        title: "Constancia",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            return `<button data-id="${data.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-certificate" ><span><i class="fa fa-file-pdf" title="Comprobante de Inscripción"></i><span>Constancia Ingreso</span></span></button> `;
                        }
                    }

                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                $("#btn_block").on("click", function () {
                    var termId = $("#select_term").val();
                    var careerId = $("#select_career").val();
                    var facultyId = $("#select_faculty").val();

                    var $btn = $(this);

                    $btn.addLoader();


                    $.fileDownload(`/reporte/estudiantes-ingresantes/constancia-bloque?termId=${termId}&careerId=${careerId}&facultyId=${facultyId}`.proto().parseURL(), {
                        httpMethod: "GET",
                        //successCallback: function (url) {
                        //}
                        successCallback: function (url) {
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");

                        },
                        failCallback: function (e, url) {
                            if (e !== null && e !== "")
                            {
                                errorText = $(e).text();
                                toastr.error(errorText, _app.constants.toastr.title.error);
                            }
                            else
                                toastr.error("Error al descargar el archivo", _app.constants.toastr.title.error);
                        }
                    })
                        //.done(function () {
                        //    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                        //})
                        //.fail(function (e) {
                        //    if (e.responseText !== null && e.responseText !== "")
                        //        toastr.error(e.responseText, _app.constants.toastr.title.error);
                        //    else
                        //        toastr.error("Error al descargar el archivo", _app.constants.toastr.title.error);
                        //})
                        .always(function () {
                            //$(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                            $btn.removeLoader();
                        });;

                })

                $("#data-table").on("click", ".btn-certificate", function () {
                    var id = $(this).data("id");
                    var $btn = $(this);

                    $btn.addLoader();

                    $.fileDownload(`/reporte/estudiantes-ingresantes/constancia/${id}`.proto().parseURL(), {
                        httpMethod: "GET",
                        //successCallback: function (url) {
                        //}
                    })
                        .done(function () {
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                        })
                        .fail(function () {
                            toastr.error("Error al descargar el archivo", "Error");
                        })
                        .always(function () {
                            //$(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                            $btn.removeLoader();
                        });;
                });
            },
            reload: function () {
                if (this.object == null) {
                    this.init();
                } else {
                    this.object.ajax.reload();
                }
            }
        }
    };

    var select = {
        init: function () {
            this.terms.init();
            this.faculties.init();
            this.careers.init();
        },
        faculties: {
            init: function () {
                this.events();
                this.load();
            },
            load: function () {
                $.ajax({
                    url: (`/facultades/get`).proto().parseURL()
                }).done(function (data) {
                    $("#select_faculty").select2({
                        data: data.items,
                    });
                });
            },
            events: function () {
                $("#select_faculty").on("change", function () {
                    var facultyId = $(this).val();
                    select.careers.load(facultyId);
                    datatable.students.reload();
                });
            }
        },
        careers: {
            init: function () {
                $("#select_career").select2();
                this.events();
            },
            reset: function () {
                $("#select_career").empty();
                $("#select_career").html(`<option value="0" selected>Todas</option>`);
            },
            load: function (id) {
                this.reset();
                $.ajax({
                    url: (`/facultades/${id}/carreras/get`).proto().parseURL()
                }).done(function (data) {
                    $("#select_career").select2({
                        data: data.items,
                    });
                });
            },
            events: function () {
                $("#select_career").on("change", function () {
                    datatable.students.reload();
                });
            }
        },
        terms: {
            init: function () {
                this.events();
                this.load();
            },
            load: function () {
                $.ajax({
                    url: ("/periodos/get").proto().parseURL()
                }).done(function (data) {
                    $("#select_term").select2({
                        placeholder: "Periodos Académicos",
                        data: data.items,
                        minimumResultsForSearch: -1
                    });

                    if (data.selected) {
                        $("#select_term").val(data.selected).trigger("change");
                    }
                });
            },
            events: function () {
                $("#select_term").on("change", function () {
                    datatable.students.reload();
                });
            }
        }
    };

    var events = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.students.reload();
            });
        }
    }

    return {
        init: function () {
            select.init();
            events.init();
        }
    };
}();

$(function () {
    InitApp.init();
});