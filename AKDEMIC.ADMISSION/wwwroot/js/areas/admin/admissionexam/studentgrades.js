var InitApp = function () {
    var datatable = {
        postulants: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/examen-admision/notas/${$("#AdmissionExamId").val()}/get`.proto().parseURL(),
                    data: function (data) {
                        delete data.columns;
                        data.applicationTermId = $("#termId").val();
                        data.searchValue = $("#search").val();
                    }
                },
                orderable: [],
                columns: [
                    {
                        data: "code",
                        title: "Código",
                        sortable: false
                    },
                    {
                        data: "name",
                        title: "Nombre Postulante",
                        sortable: false
                    },
                    {
                        data: "dni",
                        title: "DNI",
                        sortable: false,
                    },
                    {
                        data: "faculty",
                        title: "Facultad",
                        sortable: false,
                    },
                    {
                        data: "career",
                        title: "Escuela Profesional",
                        sortable: false,
                    },
                    {
                        data: "admissionState",
                        title: "Estado",
                        sortable: false, 
                        width: "140px"
                    },
                    {
                        data: "admissionType",
                        title: "Modalidad",
                        sortable: false,
                    },
                    {
                        data: "grade",
                        title: "Nota",
                        sortable: false,
                    },
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var buttons = {
        init: function () {
            $(".btn-download").on("click", function () {
                window.open(`/admin/examen-admision/formato`.proto().parseURL(), "_blank");
            });
        }
    };

    var select2 = {
        applicationTerms: {
            init: function () {
                $.ajax({
                    url: `/admin/examen-admision/procesos/${$("#AdmissionExamId").val()}/get`.proto().parseURL()
                }).done(function (result) {
                    $(".select2-terms").select2({
                        placeholder: "Seleccione Proceso",
                        data: result
                    });

                    datatable.postulants.init();

                    $(".select2-terms").on("change", function () {
                        datatable.postulants.reload();
                    });
                });
            }
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.postulants.reload();
            });
        }
    };

    var form = {
        init: function () {
            $("#uploadForm").validate({
                submitHandler: function (e) {
                    mApp.block("#upload_modal .modal-content");
                    var formData = new FormData($(e)[0]);

                    formData.append("applicationTermId", $("#termId").val());

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    }).done(function (data) {
                        if (data !== null && data.length > 0) {
                            swal("Ya tienen notas para este exámen", "Los siguientes postulantes no fueron registrados debido a que ya tienen una nota registrada: " + data.join(", "), "warning");
                        }
                        else {
                            swal("Carga de puntajes exitosa", "Se cargaron los puntajes de los postulantes de manera satisfactoria.", "success");
                        }

                        datatable.postulants.reload();
                    }).fail(function () {
                        swal("Carga de puntajes erronea", "No se pudieron cargar los resultados.", "error");
                    }).always(function () {
                        mApp.unblock("#upload_modal .modal-content");
                        $("#upload_modal").modal("hide");

                        $("#fileLabel").html("Buscar archivo...");
                        $("#uploadForm").resetForm();
                    });
                    return false;
                }
            });
        }
    };

    return {
        init: function () {
            search.init();
            buttons.init();
            form.init();
            select2.applicationTerms.init();
        }
    };
}();

$(function () {
    InitApp.init();
});