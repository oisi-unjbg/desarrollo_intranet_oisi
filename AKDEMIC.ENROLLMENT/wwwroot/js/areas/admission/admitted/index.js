var Report = function () {


    loadFaculties = function () {
         $.ajax({
            url: "/admision/admitidos/facultades/get".proto().parseURL()
        }).done(function (data) {
            $("#reportFaculties").select2({
                data: data.items,
                minimumResultsForSearch: 10
            }).val(data.selected).trigger("change");
            }); 

        $("#reportFaculties").on("change", function () {
            loadCareers($("#reportFaculties").val());
        });
    };
     

    loadCareers = function (faculty) { 
        $("#reportCareers").empty();
         $.ajax({
            url: "/admision/admitidos/carreras/" + faculty
        }).done(function (data) { 
            $("#reportCareers").select2({
                data: data.items,
                minimumResultsForSearch: 10
                }).val(data.selected).trigger("change");
            });  
   
    };

    var events = {
        init: function () {
            $(".btn-report").on("click", function () {
                var facultyId = $("#reportFaculties").val();
                var careerId = $("#reportCareers").val();
                var $btn = $(this);
                if (facultyId === "" || facultyId === null || careerId === "" || careerId == null) {
                    toastr.error("Todos los filtros son necesarios para emitir la constancia.", "Error!");
                    return;
                }
                $btn.addLoader();
                $.fileDownload(`/admision/admitidos/reporteIngresantes/${facultyId}/${careerId}`.proto().parseURL(), {
                    httpMethod: "GET", successCallback: function (url) {
                        $btn.removeLoader();
                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                    }
                });
            });
        }
    };

    return {
        init: function () {
            loadFaculties();
            events.init();
        }
    };
}();

