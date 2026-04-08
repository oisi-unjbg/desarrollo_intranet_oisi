var InitApp = function () {

    var datatable = {
        students: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/reserva-matricula/activas/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        data.term = $("#term_select").val();
                        data.faculty = $("#faculty_select").val();
                        data.career = $("#career_select").val();
                    }
                },
                columns: [
                    {
                        data: "term",
                        title: "Periodo",
                        width: "150px"
                    },
                    {
                        data: "code",
                        title: "Código",
                        width: "150px"
                    },
                    {
                        data: "name",
                        title: "Estudiante"
                    },
                    {
                        data: "career",
                        title: "Escuela Profesional"
                    },
                    {
                        data: "faculty",
                        title: "Facultad"
                    },
                    {
                        data: "startDate",
                        title: "Inicio Reserva"
                    },
                    {
                        data: "endDate",
                        title: "Fin Reserva"
                    },
                    {
                        title: "Archivo",
                        data: null,
                        render: function (data) {
                            if (data.file == null || data.file == "") {
                                return `<button data-id='${data.id}' type='button' class="btn btn-primary m-btn m-btn--icon m-btn--icon-only btn-edit"><i class="la la-edit"></i></a>`;
                            }
                            var url = `/descargar/${data.file}`.proto().parseURL();
                            return `<a href="${url}" class="btn btn-primary btn-sm m-btn m-btn--icon" download><span><i class="la la-download"></i><span> Descargar </span></span></a>`;
                        }
                    }
                ],
                dom: 'Brtip',
                buttons: [
                    {
                        text: 'Excel',
                        action: function () {
                            var button = $(this)[0].node;
                            $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);

                            $.fileDownload(`/admin/reserva-matricula/reporte-excel`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        term: $("#term_select").val(),
                                        faculty: $("#faculty_select").val(),
                                        career: $("#career_select").val()
                                    }
                                }
                            ).done(function () {
                                toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                            })
                                .fail(function () {
                                    toastr.error("Error al descargar el archivo", "Error");
                                })
                                .always(function () {
                                    $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                                });
                        }
                    },
                    {
                        text: 'PDF',
                        action: function () {
                            var button = $(this)[0].node;
                            $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);

                            $.fileDownload(`/admin/reserva-matricula/reporte-pdf`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        term: $("#term_select").val(),
                                        faculty: $("#faculty_select").val(),
                                        career: $("#career_select").val()
                                    }
                                }
                            ).done(function () {
                                toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                            })
                                .fail(function () {
                                    toastr.error("Error al descargar el archivo", "Error");
                                })
                                .always(function () {
                                    $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                                });
                        }
                    }
                ]
            },
            events: {
                onEdit: function () {
                    $("#students_table").on("click", ".btn-edit", function () {
                        var id = $(this).data("id");
                        modal.edit.events.show(id);
                    })
                },
                init: function () {
                    this.onEdit();
                }
            },
            init: function () {
                this.object = $("#students_table").DataTable(this.options);
                datatable.students.events.init();
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var select = {
        term: {
            init: function () {
                $.ajax({
                    url: "/periodos/get".proto().parseURL()
                }).done(function (data) {
                    $("#term_select").select2({
                        data: data.items
                    });

                    if (data.selected !== null) {
                        $("#term_select").val(data.selected);
                        $("#term_select").trigger("change.select2");
                    }

                    datatable.students.init();

                    $("#term_select").on("change", function (e) {
                        datatable.students.reload();
                    });
                });
            }
        },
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

                    select.faculty.events();
                });
            },
            events: function () {
                $("#faculty_select").on("change", function () {
                    var facultyId = $("#faculty_select").val();

                    if (facultyId === _app.constants.guid.empty) {
                        $("#career_select").empty();
                        $("#career_select").select2({
                            placeholder: "Seleccione una escuela",
                            disabled: true
                        });
                    } else {
                        select.career.load($("#faculty_select").val());
                    }

                    datatable.students.reload();
                });
            }
        },
        career: {
            init: function () {
                $("#career_select").select2({
                    placeholder: "Seleccione una facultad"
                });
                select.career.events();
            },
            load: function (faculty) {
                $("#career_select").empty();
                $.ajax({
                    url: `/facultades/${faculty}/carreras/get`.proto().parseURL()
                }).done(function (data) {

                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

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
                    datatable.students.reload();
                });
            }
        },
        init: function () {
            select.term.init();
            select.faculty.init();
            select.career.init();
        }
    };

    var modal = {
        edit: {
            object: $("#edit_modal"),
            events: {
                show: function (id) {
                    modal.edit.object.find("[name='Id']").val(id);
                    modal.edit.object.modal("show");
                },
                onHidden: function () {
                    modal.edit.object.on('hidden.bs.modal', function (e) {
                        modal.edit.object.find("[name='File']").val(null).trigger("change");
                        modal.edit.object.find(".custom-file-label").text("Seleccionar archivo");
                        modal.edit.form.object.resetForm();

                    });
                },
                init: function () {
                    this.onHidden();
                }
            },
            form: {
                object: $("#edit_form").validate({
                    submitHandler: function (formElement, e) {
                        var formData = new FormData(formElement);

                        modal.edit.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                        $.ajax({
                            url: "/admin/reserva-matricula/editar-reserva",
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (data) {
                                datatable.students.reload();
                                modal.edit.object.modal("hide");
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Registro editado satisfactoriamente.",
                                    confirmButtonText: "Aceptar"
                                });
                            })
                            .fail(function (e) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Aceptar",
                                    text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                });
                            })
                            .always(function () {
                                modal.edit.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                            });
                    }
                })
            },
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            modal.edit.init();
        }
    }

    return {
        init: function () {
            select.init();
            modal.init();
        }
    };
}();

$(function () {
    InitApp.init();
});