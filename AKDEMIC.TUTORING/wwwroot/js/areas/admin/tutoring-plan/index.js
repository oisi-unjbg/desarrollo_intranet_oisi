var InitApp = function () {
    var select2 = {
        init: function () {
            this.career.init();
        },
        career: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: ("/api/carreras/get").proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $(".select2-careers").select2({
                        data: result.items
                    });
                });
            }
        },
    };
    var datatable = {
        tutoringPlan: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/admin/plan/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.search = $("#search").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Tutor",
                        data: "fullname"
                    },
                    {
                        title: "Escuela Profesional",
                        data: "career"
                    },
                    {
                        data: null,
                        title: "Plan de Tutoria",
                        orderable: false,
                        render: function (data) {
                            return `<a href="/api/archivos/descargar/${data.url}" target="_blank" class="btn btn-sm m-btn m-btn--icon btn-download" title="Descarga"><i class='flaticon-file'></i></a>`;
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            //Delete
                            template += `<button type="button" `;
                            template += "class='btn btn-danger btn-delete ";
                            template += "m-btn btn-sm  m-btn--icon-only' ";
                            template += " data-id='" + data.id + "'>";
                            template += "<i class='la la-trash'></i></button>";
                            return template;
                        }
                    }
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
                this.events();
            },
            events: function () {
                $("#data-table").on('click', '.btn-delete', function () {
                    var id = $(this).data("id");
                    form.deletePlan(id);
                });
            }
        },
        init: function () {
            this.tutoringPlan.init();
        }
    };
    var form = {
        createTemplate: {
            init: function () {
                $("#plan_form").validate({
                    submitHandler: function (formElement, e) {
                        $("#btnUpload").addLoader();
                        e.preventDefault();
                        let formData = new FormData(formElement);
                        $.ajax({
                            url: $(formElement).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        }).done(function () {
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            $("#btnUpload").removeLoader();
                        }).fail(function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                            $("#btnUpload").removeLoader();

                        }).always(function () {
                            $("#btnUpload").removeLoader();
                        });
                    }
                });
            }
        },
        createPlan: {
            object: $("#add-form").validate({
                submitHandler: function (formElement, e) {
                    $("#btnSave").addLoader();
                    e.preventDefault();
                    let formData = new FormData(formElement);
                    $.ajax({
                        url: $(formElement).attr("action"),
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.tutoringPlan.reload();
                        form.createPlan.clear();
                        $("#btnSave").removeLoader();
                    }).fail(function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                        $("#btnSave").removeLoader();
                    }).always(function () {
                        $("#btnSave").removeLoader();
                    });
                }
            }),
            show: function () {
                $("#btnSave").removeLoader();
                $("#addModal").modal("toggle");
            },
            clear: function () {
                form.createPlan.object.resetForm();
                $(".select2-careers").val(0).trigger("change");
                $("#add-form").find(".custom-file-label").text("Seleccionar archivo");
            },
            events: function () {
                $("#addModal").on("hidden.bs.modal", function () {
                    form.createPlan.clear();
                });
            }
        },
        deletePlan: function (id) {
            swal({
                title: "¿Está seguro?",
                text: "El plan de tutoría será eliminado.",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí, eliminarlo",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar",
                showLoaderOnConfirm: true,
                preConfirm: () => {
                    return new Promise((resolve) => {
                        $.ajax({
                            url: ("/admin/plan/eliminar").proto().parseURL(),
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function (result) {
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "El plan ha sido eliminado con exito",
                                    confirmButtonText: "Excelente"
                                }).then(datatable.tutoringPlan.reload());
                            },
                            error: function (errormessage) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: "El plan presenta información relacionada"
                                });
                            }
                        });
                    });
                },
                allowOutsideClick: () => !swal.isLoading()
            });
        },
        init: function () {
            this.createPlan.events();
            this.createTemplate.init();
        }

    };

    var events = {
        init: function () {
            $("#btn_download").on("click", function () {
                $.fileDownload(`/admin/plan/descargar-plantilla`.proto().parseURL())
                    .done(function () {
                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                    }).fail(function () {
                        toastr.error("No se pudo descargar el archivo", "Error");
                    });
            });
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.tutoringPlan.reload();
            });
        }
    };


    return {
        init: function () {
            datatable.init();
            search.init();
            events.init();
            form.init();
            select2.init();
        }
    };
}();

$(function () {
    InitApp.init();
});