var InitApp = function () {

    var publishResults = function () {
        swal({
            title: "Publicación de resultados",
            text: "Los resultados serán publicados en el portal web de la institución. Una vez publicado, el estado de los postulantes no podrá ser modificado.",
            type: "warning",
            showCancelButton: true,
            confirmButtonText: "Publicar",
            confirmButtonClass: "btn btn-success m-btn m-btn--custom",
            cancelButtonText: "Cancelar",
            showLoaderOnConfirm: true,
            preConfirm: () => {
                return new Promise((resolve) => {
                    $.ajax({
                        url: "/admision/admitidos/publicar".proto().parseURL(),
                        type: "POST"
                    }).done(function () {
                        swal({
                            title: "Publicación satisfactoria",
                            text: "Se ha publicado los resultados de manera satisfactoria",
                            type: "success",
                            confirmButtonText: "Entendido"
                        });
                    }).fail(function (e) {
                        if (e.responseText !== null && e.responseText !== "")
                            swal({
                                title: "Publicación fallida",
                                text: e.responseText,
                                type: "error",
                                confirmButtonText: "Entendido"
                            });
                        else {
                            swal.close();
                            toastr.error(_app.constants.toastr.message.error.task, "Error");
                        }
                    });
                });
            },
            allowOutsideClick: () => !swal.isLoading()
        });
    };

    var generateCodes = function () {
        swal({
            title: "Generación de códigos",
            text: "Se procederá a generar los usuarios y códigos de estudiantes de los postulantes admitidos. El proceso puede demorar varios minutos.",
            type: "warning",
            showCancelButton: true,
            confirmButtonText: "Generar",
            confirmButtonClass: "btn btn-success m-btn m-btn--custom",
            cancelButtonText: "Cancelar",
            showLoaderOnConfirm: true,
            preConfirm: () => {
                return new Promise((resolve) => {
                    $.ajax({
                        url: "/admision/admitidos/generar/codigos".proto().parseURL(),
                        type: "POST"
                    }).done(function () {
                        swal({
                            title: "Códigos generados",
                            text: "Se han generado los códigos de manera satisfactoria",
                            type: "success",
                            confirmButtonText: "Entendido"
                        });
                        datatable.postulants.reload();
                    }).fail(function (e) {
                        if (e.responseText !== null && e.responseText !== "")
                            swal({
                                title: "Generación fallida",
                                text: e.responseText,
                                type: "error",
                                confirmButtonText: "Entendido"
                            });
                        else {
                            swal.close();
                            toastr.error(_app.constants.toastr.message.error.task, "Error");
                        }
                    });
                });
            },
            allowOutsideClick: () => !swal.isLoading()
        });
    };

    var form = {
        init: function () {
            $("#uploadForm").validate({
                submitHandler: function (e) {
                    $(".btn-submit").addLoader();
                    $("#customFile").prop("disabled", true);
                    //mApp.block("#upload_modal .modal-content", {})
                    var formData = new FormData($(e)[0]);

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    }).done(function (data) {

                        console.log(data);

                        if (data !== null && data !== "")
                            swal({
                                title: "Postulantes cargados con observaciones",
                                html: `<p style="white-space: pre-line;text-align: left;">${data}</p>`,
                                type: "warning",
                                confirmButtonText: "Entendido"
                            });

                        datatable.postulants.reload();
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);


                    }).fail(function (error) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    }).always(function () {
                        $(".btn-submit").removeLoader();
                        $("#customFile").prop("disabled", false);

                        $("#upload_modal").modal("hide");

                        $("#fileLabel").html("Buscar archivo...");
                        $("#uploadForm").resetForm();

                    });
                    return false;
                }
            });
        }
    };

    var datatable = {
        postulants: {
            object: null,
            options: {
                ajax: {
                    url: "/admision/admitidos/get2".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.faculty = $("#faculty_select").val();
                        data.career = $("#career_select").val();
                        data.year = $("#year_select").val();
                    }
                },
                columns: [
                    {
                        title: "DNI",
                        data: "dni"
                    },
                    {
                        title: "Nombre completo",
                        data: "name"
                    },
                    {
                        title: "Facultad",
                        data: "faculty"
                    },
                    {
                        title: "Escuela Profesional",
                        data: "career"
                    },
                    {
                        title: "Modalidad",
                        data: "admissionType"
                    },
                    {
                        title: "Documentos",
                        className: "text-center",
                        orderable: false,
                        data: null,
                        render: function (data) {
                            var url = `/admision/admitidos/${data.id}/requisitos`.proto().parseURL();
                            return `<a href="${url}" class="btn btn-primary btn-sm m-btn m-btn--icon m-btn--icon-only"><i class="fa fa-cloud-upload-alt" title="Documentos"></i></a> `;
                        }
                    },
                    {
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var tmp = "";
                            if (data.code === "---") {
                                tmp += "-";
                            } else {
                                tmp +=
                                    `<button data-id="${data.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-comprobant" ><span><i class="fa fa-file-pdf" title="Comprobante de Inscripción"></i><span>Comprobante</span></span></button> `;
                                tmp += `<button data-id="${data.id}" class="btn btn-brand btn-sm m-btn m-btn--icon btn-inscription"><span><i class="fa fa-file-pdf" title="Ficha de Inscripción"></i><span>Ficha</span></span></button>`;
                            }

                            return tmp;
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [{
                    text: 'Excel',
                    action: function () {
                        $.fileDownload(`/admision/admitidos/admitidos-excel`.proto().parseURL(),
                            {
                                httpMethod: 'GET',
                                data: {
                                    faculty: $("#faculty_select").val(),
                                    career: $("#career_select").val()
                                },
                                successCallback: function () {
                                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                }
                            }
                        ).done(function () {
                            console.log("entro");
                        })
                            .fail(function () { alert('Falló la descarga del archivo!'); })

                            .always(function () {
                                console.log("always");
                            });
                    }
                }]
            },
            init: function () {
                datatable.postulants.object = $("#postulants_table").DataTable(datatable.postulants.options);

                $("#postulants_table").on("click", ".btn-comprobant", function () {
                    var admitedId = $(this).data("id");
                    var $btn = $(this);
                    $btn.addLoader();
                    $.fileDownload(`/admision/admitidos/comprobante/${admitedId}`.proto().parseURL(), {
                        httpMethod: "GET", successCallback: function (url) {
                            $btn.removeLoader();
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                        }
                    });
                });

                $("#postulants_table").on("click", ".btn-inscription", function () {
                    console.log(445);
                    var admitedId = $(this).data("id");
                    var $btn = $(this);
                    $btn.addLoader();
                    $.fileDownload(`/admision/admitidos/${admitedId}/ficha`.proto().parseURL())
                        .always(function () {
                            $btn.removeLoader();
                        }).done(function () {
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                        }).fail(function () {
                            toastr.error("No se pudo descargar el archivo", "Error");
                        });
                });

            },
            reload: function () {
                datatable.postulants.object.ajax.reload();
            }
        }
    };

    var select = {    
        faculty: {
            init: function () {
                $.ajax({
                    url: ("/facultades/get").proto().parseURL()
                }).done(function (data) {

                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $("#faculty_select").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });

                    select.career.events();
                    select.faculty.events();

                    //table.load(null, null);
                });
            },
            events: function () {
                $("#faculty_select").on("change", function () {
                    var facultyId = $("#faculty_select").val();

                    if (facultyId === _app.constants.guid.empty) {
                        datatable.postulants.reload();

                        $("#career_select").empty();
                        $("#career_select").select2({
                            placeholder: "Seleccione una facultad",
                            disabled: true
                        });
                    } else {
                        console.log(facultyId);
                        datatable.postulants.reload();
                        select.career.load($("#faculty_select").val());
                    }
                });
            }
        },
        career: {
            init: function () {
                $("#career_select").select2({
                    placeholder: "Seleccione una facultad"
                });
            },
            load: function (faculty) {
                $.ajax({
                    url: `/facultades/${faculty}/carreras/get`.proto().parseURL()
                }).done(function (data) {

                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $("#career_select").empty();
                    $("#career_select").select2({
                        placeholder: "Seleccione una escuela",
                        data: data.items,
                        minimumResultsForSearch: 10,
                        disabled: false
                    });
                });
            },
            events: function () {
                $("#career_select").on("change", function () {
                    datatable.postulants.reload();
                });
            }
        },
        //type: {
        //    init: function () {
        //        $.ajax({
        //            url: ("/alumno/tipos/v2/get").proto().parseURL()
        //        }).done(function (data) {
        //            $("#type_select").select2({
        //                data: data.items,
        //                minimumResultsForSearch: 10
        //            });
        //            select.type.events();
        //        });
        //    },
        //    events: function () {
        //        $("#type_select").on("change", function () {
        //            datatable.postulants.reload();
        //        });
        //    }
        //},
        init: function () {
            select.faculty.init();
            select.career.init();
        }
    };

    return {
        init: function () {
            $(".publish").on("click", function (e) {
                publishResults();
            });

            $(".generate-codes").on("click", function (e) {
                generateCodes();
            });

            form.init();

            datatable.postulants.init();

            select.init();
        }
    };
}();

jQuery(document).ready(function () {
    InitApp.init();
    Report.init();
});
