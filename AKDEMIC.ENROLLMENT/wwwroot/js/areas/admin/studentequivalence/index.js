var InitApp = function () {
    var datatable = {
        students: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/equivalencia-alumnos/alumnos`.proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        data.searchValue = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "user.userName",
                        title: "Código"
                    },
                    {
                        data: "user.fullName",
                        title: "Nombre"
                    },
                    {
                        data: "user.dni",
                        title: "DNI"
                    },
                    {
                        data: "career.name",
                        title: "Escuela Profesional"
                    },
                    {
                        data: "currentAcademicYear",
                        title: "Ciclo"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (row) {
                            return '<button data-id="' + row.id + '" class="btn btn-info btn-sm m-btn m-btn--icon equivalence"><span><i class="la la-plus"></i><span> Procesar </span ></span ></button > ';
                        }
                    }
                ]
            },
            init: function () {
                datatable.students.object = $("#ajax_data").DataTable(datatable.students.options);

                $("#ajax_data")
                    .on("click", ".equivalence", function () {
                        var id = $(this).data("id");
                        ajax.student(id);
                    });
            }
        }
    };

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.students.object.ajax.reload();
            });
        },
        init: function () {
            this.onSearch();
        }
    };

    var ajax = {
        student: function (studentid) {
            swal({
                title: "Procesar estudiante seleccionado",
                text: "Se procesará el estudiante y su malla curricular será actualizada a la última de la escuela. Se convalidarán los cursos en base al historial del alumno.",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Procesar",
                confirmButtonClass: "btn btn-success m-btn m-btn--custom",
                cancelButtonText: "Cancelar",
                showLoaderOnConfirm: true,
                preConfirm: () => {
                    return new Promise((resolve) => {
                        //$(".btn-submit").addLoader();
                        //$("#customFile").prop("disabled", true);
                        ////mApp.block("#upload_modal .modal-content", {})
                        //var formData = new FormData($(e)[0]);
                        $.ajax({
                            url: '/admin/equivalencia-alumnos/alumnos/post'.proto().parseURL(),
                            type: "POST",
                            data: {
                                id: studentid
                            }
                        }).done(function () {
                            swal({
                                title: "Proceso satisfactorio",
                                text: "Se han convalidado los cursos satisfactoriamente y se actualizó el plan de estudios del estudiante",
                                type: "success",
                                confirmButtonText: "Entendido"
                            });
                            //toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        }).fail(function (e) {
                            //toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            if (e.responseText !== null && e.responseText !== "")
                                swal({
                                    title: "Proceso fallido",
                                    text: e.responseText,
                                    type: "error",
                                    confirmButtonText: "Entendido"
                                });
                            else {
                                swal.close();
                                toastr.error(_app.constants.toastr.message.error.task, "Error");
                            }
                        }).always(function () {
                            //$(".btn-submit").removeLoader();
                            //$("#customFile").prop("disabled", false);
                            //mApp.unblock("#upload_modal .modal-content", {})
                            //$("#upload_modal").modal("hide");
                            //$("#fileLabel").html("Buscar archivo...");
                            //$("#uploadForm").resetForm();
                        });
                    });
                },
                allowOutsideClick: () => !swal.isLoading()
            });
        }
    };

    return {
        init: function () {
            datatable.students.init();
            events.init();
        }
    };
}();

$(function() {
    InitApp.init();
});