var Report = function () {
    loadApplicationterms = function () {
        $.ajax({
            url: ("/periodos-admision/get").proto().parseURL()
        }).done(function (data) {
            $("#reportApplicationTerms").select2({
                placeholder: "Procesos de admisión",
                data: data.items,
                selected: data.selected
            }).val(data.selected)
                .trigger("change");
        });
    };

    loadFaculties = function () {
        $.ajax({
            url: "/admision/admitidos/facultades/get".proto().parseURL()
        }).done(function (data) {
            $("#reportFaculties").select2({
                data: data.items,
                minimumResultsForSearch: -1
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
                minimumResultsForSearch: -1
            }).val(data.selected).trigger("change");
        });

    };

    var events = {
        init: function () {
            $(".btn-report").on("click", function () {
                var $btn = $(this);
                var facultyId = $("#reportFaculties").val();
                var careerId = $("#reportCareers").val();
                var applicationtermId = $("#reportApplicationTerms").val();
                if (facultyId === "" || facultyId === null || careerId === "" || careerId == null || applicationtermId === "" || applicationtermId === null) {
                    toastr.error("Todos los filtros son necesarios para emitir la constancia.", "Error!");
                    return;
                }
                $btn.addLoader();
                $.fileDownload(`/admision/admitidos/reporteIngresantes/${facultyId}/${careerId}/${applicationtermId}`.proto().parseURL(), {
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
            loadApplicationterms();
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
    }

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
                        url: `/admision/admitidos/generar/codigos/${$("#applicationTerm_select").val()}`.proto().parseURL(),
                        type: "POST",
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
        observation_table: null,
        init: function () {
            $("#uploadForm").validate({
                submitHandler: function(formElement, e) {
                    e.preventDefault();
                    $(".btn-submit").addLoader();
                    $("#customFile").prop("disabled", true);
                    //mApp.block("#upload_modal .modal-content", {})
                    //var formData = new FormData($(e)[0]);
                    var formData = new FormData($(formElement).get(0));
                    $.ajax({
                        url: "/admision/admitidos/cargar-cepu/" + $("#applicationTerm_select").val(),
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    }).done(function (data) {
                        datatable.postulants.reload();

                        if(data.hasError){
                            toastr.warning("Hay observaciones pendientes", "Advertencia");

                            if(form.observation_table!= null && form.observation_table!= undefined){
                                form.observation_table.destroy();
                            }
                            
                            form.observation_table = $("#observations_table").DataTable({
                                serverSide:false,
                                columns: [
                                    {
                                         title: "Observaciones",
                                         orderable: false,
                                     },
                                ]
                            });
                            $.each(data.observations, function(index, value){
                                form.observation_table.row.add([value]).draw(false);
                            })
                            $("#obs_btn").show();
                        }else{
                            $("#obs_btn").hide();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        }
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
                pageLength: 50,
                ajax: {
                    url: "/admision/admitidos/get2".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.faculty = $("#faculty_select").val();
                        data.career = $("#career_select").val();
                        data.year = $("#year_select").val();
                        data.currentApplicationTermId = $("#applicationTerm_select").val();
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
                        title: "Carrera",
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
                        title: "Est. Constancia",
                        data: null,
                        render: function (data) {
                            var status = {
                                0: { title: "No Generada", class: " m-badge--metal" },
                                1: { title: "Generada", class: " m-badge--success" },
                                2: { title: "No se Presentó", class: " m-badge--danger" },
                                3: { title: "Entregada", class: " m-badge--success" },
                            };
                            return `<span class="m-badge ${status[data.proofOfIncomeStatus].class} m-badge--wide">${status[data.proofOfIncomeStatus].title}</span>`;
                        }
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
                                    `<button data-id="${data.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-comprobant" ><span><i class="fa fa-file-pdf" title="Comprobante de Inscripción"></i><span>Constancia Ingreso</span></span></button> `;
                            }

                            return tmp;
                        }
                    }
                ]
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

               

            },
            reload: function () {
                datatable.postulants.object.ajax.reload();
            }
        }
    };

    var select = {
        applicationTerm: {
            init: function () {
                $.ajax({
                    url: ("/periodos-admision/get").proto().parseURL()
                }).done(function (data) {
                    $("#applicationTerm_select").select2({
                        placeholder: "Procesos de admisión",
                        data: data.items,
                        selected: data.selected
                    });
                    select.applicationTerm.events();
                    $("#applicationTerm_select").val(data.selected).trigger("change");
                });
            },
            events: function () {
                $("#applicationTerm_select").on("change", function () {
                    datatable.postulants.reload();
                });
            }
        },
        faculty: {
            init: function () {
                $.ajax({
                    url: ("/facultades/get").proto().parseURL()
                }).done(function (data) {
                    $("#faculty_select").select2({
                        data: data.items,
                        minimumResultsForSearch: -1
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
                    url: `/facultades/${faculty}/carreras/v2/get`.proto().parseURL()
                }).done(function (data) {
                    $("#career_select").empty();
                    $("#career_select").select2({
                        placeholder: "Seleccione una Escuela Profesional",
                        data: data.items,
                        minimumResultsForSearch: -1,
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
        //                minimumResultsForSearch: -1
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
            select.applicationTerm.init();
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
